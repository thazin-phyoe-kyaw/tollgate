using PMS.Terminal.OnScreenKeyboards;
using System;
using System.Reflection;
using TollLane.TollLane;
using TollLane.TollLane.DataContext;
using Timer = System.Windows.Forms.Timer;

namespace TollLane {
    public partial class MainForm : Form {
        private Timer timer;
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
            //var vehicleclasses = context.VehicleClasses.ToList();
            //vehicleclasses.ForEach(v => { _classDictionary.Add(v.Name, v.fare.ToString()); });
        }
    }
    }
