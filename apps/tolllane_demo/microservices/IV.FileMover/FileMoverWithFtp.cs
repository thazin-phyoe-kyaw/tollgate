using System.Net;
using FluentFTP;

namespace IV.FileMover;

public class FileMoverWithFtp : IDisposable
{
    private FileSystemWatcher _fileWatcher;
    private string _ftpServer = "ftp://yourftpserver.com";
    private string _ftpDir;
    private string _ftpUsername = "admin";
    private string _ftpPassword = "123456";

    public FileMoverWithFtp(string pathToWatch, string ftpServer, string ftpDir, string ftpUserName, string ftpPassword)
    {
        _ftpServer = ftpServer;
        _ftpDir = ftpDir;
        _ftpUsername = ftpUserName;
        _ftpPassword = ftpPassword;

        _fileWatcher = new FileSystemWatcher
        {
            Path = pathToWatch,
            NotifyFilter = NotifyFilters.LastAccess | NotifyFilters.LastWrite
                           | NotifyFilters.FileName | NotifyFilters.DirectoryName,
            Filter = "*.*"
        };

        _fileWatcher.Created += OnCreated;
        _fileWatcher.IncludeSubdirectories = true;
        _fileWatcher.EnableRaisingEvents = true;
   
    }

    public void Dispose()
    {
        _fileWatcher.Created -= OnCreated;
        _fileWatcher.Dispose();
    }

    private async void OnCreated(object source, FileSystemEventArgs e)
    {
        try
        {
            // Ensure that the file is not in use and has been written completely
            WaitForFile(e.FullPath);

            using (var client = new AsyncFtpClient(_ftpServer, _ftpUsername, _ftpPassword,21))
            {
                // Create a FileInfo object
                FileInfo fileInfo = new FileInfo(e.FullPath);

                // Get DirectoryInfo of the directory containing the file
                DirectoryInfo directoryInfo = fileInfo.Directory;

                // Get the name of the last directory
                string lastDirName = directoryInfo.Name;

                await client.Connect();
                if (!await client.DirectoryExists(lastDirName)) {
                    await client.CreateDirectory(lastDirName);
                }
                Console.WriteLine(fileInfo.Name);
                Console.WriteLine(lastDirName);

                var uploadFilePath = Path.Combine(lastDirName, fileInfo.Name);
                Console.WriteLine(uploadFilePath);
                // Upload the file
                await client.UploadFile(e.FullPath, uploadFilePath);

                // Optionally delete the file after successful transfer
               // File.Delete(e.FullPath);

                await client.Disconnect();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Could not upload file: " + ex.Message);
        }

    }

    private async void OnCreated2(object source, FileSystemEventArgs e) {
        try {
            using var client = new AsyncFtpClient(_ftpServer, _ftpUsername, _ftpPassword, 21);
            await client.Connect();

            // Recursive upload function
            async Task UploadDirectory(string directoryPath) {
                foreach (var file in Directory.GetFiles(directoryPath)) {
                    // Ensure that the file is not in use and has been written completely
                    WaitForFile(file);

                    FileInfo fileInfo = new(file);
                    DirectoryInfo directoryInfo = fileInfo.Directory;
                    string lastDirName = directoryInfo.Name;

                    await client.Connect();
                    if (!await client.DirectoryExists(lastDirName)) {
                        await client.CreateDirectory(lastDirName);
                    }

                    var uploadFilePath = Path.Combine(lastDirName, fileInfo.Name);

                    await client.UploadFile(file, uploadFilePath, FtpRemoteExists.Overwrite);

                    // Optionally delete the file after successful transfer
                  //  File.Delete(file);
                }

                foreach (var subDir in Directory.GetDirectories(directoryPath)) {
                    await UploadDirectory(subDir);
                }
            }

            // Start the recursive upload
            await UploadDirectory(_fileWatcher.Path);

            await client.Disconnect();
        }
        catch (Exception ex) {
            Console.WriteLine("Could not upload file: " + ex.Message);
        }
    }

    // Utility method to wait until the file is writable
    private void WaitForFile(string fullPath)
    {
        while (true)
        {
            try
            {
                using (FileStream stream = File.Open(fullPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    if (stream != null)
                    {
                        break;
                    }
                }
            }
            catch (FileNotFoundException)
            {
                // The file was deleted before we could process it
                break;
            }
            catch (IOException)
            {
                // The file is still being written or locked, retrying
                System.Threading.Thread.Sleep(1000);
            }
        }
    }
}



