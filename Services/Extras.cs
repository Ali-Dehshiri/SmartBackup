using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SmartBackup.Services
{
    public class UpdateInfo
    {
        public string CurrentVersion { get; set; } = "1.0.0";
        public string LatestVersion { get; set; }
        public bool UpdateAvailable { get; set; }
        public string DownloadUrl { get; set; }
        public string ReleaseNotes { get; set; }
    }

    public class UpdateService
    {
        private const string VERSION_URL = "https://raw.githubusercontent.com/smartbackup/version/main/version.txt";

        public async Task<UpdateInfo> CheckForUpdateAsync()
        {
            var info = new UpdateInfo { CurrentVersion = "1.0.0" };

            try
            {
                using (var client = new WebClient())
                {
                    client.Encoding = Encoding.UTF8;
                    var versionData = await client.DownloadStringTaskAsync(VERSION_URL);
                    var lines = versionData.Split('\n');

                    if (lines.Length >= 1)
                        info.LatestVersion = lines[0].Trim();
                    if (lines.Length >= 2)
                        info.DownloadUrl = lines[1].Trim();
                    if (lines.Length >= 3)
                        info.ReleaseNotes = lines[2].Trim();

                    info.UpdateAvailable = info.LatestVersion != info.CurrentVersion;
                }
            }
            catch
            {
                info.LatestVersion = info.CurrentVersion;
                info.UpdateAvailable = false;
            }

            return info;
        }
    }

    public class WindowsInfoService
    {
        public string GetWindowsKey()
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = "-NoProfile -Command \"$key = (Get-WmiObject -Query \\\"SELECT OA3xOriginalProductKey FROM SoftwareLicensingService\\\").OA3xOriginalProductKey; if ($key) { $key } else { (Get-ItemProperty 'HKLM:\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion').ProductId }\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true
                };

                using (var process = Process.Start(psi))
                {
                    var output = process.StandardOutput.ReadToEnd().Trim();
                    process.WaitForExit();
                    return output;
                }
            }
            catch { return "Unable to retrieve"; }
        }

        public string GetWindowsEdition()
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "wmic.exe",
                    Arguments = "os get Caption /value",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true
                };

                using (var process = Process.Start(psi))
                {
                    var output = process.StandardOutput.ReadToEnd().Trim();
                    process.WaitForExit();
                    if (output.Contains("Caption="))
                        return output.Split('=')[1].Trim();
                    return output;
                }
            }
            catch { return "Unknown"; }
        }

        public string GetWindowsVersion()
        {
            try
            {
                return Environment.OSVersion.VersionString;
            }
            catch { return "Unknown"; }
        }

        public string GetBuildNumber()
        {
            try
            {
                return Environment.OSVersion.Version.Build.ToString();
            }
            catch { return "Unknown"; }
        }
    }

    public class NetworkBackupService
    {
        public bool TestConnection(string networkPath, string username, string password)
        {
            try
            {
                if (!string.IsNullOrEmpty(username))
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = "net.exe",
                        Arguments = $"use \"{networkPath}\" /user:{username} {password}",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    };

                    using (var process = Process.Start(psi))
                    {
                        process.WaitForExit();
                        return process.ExitCode == 0;
                    }
                }

                return Directory.Exists(networkPath);
            }
            catch { return false; }
        }

        public void Disconnect(string networkPath)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "net.exe",
                    Arguments = $"use \"{networkPath}\" /delete /yes",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (var process = Process.Start(psi))
                {
                    process.WaitForExit();
                }
            }
            catch { }
        }
    }
}
