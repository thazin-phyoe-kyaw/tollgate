
using PMS.Terminal.OnScreenKeyboards;
using System;
using System.Reflection;
using TollLane.TollLane;
using Timer = System.Windows.Forms.Timer;
using IV.SlipPrinter;
using IV.Utils;
using TollLane.TollLane.Utils;
using TGMS.TollCollector.Utils;
using System.Diagnostics;
using TollLane.TollLane.ViewModels;
using System.Windows.Media.Animation;
using TollLane.TollLane.OnScreenKeyboards;
using TollLane.OnScreenKeyboards;
using TollLane.TollLane.LprCameras;
using IV.ZKAnpr;
using System.Linq.Expressions;
using IV.TGMSDataContext;


namespace TollLane {
    public partial class MainForm : Form {
        private Timer timer;
        // private AnprController2 _anprController;
        private ICameraPlayer? _cameraPlayer;
        private AnprController2 _anprController;
        private string _anprImageFileName = string.Empty;
        private string _anprImageFolderName = string.Empty;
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
        private string _freepassId;
        //private LedController _ledController;
        //private FileMoverWithFtp _fileMoverWithFtp;
        Dictionary<string, string> _freePassDictionary = new Dictionary<string, string>();
        private System.Timers.Timer _vehicleIdleTimer;
        private string _fromCode;
        private string _toCode;
        private string _vclass;
        private int _totalAmount;
        private bool _isQRPay = false;
        private int _weight = 0;

        int _idleSec = 0;
        public MainForm() {
            InitializeComponent();
            InitializeTimer();
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            if (version != null) {
                labelTollLaneName.Text = String.Format($"{AppState.Instance.TollLane.Name}");
                this.Text = String.Format($"Tollgate Management System v{version.Major}.{version.Minor}.{version.Revision}-Cashier");
                labelCashier.Text = AppState.Instance.User.name;
                labelGateName.Text = AppState.Instance.TollLane.TollGateName;
            }
            linkLabelIntellivale.Links.Add(0, 20, "http://www.intellibale.com");
            PreviousGateLabel.Visible = false;
            NextGateOneLabel.Visible = false;
            NextGateTwoLabel.Visible = false;
        }

