using Gma.System.MouseKeyHook;
using System.Runtime.InteropServices;

namespace QRKeyboardHook {
    public partial class MainForm : Form {
        private IKeyboardMouseEvents _globalHook;
        private string _qrDataBuffer = "";

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllocConsole();

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool FreeConsole();


        public MainForm() {
            InitializeComponent();
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            labelQR.Text = "QR";
        }

        public void Subscribe() {
            // Note: for the application hook, use the Hook.AppEvents() instead
            _globalHook = Hook.GlobalEvents();

            //_globalHook.MouseDownExt += GlobalHookMouseDownExt;
            _globalHook.KeyPress += GlobalHookKeyPress;
        }

        public void Unsubscribe() {
            //_globalHook.MouseDownExt -= GlobalHookMouseDownExt;
            _globalHook.KeyPress -= GlobalHookKeyPress;

            //It is recommened to dispose it
            _globalHook.Dispose();
        }

        private void OpenConsole() {
            AllocConsole();
            Console.WriteLine("Console allocated.");
        }

        private void CloseConsole() {
            Console.WriteLine("Console will be closed.");
            FreeConsole();
        }

        private void GlobalHookKeyPress(object sender, KeyPressEventArgs e) {

            
            kConsole.WriteLine("KeyPress: \t{0}", e.KeyChar);

            // Append the pressed key to the buffer
            _qrDataBuffer += e.KeyChar;

            // Assuming the QR scanner sends a carriage return (Enter key) after the QR code
            if (e.KeyChar == (char)Keys.Enter) {
                // Process the QR data
                string qrData = _qrDataBuffer.Trim();
                labelQR.Text = qrData;
                //MessageBox.Show("QR Code Data: " + qrData);

                // Clear the buffer
                _qrDataBuffer = "";
            }
        }

        private void GlobalHookMouseDownExt(object sender, MouseEventExtArgs e) {
            Console.WriteLine("MouseDown: \t{0}; \t System Timestamp: \t{1}", e.Button, e.Timestamp);

            // uncommenting the following line will suppress the middle mouse button click
            // if (e.Buttons == MouseButtons.Middle) { e.Handled = true;
        }

        private void MainForm_Load(object sender, EventArgs e) {
            Subscribe();
            OpenConsole();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e) {
            Unsubscribe();
            CloseConsole();
        }
    }
}
