namespace SmartBackup.Models
{
    public class AppSettings
    {
        public string DefaultBackupPath { get; set; }
        public bool EnableNotifications { get; set; }
        public bool StartWithWindows { get; set; }
        public bool MinimizeToTray { get; set; }
        public bool EnableCompression { get; set; }
        public bool EnableEncryption { get; set; }
        public string EncryptionPassword { get; set; }
        public int MaxConcurrentBackups { get; set; }
        public int LogRetentionDays { get; set; }
        public string Theme { get; set; }

        public AppSettings()
        {
            DefaultBackupPath = @"C:\Backups";
            EnableNotifications = true;
            StartWithWindows = false;
            MinimizeToTray = true;
            EnableCompression = true;
            EnableEncryption = false;
            MaxConcurrentBackups = 2;
            LogRetentionDays = 30;
            Theme = "Bloom";
        }
    }
}
