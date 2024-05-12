using IV.ZKAnpr;
using PMS.Terminal.OnScreenKeyboards;
using System;
using System.Reflection;
using TollLane.TollLane;
using TollLane.TollLane.DataContext;
using Timer = System.Windows.Forms.Timer;
using IV.SlipPrinter;
using IV.Utils;
using TollLane.TollLane.Utils;
using TGMS.TollCollector.Utils;

namespace TollLane {
    public partial class MainForm : Form {
        private Timer timer;
        private AnprController2 _anprController;
        private string _anprImageFileName = string.Empty;
        private string _anprImageFolderName = string.Empty;
        private string _imagePath;
        private string _vehicleId;
        private string _previousVehicleId;
        private bool _process = false;
        //private LedController _ledController;
        //private FileMoverWithFtp _fileMoverWithFtp;
        Dictionary<string, string> _classDictionary = new Dictionary<string, string>();
        private System.Timers.Timer _vehicleIdleTimer;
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
        }

        private void MainForm_Load(object sender, EventArgs e) {
            AddDictionary();
        }

        private void button26_Click(object sender, EventArgs e) {

        }

        private void button23_Click(object sender, EventArgs e) {

        }

        private void panel5_Paint(object sender, PaintEventArgs e) {

        }

        private void Button_OnClick(object sender, EventArgs e) {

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

        private void DisplayUI(string vehicleId) {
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


        private void NumberPateButton_Click(object sender, EventArgs e) {
            var lpKb = new LicensePlateKeyboard();
            if (lpKb.ShowDialog() == DialogResult.OK) {
                DisplayUI(lpKb.LicensePlate);
            }

        }

        private void UIDataLoad() {

        }

        private void AddDictionary() {
            var context = new TollLaneContext();
            var vehicleclasses = context.VehicleClasses.ToList();
            vehicleclasses.ForEach(v => { _classDictionary.Add(v.name, $"{v.next_gate1_fare},{v.next_gate2_fare}"); });
            //var vehicleclasses = context.VehicleClasses.ToList();
            //vehicleclasses.ForEach(v => { _classDictionary.Add(v.Name, v.fare.ToString()); });
        }
        private void PrintSlip(string vehicleId, string vehicleClass, string amount, string slipnumber) {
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
                printlines.Add(new PrintLine("Cashier", $"{AppState.Instance.User.name}"));
                printlines.Add(new PrintLine("License Plate", $"{vehicleId}"));
                printlines.Add(new PrintLine("Vehicle Class", $"{vehicleClass}"));
                printlines.Add(new PrintLine($"Cash", $"Ks {price.ToString("#,##0")}"));
                printlines.Add(new PrintLine());
                printlines.Add(new PrintLine($"Total", $"Ks {price.ToString("#,##0")}"));
                printlines.Add(new PrintLine(""));

                printlines.Add(new PrintLine("_QR_", $"{AppState.Instance.TollLane?.TollGateName}||{AppState.Instance.TollLane?.Name}||{vehicleId}||{vehicleClass}||{amount}||{AppState.Instance.User.name}"));
                var slipPrinter = new SlipPrinter(printlines, 0);
                slipPrinter.PrintAsync();
            }
            catch (Exception ex) { }

        }
    }
    }
