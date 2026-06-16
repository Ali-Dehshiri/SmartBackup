using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Renci.SshNet;

namespace SmartBackup.Services
{
    public class ServerFile
    {
        public string Name { get; set; }
        public long SizeBytes { get; set; }
        public DateTime ModifiedTime { get; set; }
        public bool IsDirectory { get; set; }

        public string SizeFormatted => SizeBytes < 1024 ? $"{SizeBytes} B" :
            SizeBytes < 1048576 ? $"{SizeBytes / 1024.0:F1} KB" :
            SizeBytes < 1073741824 ? $"{SizeBytes / 1048576.0:F1} MB" :
            $"{SizeBytes / 1073741824.0:F2} GB";
    }

    public class SshService
    {
        private SshClient _sshClient;
        private SftpClient _sftpClient;
        private string _host;
        private int _port;
        private string _username;

        public bool IsConnected => _sshClient != null && _sshClient.IsConnected;

        public async Task<bool> ConnectAsync(string host, int port, string username, string password)
        {
            return await Task.Run(() =>
            {
                try
                {
                    Disconnect();

                    _host = host;
                    _port = port;
                    _username = username;

                    _sshClient = new SshClient(host, port, username, password);
                    _sshClient.ConnectionInfo.Timeout = TimeSpan.FromSeconds(10);
                    _sshClient.Connect();

                    _sftpClient = new SftpClient(host, port, username, password);
                    _sftpClient.Connect();

                    return true;
                }
                catch
                {
                    return false;
                }
            });
        }

        public void Disconnect()
        {
            try { if (_sshClient != null && _sshClient.IsConnected) _sshClient.Disconnect(); } catch { }
            try { if (_sftpClient != null && _sftpClient.IsConnected) _sftpClient.Disconnect(); } catch { }
            _sshClient = null;
            _sftpClient = null;
        }

        public async Task<bool> TestConnectionAsync()
        {
            if (!IsConnected) return false;
            return await Task.Run(() =>
            {
                try
                {
                    var cmd = _sshClient.RunCommand("echo ok");
                    return cmd.ExitStatus == 0;
                }
                catch { return false; }
            });
        }

        public async Task<string> GetServerInfoAsync()
        {
            if (!IsConnected) return "Not connected";
            return await Task.Run(() =>
            {
                try
                {
                    var sb = new StringBuilder();
                    var hostname = _sshClient.RunCommand("hostname").Result.Trim();
                    var os = _sshClient.RunCommand("cat /etc/os-release | head -1").Result.Trim();
                    var kernel = _sshClient.RunCommand("uname -r").Result.Trim();
                    var disk = _sshClient.RunCommand("df -h / | tail -1").Result.Trim();
                    var uptime = _sshClient.RunCommand("uptime -p").Result.Trim();

                    sb.AppendLine($"Hostname: {hostname}");
                    sb.AppendLine($"OS: {os}");
                    sb.AppendLine($"Kernel: {kernel}");
                    sb.AppendLine($"Disk: {disk}");
                    sb.AppendLine($"Uptime: {uptime}");
                    return sb.ToString();
                }
                catch (Exception ex) { return $"Error: {ex.Message}"; }
            });
        }

        public async Task<string> GetBackupDirAsync()
        {
            if (!IsConnected) return null;
            return await Task.Run(() =>
            {
                try
                {
                    var homeDir = _sshClient.RunCommand("echo $HOME").Result.Trim();
                    var backupDir = homeDir + "/SmartBackups";
                    _sshClient.RunCommand($"mkdir -p {backupDir}");
                    _sftpClient.CreateDirectory(backupDir);
                }
                catch { }

                try
                {
                    var homeDir = _sshClient.RunCommand("echo $HOME").Result.Trim();
                    return homeDir + "/SmartBackups";
                }
                catch { return null; }
            });
        }

