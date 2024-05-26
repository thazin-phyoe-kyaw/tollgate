using System.Diagnostics;

namespace QRCapture2 {
    public partial class MainForm : Form {
        private string _qrDataBuffer = "";
        private System.Windows.Forms.Timer _timer;

        public MainForm() {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyPress += new KeyPressEventHandler(MainForm_KeyPress);

            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 200; // 200 milliseconds
            _timer.Tick += Timer_Tick;
        }

        private void MainForm_KeyPress(object sender, KeyPressEventArgs e) {
            _qrDataBuffer += e.KeyChar;
            _timer.Stop();
            _timer.Start();

            Debug.WriteLine($"KeyPress : {e.KeyChar}");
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

        private void Timer_Tick(object sender, EventArgs e) {
            _timer.Stop();
            string qrData = _qrDataBuffer.Trim();
            if (qrData.Length > 0 && qrData.EndsWith('\n')) {
                qrData = qrData.TrimEnd('\n');
            }
            DisplayQRData(qrData);
            _qrDataBuffer = "";
        }

        private void DisplayQRData(string qrData) {
            labelQR.Text = qrData;
            Debug.WriteLine(qrData);
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            labelQR.Text = "QR";
        }

        //private void MainForm_KeyDown(object sender, KeyEventArgs e) {
        //    if (e.KeyCode == Keys.Enter) {
        //        // Handle Enter key
        //        MessageBox.Show("Enter key pressed!");
        //        e.Handled = true; // Indicate that the key was handled
        //    }
        //}
    }
}
