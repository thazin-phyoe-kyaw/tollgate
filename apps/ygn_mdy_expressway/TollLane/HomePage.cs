using System.Reflection;
using TollLane.TollLane;
using Timer = System.Windows.Forms.Timer;
using IV.SlipPrinter;
using IV.Utils;
using TollLane.TollLane.Utils;
using System.Diagnostics;
using TollLane.TollLane.ViewModels;
using TollLane.TollLane.OnScreenKeyboards;
using TollLane.OnScreenKeyboards;
using IV.ZKAnpr;
using CouchDB.Driver.Extensions;
using System.Drawing.Imaging;
using IV.FileMover;
using TollLane.ViewModels;
using IV.Serial;
using System.Reactive.Linq;
using TollLane.Helpers;
using System.Globalization;
using TollLane.Properties;
using System.Windows.Forms;
using IV.TGMSDataContext;
using IV.Interfaces;
using IV.BarrierController;
using TollLane.Utils;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using IV.HuiduGen6;
using System.Net.NetworkInformation;
using System.Runtime;
using Guna.UI2.WinForms;
using GunaTest;
using System.Timers;
using System.Diagnostics.Eventing.Reader;

namespace TollLane                                                                                                                                                                                                                                                               {
    public partial class HomePage : Form {
        private Timer timer;
        //private ICameraPlayer? _cameraPlayer;
        private AnprController3 _anprController;
        private TFIController _tfiController;
        private WeightBridgeReader _weightBridgeReader;
        private LedController _ledController;
        //private BarrierController _barrierController;
        private IBarrierController _barrierController;
        private string _imagePath;
        private string _vehicleId;
        private string _previousVehicleId;
        private Section _section;
        private bool _process;
        private bool _cashprocess;
        private SectionInfo _sectionInfo;
        private string _selectedGate;
        private List<TollFare> _tollFareList;
        private List<FreePassType> _freePassList;
        private List<IV.TGMSDataContext.SubLane> _subLaneList;
        private string _freepassId;
        private Timer buttonTimer;
        // Dictionary<string, string> _freePassDictionary = new Dictionary<string, string>();
        Dictionary<string, string> _subLaneDictionary = new Dictionary<string, string>();
        Dictionary<string, int> _vClassDictionary = new Dictionary<string, int>();
        private System.Timers.Timer _vehicleIdleTimer;
        private string _fromCode;
        private string _toCode;
        private string _vclass;
        private int _totalAmount;
        private bool _isQRPay = false;
        private string _qrslip;
        private int _weight = 0;
        int _idleSec = 0;
        private bool _isVIP = false;
        private FileMoverWithFtp _fileMoverWithFtp;

        // Add a private field for TollLaneContext
        //private TollLaneContext? _context;
        private Lazy<TollLaneContext> _lazyContext;
        private TollLaneContext _context => _lazyContext.Value;

        private string _qrDataBuffer = "";
        private System.Windows.Forms.Timer _qrScanTimer;
        private System.Windows.Forms.Timer _displayTimer;

        private Image[] _barrierStatusImages;

        private readonly ConcurrentQueue<string> _capturingImagePathQueue = new();

        private BarrierStatus _barrierStatus = BarrierStatus.CLOSE;
        private BarrierStatus BarrierStatus {
            get {
                return _barrierStatus;
            }
            set {
                _barrierStatus = value;
                UpdateBarrierStatusBoxImage();
            }
        }


        private readonly AppSettings _settings;
        private System.Timers.Timer? _deviceMonitorTimer;
        private List<Device> _devices;
        private Timer _pingTimer;



        public HomePage() {
            InitializeComponent();
            InitializePingTimer();
            this.AutoScaleMode = AutoScaleMode.None;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            var buttonHandlers = new Dictionary<IButtonControl, Action<object, EventArgs>>
            {
                {vipButton, vipButton_Click },
                {barrierOpenButton, barrierOpenButton_Click },
               // {barrierCloseButton, barrierCloseButton_Click }
            };
            ButtonUtil.AttachButtonHandlers(buttonHandlers);

          
            //buttonTimer = new Timer();
            //buttonTimer.Interval = 1000; // Set the interval to 2 seconds (2000 ms)
            //buttonTimer.Tick += ButtonTimer_Tick;
        }

        //private void ButtonTimer_Tick(object sender, EventArgs e) {
        //    // Re-enable the button and stop the timer
        //    barrierOpenButton.Enabled = true;
        //    buttonTimer.Stop();
        //}

        protected void PerformRuntimeInitialization() {
            if (DesignModeHelper.IsInDesignMode(this)) {
                return;
            }

            // Initialize the context in the constructor
            _lazyContext = new Lazy<TollLaneContext>(() => TollLaneContext.Create(AppState.Instance.Settings.DBUrl, AppState.Instance.Settings.DBUserName, AppState.Instance.Settings.DBPwd));

            InitializeTimer();

            var version = Assembly.GetExecutingAssembly().GetName().Version;
            if (version != null) {
                labelTollLaneName.Text = String.Format($"{AppState.Instance.TollLane.Name}-{AppState.Instance.TollLane.Direction}");
                this.Text = String.Format($"Tollgate Management System v{version.Major}.{version.Minor}.{version.Revision}-Cashier");
                labelCashier.Text = AppState.Instance.User.name;
                labelGateName.Text = AppState.Instance.TollLane.TollGateName;

                labelAppName.Text = String.Format($"Tollgate Management System v{version.Major}.{version.Minor}");
            }
            linkLabelIntellivale.Links.Add(0, 20, "http://www.intellivale.com");
            PreviousGateLabel.Visible = false;
            NextGateOneLabel.Visible = false;
            NextGateLabel.Visible = false;
            hiddenTextBox.Visible = false;
            //this.KeyPress += HomePage_KeyPress;

            //QR Scanner
            this.KeyPreview = true;
            this.KeyPress += HomePage_KeyPress;
            _qrScanTimer = new System.Windows.Forms.Timer();
            _qrScanTimer.Interval = 200; // 200 milliseconds
            _qrScanTimer.Tick += QrScanTimer_Tick;

            _vehicleIdleTimer = new System.Timers.Timer();
            _vehicleIdleTimer.Interval = 1000;
            _vehicleIdleTimer.Elapsed += VehicleIdleTimer_Elapsed;

            Load += HomePage_Load;

            _barrierStatusImages = new Image[] {
                Resource.barrier_down,
                Resource.barrier_up,
                Resource.barrier_up_vip
            };


            pictureBoxBarrierStatus.BackColor = Color.Transparent;
        }

        private void UpdateBarrierStatusBoxImage() {
            pictureBoxBarrierStatus.InvokeIfRequired(c => c.Image = _barrierStatusImages[(int)BarrierStatus]);
        }

        public void CopyControlProperties(Form sourceForm) {
            foreach (Control sourceControl in sourceForm.Controls) {
                Control targetControl = this.Controls.Find(sourceControl.Name, true).FirstOrDefault();
                if (targetControl != null) {
                    targetControl.Location = sourceControl.Location;
                    targetControl.Size = sourceControl.Size;
                }
            }
        }

        private void VehicleIdleTimer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e) {
            _idleSec++;

            if (_idleSec > AppState.Instance.DisplayIdelSec) {
                _idleSec = 0;
                _vehicleIdleTimer.Stop();
                Clear();
            }
        }