        private void MainForm_Load(object sender, EventArgs e) {
            loadSection();
            LoadData();
            loadTables();
            try {
                string assemblyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "IV.ZKAnpr.dll");
                if (!File.Exists(assemblyPath)) {
                    throw new FileNotFoundException($"The assembly 'IV.ZKAnpr.dll' was not found in the expected location: {assemblyPath}");
                }
                Assembly.LoadFrom(assemblyPath);
                InitializeANPRController();
                _cameraPlayer = LprCameraBuilder.Build(AppState.Instance.LprCameraType, AppState.Instance.CameraUrl, labelVideoContainer.Handle);
                _cameraPlayer?.Start();
            }
            catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }
            //  _ledController = new LedController(AppState.Instance.LedIp, AppState.Instance.Size, AppState.Instance.LineHeight, AppState.Instance.ScreenColor);
            //  _fileMoverWithFtp = new FileMoverWithFtp(AppState.Instance.ImageBaseDir, AppState.Instance.FTPServerIP, "/", AppState.Instance.FTPServerUserName, AppState.Instance.FTPServerPassword);
        
            
            //InitializeANPRController();
            //_cameraPlayer = LprCameraBuilder.Build(AppState.Instance.LprCameraType, AppState.Instance.CameraUrl, labelVideoContainer.Handle);
            //_cameraPlayer?.Start();
           


        }

        private void button26_Click(object sender, EventArgs e) {

        }

        private void panel5_Paint(object sender, PaintEventArgs e) {

        }

        #region Display

        private void DisplayUI(string vehicleId) {
            Clear();
            Action displayAction = () => {
                labelNumberPlate.Text = vehicleId ?? "";
                //_vehicleId = vehicleId;
                //ClearScreen();
            };

            if (this.InvokeRequired) {
                this.Invoke(displayAction);
            }
            else {
                this.Invoke(displayAction);
            }
        }

        private void DisplayClassUI(string vclass, string amount) {
            Action displayAction = () => {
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

                //_vehicleId = vehicleId;
                //ClearScreen();
            };

            if (this.InvokeRequired) {
                this.Invoke(displayAction);
            }
            else {
                this.Invoke(displayAction);
            }
        }

        #endregion

        #region Function

        private void InitializeANPRController() {
            try {
                _anprController = new AnprController2(AppState.Instance.CameraIp, AppState.Instance.CameraPort);//, _settings.CameraUserName, _settings.CameraPassword);
                _anprController.Initialize(IntPtr.Zero);

                _anprController.LPRCCaptureJpgEvent += AnprController_LPRCCaptureJpgEvent;
                _anprController.RecogizedNumberPlateEvent += AnprController_RecogizedNumberPlateEvent;

            }
            catch (Exception ex) {
                Console.WriteLine(ex.ToString());
            }
        }

        private void AnprController_RecogizedNumberPlateEvent(object sender, RecogizedNumberPlateEventArgs e) {
            try {
                var numberPlate = e.CarInfoList[0].NumberPlate;
                DisplayUI(numberPlate);
                var imagePartialPath = "";

                var dateFolder = DateTime.Now.ToString("yyyyMMdd");
                _anprImageFolderName = Path.Combine(AppState.Instance.ImageBaseDir, dateFolder);
                _anprImageFileName = $"{numberPlate}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                _anprController.CaptureImage();
                imagePartialPath = Path.Combine(dateFolder, _anprImageFileName);
                _imagePath = imagePartialPath;
            }
            catch (Exception ex) {

            }
        }


        private void AnprController_LPRCCaptureJpgEvent(object sender, LPRCCaptureJpgEventArgs e) {
            if (string.IsNullOrEmpty(_anprImageFolderName) || string.IsNullOrEmpty(_anprImageFileName))
                return;

            try {
                if (!Directory.Exists(_anprImageFolderName))
                    Directory.CreateDirectory(_anprImageFolderName);

                var fullPath = Path.Combine(_anprImageFolderName, _anprImageFileName);
                var resizedImage = ImageUtil.ResizeImage(e.Image, new System.Drawing.Size(1024, 1024));
                resizedImage.Save(fullPath, System.Drawing.Imaging.ImageFormat.Jpeg);
            }
            catch (Exception ex) {

            }
        }

        private async void loadTables() {
            await using var context = TollLaneContext.Create(AppState.Instance.Settings.DBUrl, AppState.Instance.Settings.DBUserName, AppState.Instance.Settings.DBPwd);
            var tollfares = context.TollFares.ToList();
            var tollfare = tollfares.Where(t => t.GateCode == AppState.Instance.GateCode).ToList();
            if (tollfare != null) {
                _tollFareList = tollfare;
            }

            var freepass = context.FreePassTypes.ToList();

            if (freepass != null) {
                _freePassList = freepass;
                freepass.ForEach(v => { _freePassDictionary.Add(v.name, v._id); });
            }

        }

        private async void LoadData() {
            // Hide labels initially to avoid multiple UI updates


            // Use a local variable to reduce repeated field access
            var tollLane = AppState.Instance.TollLane;

            // Collect gate codes
            var previousGate = tollLane.PreviousGateCode;
            var nextFirstGate = tollLane.NextFirstGateCode;
            var nextSecondGate = tollLane.NextSecondGateCode;

            // Update the UI once all data is ready
            CurrentGateLabel.Text = tollLane.CurrentGateCode;

            // Efficiently update visibility and text of labels
            UpdateLabel(PreviousGateLabel, previousGate);
            UpdateLabel(NextGateOneLabel, nextFirstGate);
            UpdateLabel(NextGateTwoLabel, nextSecondGate);
        }

        private void UpdateLabel(Button label, string gateCode) {
            if (!string.IsNullOrEmpty(gateCode)) {
                label.Text = gateCode;
                label.Visible = true;
            }
        }

        private void ClearScreen() {
            _vclass = null;
            labelClass.Text = string.Empty;
            labelTotalAmount.Text = "0 K";
        }

        private void getTollFare(string vclass) {
            var tollfare = _tollFareList.Find(t => t.FromCode == _fromCode && t.ToCode == _toCode && t.VehicleClass == vclass);
            _totalAmount = tollfare?.Fare ?? 0;
            DisplayClassUI(vclass, (tollfare?.Fare).ToString() ?? "");
        }

        private void PrintSlip(string vehicleId, string vehicleClass, int amount, string slipnumber, int weight, string section, string from, string to) {
            try {
                var price = Convert.ToInt16(amount);
                var date = DateTime.Now.ToDateOnlyStr();
                var time = DateTime.Now.ToTimeOnlyStr();
                var printlines = PrintHelper.GetSlipHeader();
                printlines.Add(new PrintLine(AppState.Instance.SlipHeader1));
                printlines.Add(new PrintLine(AppState.Instance.SlipHeader2));
                printlines.Add(new PrintLine(AppState.Instance.SlipHeader3));
                printlines.Add(new PrintLine($"{DateTime.Now.ToStr()}"));
                // printlines.Add(new PrintLine(AppState.Instance.SlipHeader4));
                // printlines.Add(new PrintLine($"{AppState.Instance.TollLane?.Name}"));
                printlines.Add(new PrintLine(""));
                printlines.Add(new PrintLine());
                printlines.Add(new PrintLine($"Voucher No:", $"{slipnumber}"));
                printlines.Add(new PrintLine($"Section No:", $"{section}"));
                //printlines.Add(new PrintLine("Cashier", $"{AppState.Instance.User.name}"));
                printlines.Add(new PrintLine("License Plate", $"{vehicleId}"));
                printlines.Add(new PrintLine("Vehicle Class", $"{vehicleClass}"));
                printlines.Add(new PrintLine($"Weight:", $"{weight}"));
                printlines.Add(new PrintLine($"From:", $"{from}"));
                printlines.Add(new PrintLine($"To:", $"{to}"));
                printlines.Add(new PrintLine($"Charge", $"Ks {price.ToString("#,##0")}"));
                printlines.Add(new PrintLine());
                //printlines.Add(new PrintLine($"Total", $"Ks {price.ToString("#,##0")}"));
                //printlines.Add(new PrintLine(""));

                printlines.Add(new PrintLine("_QR_", $"V-{slipnumber},S-{section},L-{vehicleId},F-{from},T-{to},C-{vehicleClass},F{amount},W-{weight},D-{date},T-{time},G-{AppState.Instance.GateId},N-{AppState.Instance.TollLaneId}"));
                var slipPrinter = new SlipPrinter(printlines, 0);
                slipPrinter.PrintAsync();
            }
            catch (Exception ex) { }

        }

        private void PrintSectionSlip() {
            try {
                if (_sectionInfo != null) {
                    var price = Convert.ToInt16(_sectionInfo.SectionTotalAmount);
                    var printlines = PrintHelper.GetSlipHeader();


                    printlines.Add(new PrintLine(AppState.Instance.GateCode));
                    printlines.Add(new PrintLine($"{AppState.Instance.TollLane?.Name}"));
                    printlines.Add(new PrintLine($"{DateTime.Now.ToStr()}"));
                    printlines.Add(new PrintLine(""));
                    printlines.Add(new PrintLine());
                    printlines.Add(new PrintLine("Section:", $"{_sectionInfo.section}"));
                    printlines.Add(new PrintLine("Pay Car:", $"{_sectionInfo.payCar}"));
                    printlines.Add(new PrintLine("Free Car", $"{_sectionInfo.freeCar}"));
                    printlines.Add(new PrintLine("QR Car", $"{_sectionInfo.qrCar}"));
                    printlines.Add(new PrintLine("VIP Car", $"{_sectionInfo.vipCar}"));
                    printlines.Add(new PrintLine());
                    printlines.Add(new PrintLine($"Total Amount", $"Ks {price.ToString("#,##0")}"));
                    printlines.Add(new PrintLine(""));

                    // printlines.Add(new PrintLine("_QR_", $"{AppState.Instance.TollLane?.TollGateName}||{AppState.Instance.TollLane?.Name}||{vehicleId}||{vehicleClass}||{amount}||{AppState.Instance.User.name}"));
                    var slipPrinter = new SlipPrinter(printlines, 0);
                    slipPrinter.PrintAsync();
                }
            }
            catch (Exception ex) { }

        }

        private async void loadSection() {
            await using var context = TollLaneContext.Create(AppState.Instance.Settings.DBUrl, AppState.Instance.Settings.DBUserName, AppState.Instance.Settings.DBPwd);
            var sections = context.Sections.ToList();
            var section = sections.FirstOrDefault(s => s.laneId == AppState.Instance.TollLane?._id);
            _section = section;
            if (section != null) {
                sectionLabel.Text = (section.count).ToString();
                var payCar = context.TollRecords.Where(t => t.section == section.count && t.totalFare > 0).ToList().Count();
                var freeCar = context.TollRecords.Where(t => t.section == section.count && t.isFreePass == true).ToList().Count();
                var qrCar = context.TollRecords.Where(t => t.section == section.count && t.isQR == true).ToList().Count();
                var totalAmount = context.TollRecords.Where(t => t.section == section.count && t.totalFare > 0).ToList().Sum(s => s.totalFare);
                _sectionInfo = new SectionInfo {
                    section = section.count,
                    payCar = payCar,
                    freeCar = freeCar,
                    qrCar = qrCar,
                    vipCar = 0,
                    SectionTotalAmount = totalAmount,
                };
                payCarLabel.Text = payCar.ToString();
                freeCarLabel.Text = freeCar.ToString();
                qrCarLabel.Text = qrCar.ToString();
                vipCarLabel.Text = "0";
                sectionAmountLabel.Text = totalAmount.ToString();
            }
        }


        private void InitializeTimer() {
            labelDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

            timer = new Timer();
            timer.Interval = 1000; // Set the timer to tick every 1000ms (1 second)
            timer.Tick += UpdateTime; // Attach the event handler
            timer.Start(); // Start the timer
            UpdateTime(null, null); // Initial time display
        }

        private void UpdateTime(object sender, EventArgs e) {
            // Update the label with the current time
            labelTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private async void DataSave() {
            try {
                var vehicleId = labelNumberPlate.Text;
                var vehicleClass = !String.IsNullOrEmpty(labelClass.Text) ? labelClass.Text : _vclass;
                var totalfare = _totalAmount;
                var section = sectionLabel.Text;
                var weight = 0;
                var allowedWeight = 0;
                var isLoadedVehicle = false;
                var isFreePass = false;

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
                        freepassId = _freePassDictionary[_freepassId];
                        totalfare = 0;
                        isFreePass = true;
                    };
                    var date = DateTime.Now;
                    if (!String.IsNullOrEmpty(vehicleId) && !String.IsNullOrEmpty(vehicleClass)) {
                        await using var context = TollLaneContext.Create(AppState.Instance.Settings.DBUrl, AppState.Instance.Settings.DBUserName, AppState.Instance.Settings.DBPwd);

                        var slip = context.SystemData.FirstOrDefault(s => s.name == AppState.Instance.LaneId);
                        if (slip != null) {
                            var doc = await context.SystemData.FindAsync(slip._id);
                            var slipno = slip.value + 1;
                            slipnumber = $"{AppState.Instance.LaneId}{slipno.ToString()}";
                            var systemDataRecord = new SystemData();
                            systemDataRecord._id = slip._id;
                            systemDataRecord._rev = slip._rev;
                            systemDataRecord.name = slip.name;
                            systemDataRecord.value = slipno;
                            if (string.IsNullOrEmpty(systemDataRecord._id)) {
                                throw new InvalidOperationException("The document _id cannot be null or empty.");
                            }
                            await context.SystemData.AddAsync(systemDataRecord);

                        }
                        var subLane = $"{_fromCode}-{_toCode}";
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
                            fromGateCode = _fromCode,
                            fromGateName = _fromCode,
                            toGateCode = _toCode,
                            toGateName = _toCode,
                            section = Convert.ToInt32(section),
                            slipNumber = slipnumber,
                            weight = weight,
                            allowedWeight = allowedWeight,
                            IsLoadedVehicle = isLoadedVehicle,
                            isFreePass = isFreePass,
                            imagePath = !string.IsNullOrEmpty(_imagePath) ? _imagePath : "MANUAL",
                            directionName = AppState.Instance.DirecitonName,
                            sublaneName = subLane,
                            isQR = _isQRPay
                        };
                        await context.TollRecords.AddAsync(tollrecord);

                        if (string.IsNullOrEmpty(freepassName) && !_isQRPay) {
                            PrintSlip(vehicleId, vehicleClass, totalfare, slipnumber, weight, section, _fromCode, _toCode);
                        }
                        loadSection();
                        Clear();

                    }
                    _cashprocess = false;
                    // ButtonStatusClear();
                    //_anprController.OpenBarrier();
                }
            }
            finally { _cashprocess = false; };
        }

        private async void Clear() {
            _freepassId = null;
            _vclass = null;
            _vclass = null;
            _totalAmount = 0;
            _isQRPay = false;
            _imagePath = "Manual";
            _weight = 0;
            labelNumberPlate.Text = string.Empty;
            labelFromGate.Text = string.Empty;
            labelToGate.Text = string.Empty;
            labelClass.Text = string.Empty;
            labelTotalAmount.Text = "0 K";
        }

        private async void ApplyQRCodeProcess(string qrCode) {
            try {
                var todayDateOnly = DateTime.Now.ToDateOnlyStr();
                var qrArr = qrCode.Split(",");

                var from = qrArr[3].Split("-");
                var to = qrArr[4].Split("-");
                var classes = qrArr[5].Split("-");
                var weight = qrArr[7].Split("-");
                var date = qrArr[8].Split("-");

                _fromCode = from[1];
                _toCode = to[1];
                _vclass = classes[1];
                var Wg = weight[1];
                var dateOnly = date[1];

                if (dateOnly == todayDateOnly) {
                    DisplayClassUI(_vclass, "0");
                    if (_toCode == AppState.Instance.GateCode || _toCode == AppState.Instance.NextFirstGate) {

                        _isQRPay = true;
                        _totalAmount = 0;
                        DataSave();

                    }

                }
            }
            catch(Exception ex) {

            }
        }


        #endregion

        #region ButtonClick
        private void NumberPateButton_Click(object sender, EventArgs e) {
            var lpKb = new LicensePlateKeyboard();
            if (lpKb.ShowDialog() == DialogResult.OK) {
                _vehicleId = lpKb.LicensePlate;
                DisplayUI(lpKb.LicensePlate);
                ClearScreen();
            }

        }

        private void PreviousGateLabel_Click(object sender, EventArgs e) {
            if (sender is Button button) {
                _fromCode = button.Text.ToString();
                _toCode = AppState.Instance.GateCode;
            }

        }

        private async void newSectionButton_Click(object sender, EventArgs e) {
            if (_process == false) {
                try {
                    _process = true;
                    var context = TollLaneContext.Create(AppState.Instance.Settings.DBUrl, AppState.Instance.Settings.DBUserName, AppState.Instance.Settings.DBPwd);
                    var section = _section;
                    var sectionCount = section.count + 1;
                    var sectionData = new Section();
                    sectionData._id = section._id;
                    sectionData._rev = section._rev;
                    sectionData.count = sectionCount;
                    sectionData.laneId = section.laneId;
                    sectionData.gateId = section.gateId;
                    if (string.IsNullOrEmpty(sectionData._id)) {
                        throw new InvalidOperationException("The document _id cannot be null or empty.");
                    }
                    await context.Sections.AddAsync(sectionData);
                    loadSection();
                }
                finally {
                    _process = false;
                }
            }
        }

        private void sectionButton_Click(object sender, EventArgs e) {
            PrintSectionSlip();
        }


        private void Button_OnClick(object sender, EventArgs e) {
            if (sender is Button button) {
                var data = button.Text.ToString();
                _vclass = data;
                if (_fromCode != null & _toCode != null) {
                    getTollFare(data);
                }
                else {
                    _fromCode = AppState.Instance.GateCode;
                    _toCode = AppState.Instance.NextFirstGate != null ? AppState.Instance.NextFirstGate : AppState.Instance.PreviousGate;
                    getTollFare(data);
                }

            }
        }


        private void NextGateOneLabel_Click(object sender, EventArgs e) {
            if (sender is Button button) {
                _toCode = button.Text.ToString();
                _fromCode = AppState.Instance.GateCode;
                getTollFare(_vclass);
            }
        }

        private void NextGateTwoLabel_Click(object sender, EventArgs e) {
            if (sender is Button button) {
                _toCode = button.Text.ToString();
                _fromCode = AppState.Instance.GateCode;
                getTollFare(_vclass);
            }
        }

        private void ClassAmountButton_Click(object sender, EventArgs e) {
            var pwdKb = new AmountKeyboard();
            if (pwdKb.ShowDialog() == DialogResult.OK) {
                labelTotalAmount.Text = $"{pwdKb.Password} K";
                _totalAmount = Convert.ToInt16(pwdKb.Password);
                _vclass = "custom";
            }
        }

        private async void cashButton_Click(object sender, EventArgs e) {
            DataSave();
        }

        private void freePassButton_Click(object sender, EventArgs e) {
            using (var freepassForm = new FreePassKeyboard(_freePassList)) {
                // Set the owner to ensure the form is in front
                freepassForm.Owner = this;
                freepassForm.TopMost = true;
                freepassForm.Focus();
                // Show the form as a modal dialog
                DialogResult result = freepassForm.ShowDialog();

                if (result == DialogResult.OK) {
                    var freePass = freepassForm.freepass;
                    if (freePass != null) {
                        _freepassId = freePass;
                    }
                    DataSave();
                }
            }
        }

        private void qrButton_Click(object sender, EventArgs e) {
            using (var qrForm = new QRForm()) {
                // Set the owner to ensure the form is in front
                qrForm.Owner = this;
                qrForm.TopMost = true;
                qrForm.Focus();
                // Show the form as a modal dialog
                DialogResult result = qrForm.ShowDialog();

                if (result == DialogResult.OK) {
                    var qrCode = qrForm.qrCode;
                    if (qrCode != null) {
                        ApplyQRCodeProcess(qrCode);
                    }
                }
            }
        }

        #endregion

        private void button22_Click(object sender, EventArgs e) {
            Clear();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e) {
            _cameraPlayer?.Dispose();
            _anprController?.Dispose();
            //_fileMoverWithFtp?.Dispose();
        }
    }
}
