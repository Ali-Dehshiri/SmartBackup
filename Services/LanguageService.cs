using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace SmartBackup.Services
{
    public enum AppLanguage
    {
        English,
        Farsi
    }

    public static class LanguageService
    {
        private static AppLanguage _currentLanguage = AppLanguage.English;
        private static Dictionary<string, string> _translations;

        public static event Action LanguageChanged;

        public static AppLanguage CurrentLanguage => _currentLanguage;

        static LanguageService()
        {
            _translations = new Dictionary<string, string>();
            LoadFarsiTranslations();
        }

        public static void SetLanguage(AppLanguage lang)
        {
            _currentLanguage = lang;
            SaveLanguagePreference();
            LanguageChanged?.Invoke();
        }

        public static void ToggleLanguage()
        {
            SetLanguage(_currentLanguage == AppLanguage.English ? AppLanguage.Farsi : AppLanguage.English);
        }

        public static string T(string key)
        {
            if (_currentLanguage == AppLanguage.English)
                return key;

            if (_translations.ContainsKey(key))
                return _translations[key];

            return key;
        }

        public static bool IsRtl => _currentLanguage == AppLanguage.Farsi;

        public static string FontFamily => _currentLanguage == AppLanguage.Farsi ? "B Nazanin, Segoe UI" : "Segoe UI";

        private static void LoadFarsiTranslations()
        {
            _translations = new Dictionary<string, string>
            {
                // Navigation
                { "Dashboard", "\u062F\u0634\u0628\u0631\u062F" },
                { "Backups", "\u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Restore", "\u0628\u0627\u0632\u06CC\u0622\u0628\u06CC" },
                { "History", "\u062A\u0627\u0631\u06CC\u062E\u0686\u0647" },
                { "Settings", "\u062A\u0646\u0638\u06CC\u0645\u0627\u062A" },
                { "Online Server", "\u0633\u0631\u0648\u0631 \u0622\u0646\u0644\u0627\u06CC\u0646" },
                { "About", "\u062F\u0631\u0628\u0627\u0631\u0647" },

                // Dashboard
                { "Overview of your backups and system health", "\u0645\u0634\u0627\u0647\u062F\u0647 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC\u200C\u0647\u0627 \u0648 \u0633\u0644\u0627\u0645\u062A \u0633\u0636\u0627\u0645\u062A" },
                { "Total Backup Size", "\u062D\u062C\u0645 \u0627\u0635\u0644\u06CC \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Total Backups", "\u062A\u0639\u062F\u0627\u062F \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u0647\u0627" },
                { "Files Protected", "\u0641\u0627\u06CC\u0644 \u0647\u0627\u06CC \u0645\u062D\u0627\u0641\u0638\u062A \u0634\u062F\u0647" },
                { "Your Backup Jobs", "\u06A9\u0627\u0631\u0647\u0627\u06CC \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u0634\u0645\u0627" },
                { "View All", "\u0645\u0634\u0627\u0647\u062F\u0647 \u0647\u0645\u0647" },
                { "Next Scheduled Backup", "\u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u0628\u0639\u062F\u06CC" },
                { "Storage Overview", "\u0645\u0634\u0627\u0647\u062F\u0647 \u0641\u0636\u0627\u06CC \u062E\u0627\u0644\u0635" },
                { "Your data is safe and protected", "\u0627\u0637\u0644\u0627\u0639\u0627\u062A \u0634\u0645\u0627 \u0627\u0645\u0646 \u0648 \u0645\u062D\u0627\u0641\u0638 \u0634\u062F\u0647 \u0627\u0633\u062A" },
                { "active jobs", "\u06A9\u0627\u0631 \u0641\u0639\u0627\u0644" },
                { "completed today", "\u0627\u0645\u0631\u0648\u0632 \u062A\u0643\u0645\u06CC\u0644 \u0634\u062F" },
                { "Across all jobs", "\u062F\u0631 \u0647\u0645\u0647 \u06A9\u0627\u0631\u0647\u0627" },

                // Backup
                { "Configure and run your backups", "\u067E\u06CC\u06A9\u0631\u0628\u0646\u062F\u06CC \u0648 \u0627\u062C\u0631\u0627\u06CC \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u0647\u0627" },
                { "Backup Settings", "\u062A\u0646\u0638\u06CC\u0645\u0627\u062F \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Select What to Backup", "\u0627\u0646\u062A\u062E\u0627\u0628 \u06A9\u0646\u06CC\u062F \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u0634\u0648\u062F" },
                { "Select All", "\u0627\u0646\u062A\u062E\u0627\u0628 \u0647\u0645\u0647" },
                { "Deselect All", "\u062D\u0630\u0641 \u0647\u0645\u0647" },
                { "Job Name", "\u0646\u0627\u0645 \u06A9\u0627\u0631" },
                { "Destination", "\u0645\u0642\u0635\u062F" },
                { "Backup Type", "\u0646\u0648\u0639 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Schedule", "\u0632\u0645\u0627\u0646\u0628\u0646\u062F\u06CC" },
                { "Start Smart Backup", "\u0634\u0631\u0648\u0639 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Full Backup", "\u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u06A9\u0627\u0645\u0644" },
                { "Incremental", "\u0627\u0646\u0642\u0636\u0627\u0626\u06CC" },
                { "Differential", "\u062A\u0641\u0627\u0648\u062A\u06CC" },
                { "Mirror", "\u0622\u06CC\u0646\u0647" },
                { "Manual", "\u062F\u0633\u062A\u064A" },
                { "Daily", "\u0631\u0648\u0632\u0627\u0646\u0647" },
                { "Weekly", "\u0647\u0641\u062A\u06AF\u0627\u0646\u0647" },
                { "Monthly", "\u0645\u0627\u0647\u0627\u0646\u0647" },

                // Categories
                { "USER FOLDERS", "\u067E\u0648\u0634\u0647 \u06A9\u0627\u0631\u0628\u0631" },
                { "SYSTEM & CONFIGURATION", "\u0633\u0636\u0627\u0645\u062A \u0648 \u067E\u06CC\u06A9\u0631\u0628\u0646\u062F\u06CC" },
                { "APPS & DATA", "\u0628\u0631\u0646\u0627\u0645\u0698 \u0648 \u062F\u0627\u062F\u0647" },
                { "EXTRA FOLDERS & DATA", "\u067E\u0648\u0634\u0647 \u0648 \u062F\u0627\u062F\u0647 \u0627\u0635\u0641\u06CC" },
                { "Documents", "\u0627\u0635\u0644\u0627\u062D\u0646\u0627\u0645\u0647" },
                { "Pictures", "\u062A\u0635\u0627\u0648\u06CC\u0631" },
                { "Music", "\u0645\u0648\u0633\u06CC\u0642\u06CC" },
                { "Videos", "\u0648\u06CC\u062F\u06CC\u0648" },
                { "Desktop", "\u0645\u06CC\u0632 \u06A9\u0627\u0631" },
                { "Downloads", "\u062F\u0627\u0646\u0644\u0648\u062F\u0647\u0627" },
                { "Contacts", "\u0645\u062A\u0627\u0636\u06CC\u0646" },
                { "Favorites", "\u0645\u0639\u062C\u0648\u0628\u0627\u062A" },
                { "Saved Games", "\u0628\u0627\u0632\u06CC \u0647\u0627\u06CC \u0630\u062E\u06CC\u0631\u0647 \u0634\u062F\u0647" },
                { "Links", "\u0644\u06CC\u0646\u06A9 \u0647\u0627" },
                { "Searches", "\u062C\u0633\u062A\u062C\u0648\u0647\u0627" },
                { "Drivers", "\u062F\u0631\u0627\u06CC\u0648\u0631\u0647\u0627" },
                { "Printers & Printer Drivers", "\u0686\u0627\u067E\u0631 \u0648 \u062F\u0631\u0627\u06CC\u0648\u0631 \u0686\u0627\u067E\u0631" },
                { "WiFi Profiles & Passwords", "\u067E\u0631\u0648\u0641\u0627\u06CC\u0644 \u0648 \u06AF\u0639\u0648\u0627\u0647\u06CC \u0648\u0627\u06CC\u0641\u0627\u06CC" },
                { "System Info (IP, Disks, Firewall, Env)", "\u0627\u0637\u0644\u0627\u0639\u0627\u062A \u0633\u0636\u0627\u0645\u062A" },
                { "Registry Hives", "\u0631\u06CC\u062C\u0633\u062A\u0631\u06CC" },
                { "System Fonts", "\u0641\u0648\u0646\u062A \u0647\u0627\u06CC \u0633\u0636\u0627\u0645\u062A" },
                { "Installed Apps List", "\u0644\u06CC\u0633\u062A \u0628\u0631\u0646\u0627\u0645\u0698 \u0647\u0627\u06CC \u0646\u0635\u0628 \u0634\u062F\u0647" },
                { "Browser Bookmarks (Chrome, Edge, Firefox)", "\u0646\u0634\u0627\u0646\u0647 \u06AF\u0631\u062F\u06AF\u0631\u062F" },
                { "Screenshots", "\u0639\u06A9\u0633 \u0635\u0641\u062D\u0647" },
                { "AppData (app settings & configs)", "\u062F\u0627\u062F\u0647 \u0628\u0631\u0646\u0627\u0645\u0698" },
                { "OneDrive", "\u0648\u0646\u062F\u0631\u0627\u06CC\u0648" },
                { "Templates", "\u0642\u0627\u0644\u0628 \u0647\u0627" },
                { "Start Menu Shortcuts", "\u0645\u06CC\u0627\u0646\u0628\u0631 \u0634\u0631\u0648\u0639" },
                { "Startup Programs", "\u0628\u0631\u0646\u0627\u0645\u0698 \u0634\u0631\u0648\u0639\u06CC" },

                // Restore
                { "Recover files from your backups", "\u0628\u0627\u0632\u06CC\u0627\u0628\u06CC\u060C \u0641\u0627\u06CC\u0644 \u0647\u0627\u06CC \u062E\u0648\u062F \u0631\u0627 \u0628\u0631\u06AF\u0631\u062F\u0627\u0646\u06CC\u062F" },
                { "Available Backups", "\u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u0647\u0627\u06CC \u0642\u0627\u0628\u0644" },
                { "Refresh", "\u0628\u0647\u200C\u0631\u0648\u0632\u0631\u0633\u0627\u0646\u06CC" },
                { "Click to browse backup folder...", "\u0628\u0631\u0627\u06CC \u0627\u0646\u062A\u062E\u0627\u0628 \u067E\u0648\u0634\u0647 \u06A9\u0644\u06CC\u06A9 \u06A9\u0646\u06CC\u062F..." },
                { "Restore Options", "\u06AF\u0632\u06CC\u0646\u0647 \u0647\u0627\u06CC \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Restore To", "\u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u062F\u0631" },
                { "Select restore location...", "\u0645\u0642\u0635\u062F \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u0631\u0627 \u0627\u0646\u062A\u062E\u0627\u0628 \u06A9\u0646\u06CC\u062F..." },
                { "Options", "\u06AF\u0632\u06CC\u0646\u0647 \u0647\u0627" },
                { "Overwrite existing files", "\u062C\u0627\u06CC\u063A\u0632\u06CC \u0641\u0627\u06CC\u0644 \u0647\u0627\u06CC \u0645\u0648\u062C\u0648\u062F" },
                { "Preserve folder structure", "\u062D\u0641\u0638 \u0633\u0627\u062E\u062A\u0645\u0627\u0646 \u067E\u0648\u0634\u0647" },
                { "Verify after restore", "\u062A\u0623\u06CC\u06CC\u062F \u0628\u0639\u062F \u0627\u0632 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Restore Now", "\u0627\u0646\u062C\u0627\u0645 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },

                // History
                { "View all backup activities", "\u0645\u0634\u0627\u0647\u062F\u0647 \u0647\u0645\u0647 \u0641\u0639\u0627\u0644\u06CC\u062A\u200C\u0647\u0627\u06CC \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Backup History", "\u062A\u0627\u0631\u06CC\u062E\u0686\u0647 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "No backup history yet. Run a backup to see it here.", "\u062A\u0627\u0631\u06CC\u062E\u0686\u0647 \u0627\u06CC \u0648\u062C\u0648\u062F \u0646\u062F\u0627\u0631\u062F." },
                { "Job", "\u06A9\u0627\u0631" },
                { "Type", "\u0646\u0648\u0639" },
                { "Files", "\u0641\u0627\u06CC\u0644" },
                { "Size", "\u0627\u0635\u0644" },
                { "Duration", "\u0645\u062F\u062A" },
                { "Status", "\u0648\u0636\u0639\u06CC\u062A" },
                { "Completed", "\u062A\u06A9\u0645\u06CC\u0644 \u0634\u062F" },
                { "Failed", "\u0646\u0627\u0645\u0648\u0641\u0642" },
                { "Cancelled", "\u0644\u063A\u0648 \u0634\u062F\u0647" },

                // Settings
                { "Configure your preferences", "\u062A\u0646\u0638\u06CC\u0645\u0627\u062A \u062E\u0648\u062F \u0631\u0627 \u0633\u0641\u0627\u0631\u0634 \u062F\u0647\u06CC\u062F" },
                { "General Settings", "\u062A\u0646\u0638\u06CC\u0645\u0627\u062A \u0639\u0645\u0648\u0645\u06CC" },
                { "Default Backup Location", "\u0645\u0642\u0635\u062F \u067E\u06CC\u0634\u0634\u0631\u0636 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Change", "\u062A\u063A\u06CC\u06CC\u0631" },
                { "Enable Notifications", "\u0641\u0639\u0627\u0644 \u0634\u062F\u0646 \u0627\u0637\u0644\u0627\u0639\u0631\u0633\u0627\u0646\u06CC" },
                { "Get notified when backups complete", "\u0627\u0637\u0644\u0627\u0639\u0631\u0633\u0627\u0646\u06CC \u0628\u0647 \u062A\u06A9\u0645\u06CC\u0644 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Start with Windows", "\u0627\u0631\u0627\u0626\u0647 \u0628\u0627 \u0648\u06CC\u0646\u062F\u0648\u0632" },
                { "Launch SmartBackup on startup", "\u0627\u0631\u0627\u0626\u0647 \u0628\u0647 \u0635\u0641\u062D\u0647 \u0627\u0632 \u0648\u06CC\u0646\u062F\u0648\u0632" },
                { "Minimize to System Tray", "\u06A9\u0645\u0646\u0648\u0631 \u0631\u0648\u06CC \u0633\u06CC\u0633\u062A\u0645" },
                { "Keep running in background", "\u0627\u062F\u0627\u0645\u0647 \u062F\u0631 \u067E\u0634\u062A \u0632\u0645\u06CC\u0646\u0647" },
                { "Enable Compression", "\u0641\u0639\u0627\u0644 \u0634\u062F\u0646 \u0641\u0634\u0631" },
                { "Reduce backup size with compression", "\u06A9\u0645 \u06A9\u0631\u062F\u0646 \u062D\u062C\u0645 \u0628\u0627 \u0641\u0634\u0631" },
                { "Log Retention", "\u0646\u06AF\u0647\u062F\u0627\u0631\u06CC \u0633\u0646\u062C" },
                { "Keep backup history", "\u0646\u06AF\u0647\u062F\u0627\u0631\u06CC \u062A\u0627\u0631\u06CC\u062E\u0686\u0647" },
                { "Disk Information", "\u0627\u0637\u0644\u0627\u0639\u0627\u062A \u062F\u06CC\u0633\u06A9" },
                { "Actions", "\u0627\u0648\u0627\u0645\u0631" },
                { "Open Backup Folder", "\u0628\u0627\u0632 \u06A9\u0631\u062F\u0646 \u067E\u0648\u0634\u0647 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Open Log Folder", "\u0628\u0627\u0632 \u06A9\u0631\u062F\u0646 \u067E\u0648\u0634\u0647 \u0633\u0646\u062C" },
                { "Clear History", "\u067E\u0627\u06A9 \u06A9\u0631\u062F\u0646 \u062A\u0627\u0631\u06CC\u062E\u0686\u0647" },

                // Online Server
                { "Backup to remote Linux VPS", "\u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u062F\u0631 \u0633\u0631\u0648\u0631 \u0644\u06CC\u0646\u0648\u06A9\u0633\u06CC" },
                { "Server Connection", "\u0627\u062A\u0635\u0627\u0644 \u0628\u0647 \u0633\u0631\u0648\u0631" },
                { "Server IP / Hostname", "\u0622\u062F\u0631\u0633 \u0633\u0631\u0648\u0631" },
                { "Port", "\u067E\u0648\u0631\u062A" },
                { "Username", "\u0646\u0627\u0645 \u06A9\u0627\u0631\u0628\u0631\u06CC" },
                { "Password", "\u06AF\u0639\u0648\u0627\u0647\u06CC" },
                { "Connect to Server", "\u0627\u062A\u0635\u0627\u0644 \u0628\u0647 \u0633\u0631\u0648\u0631" },
                { "Upload Backup to Server", "\u0627\u0631\u0633\u0627\u0644 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u0628\u0647 \u0633\u0631\u0648\u0631" },
                { "Customer Name", "\u0646\u0627\u0645 \u0645\u0634\u062A\u0631\u06CC" },
                { "Device Name", "\u0646\u0627\u0645 \u062F\u0633\u062A\u06AF\u0627\u0647" },
                { "Backup Folder", "\u067E\u0648\u0634\u0647 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Click to select backup folder...", "\u0628\u0631\u0627\u06CC \u0627\u0646\u062A\u062E\u0627\u0628 \u06A9\u0644\u06CC\u06A9 \u06A9\u0646\u06CC\u062F..." },
                { "Zip & Upload to Server", "\u0641\u0634\u0631 \u0648 \u0627\u0631\u0633\u0627\u0644 \u0628\u0647 \u0633\u0631\u0648\u0631" },
                { "Server Backups", "\u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u0647\u0627\u06CC \u0633\u0631\u0648\u0631" },
                { "Server Info", "\u0627\u0637\u0644\u0627\u0639\u0627\u062A \u0633\u0631\u0648\u0631" },
                { "Connect to server to see backups", "\u0628\u0631\u0627\u06CC \u0645\u0634\u0627\u0647\u062F\u0647 \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u0647\u0627\u060C \u0628\u0647 \u0633\u0631\u0648\u0631 \u0635\u0644\u0637 \u06A9\u0646\u06CC\u062F" },
                { "How to Use", "\u062E\u0637\u0648\u0647 \u0627\u0633\u062A\u0641\u0627\u062F\u0647" },

                // Progress
                { "Scanning...", "\u062F\u0631 \u062D\u0627\u0644 \u0627\u0635\u0644\u0627\u062D..." },
                { "Running", "\u062F\u0631 \u062D\u0627\u0644 \u0627\u062C\u0631\u0627" },
                { "Complete!", "\u062A\u06A9\u0645\u06CC\u0644 \u0634\u062F!" },
                { "Cancelling", "\u0644\u063A\u0648 \u062F\u0631 \u062D\u0627\u0644" },
                { "Cancel Backup", "\u0644\u063A\u0648\u06CC \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "Activity Log", "\u0633\u0646\u062C \u0641\u0639\u0627\u0644\u06CC\u062A\u200C\u0647\u0627" },
                { "Backup Complete!", "\u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u062A\u06A9\u0645\u06CC\u0644 \u0634\u062F!" },
                { "Back to Dashboard", "\u0628\u0631\u06AF\u0634\u062A \u0628\u0647 \u062F\u0634\u0628\u0631\u062F" },
                { "Elapsed: ", "\u0632\u0645\u0627\u0646 \u0633\u067F\u0631\u06CC\u062A\u0647: " },
                { "Preparing...", "\u062F\u0631 \u062D\u0627\u0644 \u0622\u0645\u0627\u062F\u06AF\u06CC\u0631\u06CC..." },
                { "FILES", "\u0641\u0627\u06CC\u0644" },
                { "SPEED", "\u0633\u0631\u0639\u062A" },
                { "ETA", "\u0632\u0645\u0627\u0646 \u0628\u0627\u0642\u06CC\u0645\u0627\u0646\u062F\u0647" },
                { "Calculating...", "\u062F\u0631 \u062D\u0627\u0644 \u0627\u0646\u062F\u0627\u0632\u0647..." },
                { "Done!", "\u0627\u0646\u062C\u0627\u0645 \u0634\u062F!" },

                // About
                { "Smart & Automatic Backup Recovery", "\u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u062E\u0648\u062F\u06A9\u0627\u0631 \u0648 \u062E\u0648\u062F\u06A9\u0627\u0631" },
                { "Features", "\u0642\u0635\u06CC\u0645\u0647\u0627\u062A" },
                { "Technology", "\u062A\u0642\u0646\u0648\u0644\u0648\u0698\u06CC" },
                { "License", "\u0645\u0642\u0631\u0636 \u0627\u0635\u0644\u06CC" },

                // Common
                { "Ready to backup", "\u0622\u0645\u0627\u062F\u0647 \u0628\u0631\u0627\u06CC \u0628\u0627\u0632\u06CC\u0627\u0628\u06CC" },
                { "New Backup", "\u0628\u0627\u0632\u06CC\u0627\u0628\u06CC \u062C\u062F\u06CC\u062F" },
            };
        }

        private static string _settingsFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SmartBackup", "language.txt");

        private static void SaveLanguagePreference()
        {
            try
            {
                var dir = Path.GetDirectoryName(_settingsFile);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(_settingsFile, _currentLanguage.ToString(), Encoding.UTF8);
            }
            catch { }
        }

        public static void LoadLanguagePreference()
        {
            try
            {
                if (File.Exists(_settingsFile))
                {
                    var lang = File.ReadAllText(_settingsFile).Trim();
                    if (lang == "Farsi")
                        _currentLanguage = AppLanguage.Farsi;
                    else
                        _currentLanguage = AppLanguage.English;
                }
            }
            catch { }
        }
    }
}