        private void HomePage_KeyPress(object? sender, KeyPressEventArgs e) {
            _qrDataBuffer += e.KeyChar;
            _qrScanTimer.Stop();
            _qrScanTimer.Start();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            if (keyData == Keys.Enter) {
                Debug.WriteLine($"ProcessCmdKey : Enter");
                _qrDataBuffer += '\n';
                return true; // Indicate that the key was handled
            }
            else {
                return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        private void QrScanTimer_Tick(object? sender, EventArgs e) {
            try {
                _qrScanTimer.Stop();
                string qrData = _qrDataBuffer.Trim();
                if (qrData.Length > 0 && qrData.EndsWith('\n')) {
                    qrData = qrData.TrimEnd('\n');
                }
                if (!string.IsNullOrWhiteSpace(qrData)) {
                    ApplyQRCodeProcess(qrData);
                }
            }
            catch { }
            finally {
                _qrDataBuffer = "";
            }
        }

        private void HomePage_Load(object? sender, EventArgs e) {
            hiddenTextBox.Focus();
            LoadSection();
            //LoadSectionAsync();
            LoadData();
            LoadTables();

            UpdateBarrierStatusBoxImage();
            EnableButtonsUI(false);
            PingBarrier();
            PingTFI();
            PingServer();

            try {
                InitializeANPRController();
                InitializeBarrierController();

                if (AppState.Instance.TFIType == "Serial") {
                    _tfiController = new TFIController(AppState.Instance.TollLane.TFICOMPort, AppState.Instance.TollLane.IsWeightLane);
                    _tfiController.Initialize();
                }

                _ledController = new LedController(AppState.Instance.LedIp, AppState.Instance.Size, AppState.Instance.LineHeight, AppState.Instance.ScreenColor);
                //var barrierConfig = BarrierHelper.CreateConfig();                                                                                                                                                                                                                                  
                //if (barrierConfig != null) {
                //    _barrierController = BarrierControllerFactory.Create(barrierConfig); // new BarrierController(AppState.Instance.TollLane.BarrierCOMPort);
                //    _barrierController.Initialize();
                //}

                if (AppState.Instance.TollLane.IsWeightLane && AppState.Instance.TollLane.WeightBridgeCOMPort != null) {
                    _weightBridgeReader = new WeightBridgeReader(AppState.Instance.TollLane.WeightBridgeCOMPort);
                    _weightBridgeReader.WeightData.DistinctUntilChanged().Subscribe(w => {
                        //display to screen
                        labelWeight.InvokeIfRequired(c => c.Text = w.ToString());

                        if (AppState.Instance.TFIType == "Serial") {
                            _tfiController?.DisplyWeight(w);
                        }
                        else {
                            _weight = w;
                        }
                    });
                    _weightBridgeReader.OpenPort();
                    _weightBridgeReader.StartReading(64);
                }

                _fileMoverWithFtp = new FileMoverWithFtp(AppState.Instance.ImageBaseDir, AppState.Instance.FTPServerIP, "/", AppState.Instance.FTPServerUserName, AppState.Instance.FTPServerPassword);
            }
            catch (Exception ex) {
                // MessageBox.Show(ex.ToString());
            }

        }

        #region Display

        private void DisplayUI(string vehicleId) {
            if (vehicleId != _vehicleId) {
                Clear();

                this.InvokeIfRequired((HomePage) => {
                    labelNumberPlate.Text = vehicleId ?? "";
                    _vehicleId = vehicleId;
                });

                //Action displayAction = () => {
                //    labelNumberPlate.Text = vehicleId ?? "";
                //    _vehicleId = vehicleId;
                //};

                //if (this.InvokeRequired) {
                //    this.Invoke(displayAction);
                //}

                //else {
                //    this.Invoke(displayAction);
                //}
            }
            //if (AppState.Instance.TFIType == "Network") {
            //    DisplayLEDAsync(vehicleId, "", "", "");
            //}

        }

        private void EnableButtonsUI(bool btnStatus) {
            this.InvokeIfRequired((HomePage) => {
                cashButton.Enabled = btnStatus;
                freeButton.Enabled = btnStatus;
                voucherButton.Enabled = btnStatus;
            });

            //Action displayAction = () => {
            //    cashButton.Enabled = btnStatus;
            //    freeButton.Enabled = btnStatus;
            //};

            //if (this.InvokeRequired) {
            //    this.Invoke(displayAction);
            //}
            //else {
            //    this.Invoke(displayAction);
            //}
        }
        private void DisplayVClass(string vclass) {
            this.InvokeIfRequired((HomePage) => {
                labelClass.Text = vclass ?? "";
            });

            //Action displayAction = () => {
            //    labelClass.Text = vclass ?? "";
            //};

            //if (this.InvokeRequired) {
            //    this.Invoke(displayAction);
            //}
            //else {
            //    this.Invoke(displayAction);
            //}
        }


        private void DisplayQR(string vclass, string from, string to) {
            this.InvokeIfRequired((HomePage) => {
                labelClass.Text = vclass ?? "";
                labelFromGate.Text = from ?? "";
                labelToGate.Text = to ?? "";
            });

            //Action displayAction = () => {
            //    labelClass.Text = vclass ?? "";
            //    labelFromGate.Text = from ?? "";
            //    labelToGate.Text = to ?? "";

            //};

            //if (this.InvokeRequired) {
            //    this.Invoke(displayAction);
            //}
            //else {
            //    this.Invoke(displayAction);
            //}
        }

        private void DisplayClassUI(string vclass, string amount) {
            EnableButtonsUI(true);
            this.InvokeIfRequired((homePage) => {
                if (_vehicleId != null) {
                    if (vclass != null) {
                        labelClass.Text = vclass ?? "";
                        labelTotalAmount.Text = $"{amount} K" ?? "0";
                    }
                    if (_fromCode != null && _toCode != null) {
                        labelFromGate.Text = _fromCode.ToString() ?? "";
                        labelToGate.Text = _toCode.ToString() ?? "";
                    }
                }
            });

            //Action displayAction = () => {
            //    if (_vehicleId != null) {
            //        if (vclass != null) {
            //            labelClass.Text = vclass ?? "";
            //            labelTotalAmount.Text = $"{amount} K" ?? "0";
            //        }
            //        if (_fromCode != null && _toCode != null) {
            //            labelFromGate.Text = _fromCode.ToString() ?? "";
            //            labelToGate.Text = _toCode.ToString() ?? "";
            //        }
            //    }
            //};

            //if (this.InvokeRequired) {
            //    this.Invoke(displayAction);
            //}
            //else {
            //    this.Invoke(displayAction);
            //}
        }

        private void DisplayAllowWeightUI(string vclass) {
            if (_vClassDictionary.ContainsKey(vclass)) {
                var allowWeight = _vClassDictionary[vclass];
                this.InvokeIfRequired((homePage) => {
                    if (_vehicleId != null && vclass != null) {
                        labelAllowWeight.Text = allowWeight.ToString();
                    }
                });

                //Action displayAction = () => {
                //    if (_vehicleId != null && vclass != null) {
                //        labelAllowWeight.Text = allowWeight.ToString();
                //    }
                //};

                //if (this.InvokeRequired) {
                //    this.Invoke(displayAction);
                //}
                //else {
                //    this.Invoke(displayAction);
                //}
                EnableButtonsUI(true);
            }

        }

        private void DisplayWeightUI(int weight) {
            this.InvokeIfRequired((homePage) => {
                if (_vehicleId != null && _vclass != null) {
                    labelWeight.Text = weight.ToString();
                }
            });

            //Action displayAction = () => {
            //    if (_vehicleId != null && _vclass != null) {
            //        labelWeight.Text = weight.ToString();
            //    }
            //};

            //if (this.InvokeRequired) {
            //    this.Invoke(displayAction);
            //}
            //else {
            //    this.Invoke(displayAction);
            //}
        }

        private void DisplayGateUI() {
            this.InvokeIfRequired((homePage) => {
                if (_vehicleId != null) {
                    if (_fromCode != null && _toCode != null) {
                        labelFromGate.Text = _fromCode.ToString() ?? "";
                        labelToGate.Text = _toCode.ToString() ?? "";
                    }
                }
            });

            //Action displayAction = () => {
            //    if (_vehicleId != null) {
            //        if (_fromCode != null && _toCode != null) {
            //            labelFromGate.Text = _fromCode.ToString() ?? "";
            //            labelToGate.Text = _toCode.ToString() ?? "";
            //        }
            //    }
            //};

            //if (this.InvokeRequired) {
            //    this.Invoke(displayAction);
            //}
            //else {
            //    this.Invoke(displayAction);
            //}
        }

        private void NumberPlateClear() {
            this.InvokeIfRequired((homePage) => {
                labelNumberPlate.Text = string.Empty;
                labelFromGate.Text = string.Empty;
                labelToGate.Text = string.Empty;
                labelTotalAmount.Text = "0 K";
            });

            //Action displayAction = () => {
            //    labelNumberPlate.Text = string.Empty;
            //    labelFromGate.Text = string.Empty;
            //    labelToGate.Text = string.Empty;
            //    labelTotalAmount.Text = "0 K";
            //};

            //if (this.InvokeRequired) {
            //    this.Invoke(displayAction);
            //}
            //else {
            //    this.Invoke(displayAction);
            //}
        }

        private void DisplayLED(string vehicleId, string vehicleClass, string amount, string FreePassName) {
            var ledMessage = "";

            string weightPart = _weight > 0 ? $"W-{_weight}" : string.Empty;
            if (!String.IsNullOrWhiteSpace(vehicleClass)) {
                ledMessage = $"{vehicleId}{AppState.Instance.PriceLEDFormat}|Class {vehicleClass}{AppState.Instance.PriceLEDFormat}|{weightPart}{AppState.Instance.PriceLEDFormat}|{amount}{AppState.Instance.PriceLEDFormat}";
                if (!string.IsNullOrEmpty(FreePassName)) {
                    if (FreePassName == "QR") {
                        ledMessage = $"{vehicleId}{AppState.Instance.PriceLEDFormat}|Class {vehicleClass}{AppState.Instance.PriceLEDFormat}|{weightPart}{AppState.Instance.PriceLEDFormat}|QR{AppState.Instance.PriceLEDFormat}";
                    }
                    else {
                        ledMessage = $"{vehicleId}{AppState.Instance.PriceLEDFormat}|Class {vehicleClass}{AppState.Instance.PriceLEDFormat}|{weightPart}{AppState.Instance.PriceLEDFormat}|FREE{AppState.Instance.PriceLEDFormat}";
                    }

                }
            }
            else {
                ledMessage = $"{vehicleId}{AppState.Instance.PriceLEDFormat}|{vehicleClass}{AppState.Instance.PriceLEDFormat}|{weightPart}{AppState.Instance.PriceLEDFormat}|{amount}{AppState.Instance.PriceLEDFormat}";
            }

            var ledMesFormat = new LedMessage(ledMessage);
            if (ledMesFormat.LedLines.Count > 0) {
                _ledController.DisplayText(ledMesFormat.LedLines);
            }

        }

        private void DisplayLEDEachLine(string text, int linenumber) {
            var ledMessage = LEDFormatAndLineNo(text, linenumber);
            var ledMesFormat = new LedMessage(ledMessage);
            if (ledMesFormat.LedLines.Count > 0) {
                _ledController.DisplayText(ledMesFormat.LedLines);
            }
        }

        private async void DisplayLEDLine(string text, int linenumber) {

            await Task.Run(() => {
                DisplayLEDEachLine(text, linenumber);
            });

        }

        private async Task DisplayLEDAsync(string vehicleId, string vehicleClass, string amount, string FreePassName) {

            await Task.Run(() => {
                DisplayLED(vehicleId, vehicleClass, amount, FreePassName);
            });

        }

        private void LabelClassClear() {
            this.InvokeIfRequired((homePage) => {
                labelClass.Text = string.Empty;
            });

            //Action displayAction = () => {
            //    labelClass.Text = string.Empty;
            //};

            //if (this.InvokeRequired) {
            //    this.Invoke(displayAction);
            //}
            //else {
            //    this.Invoke(displayAction);
            //}
        }

        #endregion

        #region Function

        private void InitializeANPRController() {
            Task.Run(() => {
                try {
                    _anprController = new AnprController3(AppState.Instance.CameraIp, AppState.Instance.CameraPort);
                    IntPtr handle = IntPtr.Zero;

                    // Invoke to get the handle on the UI thread
                    labelVideoContainer.Invoke((System.Windows.Forms.MethodInvoker)delegate {
                        handle = labelVideoContainer.Handle;
                    });

                    _anprController.Initialize(handle);
                    _anprController.RecogizedNumberPlateEvent += AnprController_RecogizedNumberPlateEvent;
                    _anprController.LPRCCaptureJpgEvent += AnprController_LPRCCaptureJpgEvent;
                }
                catch (Exception ex) {
                    Console.WriteLine(ex.ToString());
                }
            });
        }

        private void InitializeBarrierController() {
            Task.Run(() => {
                try {
                    var barrierConfig = BarrierHelper.CreateConfig();
                    if (barrierConfig != null) {
                        _barrierController = BarrierControllerFactory.Create(barrierConfig); // new BarrierController(AppState.Instance.TollLane.BarrierCOMPort);
                        _barrierController.Initialize();
                        //  MessageBox.Show("Controller Initialized");
                    }
                }
                catch (Exception ex) {
                    Console.WriteLine(ex.ToString());
                    MessageBox.Show(ex.ToString());
                }
            });
        }

        private void LoadSectionAsync() {
            Task.Run(() => {
                try {
                    LoadSection();
                }
                catch (Exception ex) {
                    Console.WriteLine(ex.ToString());
                }
            });
        }

        private void AnprController_RecogizedNumberPlateEvent(object sender, RecogizedNumberPlateEvent2Args e) {
            try {
                var numberPlate = e.CarInfo.NumberPlate;
                DisplayUI(numberPlate);
                var dateFolder = DateTime.Now.ToString("yyyyMMdd");
                var folderName = Path.Combine(AppState.Instance.ImageBaseDir, dateFolder);
                var fileName = $"{numberPlate}_{DateTime.Now:yyyyMMddHHmmss}.jpg";

                if (!Directory.Exists(folderName))
                    Directory.CreateDirectory(folderName);

                var fullPath = Path.Combine(folderName, fileName);
                var resizedImage = ImageUtil.ResizeImage2(e.CarInfo.Image, 1024, 1024);
                resizedImage.Save(fullPath, ImageFormat.Jpeg);

                _imagePath = Path.Combine(dateFolder, fileName);
                if (AppState.Instance.TFIType == "Network") {
                    DisplayLEDLine(_vehicleId, 1);
                }
            }
            catch (Exception ex) { }
        }

        private void AnprController_LPRCCaptureJpgEvent(object sender, LPRCCaptureJpgEventArgs e) {
            if (_capturingImagePathQueue.TryDequeue(out var fullPath)) {
                //var plate = e.LicensePlate;
                var resizedImage = ImageUtil.ResizeImage2(e.Image, 1024, 1024);
                resizedImage.Save(fullPath, ImageFormat.Jpeg);
            }
        }

        private void LoadTables() {
            try {
                int maxrow = 100;
                //var tollfares = _context.TollFares.ToList();
                var tollfare = _context.TollFares.Take(maxrow).ToList();
                if (tollfare != null) {
                    _tollFareList = tollfare;
                }

                //var freepass = _context.FreePassTypes.ToList();
                //if (freepass != null) {
                //    _freePassList = freepass;
                //    freepass.ForEach(v => { _freePassDictionary.Add(v.name, v._id); });
                //}
                var subLaneList = _context.SubLane.ToList();
                if (subLaneList != null) {
                    _subLaneList = subLaneList;
                    subLaneList.ForEach(v => { _subLaneDictionary.Add(v.name, v.id); });
                }

                var vlassList = _context.VehicleClasses.ToList();
                if (vlassList != null) {
                    vlassList.ForEach(v => { _vClassDictionary.Add(v.ClassCode, v.AllowWeight); });
                }

            }
            catch {

            }

        }



        private void LoadData() {
            var tollLane = AppState.Instance.TollLane;

            var previousGate = tollLane.PreviousGateCode;
            var nextFirstGate = tollLane.NextFirstGateCode;
            var nextSecondGate = tollLane.NextSecondGateCode;

            CurrentGateLabel.Text = tollLane.CurrentGateCode;

            UpdateLabel(PreviousGateLabel, previousGate);
            UpdateLabel(NextGateOneLabel, nextFirstGate);
            UpdateLabel(NextGateLabel, nextSecondGate);
        }

        private void UpdateLabel(Guna2Button label, string gateCode) {
            if (!string.IsNullOrEmpty(gateCode) && label != null) {
                label.Text = gateCode;
                label.Visible = true;
            }
        }

        private void ClearScreen() {
            _vclass = null;
            NumberPlateClear();
        }

        private async void getTollFare(string vclass) {
            var tollfare = _tollFareList.Find(t => t.FromCode == _fromCode && t.ToCode == _toCode && t.VehicleClass == vclass);
            _totalAmount = tollfare?.Fare ?? 0;
            DisplayClassUI(vclass, (tollfare?.Fare).ToString() ?? "");
            if (Convert.ToInt32(vclass) > 4) {
                DisplayAllowWeightUI(vclass);
            }
            if (AppState.Instance.TFIType == "Network") {
                await DisplayLEDAsync(_vehicleId, vclass, $"{_totalAmount} K", "");
            }
            else {
                _tfiController?.DisplayTollFare(_totalAmount);
            }
        }

        private String PrintSlip(string vehicleId, string vehicleClass, int amount, string slipnumber, int weight, string section, string from, string to) {
            try {
                var price = Convert.ToInt32(amount);
                var date = DateTime.Now.ToDateOnlyStr();
                var time = DateTime.Now.ToTimeOnlyStr();
                var printlines = PrintHelper.GetSlipHeader();

                var header1Line = new PrintLine(AppState.Instance.SlipHeader1) {
                    FontType = FontType.PyiHtaungSu,
                    FontSize = 12,
                };
                printlines.Add(header1Line);

                var header2Line = new PrintLine(AppState.Instance.SlipHeader2) {
                    FontType = FontType.PyiHtaungSu,
                    FontSize = 12,
                };
                printlines.Add(header2Line);
                printlines.Add(new PrintLine(($"{AppState.Instance.TollLane?.TollGateName}, {AppState.Instance.TollLane?.Name}")));
                printlines.Add(new PrintLine($"{DateTime.Now.ToStr()}"));

                var vehicleIdLine = new PrintLine($"{vehicleId}") {
                    FontSize = 14,
                    IsBold = true
                };

                printlines.Add(vehicleIdLine);
                //printlines.Add(new PrintLine(""));
                printlines.Add(new PrintLine($"Voucher : {slipnumber}", $"Section : {section}"));
                //printlines.Add(new PrintLine($"Section No :", $"{section}"));
                //printlines.Add(new PrintLine("License Plate :", $"{vehicleId}"));
                printlines.Add(new PrintLine($"From : {from}, To : {to}", $"Class : {vehicleClass}"));
                printlines.Add(new PrintLine($"Weight :", $"{weight}"));
                //printlines.Add(new PrintLine($"From : {from}", $"To : {to}"));
                //printlines.Add(new PrintLine($"To :", $"{to}"));
                printlines.Add(new PrintLine($"Charge :", $"Ks {price.ToString("#,##0")}"));

                printlines.Add(new PrintLine("_QR_", $"V-{slipnumber},S-{section},L-{vehicleId},F-{from},T-{to},C-{vehicleClass},F{amount},W-{weight},D-{date},T-{time},G-{AppState.Instance.GateId},N-{AppState.Instance.TollLaneId}"));
                var slipPrinter = new SlipPrinter(printlines, 0);
                slipPrinter.PrintAsync();
                return "success";
            }
            catch (Exception ex) {
                return "error";
            }
        }

        private void PrintSectionSlip() {
            try {
                if (_sectionInfo != null) {
                    var records = SectionDetailReport(_sectionInfo.section);
                    var price = Convert.ToInt32(_sectionInfo.SectionTotalAmount);
                    var printlines = PrintHelper.GetSlipHeader();
                    printlines.Add(new PrintLine(AppState.Instance.SlipHeader1));
                    printlines.Add(new PrintLine(AppState.Instance.SlipHeader2));
                    printlines.Add(new PrintLine($"{AppState.Instance.TollLane?.TollGateName}"));
                    printlines.Add(new PrintLine($"{AppState.Instance.TollLane?.Name}-{AppState.Instance.TollLane?.Direction}"));
                    printlines.Add(new PrintLine($"Section Report [{_sectionInfo.section}]"));

                    printlines.Add(new PrintLine($"{_sectionInfo.SectionStartTime.ToSlipStr()} To {DateTime.Now.ToSlipStr()}"));
                    printlines.Add(new PrintLine());
                    if (records.Length > 0) {
                        foreach (var record in records) {
                            printlines.Add(new PrintLine($"Class-{(Convert.ToInt16(record.VehicleClassCode)).ToString("D2")}   {record.SublaneName}   {record.TollFareType}   {record.Count}", $" {record.Amount}"));
                        }
                        printlines.Add(new PrintLine());
                    }

                    //printlines.Add(new PrintLine("Section:", $"{_sectionInfo.section}"));
                    printlines.Add(new PrintLine("Pay Car:", $"{_sectionInfo.payCar}"));
                    printlines.Add(new PrintLine("Free Car", $"{_sectionInfo.freeCar}"));
                    printlines.Add(new PrintLine("Handwriting", $"{_sectionInfo.voucherCar}"));
                    printlines.Add(new PrintLine("QR Car", $"{_sectionInfo.qrCar}"));
                    printlines.Add(new PrintLine("VIP Car", $"{_sectionInfo.vipCar}"));
                    printlines.Add(new PrintLine("Manual", $"{_sectionInfo.manualCar}"));
                    printlines.Add(new PrintLine());
                    printlines.Add(new PrintLine($"Total Count", $"{_sectionInfo.sectionTotalCount + _sectionInfo.vipCar + _sectionInfo.manualCar}"));
                    printlines.Add(new PrintLine($"Total Amount", $"Ks {price.ToString("#,##0")}"));
                    printlines.Add(new PrintLine(""));
                    var slipPrinter = new SlipPrinter(printlines, 0);
                    slipPrinter.PrintAsync();
                }
            }
            catch (Exception ex) { }
        }

        private void LoadSection() {
            string tollLaneId = AppState.Instance.TollLane?._id;
            var sections = _context.Sections.ToList();
            var section = sections.FirstOrDefault(s => s.laneId == tollLaneId);
            _section = section;
            if (section != null) {
                var startTime = _context.SectionDetail.Take(10000).Where(t => t.section == section.count && t.laneId == AppState.Instance.TollLane._id).ToList();
                var payCar = _context.TollRecords.Take(100000).Where(t => t.section == section.count && t.totalFare > 0 && t.tollLaneId == AppState.Instance.TollLane._id).ToList().Count();
                var freeCar = _context.TollRecords.Take(100000).Where(t => t.section == section.count && t.isFreePass == true && t.freePass == "General" && t.tollLaneId == AppState.Instance.TollLane._id).ToList().Count();
                var voucherCar = _context.TollRecords.Take(100000).Where(t => t.section == section.count && t.isFreePass == true && t.freePass == "Handwriting" && t.tollLaneId == AppState.Instance.TollLane._id).ToList().Count();
                var qrCar = _context.TollRecords.Take(100000).Where(t => t.section == section.count && t.isQR == true && t.tollLaneId == AppState.Instance.TollLane._id).ToList().Count();
                var TotalCount = _context.TollRecords.Take(100000).Where(t => t.section == section.count && t.tollLaneId == AppState.Instance.TollLane._id).ToList().Count();
                var vipCar = _context.BarrierActions.Take(100000).Where(t => t.section == section.count && t.type == "VIP" && t.laneId == AppState.Instance.TollLane._id).ToList().Count();
                var manualCar = _context.BarrierActions.Take(100000).Where(t => t.section == section.count && t.type == "OPEN" && t.laneId == AppState.Instance.TollLane._id).ToList().Count();
                var totalAmount = _context.TollRecords.Take(100000).Where(t => t.section == section.count && t.totalFare > 0 && t.tollLaneId == AppState.Instance.TollLane._id).ToList().Sum(s => s.totalFare);
                _sectionInfo = new SectionInfo {
                    section = section.count,
                    payCar = payCar,
                    freeCar = freeCar,
                    voucherCar = voucherCar,
                    qrCar = qrCar,
                    vipCar = vipCar,
                    manualCar = manualCar,
                    sectionTotalCount = TotalCount,
                    SectionTotalAmount = totalAmount,
                    SectionStartTime = startTime.Count > 0 ? startTime[0].StartTime : DateTime.Now,
                };

                this.InvokeIfRequired((homePage) => {
                    sectionLabel.Text = (section.count).ToString();
                    payCarLabel.Text = payCar.ToString();
                    freeCarLabel.Text = freeCar.ToString();
                    qrCarLabel.Text = qrCar.ToString();
                    vipCarLabel.Text = vipCar.ToString();
                    sectionAmountLabel.Text = totalAmount.ToString();
                    VoucherCarLabel.Text = voucherCar.ToString();
                });
            }
        }


        private SectionDetailVM[] SectionDetailReport(int sectionCount) {
            var records = _context.TollRecords.Take(100000).Where(t => t.section == sectionCount && t.tollLaneId == AppState.Instance.TollLane._id && !t.isQR).ToList();
            var groupedRecords = records
       .GroupBy(r => r.vehicleClassCode)
       .SelectMany(vehicleClassGroup => vehicleClassGroup
           .GroupBy(r => r.sublaneName)
           .SelectMany(sublaneGroup => sublaneGroup
               .GroupBy(r => r.totalFare > 0 ? "Cash" : "Free")
               .Select(tollFareGroup => new SectionDetailVM {
                   VehicleClassCode = vehicleClassGroup.Key,
                   SublaneName = sublaneGroup.Key,
                   TollFareType = tollFareGroup.Key, // Assuming TollFareType property exists in SectionDetailVM
                   Count = tollFareGroup.Count(),
                   Amount = tollFareGroup.Sum(r => r.totalFare)
               })
           )
       )
        .OrderBy(vm => Convert.ToInt32(vm.VehicleClassCode))
       .ToArray();

            return groupedRecords;
        }

        protected virtual void InitializeTimer() {
            labelDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            timer = new Timer();
            timer.Interval = 1000; // Set the timer to tick every 1000ms (1 second)
            timer.Tick += UpdateTime; // Attach the event handler
            timer.Start(); // Start the timer
            UpdateTime(null, new EventArgs()); // Initial time display
        }

        private void UpdateTime(object? sender, EventArgs e) {
            labelTime.InvokeIfRequired(ctrl => ctrl.Text = DateTime.Now.ToString("hh:mm:ss tt"));
        }

        private async void processBarrierAction(string type) {
            try {
                int section = Convert.ToInt32(sectionLabel.Text);
                var barrierRecord = new BarrierAction {
                    type = type,
                    section = section,
                    time = DateTime.Now,
                    laneId = AppState.Instance.TollLane._id,
                    laneName = AppState.Instance.TollLane.Name,
                    gateId = AppState.Instance.GateId,
                    gateName = AppState.Instance.TollLane.TollGateName,
                };
                if (barrierRecord != null) {
                    await _context.BarrierActions.AddAsync(barrierRecord);
                }
                // Update properties
            }
            catch (Exception ex) {
                Console.WriteLine(ex.ToString());
            }
        }

        private async void DataSave() {
            try {
                var vehicleId = _vehicleId;
                var vehicleClass = _vclass;
                var totalfare = _totalAmount;
                var section = sectionLabel.Text;
                var weight = 0;
                var allowedWeight = 0;
                var isLoadedVehicle = false;
                var isFreePass = false;
                var qrPay = _isQRPay;
                if (!String.IsNullOrEmpty(vehicleId) && !String.IsNullOrEmpty(vehicleClass) && vehicleId != _previousVehicleId && _cashprocess == false) {
                    _cashprocess = true;
                    var slipnumber = "";
                    var freepassId = "";
                    var freepassName = "";
                    weight = Convert.ToInt32(labelWeight.Text ?? "0");
                    if (weight > 0) {
                        isLoadedVehicle = true;
                        allowedWeight = Convert.ToInt32(labelAllowWeight.Text ?? "0");
                    }

                    _previousVehicleId = vehicleId;
                    if (!String.IsNullOrEmpty(_freepassId)) {
                        freepassName = _freepassId;
                        freepassId = "1";
                        totalfare = 0;
                        isFreePass = true;
                    };
                    var date = DateTime.Now;
                    if (!String.IsNullOrEmpty(vehicleId) && !String.IsNullOrEmpty(vehicleClass)) {
                        if (!qrPay) {
                            var slip = _context.SystemData.FirstOrDefault(s => s.name == AppState.Instance.LaneId);
                            if (slip != null) {
                                var doc = await _context.SystemData.FindAsync(slip._id);
                                var slipno = slip.value + 1;
                                slipnumber = $"{AppState.Instance.LaneId}{slipno.ToString()}";
                                var systemDataRecord = new SystemData {
                                    _id = slip._id,
                                    _rev = slip._rev,
                                    name = slip.name,
                                    value = slipno
                                };
                                if (string.IsNullOrEmpty(systemDataRecord._id)) {
                                    throw new InvalidOperationException("The document _id cannot be null or empty.");
                                }
                                await _context.SystemData.AddAsync(systemDataRecord);
                            }
                        }

                        var subLane = $"{_fromCode}-{_toCode}";
                        if (_subLaneDictionary.ContainsKey(subLane)) {
                            var subLaneId = _subLaneDictionary[subLane];
                            var cashier = AppState.Instance.User.name;
                            var tollrecord = new TollRecord {
                                vehicleId = vehicleId,
                                vehicleClassCode = vehicleClass,
                                totalFare = totalfare,
                                createdAt = date,
                                tollFare = totalfare,
                                cashier = AppState.Instance.User.name,
                                freePass = freepassName,
                                freePassId = freepassId,
                                tollLaneId = AppState.Instance.TollLane._id,
                                tollLaneName = AppState.Instance.TollLane.Name,
                                tollGateName = AppState.Instance.TollLane.TollGateName,
                                tollGateId = AppState.Instance.GateId,
                                fromGateCode = _fromCode,
                                fromGateName = _fromCode,
                                toGateCode = _toCode,
                                toGateName = _toCode,
                                section = Convert.ToInt32(section),
                                slipNumber = qrPay ? _qrslip : slipnumber,
                                weight = weight,
                                allowedWeight = allowedWeight,
                                IsLoadedVehicle = isLoadedVehicle,
                                isFreePass = isFreePass,
                                imagePath = !string.IsNullOrEmpty(_imagePath) ? _imagePath : "MANUAL",
                                directionName = AppState.Instance.DirecitonName,
                                sublaneName = subLane,
                                sublaneId = subLaneId,
                                isQR = qrPay,
                            };
                            var saveRecord = await _context.TollRecords.AddAsync(tollrecord);
                            if (saveRecord != null && !string.IsNullOrEmpty(saveRecord.Id)) {
                                if (string.IsNullOrEmpty(freepassName) && !qrPay) {
                                    var printrecord = PrintSlip(vehicleId, vehicleClass, totalfare, slipnumber, weight, section, _fromCode, _toCode);
                                    if (printrecord != null) {
                                        BarrierOpen();
                                        Clear();
                                    }
                                }
                                else {

                                    BarrierOpen();
                                    Clear();

                                }
                                LoadSection();
                                EnableButtonsUI(false);
                            }
                        }
                    }
                    _cashprocess = false;
                }
            }
            finally {
                _cashprocess = false;
                //Clear();
            }
        }

        private async void BarrierOpen() {
            //  Thread.Sleep(400);
            _barrierController.Open();
        }

        private async void Clear() {
            _freepassId = null;
            _vclass = null;
            _vclass = null;
            _totalAmount = 0;
            _isQRPay = false;
            NumberPlateClear();
            LabelClassClear();
            _qrslip = null;
            _vehicleId = null;
            _imagePath = "Manual";
            _weight = 0;
            _fromCode = null;
            _toCode = null;
            _imagePath = null;
            EnableButtonsUI(false);

            // labelTotalAmount.Text = "0 K";
            labelAllowWeight.Text = "0";
        }

        private async void ApplyQRCodeProcess(string qrCode) {
            try {
                var todayDateOnly = DateTime.Now.ToDateOnlyStr();
                var qrArr = qrCode.Split(",");

                var from = qrArr[3].Split("-");
                var to = qrArr[4].Split("-");
                var classes = qrArr[5].Split("-");
                var fares = qrArr[6].Split("-");
                var weight = qrArr[7].Split("-");
                var date = qrArr[8].Split("-");
                var time = qrArr[9].Split("-");
                var vehicleId = qrArr[2].Split("-");
                var slipNumber = qrArr[0].Split("-");
                var slip = slipNumber[1];

                var numberPlate = "";
                if (vehicleId.Length > 2) {
                    numberPlate = $"{vehicleId[1]}-{vehicleId[2]}";
                }
                else {
                    numberPlate = vehicleId[1];
                }
                DisplayUI(numberPlate);
                _qrslip = slip;
                var Wg = weight[1];
                var dateOnly = date[1];
                var timeOnly = time[1];
                var dateTime = ToDateTime(dateOnly, timeOnly);
                _vehicleId = numberPlate;
                _fromCode = from[1];
                _toCode = to[1];
                _vclass = classes[1];
                var vclass = classes[1];
                var tollfare = 0;
                if (fares.Length > 1) {
                    tollfare = Convert.ToInt32(fares[1]);
                }
                else {
                    var tf = fares[0].Substring(1);
                    tollfare = Convert.ToInt32(tf);
                }



                //if (dateOnly == todayDateOnly) {            

                if (to[1].ToString() == AppState.Instance.GateCode || to[1].ToString() == AppState.Instance.NextFirstGate) {
                    if (dateTime >= DateTime.Now && _fromCode != AppState.Instance.GateCode) {
                        //var record = _context.TollRecords.Take(1).FirstOrDefault(s => s.slipNumber == _qrslip && s.isQR == true);
                        //if (record == null) {
                        // CaptureImage(_vehicleId);
                        CapturePng(_vehicleId);
                        _isQRPay = true;
                        _totalAmount = 0;
                        _idleSec = 0;
                        _vehicleIdleTimer.Start();
                        DisplayQR(classes[1], from[1], to[1]);
                        DataSave();
                        if (AppState.Instance.TFIType == "Serial") {
                            _tfiController?.DisplayTollFare(tollfare);
                            _tfiController?.DisplayClass(vclass);
                        }
                        else {
                            await DisplayLEDAsync(numberPlate, vclass, $"0 K", "QR");
                        }
                        //}
                        //else {
                        //    MessageBox.Show("QR Multiple Read!.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //}
                    }
                    else {
                        MessageBox.Show("QR Expired!.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    //  }
                }
                else {
                    MessageBox.Show("Invalid QR!.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
            catch (Exception ex) {
                MessageBox.Show("Invalid QR!.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Console.WriteLine(ex.ToString());
            }
        }

        private DateTime ToDateTime(string date, string time) {
            var format = "yyMMdd HHmmss";
            var timeString = $"{date} {time}";

            try {
                // Parse the string into a DateTime object
                DateTime dateTime = DateTime.ParseExact(timeString, format, CultureInfo.InvariantCulture);
                DateTime newDate = dateTime.AddHours(24);
                Console.WriteLine("Parsed DateTime: " + dateTime.ToString("HH:mm:ss"));
                return newDate;
            }
            catch (FormatException ex) {
                // Handle the exception if the string is not in the correct format
                Console.WriteLine("Invalid time format: " + ex.Message);
                return DateTime.Now;
            }

        }

        private async void ReprintProcess() {
            try {

                var record = await _context.TollRecords
                                 .OrderByDescending(r => r.createdAt) // Assuming CreatedAt is the timestamp
                                 .FirstOrDefaultAsync();



                if (record != null && record.tollFare > 0) {
                    PrintSlip(record.vehicleId, record.vehicleClassCode, record.totalFare, record.slipNumber, record.weight, (record.section).ToString(), record.fromGateCode, record.toGateCode);
                }
                //&& records.total .Count>0 && records[0].tollFare>0) {
                //record = records[0];
                //PrintSlip()
            }
            catch { }
        }

        #endregion

        #region ButtonClick

        private void NumberPateButton_Click(object sender, EventArgs e) {
            var lpKb = new LicensePlateKeyboard();
            if (lpKb.ShowDialog() == DialogResult.OK) {
                // _vehicleId = lpKb.LicensePlate;
                DisplayUI(lpKb.LicensePlate);
                if (lpKb.LicensePlate != null) {
                    Thread.Sleep(300);
                    CapturePng(lpKb.LicensePlate);
                }
                //CaptureImage(lpKb.LicensePlate);

            }
        }




        private async void newSection() {
            if (_process == false) {
                try {
                    _process = true;
                    var section = _section;
                    var sectionCount = section.count + 1;
                    var sectionData = new Section {
                        _id = section._id,
                        _rev = section._rev,
                        count = sectionCount,
                        laneId = section.laneId,
                        gateId = section.gateId
                    };
                    var sectionDetail = new SectionDetail {
                        section = sectionCount,
                        payCar = 0,
                        freeCar = 0,
                        vipCar = 0,
                        qrCar = 0,
                        totalCar = 0,
                        totalAmount = 0,
                        gateId = AppState.Instance.TollLane.TollGateId,
                        laneId = AppState.Instance.TollLane._id,
                        StartTime = DateTime.Now,
                    };
                    if (string.IsNullOrEmpty(sectionData._id)) {
                        throw new InvalidOperationException("The document _id cannot be null or empty.");
                    }
                    await _context.Sections.AddAsync(sectionData);
                    await _context.SectionDetail.AddAsync(sectionDetail);
                    LoadSection();
                }
                finally {
                    _process = false;
                }
            }
        }

        private void sectionButton_Click(object sender, EventArgs e) {
            using (var scForm = new SectionForm()) {
                scForm.Owner = this;
                scForm.TopMost = true;
                scForm.Focus();
                DialogResult result = scForm.ShowDialog();

                if (result == DialogResult.OK) {
                    var labelSc = scForm.labelSc;
                    if (labelSc == "new") {
                        newSection();
                    }
                    else {
                        var printCount = Convert.ToInt32(labelSc);
                        LoadSection();
                        PrintSlips(printCount);

                    }

                }
            }

        }

        private void PrintSlips(int count) {
            for (int i = 0; i < count; i++) {
                PrintSectionSlip();
                Thread.Sleep(100);
            }
        }

        private void Button_OnClick(object sender, EventArgs e) {
            if (sender is Button button) {
                var data = button?.Tag?.ToString();
                _vclass = data;
                var className = $"Class {_vclass}";
                if (_fromCode != null & _toCode != null) {
                    getTollFare(data);
                }
                else {
                    _fromCode = String.IsNullOrEmpty(AppState.Instance.NextFirstGate) || AppState.Instance.NextFirstGate == "" ? AppState.Instance.PreviousGate : AppState.Instance.GateCode;
                    _toCode = String.IsNullOrEmpty(AppState.Instance.NextFirstGate) || AppState.Instance.NextFirstGate == "" ? AppState.Instance.GateCode : AppState.Instance.NextFirstGate;
                    getTollFare(data);
                }
                if (AppState.Instance.TFIType == "Serial") {
                    _tfiController?.DisplayClass(_vclass);
                }

            }
        }

        private void PreviousGateLabel_Click(object sender, EventArgs e) {
            if (sender is Guna2Button button) {
                _fromCode = button.Text.ToString();
                _toCode = AppState.Instance.GateCode;
                getTollFare(_vclass);
            }
        }

        private void NextGateOneLabel_Click(object sender, EventArgs e) {
            if (sender is Guna2Button button) {
                _toCode = button.Text.ToString();
                _fromCode = AppState.Instance.GateCode;
                getTollFare(_vclass);
            }
        }

        private void NextGateTwoLabel_Click(object sender, EventArgs e) {
            if (sender is Guna2Button button) {
                var gates = button.Text.ToString();
                var gate = gates.Split('-');
                if (gate.Length >= 2) {
                    _fromCode = gate[0];
                    _toCode = gate[1];

                }
                else {
                    _toCode = gate[0];
                    _fromCode = AppState.Instance.GateCode;
                }
                getTollFare(_vclass);
            }
        }

        private void ClassAmountButton_Click(object sender, EventArgs e) {
            var pwdKb = new AmountKeyboard();
            if (pwdKb.ShowDialog() == DialogResult.OK) {
                labelTotalAmount.Text = $"{pwdKb.Password} K";
                _totalAmount = Convert.ToInt32(pwdKb.Password);
                _vclass = "12";

                if (_fromCode == null && _toCode == null) {
                    _fromCode = String.IsNullOrEmpty(AppState.Instance.NextFirstGate) || AppState.Instance.NextFirstGate == "" ? AppState.Instance.PreviousGate : AppState.Instance.GateCode;
                    _toCode = String.IsNullOrEmpty(AppState.Instance.NextFirstGate) || AppState.Instance.NextFirstGate == "" ? AppState.Instance.GateCode : AppState.Instance.NextFirstGate;
                }
                DisplayGateUI();
                DisplayVClass(_vclass);
                if (AppState.Instance.TFIType == "Serial") {
                    _tfiController.DisplayClass(_vclass);
                    _tfiController.DisplayTollFare(_totalAmount);
                }
                else {
                    // DisplayLEDLine(className,2);
                    DisplayLEDAsync(_vehicleId, _vclass, $"{_totalAmount}", "");
                }
                DisplayAllowWeightUI(_vclass);
            }
        }

        private async void cashButton_Click(object sender, EventArgs e) {
            if (_totalAmount > 0) {
                DataSave();

                // BarrierOpen();
                // Clear();

            }
            else {
                MessageBox.Show("Amount 0!.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void freePassButton_Click(object sender, EventArgs e) {
            _freepassId = "General";
            var className = $"{_vclass}";
            if (AppState.Instance.TFIType == "Network") {
                DisplayLEDAsync(_vehicleId, className, "", "FREE");
            }
            DataSave();
            //NumberPlateClear();
        }

        private void qrButton_Click(object sender, EventArgs e) {
            using (var qrForm = new QRForm()) {
                qrForm.Owner = this;
                qrForm.TopMost = true;
                qrForm.Focus();
                DialogResult result = qrForm.ShowDialog();

                if (result == DialogResult.OK) {
                    var qrCode = qrForm.qrCode;
                    if (qrCode != null) {
                        ApplyQRCodeProcess(qrCode);
                    }
                }
            }
        }

        private void HomePage_FormClosing(object sender, FormClosingEventArgs e) {
            //_cameraPlayer?.Dispose();
            _anprController?.Dispose();
            _fileMoverWithFtp?.Dispose();
            _weightBridgeReader?.Dispose();
            _barrierController?.Dispose();
            // _context.Dispose(); // Dispose the context when the form is closing
        }

        private void iconButtonLogout_Click(object sender, EventArgs e) {
            //_anprController?.Dispose();
            //_fileMoverWithFtp?.Dispose();
            //_weightBridgeReader?.Dispose();
            //_barrierController?.Dispose();
            this.Close();
        }


        private void voucherButton_Click(object sender, EventArgs e) {
            ReprintProcess();
        }

        private void logoutButton_Click(object sender, EventArgs e) {
            //_anprController?.Dispose();
            //_fileMoverWithFtp?.Dispose();
            //_weightBridgeReader?.Dispose();
            //_barrierController?.Dispose();
            this.Close();
        }

        private void iconButtonClearData_Click(object sender, EventArgs e) {
            Clear();
        }

        private void vipButton_Click(object sender, EventArgs e) {
            _barrierController.OpenAndHold();
            processBarrierAction("VIP");
            LoadSection();

            BarrierStatus = BarrierStatus.VIP_OPEN;

        }
        private void barrierOpenButton_Click(object sender, EventArgs e) {
            // barrierOpenButton.Enabled = false;
            _barrierController.Open();
            processBarrierAction("OPEN");
            BarrierStatus = BarrierStatus.OPEN;
            //MessageBox.Show("Btn Click");
            //buttonTimer.Start();
        }

        private void barrierCloseButton_Click(object sender, EventArgs e) {
            if (BarrierStatus == BarrierStatus.VIP_OPEN) {
                _barrierController.Close();
                processBarrierAction("VIPCLOSE");
            }
            else {
                _barrierController?.Close();
                processBarrierAction("CLOSE");
            }

            BarrierStatus = BarrierStatus.CLOSE;
        }
        #endregion

        private void CaptureImage(string numberPlate) {
            var dateFolder = DateTime.Now.ToString("yyyyMMdd");
            var folderName = Path.Combine(AppState.Instance.ImageBaseDir, dateFolder);
            var fileName = $"{numberPlate}_{DateTime.Now:yyyyMMddHHmmss}.jpg";

            if (!Directory.Exists(folderName))
                Directory.CreateDirectory(folderName);

            var fullPath = Path.Combine(folderName, fileName);
            //var resizedImage = ImageUtil.ResizeImage2(e.CarInfo.Image, 1024, 1024);
            //resizedImage.Save(fullPath, ImageFormat.Jpeg);

            //_imagePath
            _imagePath = Path.Combine(dateFolder, fileName);
            _capturingImagePathQueue.Enqueue(fullPath);
            _anprController.CaptureImage();
        }

        private bool PingHost
            (string nameOrAddress) {
            bool pingable = false;
            Ping pinger = null;

            try {
                pinger = new Ping();
                PingReply reply = pinger.Send(nameOrAddress);
                pingable = reply.Status == IPStatus.Success;
            }
            catch (PingException) {
                // Discard PingExceptions and return false;
            }
            finally {
                if (pinger != null) {
                    pinger.Dispose();
                }
            }

            return pingable;
        }

        private String LEDFormatAndLineNo(string text, int number) {
            var format = $"{text}{AppState.Instance.PriceLEDFormat}~{number}";
            return format;
        }

        private void CapturePng(string licensePlate) {
            try {
                var dateFolder = DateTime.Now.ToString("yyyyMMdd");
                var folderName = Path.Combine(AppState.Instance.ImageBaseDir, dateFolder);
                var fileName = $"{licensePlate}_{DateTime.Now:yyyyMMddHHmmss}.jpg";

                if (!Directory.Exists(folderName)) {
                    Directory.CreateDirectory(folderName); // Create the folder if it doesn't exist
                }

                Rectangle captureRect = labelVideoContainer.RectangleToScreen(labelVideoContainer.ClientRectangle);

                // Create a bitmap with the same size as the labelVideoContainer
                Bitmap screenshot = new Bitmap(captureRect.Width, captureRect.Height);
                Graphics g = Graphics.FromImage(screenshot);

                // Capture only the area of labelVideoContainer
                g.CopyFromScreen(captureRect.Left, captureRect.Top, 0, 0, captureRect.Size);

                // Save the screenshot to a file
                string savePath = Path.Combine(folderName, fileName);   // @"C:\images\label_capture.png"; // Update the path as needed
                screenshot.Save(savePath, ImageFormat.Jpeg);
                _imagePath = Path.Combine(dateFolder, fileName);
            }
            catch {

            }
        }

        private void voucherButton_Click_1(object sender, EventArgs e) {
            _freepassId = "Handwriting";
            var className = $"{_vclass}";
            if (AppState.Instance.TFIType == "Network") {
                DisplayLEDAsync(_vehicleId, className, "", "FREE");
            }
            DataSave();

        }

        private void testPrintButton_Click(object sender, EventArgs e) {
            var printlines = PrintHelper.GetSlipHeader();
            printlines.Add(new PrintLine($"TEST PRINT"));
            printlines.Add(new PrintLine($"{DateTime.Now.ToStr()}"));
            printlines.Add(new PrintLine($"{AppState.Instance.TollLane?.TollGateName}"));
            printlines.Add(new PrintLine($"{AppState.Instance.TollLane?.Name}-{AppState.Instance.TollLane?.Direction}"));
            var slipPrinter = new SlipPrinter(printlines, 0);
            slipPrinter.PrintAsync();
        }

        private void PingTimer_Tick(object sender, EventArgs e) {
            PingBarrier();
            PingTFI();
            PingServer();
        }


        private void InitializePingTimer() {
            _pingTimer = new Timer();
            _pingTimer.Interval = 60000; // 2 minutes in milliseconds
            _pingTimer.Tick += PingTimer_Tick;
            _pingTimer.Start();
        }


        private void PingTFI() {
            try {
                var TFIIP = AppState.Instance.TollLane?.LedIp;
                Ping ping = new Ping();
                PingReply reply = ping.Send(TFIIP);
                if (reply.Status == IPStatus.Success) {
                    tfiButton.FillColor = Color.Green;
                }
                else {
                    tfiButton.FillColor = Color.Red;
                }
            }
            catch {
                Console.WriteLine("Error");
            }
        }

        private void PingServer() {
            try {
                var ServerIP = AppState.Instance.TollLane?.FTPServerIP;
                Ping ping = new Ping();
                PingReply reply = ping.Send(ServerIP);
                if (reply.Status == IPStatus.Success) {
                    serverButton.FillColor = Color.Green;
                }
                else {
                    serverButton.FillColor = Color.Red;
                }
            }
            catch {
                Console.WriteLine("Error");
            }
        }

        private void PingBarrier() {
            try {
                var BarrierIP = AppState.Instance.TollLane?.BarrierIp;
                Ping ping = new Ping();
                PingReply reply = ping.Send(BarrierIP);
                if (reply.Status == IPStatus.Success) {
                    barrierStatusButton.FillColor = Color.Green;
                }
                else {
                    barrierStatusButton.FillColor = Color.Red;
                }
            }
            catch {
                Console.WriteLine("Error");
            }
        }

    }
}
