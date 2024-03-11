using CouchDB.Driver.Extensions;
using IV.HuiduGen6;
using IV.SlipPrinter;
using IV.Utils;
using IV.ZKAnpr;
using LibVLCSharp.Shared;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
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
using Timer = System.Windows.Forms.Timer;
using WinApi = TGMS.TollCollector.Utils.WinApi;

namespace TGMS.TollCollector {
    public partial class MainForm : Form {
        private Timer timer;
        private LibVLC _libVLC;
        private Media _media;
        private MediaPlayer _mediaPlayer;
        private AnprController2 _anprController;
        private string _anprImageFileName = string.Empty;
        private string _anprImageFolderName = string.Empty;
        private string _imagePath;
        private string _vehicleId;
        private LedController _ledController;
        Dictionary<string, string> _classDictionary = new Dictionary<string, string>();

        private ICameraPlayer? _cameraPlayer;
        int _idleSec = 0;
        public MainForm() {
            InitializeComponent();
            InitializeTimer();

            linkLabelIntellivale.Links.Add(0, 20, "http://www.intellibale.com");
        }

        protected override void WndProc(ref Message m) {
            base.WndProc(ref m);
            if (m.Msg == WinApi.WM_NCHITTEST)
                m.Result = (IntPtr)(WinApi.HT_CAPTION);
        }




