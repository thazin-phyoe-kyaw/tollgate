using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace QRHook2 {
    public partial class MainForm : Form {

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        private LowLevelKeyboardProc _proc;
        private IntPtr _hookID = IntPtr.Zero;

        private string _kbBuffer = "";
        private System.Windows.Forms.Timer _timer;

        public MainForm() {
            InitializeComponent();

            _proc = HookCallback2;
            _hookID = SetHook(_proc);
            this.FormClosing += (s, e) => UnhookWindowsHookEx(_hookID);

            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 200; // 200 milliseconds
            _timer.Tick += Timer_Tick;

        }

        private void Timer_Tick(object sender, EventArgs e) {
            // Stop the timer
            _timer.Stop();

            // Process the QR data
            string qrData = _kbBuffer.Trim();
            if (qrData.Length > 0 && qrData.EndsWith('\n')) {
                qrData = qrData.TrimEnd('\n');
            }
            DisplayQRData(qrData);

            // Clear the buffer
            _kbBuffer = "";
        }

        private void DisplayQRData(string qrData) {
            // Update the label with the QR data
            labelQR.Text = qrData;
            Debug.WriteLine(qrData);
        }

        private IntPtr SetHook(LowLevelKeyboardProc proc) {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule) {
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;

        //private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam) {
        //    IntPtr hwnd = GetForegroundWindow();
        //    if (hwnd != this.Handle) {
        //        return (IntPtr.Zero);
        //    }
        //    if (nCode >= 0) {
        //        if (wParam == (IntPtr)WM_KEYDOWN) {
        //            int vkCode = Marshal.ReadInt32(lParam);
        //            Keys key = (Keys)vkCode;
        //            if (key == Keys.Enter) {
        //                Debug.WriteLine("Enter key down!");
        //                return (IntPtr)1; // Return non-zero to block further processing
        //            }
        //            else {
        //                Debug.WriteLine("Hook Down : " + key);
        //            }
        //        }
        //        else if(wParam == (IntPtr)WM_KEYUP) {
        //            int vkCode = Marshal.ReadInt32(lParam);
        //            Keys key = (Keys)vkCode;
        //            if (key == Keys.Enter) {
        //                Debug.WriteLine("Enter key up!");
        //                return (IntPtr)1; // Return non-zero to block further processing
        //            }
        //            else {
        //                Debug.WriteLine("Hook Up : " + key);
        //            }
        //        }
        //    }
        //    return CallNextHookEx(_hookID, nCode, wParam, lParam);
        //}

        private IntPtr HookCallback2(int nCode, IntPtr wParam, IntPtr lParam) {
            if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN) {
                int vkCode = Marshal.ReadInt32(lParam);
                Keys key = (Keys)vkCode;
                bool shiftPressed = (Control.ModifierKeys & Keys.Shift) == Keys.Shift;
                bool ctrlPressed = (Control.ModifierKeys & Keys.Control) == Keys.Control;
                bool capsLockOn = Control.IsKeyLocked(Keys.CapsLock);

                char keyChar = ConvertKeyToChar(key, shiftPressed, ctrlPressed, capsLockOn);
                ProcessKey(keyChar);
            }
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        private char ConvertKeyToChar(Keys key, bool shiftPressed, bool ctrlPressed, bool capsLockOn) {
            Debug.WriteLine($"Key Pressed: {key}, {(shiftPressed? "Shift":"No Shift")}, {(ctrlPressed ? "ctrl" : "no ctrl")}, {(capsLockOn?"Caps":"No caps")}");
            char keyChar = (char)0;
            if (key >= Keys.A && key <= Keys.Z) {
                keyChar = (char)key;
                if (capsLockOn ^ shiftPressed) {
                    keyChar = char.ToUpper(keyChar);
                }
                else {
                    keyChar = char.ToLower(keyChar);
                }
            }
            else if (key >= Keys.D0 && key <= Keys.D9) {
                keyChar = (char)key;
                if (shiftPressed) {
                    // Handle shift for number keys
                    switch (key) {
                        case Keys.D1:
                            keyChar = '!';
                            break;
                        case Keys.D2:
                            keyChar = '@';
                            break;
                        case Keys.D3:
                            keyChar = '#';
                            break;
                        case Keys.D4:
                            keyChar = '$';
                            break;
                        case Keys.D5:
                            keyChar = '%';
                            break;
                        case Keys.D6:
                            keyChar = '^';
                            break;
                        case Keys.D7:
                            keyChar = '&';
                            break;
                        case Keys.D8:
                            keyChar = '*';
                            break;
                        case Keys.D9:
                            keyChar = '(';
                            break;
                        case Keys.D0:
                            keyChar = ')';
                            break;
                    }
                }
                else {
                    keyChar = (char)('0' + (key - Keys.D0));
                }
            }
            else {
                switch (key) {
                    case Keys.Space:
                        keyChar = ' ';
                        break;
                    case Keys.Enter:
                        keyChar = '\n';
                        break;
                    case Keys.OemPeriod:
                        keyChar = shiftPressed ? '>' : '.';
                        break;
                    case Keys.Oemcomma:
                        keyChar = shiftPressed ? '<' : ',';
                        break;
                    case Keys.OemMinus:
                        keyChar = shiftPressed ? '_' : '-';
                        break;
                    case Keys.Oemplus:
                        keyChar = shiftPressed ? '+' : '=';
                        break;
                        // Add other special keys as needed
                }
            }

            return keyChar;
        }

        private void ProcessKey(char keyChar) {
            if (keyChar != (char)0) {
                // Send the key character to your desired destination for processing
                // Example: Log the key or send it to a server
                Debug.WriteLine($"Key Pressed: {keyChar}");
                // You can replace this with any processing logic you need

                _kbBuffer += keyChar;
                _timer.Stop();
                _timer.Start();
            }
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        private void buttonClear_Click(object sender, EventArgs e) {
            labelQR.Text = "QR";
        }
    }
}
