using IV.Utils;
using Microsoft.Extensions.Configuration;
using Serilog;
using System.Diagnostics;
using System.Threading;
using TollLane.TollLane;
using IV.TGMSDataContext;
using Microsoft.Extensions.Logging;
using Serilog.Core;

namespace TollLane.TollLane {
    internal static class Program {
        private static Mutex _mutex;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var baseDirEnvVar = "TollLane_BaseDir";
            Environment.SetEnvironmentVariable(baseDirEnvVar, AppContext.BaseDirectory);

            Serilog.Debugging.SelfLog.Enable(msg => Debug.WriteLine(msg));
            Serilog.Debugging.SelfLog.Enable(Console.Error);

            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .Build();

            var appSettings = config.GetSection("TollCollector").Get<AppSettings>();
            AppState.Instance.ApplyAppSettings(appSettings);

            if (AppState.Instance.TollLane == null) {
                MessageBox.Show("Invalid TollLane Id", "Error in TGMS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var logger = new LoggerConfiguration()
             .ReadFrom.Configuration(config)
             .CreateLogger();
            Log.Logger = logger;

            var tollLaneId = appSettings.TollLaneId;
            var mutexString = $"TGMS_TollCollector-{tollLaneId}-a55e55ed-e15e-ba1e-fee1-c01a51a550e5";
            _mutex = new Mutex(true, mutexString, out var createdNew);

            Log.Information("PMS Terminal starts.");

            var currentDir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.SetCurrentDirectory(currentDir);

            Log.Information(currentDir);
            Log.Information($"Mutex ownership status : {createdNew}");

            //Application.Run(new MainForm());

            if (_mutex.WaitOne(TimeSpan.Zero, true)) {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                var loginForm = new LoginForm();

            Login:
                //loginForm.LoginUser = null;

                if (loginForm.ShowDialog() == DialogResult.OK) {
                    if (loginForm.LoginUser != null) {
                        try {
                            Log.Information($"Login User : {loginForm.LoginUser.name} ({loginForm.LoginUser._id})");
                            AppState.Instance.SetUser(loginForm.LoginUser);

                            var loggerFactory = LoggerFactory.Create(builder =>
                            {
                                builder.AddSerilog();
                            });
                           var mslogger = loggerFactory.CreateLogger<HomePage>();

                            if (AppState.Instance.Resolution == "2") {
                                if (AppState.Instance.APPType == "TGT") {
                                    Application.Run(new MainForm3());
                                }
                                else {
                                    Application.Run(new SmallScreenPage(mslogger));
                                }
                            }
                            else {
                                if (AppState.Instance.APPType == "TGT") {
                                    Application.Run(new MainForm3());
                                }
                                else {
                                    Application.Run(new BigScreenPage(mslogger));
                                }
                            }


                            //else {
                            //if (AppState.Instance.APPType == "TGT") {
                            //    Application.Run(new MainForm3());
                            //}
                            //else {
                            //    Application.Run(new MainForm2());
                            //}
                            //}
                        }
                        catch (Exception ex) {
                            Log.Error(ex, ex.Message);
                        }
                    }
                    goto Login;
                }
                else {
                    Application.Exit();
                }
            }
            else {
                Log.Information("TGMS.Terminal is already running.");
                // send our Win32 message to make the currently running instance
                // jump on top of all the other windows
                WinApi.PostMessage(
                    (IntPtr)WinApi.HWND_BROADCAST,
                    WinApi.WM_PMS_SHOWME,
                    IntPtr.Zero,
                    IntPtr.Zero);
            }

            Log.Information("TGMS.Terminal exits.\r\n");
        }
    }
}