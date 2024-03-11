using CouchDB.Driver;
using CouchDB.Driver.Extensions;
using IV.FileMover;
using IV.HuiduGen6;
using IV.SlipPrinter;
using IV.Utils;
using IV.ZKAnpr;
using LibVLCSharp.Shared;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using PMS.Terminal.OnScreenKeyboards;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Interop;
using TGMS.TollCollector.DataContext;
using TGMS.TollCollector.LprCameras;
using TGMS.TollCollector.OnScreenKeyboards;
using TGMS.TollCollector.Utils;
using TGMS.TollCollector.ViewModels;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using Timer = System.Windows.Forms.Timer;
using WinApi = TGMS.TollCollector.Utils.WinApi;

namespace TGMS.TollCollector {
    public partial class MainForm1024 : Form {
        private Timer timer;
        private AnprController2 _anprController;
        private string _anprImageFileName = string.Empty;
        private string _anprImageFolderName = string.Empty;
        private string _imagePath;
        private string _vehicleId;
        private string _previousVehicleId;
        private string[] _btnList;
        private string _tollGateId;
        private int _laneSequence;
        private string _destinationId;
        private string _destinationName;
        private bool _process = false;
        private LedController _ledController;
        private FileMoverWithFtp _fileMoverWithFtp;
        Dictionary<string, string> _classDictionary = new Dictionary<string, string>();

        private System.Timers.Timer _vehicleIdleTimer;
        private bool isDialogOpen = false;
        private int _upSequence = 0;
        private int _downSequence = 0;

        int _idleSec = 0;


        private ICameraPlayer? _cameraPlayer;
        public MainForm1024() {
            InitializeComponent();
            InitializeTimer();
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            if (version != null) {
                labelTollLaneName.Text = String.Format($"{AppState.Instance.TollLane.Name}");
                this.Text = String.Format($"Tollgate Management System v{version.Major}.{version.Minor}.{version.Revision}-Cashier");
                labelCashier.Text = AppState.Instance.User.name;
                labelGateName.Text = AppState.Instance.TollLane.TollGateName;
                labelDirection.Text = AppState.Instance.TollLane.Direction;
            }
            _tollGateId = AppState.Instance.TollLane.TollGateId;
            _laneSequence = AppState.Instance.TollLane.Sequence;
            linkLabelIntellivale.Links.Add(0, 20, "http://www.intellibale.com");
            _btnList = new string[] { "btngate1", "btngate2", "btngate3", "btngate4", "btngate5" };
        }

        //protected override void WndProc(ref Message m) {
        //    base.WndProc(ref m);
        //    if (m.Msg == WinApi.WM_NCHITTEST)
        //        m.Result = (IntPtr)(WinApi.HT_CAPTION);
        //}

        private void panel_MouseMove(object sender, MouseEventArgs e) {
            //if (e.Button == MouseButtons.Left) {
            //    WinApi.ReleaseCapture();
            //    WinApi.SendMessage(Handle, WinApi.WM_NCLBUTTONDOWN, WinApi.HT_CAPTION, 0);
            //}
        }

        private void InitializeTimer() {
            labelDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

            timer = new Timer();
            timer.Interval = 1000; // Set the timer to tick every 1000ms (1 second)
            timer.Tick += UpdateTime; // Attach the event handler
            timer.Start(); // Start the timer
            UpdateTime(null, null); // Initial time display
        }

