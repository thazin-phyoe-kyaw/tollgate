using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLaneBootstrapper {
    internal static class ProcessHelper {
        public static void RunApplication() {
            string appPath = AppState.Instance.Settings.AppPath;
            if (File.Exists(appPath)) {
                string workingDir = AppState.Instance.Settings.WorkingDir;
                if (string.IsNullOrWhiteSpace(workingDir) || !Directory.Exists(workingDir)) {
                    workingDir = Path.GetDirectoryName(appPath);
                }

                //await RunExternalApplicationAsync(appPath, "", workingDir);
                // Define the process start information
                ProcessStartInfo processStartInfo = new ProcessStartInfo();
                processStartInfo.FileName = appPath; // Specify the application to run
                processStartInfo.WorkingDirectory = workingDir;
                processStartInfo.Arguments = ""; // Add any arguments if needed
                processStartInfo.UseShellExecute = false; // Use shell execute to run the app without redirecting streams
                processStartInfo.CreateNoWindow = false; // Optionally create a window for the process

                // Start the process
                Process.Start(processStartInfo);
            }
        }
    }
}
