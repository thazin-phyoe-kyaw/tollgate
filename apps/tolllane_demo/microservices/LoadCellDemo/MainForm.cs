using IV.LoadCell;
using Microsoft.Extensions.Logging;
using System.IO.Ports;

namespace LoadCellDemo {
    public partial class MainForm : Form {
        LoadCellController _loadCellController;
        private IDisposable _loadCellDisposable;

        private readonly ILogger<MainForm> _logger;
        public MainForm(ILogger<MainForm> logger) {
            _logger = logger;

            InitializeComponent();
            ListComPorts();
        }

        private void ListComPorts() {
            comboBoxComPorts.Items.Clear(); // Clear existing items
            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports) {
                comboBoxComPorts.Items.Add(port);
            }

            if (comboBoxComPorts.Items.Count > 0)
                comboBoxComPorts.SelectedIndex = 0; // Optionally set the first found port as the selected one
        }

        private void buttonConnect_Click(object sender, EventArgs e) {
            if(buttonConnect.Tag == null) {
                var success = ConnectToLoadCell();
                if (success) {
                    buttonConnect.Tag = true;
                    buttonConnect.Text = "Disconnect";
                }
            }
            else {
                buttonConnect.Tag = null;
                DisconnectToLoadCell();
                buttonConnect.Text = "Connect";
            }
        }

        private bool ConnectToLoadCell() {
            if (_loadCellController != null) {
                _loadCellController.Dispose();
            }
            if (comboBoxComPorts.SelectedItem == null) {
                MessageBox.Show("Please select a COM port");
                return false;
            }

            try {
                var comPort = comboBoxComPorts.SelectedItem.ToString();
                if (string.IsNullOrEmpty(comPort)) {
                    comPort = "COM1";
                }
                var portStr = comPort.Substring(3);
                var port = int.Parse(portStr);
                _loadCellController = new LoadCellController(_logger, port, 9600);

                _loadCellDisposable = _loadCellController.WeightData.Subscribe((weight) => {
                    var vehicleWeight = (int)weight;
                    if (this.InvokeRequired) {
                        labelWeight.Invoke(new Action(() => {
                            labelWeight.Text = vehicleWeight.ToString("#,##0");
                            labelWeight.Tag = vehicleWeight;
                        }));
                    }
                    else {
                        labelWeight.Text = vehicleWeight.ToString("#,##0");
                        labelWeight.Tag = vehicleWeight;
                    }
                });
                _loadCellController.InitializeSerialPort();
                return true;
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private void DisconnectToLoadCell() {
            if (_loadCellController != null)
                _loadCellController.Dispose();

            if (_loadCellDisposable != null)
                _loadCellDisposable.Dispose();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e) {
            DisconnectToLoadCell();
        }
    }
}
