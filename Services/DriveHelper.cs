using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SmartBackup.Services
{
    public static class DriveHelper
    {
        public static DriveInfo GetBestBackupDrive()
        {
            var drives = DriveInfo.GetDrives()
                .Where(d => d.IsReady && d.DriveType == DriveType.Fixed)
                .Where(d => !d.Name.Equals(@"C:\", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (drives.Count == 0)
            {
                var cDrive = DriveInfo.GetDrives().FirstOrDefault(d => d.Name.Equals(@"C:\", StringComparison.OrdinalIgnoreCase));
                if (cDrive != null && cDrive.IsReady)
                    return cDrive;
                return null;
            }

            return drives.OrderByDescending(d => d.AvailableFreeSpace).First();
        }

        public static string GetDefaultBackupPath()
        {
            var drive = GetBestBackupDrive();
            if (drive == null)
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Backups");

            var path = Path.Combine(drive.RootDirectory.FullName, "SmartBackups");
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            return path;
        }

        public static List<DriveInfo> GetAllDrives()
        {
            return DriveInfo.GetDrives()
                .Where(d => d.IsReady && d.DriveType == DriveType.Fixed)
                .OrderByDescending(d => d.AvailableFreeSpace)
                .ToList();
        }

        public static string FormatDriveSpace(DriveInfo drive)
        {
            var free = drive.AvailableFreeSpace;
            var total = drive.TotalSize;
            if (free < 1073741824) return $"{free / 1048576.0:F0} MB free of {total / 1073741824.0:F0} GB";
            return $"{free / 1073741824.0:F1} GB free of {total / 1073741824.0:F0} GB";
        }
    }
}
