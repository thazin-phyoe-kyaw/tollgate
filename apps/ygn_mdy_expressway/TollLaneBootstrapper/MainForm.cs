
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace TollLaneBootstrapper {
    public partial class MainForm : Form {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;
        private const int WM_NCHITTEST = 0x84;
        private const int HTCLIENT = 0x1;
        private const int HTCAPTION = 0x2;

        private readonly int _max_timer_count = AppState.Instance.Settings.LoaderWait;
        private int _current_timer_count = 0;

        private System.Windows.Forms.Timer _closeTimer = new System.Windows.Forms.Timer();

        public MainForm() {
            InitializeComponent();

            _closeTimer.Interval = 1000 * AppState.Instance.Settings.LoaderWait;
            _closeTimer.Tick += (sender, e) => {
                _closeTimer.Stop();
                this.Close();
                //if (_current_timer_count == 0) {
                //    //ProcessHelper.RunApplication();
                //}

                //_current_timer_count++;
                
                //if (_current_timer_count == _max_timer_count) {
                //    _closeTimer.Stop();
                //    this.Close();
                //}
            };
        }

        protected override void WndProc(ref Message m) {
            if (m.Msg == WM_NCHITTEST) {
                // Get the point from the message's LParam
                //int x = (int)(m.LParam.ToInt32() & 0xFFFF);
                //int y = (int)((m.LParam.ToInt32() >> 16) & 0xFFFF);
                //Point pt = PointToClient(new Point(x, y));

                //// Define an area of the form to act as the title bar (e.g., top 40 pixels)
                //Rectangle dragArea = new Rectangle(0, 0, this.Width, this.Height);
                //if (dragArea.Contains(pt)) {
                //    m.Result = (IntPtr)HTCAPTION;
                //    return;
                //}

                m.Result = (IntPtr)HTCAPTION;
                return;
            }
            base.WndProc(ref m);
        }

        private void pictureBoxLoading_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void MainForm_Load(object sender, EventArgs e) {
            _closeTimer.Start();
            //RunApplication();
        }

        async Task RunExternalApplicationAsync(string fileName, string arguments, string directory) {
            await Task.Run(() =>
            {
                // Define the process start information
                ProcessStartInfo processStartInfo = new ProcessStartInfo {
                    FileName = fileName,
                    Arguments = arguments,
                    WorkingDirectory = directory,
                    UseShellExecute = true,
                    CreateNoWindow = false
                };

                // Start the process
                Process.Start(processStartInfo);
            });
        }

        //private void RunApplication() {
        //    string appPath = AppState.Instance.Settings.AppPath;
        //    if (File.Exists(appPath)) {
        //        string workingDir = AppState.Instance.Settings.WorkingDir;
        //        if (string.IsNullOrWhiteSpace(workingDir) || !Directory.Exists(workingDir)) {
        //            workingDir = Path.GetDirectoryName(appPath);
        //        }

        //        //await RunExternalApplicationAsync(appPath, "", workingDir);
        //        // Define the process start information
        //        ProcessStartInfo processStartInfo = new ProcessStartInfo();
        //        processStartInfo.FileName = appPath; // Specify the application to run
        //        processStartInfo.WorkingDirectory = workingDir;
        //        processStartInfo.Arguments = ""; // Add any arguments if needed
        //        processStartInfo.UseShellExecute = false; // Use shell execute to run the app without redirecting streams
        //        processStartInfo.CreateNoWindow = false; // Optionally create a window for the process

        //        // Start the process
        //        Process.Start(processStartInfo);
        //    }
        //}
    }
}
