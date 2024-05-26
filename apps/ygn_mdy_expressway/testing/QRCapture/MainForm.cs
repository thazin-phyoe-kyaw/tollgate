using System.Diagnostics;
using System.Xml.Linq;
using System.Windows.Forms;

namespace QRCapture {
    public partial class Form1 : Form, IMessageFilter {
        private string _qrDataBuffer = "";
        private System.Windows.Forms.Timer _timer;
        public Form1() {
            InitializeComponent();
            textBox1.Enabled = false;
            this.KeyPreview = true;

            this.KeyPress += new KeyPressEventHandler(Form1_KeyPress);
            this.KeyDown += new KeyEventHandler(Form1_KeyDown);

            // Initialize the timer
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 200; // 200 milliseconds
            _timer.Tick += Timer_Tick;
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e) {
            // Append the pressed key to the buffer
            //if (e.KeyChar != (char)Keys.Enter) {
            //    _qrDataBuffer += e.KeyChar;
            //}

            _qrDataBuffer += e.KeyChar;
            _timer.Stop();
            _timer.Start();

            Debug.WriteLine($"KeyPress : {e.KeyChar}");
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e) {
            //Debug.WriteLine($"KeyDown : {e.KeyCode}, {e.KeyValue}, {e.KeyData}");
            //// Check if Enter key is pressed
            //if (e.KeyCode == Keys.Enter) {
            //    // Process the QR data
            //    string qrData = _qrDataBuffer.Trim();
            //    DisplayQRData(qrData);

            //    // Clear the buffer
            //    _qrDataBuffer = "";

            //    // Mark the event as handled
            //    e.Handled = true;
            //    e.SuppressKeyPress = true;
            //}
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            //Debug.WriteLine($"ProcessCmdKey : {keyData}");
            if (keyData == Keys.Enter) {
                //MessageBox.Show("Combo Enter");
                Debug.WriteLine($"ProcessCmdKey : Enter");
                _qrDataBuffer += '\n';

                //string qrData = _qrDataBuffer.Trim();
                //if (qrData.Length > 0) {
                //    DisplayQRData(qrData);

                //    // Clear the buffer
                //    _qrDataBuffer = "";
                //}

                return false;
            }
            else {
                return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        private void Timer_Tick(object sender, EventArgs e) {
            // Stop the timer
            _timer.Stop();

            // Process the QR data
            string qrData = _qrDataBuffer.Trim();
            if(qrData.Length > 0 && qrData.EndsWith('\n')) {
                qrData = qrData.TrimEnd('\n');
            }
            DisplayQRData(qrData);

            // Clear the buffer
            _qrDataBuffer = "";
        }

        //protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
        //    // Check if a key is pressed
        //    if (msg.Msg == 0x100 || msg.Msg == 0x104) // WM_KEYDOWN or WM_SYSKEYDOWN
        //    {
        //        // Write the key data to the console
        //        Console.WriteLine($"Key Pressed: {keyData}");

        //        // Optionally, process the key data as needed
        //        ProcessKeyData(keyData);

        //        // Indicate that the key press has been handled
        //        return true;
        //    }
        //    return base.ProcessCmdKey(ref msg, keyData);
        //}

        private void ProcessKeyData(Keys keyData) {
            // Implement your logic to process the key data
            // For example, you could store it in a buffer, handle specific keys, etc.
            // This example just shows the key data in a MessageBox
            //MessageBox.Show($"Key Pressed: {keyData}");

            // Append the pressed key to the buffer
            char keyChar = (char)keyData;
            _qrDataBuffer += keyChar;

            // Assuming the QR scanner sends a carriage return (Enter key) after the QR code
            if (keyChar == (char)Keys.Enter) {
                // Process the QR data
                string qrData = _qrDataBuffer.Trim();
                if (qrData.Length > 0) {
                    DisplayQRData(qrData);

                    // Clear the buffer
                    _qrDataBuffer = "";
                }
            }
        }

        private void DisplayQRData(string qrData) {
            // Update the label with the QR data
            labelQR.Text = qrData;
            Debug.WriteLine(qrData);
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            labelQR.Text = "QR";
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e) {
            Debug.WriteLine($"TextBox-KeyDown : {e.KeyCode}, {e.KeyValue}, {e.KeyData}");
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e) {
            Debug.WriteLine($"TextBox-KeyPress : {e.KeyChar}");
        }

        public bool PreFilterMessage(ref Message m) {
            if (m.Msg == 0x0100 && (Keys)m.WParam.ToInt32() == Keys.S &&
            ModifierKeys == Keys.Control) {
                return true;
            }
            else {
                return false;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e) {
            //Application.RemoveMessageFilter(this);
        }
    }
}