        private void InitializeANPRController() {
            _anprController = new AnprController2(AppState.Instance.CameraIp, AppState.Instance.CameraPort);//, _settings.CameraUserName, _settings.CameraPassword);
            _anprController.Initialize(IntPtr.Zero);

            _anprController.LPRCCaptureJpgEvent += AnprController_LPRCCaptureJpgEvent;
            _anprController.RecogizedNumberPlateEvent += AnprController_RecogizedNumberPlateEvent;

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

        private void UpdateTime(object sender, EventArgs e) {
            // Update the label with the current time
            labelTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void linkLabelIntellivale_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            linkLabelIntellivale.LinkVisited = true;
            //System.Diagnostics.Process.Start("http://www.intellivale.com");
            var psi = new System.Diagnostics.ProcessStartInfo {
                FileName = "http://www.intellivale.com",
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(psi);
        }

        private void iconButtonPlateNumberKeyboard_Click(object sender, EventArgs e) {
            var lpKb = new LicensePlateKeyboard();
            if (lpKb.ShowDialog() == DialogResult.OK) {
                DisplayUI(lpKb.LicensePlate);
            }
        }

        private void iconButtonVehicleClassKeyboard1_Click(object sender, EventArgs e) {
            var vclass = new VehicleClassForm();
            if (vclass.ShowDialog() == DialogResult.OK) {
                if (!String.IsNullOrEmpty(vclass.carClass)) {
                    var amount = _classDictionary[vclass.carClass];
                    var freepassName = "";
                    if (!String.IsNullOrEmpty(comboBox1.Text)) {
                        freepassName = comboBox1.Text;
                    };
                    vehicleClassUIAndLEDDisplay(vclass.carClass, amount);
                    DisplayLEDAsync(_vehicleId, vclass.carClass, $"{amount} K", freepassName);
                }
            }
        }

        private void iconButtonClearData_Click(object sender, EventArgs e) {
            ClearScreen();
        }

        private void iconButtonLogout_Click(object sender, EventArgs e) {
            this.Close();
        }


        private async void iconButtonPaid_Click(object sender, EventArgs e) {
            try {
                DataSave();
            }
            catch (InvalidOperationException ex) {
                // Handle exception, e.g., log the error or notify the user
                Console.WriteLine(ex.Message);
                // Additional error handling logic here...
            }
            catch (Exception ex) {
                Console.WriteLine(ex.Message);
            }

        }

        private async void DataSave() {
            try {
                var vehicleId = labelNumberPlate.Text;
                var vehicleClass = vehicleClassLabel.Text;
                var amount = _classDictionary[vehicleClass];
                var totalfare = 0;
                totalfare = Convert.ToInt16(amount);
                if (!String.IsNullOrEmpty(vehicleId) && !String.IsNullOrEmpty(vehicleClass) && !String.IsNullOrEmpty(amount) && vehicleId != _previousVehicleId && _process == false) {
                    _process = true;
                    var slipnumber = "";
                    var freepassId = "";
                    var freepassName = "";
                    _previousVehicleId = vehicleId;
                    if (!String.IsNullOrEmpty(comboBox1.Text)) {
                        freepassName = comboBox1.Text;
                        freepassId = comboBox1.SelectedItem.ToString();
                        totalfare = 0;
                    };
                    var date = DateTime.Now;
                    if (!String.IsNullOrEmpty(vehicleId) && !String.IsNullOrEmpty(vehicleClass)) {
                        await using var context = new TGMSContext();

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
                        var cashier = AppState.Instance.User.name;
                        var tollrecord = new TollRecord {
                            VehicleId = vehicleId,
                            VehicleClass = vehicleClass,
                            TollFare = totalfare,
                            CreatedAt = date,
                            TotalFare = totalfare,
                            Cashier = AppState.Instance.User.name,
                            FreePass = freepassName,
                            FreePassId = freepassId,
                            TollLaneId = AppState.Instance.TollLane._id,
                            TollLaneName = AppState.Instance.TollLane.Name,
                            TollGateName = AppState.Instance.TollLane.TollGateName,
                            DestinationGateId = _destinationId,
                            DestinationGateName = _destinationName,

                            SlipNumber = slipnumber,
                            ImagePath = !string.IsNullOrEmpty(_imagePath) ? _imagePath : "MANUAL",
                        };
                        await context.TollRecords.AddAsync(tollrecord);
                        if (string.IsNullOrEmpty(freepassName)) {
                            PrintSlip(vehicleId, vehicleClass, amount, slipnumber, _destinationId, _destinationName);
                        }

                    }
                    _process = false;
                    ButtonStatusClear();
                    _anprController.OpenBarrier();
                }
            }
            finally { _process = false; }
        }

        private void iconButtonFree_Click(object sender, EventArgs e) {
            DataSave();
            _anprController.OpenBarrier();
        }

        private void iconButtonFreePassType_Click(object sender, EventArgs e) {

        }

        private void DisplayUI(string vehicleId) {
            Action displayAction = () => {
                labelNumberPlate.Text = vehicleId ?? "";
                _vehicleId = vehicleId;
                ClearScreen();
            };

            if (this.InvokeRequired) {
                this.Invoke(displayAction);
            }
            else {
                this.Invoke(displayAction);
            }
        }

        private void DisplayUIFromQR(string vehicleId) {
            Action displayAction = () => {
                labelNumberPlate.Text = vehicleId ?? "";
                _vehicleId = vehicleId;
                ClearScreen();
            };

            if (this.InvokeRequired) {
                this.Invoke(displayAction);
            }
            else {
                this.Invoke(displayAction);
            }
        }

        private void vehicleClassUIAndLEDDisplay(string label, string amount) {
            Action displayAction = () => {
                if (label.Length > 0) {

                    vehicleClassLabel.Text = label;
                    // label8.Text = $"{amount} K";
                }
            };

            if (this.InvokeRequired) {
                this.Invoke(displayAction);
            }
            else {
                this.Invoke(displayAction);
            }
        }

        private void DestinationUIAndLEDDisplay(string amount) {
            Action displayAction = () => {
                label8.Text = $"{amount} K";
            };

            if (this.InvokeRequired) {
                this.Invoke(displayAction);
            }
            else {
                this.Invoke(displayAction);
            }
        }


        private void DisplayLED(string vehicleId, string vehicleClass, string amount, string FreePassName) {
            var ledMessage = $"{vehicleId}{AppState.Instance.PriceLEDFormat}|Class {vehicleClass}{AppState.Instance.PriceLEDFormat}|{amount}{AppState.Instance.PriceLEDFormat}";
            if (!string.IsNullOrEmpty(FreePassName)) {
                ledMessage = $"{vehicleId}{AppState.Instance.PriceLEDFormat}|Class {vehicleClass}{AppState.Instance.PriceLEDFormat}|FREE{AppState.Instance.PriceLEDFormat}";
            }
            var ledMesFormat = new LedMessage(ledMessage);
            if (ledMesFormat.LedLines.Count > 0) {
                _ledController.DisplayText(ledMesFormat.LedLines);
            }
        }

        private async Task DisplayLEDAsync(string vehicleId, string vehicleClass, string amount, string FreePassName) {
            await Task.Run(() => {
                DisplayLED(vehicleId, vehicleClass, amount, FreePassName);
            });
        }

        private void DisplayDefaultLED() {
            var defaultMsg = AppState.Instance.DefaultLEDMsg;
            var defaultMsgParts = new LedMessage(defaultMsg);
            _ledController.DisplayText(defaultMsgParts.LedLines);
        }

        private void VehicleIdleTimer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e) {
            _idleSec++;

            if (_idleSec > AppState.Instance.LEDMsgIdleTime) {
                _idleSec = 0;
                _vehicleIdleTimer.Stop();
                DisplayDefaultLED();
            }
        }

        private void MainForm_Load(object sender, EventArgs e) {
            InitializeANPRController();
            _cameraPlayer = LprCameraBuilder.Build(AppState.Instance.LprCameraType, AppState.Instance.CameraUrl, labelVideoContainer.Handle);
            _cameraPlayer?.Start();

            _ledController = new LedController(AppState.Instance.LedIp, AppState.Instance.Size, AppState.Instance.LineHeight, AppState.Instance.ScreenColor);
            _fileMoverWithFtp = new FileMoverWithFtp(AppState.Instance.ImageBaseDir, AppState.Instance.FTPServerIP, "/", AppState.Instance.FTPServerUserName, AppState.Instance.FTPServerPassword);
            LoadFreePassData();
            LoadGateData();
            //comboBox1.DataSource = FreePassList;
            AddDictionary();

            //if (!this.DesignMode) {
            //    var left = (this.Width - (labelPowerBy.Width + linkLabelIntellivale.Width - 4)) / 2;
            //    labelPowerBy.Left = left;
            //    linkLabelIntellivale.Left = labelPowerBy.Right - 4;
            //}
            //_vehicleIdleTimer = new System.Timers.Timer();
            //_vehicleIdleTimer.Interval = 1000;
            //_vehicleIdleTimer.Elapsed += VehicleIdleTimer_Elapsed;

        }


        private async void LoadFreePassData() {

            await using var context = new TGMSContext();
            var freepasses = context.FreePassTypes.ToList();
            freepasses.ForEach(u => {
                comboBox1.Items.Add(u.Name);
            });
        }

        private async void LoadGateData() {

            await using var context = new TGMSContext();
            var tollgate = context.TollGates.ToList().OrderBy(t => t.UpSequence);
            Console.WriteLine(tollgate);
            if (AppState.Instance.TollLane.Direction == "UP") {
                var activegate = tollgate.Where(t => t.UpSequence > AppState.Instance.TollLane.Sequence).ToList();
                activegate.ForEach(u => {
                    var no = u.UpSequence - 1;

                    if (_btnList[no] == "btngate1") {
                        btngate1.Enabled = true;
                    }
                    if (_btnList[no] == "btngate2") {
                        btngate2.Enabled = true;
                    }
                    if (_btnList[no] == "btngate3") {
                        btngate3.Enabled = true;
                    }
                    if (_btnList[no] == "btngate4") {
                        btngate4.Enabled = true;
                    }
                    if (_btnList[no] == "btngate5") {
                        btngate5.Enabled = true;
                    }
                });

            }
        }



        private void AddDictionary() {
            var context = new TGMSContext();
            var vehicleclasses = context.VehicleClasses.ToList();
            vehicleclasses.ForEach(v => { _classDictionary.Add(v.Name, v.fare.ToString()); });
        }

        private void PrintSlip(string vehicleId, string vehicleClass, string amount, string slipnumber, string destinationId, string destinationName) {
            try {
                var price = Convert.ToInt16(amount);
                var printlines = PrintHelper.GetSlipHeader();
                printlines.Add(new PrintLine(AppState.Instance.SlipHeader1));
                printlines.Add(new PrintLine(AppState.Instance.SlipHeader2));
                printlines.Add(new PrintLine(AppState.Instance.SlipHeader3));
                printlines.Add(new PrintLine(AppState.Instance.SlipHeader4));
                printlines.Add(new PrintLine($"{AppState.Instance.TollLane?.Name}"));
                printlines.Add(new PrintLine(""));
                printlines.Add(new PrintLine());
                printlines.Add(new PrintLine($"Slip No: {slipnumber}", $"{DateTime.Now.ToStr()}", ""));
                printlines.Add(new PrintLine("Destination", $"{destinationName}"));
                printlines.Add(new PrintLine("Cashier", $"{AppState.Instance.User.name}"));
                printlines.Add(new PrintLine("License Plate", $"{vehicleId}"));
                printlines.Add(new PrintLine("Vehicle Class", $"{vehicleClass}"));
                printlines.Add(new PrintLine("Weight", $"0.0"));
                printlines.Add(new PrintLine($"Cash", $"Ks {price.ToString("#,##0")}"));
                printlines.Add(new PrintLine());
                printlines.Add(new PrintLine($"Total", $"Ks {price.ToString("#,##0")}"));
                printlines.Add(new PrintLine(""));

                printlines.Add(new PrintLine("_QR_", $"{AppState.Instance.TollLane?.TollGateName}||{AppState.Instance.TollLane?.TollGateId}||{destinationId}||{destinationName}||{AppState.Instance.TollLane?.Name}||{vehicleId}||{vehicleClass}||{amount}||{AppState.Instance.User.name}"));
                var slipPrinter = new SlipPrinter(printlines, 0);
                slipPrinter.PrintAsync();
            }
            catch (Exception ex) { }

        }

        static int IncreaseSlipNumber(int originalNum) {

            return originalNum + 1;
        }

        private void ClearScreen() {
            vehicleClassLabel.Text = "";
            //label5.Text = "0";
            comboBox1.SelectedIndex = -1;
            label8.Text = "0";
            ButtonStatusClear();
        }

        private void ButtonBarrieropen_Click(object sender, EventArgs e) {
            _anprController.OpenBarrier();
        }

        private void buttonAlarm_Click(object sender, EventArgs e) {

            DingTianRelayUtil.ToggleRelayOnOffAsync(AppState.Instance.AlarmIP, AppState.Instance.AlarmRelayNo, AppState.Instance.AlarmDurationSec, AppState.Instance.AlarmPort);

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) {
            var vehicleClass = vehicleClassLabel.Text;
            DisplayLEDAsync(_vehicleId, vehicleClass, "", comboBox1.Text);
        }

        private void MainForm1024_FormClosing(object sender, FormClosingEventArgs e) {
            _cameraPlayer?.Dispose();
            _anprController?.Dispose();
            _fileMoverWithFtp?.Dispose();
        }

        private void qrButton_Click(object sender, EventArgs e) {
            try {

                var lpKb = new PaymentForm();
                if (lpKb.ShowDialog() == DialogResult.OK) {
                    saveQRDataAndDisplayUI(lpKb.qrString);
                }


            }
            catch (Exception ex) {

            }
        }

        private void saveQRDataAndDisplayUI(string qrString) {
            if (qrString.Length > 0) {
                var qrStr = qrString.Split("|");
                var VehicleId = qrStr[0];
                var GateId = qrStr[1];
                var DistinationId = qrStr[2];
                var DistSequence = qrStr[3];
                var VehicleClass = qrStr[4];

                DateTime dt;
                var now = DateTime.Now;
                var provider = CultureInfo.InvariantCulture;
                var format = "";
                if (DateTime.TryParseExact(qrStr[5], format, provider, DateTimeStyles.None, out dt))


                    if (dt < now) {
                        var d = now - dt;
                        var totalhours = d.Hours;
                        if (totalhours <= 24) {
                            DataSave();
                        }
                        else {

                        }
                    }
            }

        }

        private void iconButton1_Click(object sender, EventArgs e) {

        }

        private void Button_Click(object sender, EventArgs e) {
            ButtonStatusClear();
            if (sender is Button button) {
                button.BackColor = Color.LightBlue;
                var data = button.Tag.ToString();
                var dataStr = data.Split("|");
                _destinationId = dataStr[0];
                DestinationUIAndLEDDisplay(dataStr[4]);
                _destinationName = dataStr[1];
                Console.WriteLine($"{data}");
            }
        }

        private void ButtonStatusClear() {
            btngate1.BackColor = Color.White;
            btngate2.BackColor = Color.White;
            btngate3.BackColor = Color.White;
            btngate4.BackColor = Color.White;
            btngate5.BackColor = Color.White;
        }

        private void labelNumberPlate_Click(object sender, EventArgs e) {

        }

        private void label4_Click(object sender, EventArgs e) {
        }

        private void vehicleClassLabel_Click(object sender, EventArgs e) {
        }

        private void label9_Click(object sender, EventArgs e) {
        }

        private void label5_Click(object sender, EventArgs e) {
        }

        private void label2_Click(object sender, EventArgs e) {
        }
    }
}
