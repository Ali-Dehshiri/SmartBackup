using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBackup.Services
{
    public static class BackupVerifier
    {
        public static async Task<VerificationResult> VerifyBackupAsync(string backupPath, Action<string> progressCallback)
        {
            return await Task.Run(() =>
            {
                var result = new VerificationResult();

                if (!Directory.Exists(backupPath))
                {
                    result.Success = false;
                    result.Errors.Add("Backup folder not found");
                    return result;
                }

                var allFiles = Directory.GetFiles(backupPath, "*.*", SearchOption.AllDirectories);
                result.TotalFiles = allFiles.Length;

                foreach (var file in allFiles)
                {
                    try
                    {
                        var fi = new FileInfo(file);
                        if (fi.Length == 0 && !file.EndsWith(".log") && !file.EndsWith(".txt"))
                        {
                            result.Warnings.Add($"Empty file: {Path.GetFileName(file)}");
                        }
                        result.VerifiedFiles++;
                    }
                    catch (Exception ex)
                    {
                        result.Errors.Add($"Cannot read: {Path.GetFileName(file)} - {ex.Message}");
                    }
                }

                var logFile = Path.Combine(backupPath, "BackupLog.txt");
                if (File.Exists(logFile))
                {
                    result.HasLog = true;
                    var logContent = File.ReadAllText(logFile);
                    if (logContent.Contains("[ERROR]"))
                    {
                        result.Warnings.Add("Backup log contains errors");
                    }
                }

                result.Success = result.Errors.Count == 0;
                return result;
            });
        }

        public static async Task<DiskSpaceCheck> CheckDiskSpaceAsync(string backupPath, long requiredBytes)
        {
            return await Task.Run(() =>
            {
                var check = new DiskSpaceCheck();
                try
                {
                    var root = Path.GetPathRoot(backupPath);
                    if (string.IsNullOrEmpty(root)) root = backupPath;
                    var drive = new DriveInfo(root);
                    check.DriveName = drive.Name;
                    check.TotalBytes = drive.TotalSize;
                    check.FreeBytes = drive.AvailableFreeSpace;
                    check.RequiredBytes = requiredBytes;
                    check.HasEnoughSpace = drive.AvailableFreeSpace > requiredBytes * 1.1;
                }
                catch
                {
                    check.HasEnoughSpace = true;
                    check.DriveName = "Unknown";
                }
                return check;
            });
        }
    }

    public class VerificationResult
    {
        public bool Success { get; set; }
        public int TotalFiles { get; set; }
        public int VerifiedFiles { get; set; }
        public bool HasLog { get; set; }
        public System.Collections.Generic.List<string> Errors { get; set; } = new System.Collections.Generic.List<string>();
        public System.Collections.Generic.List<string> Warnings { get; set; } = new System.Collections.Generic.List<string>();
    }

    public class DiskSpaceCheck
    {
        public string DriveName { get; set; }
        public long TotalBytes { get; set; }
        public long FreeBytes { get; set; }
        public long RequiredBytes { get; set; }
        public bool HasEnoughSpace { get; set; }

        public string FreeFormatted => FormatSize(FreeBytes);
        public string RequiredFormatted => FormatSize(RequiredBytes);
        public string TotalFormatted => FormatSize(TotalBytes);

        private string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1048576) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1073741824) return $"{bytes / 1048576.0:F1} MB";
            return $"{bytes / 1073741824.0:F2} GB";
        }
    }
}