        public async Task<List<ServerFile>> ListBackupsAsync(string remotePath)
        {
            if (!IsConnected) return new List<ServerFile>();
            return await Task.Run(() =>
            {
                var files = new List<ServerFile>();
                try
                {
                    var items = _sftpClient.ListDirectory(remotePath);
                    foreach (var item in items)
                    {
                        if (item.Name == "." || item.Name == "..") continue;
                        files.Add(new ServerFile
                        {
                            Name = item.Name,
                            SizeBytes = item.Length,
                            ModifiedTime = item.LastWriteTime,
                            IsDirectory = item.IsDirectory
                        });
                    }
                }
                catch { }
                return files.OrderByDescending(f => f.ModifiedTime).ToList();
            });
        }

        public async Task<string> ZipAndUploadAsync(string sourceFolder, string customerName, string laptopName, Action<string> progressCallback)
        {
            if (!IsConnected) return "Not connected";

            var backupDir = await GetBackupDirAsync();
            if (string.IsNullOrEmpty(backupDir)) return "Failed to create backup directory";

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var zipName = $"{Sanitize(customerName)}_{Sanitize(laptopName)}_{timestamp}.zip";
            var localZipPath = Path.Combine(Path.GetTempPath(), zipName);
            var remotePath = $"{backupDir}/{zipName}";

            progressCallback?.Invoke("Creating zip archive...");

            await Task.Run(() =>
            {
                if (File.Exists(localZipPath))
                    File.Delete(localZipPath);
                ZipFile.CreateFromDirectory(sourceFolder, localZipPath, CompressionLevel.Optimal, false);
            });

            var zipSize = new FileInfo(localZipPath).Length;
            progressCallback?.Invoke($"Uploading {FormatSize(zipSize)} to server...");

            await UploadFileAsync(localZipPath, remotePath, progressCallback);

            try { File.Delete(localZipPath); } catch { }

            progressCallback?.Invoke("Upload complete!");
            return remotePath;
        }

        public async Task UploadFileAsync(string localPath, string remotePath, Action<string> progressCallback)
        {
            if (!IsConnected || !File.Exists(localPath)) return;

            await Task.Run(() =>
            {
                try
                {
                    var dir = remotePath.Substring(0, remotePath.LastIndexOf('/'));
                    if (!string.IsNullOrEmpty(dir))
                    {
                        _sshClient.RunCommand($"mkdir -p {dir}");
                        try { _sftpClient.CreateDirectory(dir); } catch { }
                    }
                }
                catch { }

                using (var fs = File.OpenRead(localPath))
                {
                    _sftpClient.UploadFile(fs, remotePath, true);
                }
            });
        }

        public async Task DownloadAndExtractAsync(string remoteZipPath, string localDestFolder, Action<string> progressCallback)
        {
            if (!IsConnected) return;

            var localZipPath = Path.Combine(Path.GetTempPath(), Path.GetFileName(remoteZipPath));

            progressCallback?.Invoke("Downloading backup from server...");

            await Task.Run(() =>
            {
                using (var fs = File.Create(localZipPath))
                {
                    _sftpClient.DownloadFile(remoteZipPath, fs);
                }
            });

            progressCallback?.Invoke("Extracting backup...");

            await Task.Run(() =>
            {
                if (Directory.Exists(localDestFolder))
                    Directory.Delete(localDestFolder, true);
                ZipFile.ExtractToDirectory(localZipPath, localDestFolder);
            });

            try { File.Delete(localZipPath); } catch { }

            progressCallback?.Invoke("Restore complete!");
        }

        public async Task<bool> DeleteBackupAsync(string remotePath)
        {
            if (!IsConnected) return false;
            return await Task.Run(() =>
            {
                try
                {
                    _sftpClient.DeleteFile(remotePath);
                    return true;
                }
                catch { return false; }
            });
        }

        private string Sanitize(string name)
        {
            if (string.IsNullOrEmpty(name)) return "Unknown";
            var invalid = Path.GetInvalidFileNameChars();
            var result = new string(name.Where(c => !invalid.Contains(c) && c != ' ').ToArray());
            return string.IsNullOrWhiteSpace(result) ? "Unknown" : result.Replace(" ", "_");
        }

        private string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1048576) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1073741824) return $"{bytes / 1048576.0:F1} MB";
            return $"{bytes / 1073741824.0:F2} GB";
        }
    }
}
