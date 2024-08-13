using IV.Serial;
using IV.SerialRelay;
using System.Diagnostics.Eventing.Reader;
using System.Management;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SerialDemo {
    public partial class MainForm : Form {

        private SerialRelayController _serialRelayController;

        private bool _isChannel1Open = false;
        private bool _isChannel2Open = false;

        public MainForm() {
            InitializeComponent();
        }

        private void ListComPorts() {
            // Use WMI to query for COM ports
            ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'");

            // Clear existing items in the ComboBox
            comboBoxComPorts.Items.Clear();

            // Regular expression to match the COM port
            Regex regex = new Regex(@"\(COM\d+\)");

            // Add COM ports to the ComboBox
            foreach (ManagementObject queryObj in searcher.Get()) {
                string name = queryObj["Name"].ToString();
                Match match = regex.Match(name);
                if (match.Success) {
                    var comName = match.Value.Trim('(', ')');
                    ComPort com = new() { Name = comName, Description = name };
                    // Extract the COM port (e.g., "COM3") and add it to the ComboBox
                    comboBoxComPorts.Items.Add(com);
                }
            }

            // Optionally, select the first item
            if (comboBoxComPorts.Items.Count > 0) {
                comboBoxComPorts.SelectedIndex = 0;
            }
        }

        private void buttonChannel1_Click(object? sender, EventArgs e) {
            if (_isChannel1Open) {
                var status = _serialRelayController.CloseChannel(1);
                if(status == RelayStatus.Close) {
                    _isChannel1Open = false;
                    buttonChannel1.BackColor = Color.Red;
                }
            }
            else {
                var status = _serialRelayController.OpenChannel(1);
                if (status == RelayStatus.Open) {
                    _isChannel1Open = true;
                    buttonChannel1.BackColor = Color.Red;
                }
            }
            
        }

        private void buttonChannel2_Click(object? sender, EventArgs e) {
            if (_isChannel2Open) {
                var status = _serialRelayController.CloseChannel(2);
                if (status == RelayStatus.Open) {
                    _isChannel2Open = false;
                    buttonChannel2.BackColor = Color.Red;
                }
            }
            else {
                var status = _serialRelayController.OpenChannel(2);
                if (status == RelayStatus.Open) {
                    _isChannel2Open = true;
                    buttonChannel2.BackColor = Color.Green;
                }
            }
        }

        private void buttonReadStatus_Click(object? sender, EventArgs e) {
            var channel1 = _serialRelayController.ReadChannel(1);
            if(channel1 == RelayStatus.Open) {
                buttonChannel1.BackColor = Color.Green;
                _isChannel1Open = true;
            }
            else if(channel1 == RelayStatus.Close)  {
                buttonChannel1.BackColor = Color.Red;
                _isChannel1Open = false;
            }
            var channel2 = _serialRelayController.ReadChannel(2);
            if(channel2 == RelayStatus.Open) {
                buttonChannel2.BackColor = Color.Green;
                _isChannel2Open = true;
            }
            else if (channel1 == RelayStatus.Close) {
                buttonChannel2.BackColor = Color.Red;
                _isChannel2Open = false;
            }
        }

        private void MainForm_Load(object sender, EventArgs e) {
            ListComPorts();
        }

        private void comboBoxComPorts_SelectedIndexChanged(object? sender, EventArgs e) {
            var comPort = comboBoxComPorts.SelectedItem as ComPort;
            if (comPort != null) {
                _serialRelayController = new(comPort.Name);
                _serialRelayController.Initialize();
            }

        }
    }
}