        private void panel_MouseMove(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                WinApi.ReleaseCapture();
                WinApi.SendMessage(Handle, WinApi.WM_NCLBUTTONDOWN, WinApi.HT_CAPTION, 0);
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

        private  void iconButtonVehicleClassKeyboard1_Click(object sender, EventArgs e) {
            var vclass = new VehicleClassForm();
            if (vclass.ShowDialog() == DialogResult.OK) {
                if (!String.IsNullOrEmpty(vclass.carClass)) {
                    vehicleClassUIAndLEDDisplay(vclass.carClass);
                     DisplayLED(_vehicleId, vclass.carClass, "1000");
                }
            }
        }

        private void iconButtonClearData_Click(object sender, EventArgs e) {

        }

        private void iconButtonLogout_Click(object sender, EventArgs e) {
            _cameraPlayer?.Dispose();
            this.Close();
        }

        private async void iconButtonPaid_Click(object sender, EventArgs e) {
            try {
                var vehicleId = labelNumberPlate.Text;
                var vehicleClass = vehicleClassLabel.Text;
                var amount = _classDictionary[vehicleClass];
                var date = DateTime.Now;
                if (!String.IsNullOrEmpty(vehicleId) && !String.IsNullOrEmpty(vehicleClass)) {

                    await using var context = new TGMSContext();
                    var cashier = AppState.Instance.User.name;
                    var tollrecord = new TollRecord {
                        VehicleId = vehicleId,
                        VehicleClass = vehicleClass,
                        TollFare = Convert.ToInt16(amount),
                        CreatedAt = date,
                        TotalFare = Convert.ToInt16(amount),
                        Cashier = AppState.Instance.User.name,
                        FreePass = null,
                        TollLaneId = AppState.Instance.TollLane?._id,
                        TollLaneName = AppState.Instance.TollLane.Name,
                        TollGateName = AppState.Instance.TollLane.TollGateName,
                        ImagePath = _imagePath,
                    };
                    await context.TollRecords.AddAsync(tollrecord);
                    PrintSlip(vehicleId, vehicleClass, amount);
                }
                _anprController.OpenBarrier();
            }
            catch (Exception ex) {
                Console.WriteLine(ex);
            }

        }

        private void iconButtonFree_Click(object sender, EventArgs e) {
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

        private void vehicleClassUIAndLEDDisplay(string label) {
            Action displayAction = () => {
                if (label.Length > 0) {
                    var amount = _classDictionary[label];
                    vehicleClassLabel.Text = label;
                    label5.Text = $"{amount} K";
                    label8.Text = $"{amount} K";

                }
            };

            if (this.InvokeRequired) {
                this.Invoke(displayAction);
            }
            else {
                this.Invoke(displayAction);
            }
        }
        private void DisplayLED(string vehicleId, string vehicleClass, string amount) {
            var ledMessage = $"{vehicleId}{AppState.Instance.PriceLEDFormat}|Class {vehicleClass}{AppState.Instance.PriceLEDFormat}|K {amount}{AppState.Instance.PriceLEDFormat}";
            var ledMesFormat = new LedMessage(ledMessage);
            if (ledMesFormat.LedLines.Count > 0) {
                _ledController.DisplayText(ledMesFormat.LedLines);
            }
        }

        private void DisplayDefaultLED() {
            var defaultMsg = AppState.Instance.DefaultLEDMsg;
            var defaultMsgParts = new LedMessage(defaultMsg);
            _ledController.DisplayText(defaultMsgParts.LedLines);
        }


        private void MainForm_Load(object sender, EventArgs e) {
            InitializeANPRController();
            _cameraPlayer = LprCameraBuilder.Build(AppState.Instance.LprCameraType, AppState.Instance.CameraUrl, labelVideoContainer.Handle);
            _cameraPlayer?.Start();

            _ledController = new LedController(AppState.Instance.LedIp, AppState.Instance.Size, AppState.Instance.LineHeight, AppState.Instance.ScreenColor);

            LoadData();

            List<string> FreePassList = new List<string>
                    {
                        "General",
                        "Government",
                        "Ministry of Construction",
                        "Ambulance",
                        "ဒေသခံ",
                    };
            //comboBox1.DataSource = FreePassList;
            AddDictionary();

            //if (!this.DesignMode) {
            //    var left = (this.Width - (labelPowerBy.Width + linkLabelIntellivale.Width - 4)) / 2;
            //    labelPowerBy.Left = left;
            //    linkLabelIntellivale.Left = labelPowerBy.Right - 4;
            //}

        }

        private async void LoadData() {

            await using var context = new TGMSContext();
            var freepasses = context.FreePassTypes.ToList();
            freepasses.ForEach(u => {
                comboBox1.Items.Add(u.Name);
            });
        }

        private void AddDictionary() {
            _classDictionary.Add("1", "100");
            _classDictionary.Add("2", "200");
            _classDictionary.Add("3", "300");
            _classDictionary.Add("4", "400");
            _classDictionary.Add("5", "500");
            _classDictionary.Add("6", "700");
            _classDictionary.Add("7", "100");
            _classDictionary.Add("8", "200");
            _classDictionary.Add("9", "300");
            _classDictionary.Add("10", "800");
            _classDictionary.Add("11", "1000");
            _classDictionary.Add("12", "1000");
            _classDictionary.Add("13", "1000");
            _classDictionary.Add("14", "1000");
            _classDictionary.Add("15", "1000");
            _classDictionary.Add("16", "1000");
            _classDictionary.Add("17", "1000");
            _classDictionary.Add("18", "1000");
            _classDictionary.Add("19", "1000");
            _classDictionary.Add("20", "2000");
            _classDictionary.Add("21", "2000");
            _classDictionary.Add("22", "2000");
        }

        private void PrintSlip(string vehicleId, string vehicleClass, string amount) {
            try {
                var printlines = PrintHelper.GetSlipHeader();
                printlines.Add(new PrintLine("0 Mile TollGate"));
                printlines.Add(new PrintLine("ဆောက်လုပ်ရေးဝန်ကြီးဌာန"));
                printlines.Add(new PrintLine("အမြန်လမ်းတိုးဂိတ် ယာဉ်ဖြတ်သန်းခ"));
                printlines.Add(new PrintLine("0 မိုင် - ဖြူး လမ်းပိုင်း"));
                printlines.Add(new PrintLine($"{AppState.Instance.TollLane?.Name}"));
                printlines.Add(new PrintLine(""));
                printlines.Add(new PrintLine());
                printlines.Add(new PrintLine($"Slip No: 1299034", $"{DateTime.Now.ToStr()}", ""));
                printlines.Add(new PrintLine("Cashier", $"{AppState.Instance.User.name}"));
                printlines.Add(new PrintLine("License Plate", $"{vehicleId}"));
                printlines.Add(new PrintLine("Vehicle Class", $"{vehicleClass}"));
                printlines.Add(new PrintLine($"Cash", $"Ks {amount}"));
                printlines.Add(new PrintLine());
                printlines.Add(new PrintLine($"Total", $"Ks {amount}"));
                printlines.Add(new PrintLine(""));

                printlines.Add(new PrintLine("_QR_", $"{AppState.Instance.TollLane?.TollGateName}||{AppState.Instance.TollLane?.Name}||{vehicleId}||{vehicleClass}||{amount}||{AppState.Instance.User.name}"));
                var slipPrinter = new SlipPrinter(printlines, 0);
                slipPrinter.PrintAsync();
            }
            catch (Exception ex) { }

        }

        private void ClearScreen() {
            vehicleClassLabel.Text = "";
            label5.Text = "0";
            label8.Text = "0";
        }

        private void ButtonBarrieropen_Click(object sender, EventArgs e) {
            _anprController.OpenBarrier();
        }
    }
}
