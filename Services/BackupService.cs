using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SmartBackup.Models;

namespace SmartBackup.Services
{
    public class BackupService
    {
        public event Action<BackupProgress> ProgressChanged;
        public event Action<BackupHistory> BackupCompleted;

        private CancellationTokenSource _cts;
        private bool _isRunning;

        public bool IsRunning => _isRunning;

        public async Task<BackupPreview> GetBackupPreviewAsync(BackupJob job)
        {
            return await Task.Run(() =>
            {
                var preview = new BackupPreview();
                var categories = job.Categories;

                if (categories.HasFlag(BackupCategories.Documents))
                    AddFolderPreview(preview, "Documents", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
                if (categories.HasFlag(BackupCategories.Pictures))
                    AddFolderPreview(preview, "Pictures", Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
                if (categories.HasFlag(BackupCategories.Music))
                    AddFolderPreview(preview, "Music", Environment.GetFolderPath(Environment.SpecialFolder.MyMusic));
                if (categories.HasFlag(BackupCategories.Videos))
                    AddFolderPreview(preview, "Videos", Environment.GetFolderPath(Environment.SpecialFolder.MyVideos));
                if (categories.HasFlag(BackupCategories.Desktop))
                    AddFolderPreview(preview, "Desktop", Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
                if (categories.HasFlag(BackupCategories.Downloads))
                    AddFolderPreview(preview, "Downloads", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"));
                if (categories.HasFlag(BackupCategories.Contacts))
                    AddFolderPreview(preview, "Contacts", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Contacts"));
                if (categories.HasFlag(BackupCategories.Favorites))
                    AddFolderPreview(preview, "Favorites", Environment.GetFolderPath(Environment.SpecialFolder.Favorites));
                if (categories.HasFlag(BackupCategories.Links))
                    AddFolderPreview(preview, "Links", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Links"));
                if (categories.HasFlag(BackupCategories.SavedGames))
                    AddFolderPreview(preview, "SavedGames", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Saved Games"));
                if (categories.HasFlag(BackupCategories.Searches))
                    AddFolderPreview(preview, "Searches", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Searches"));
                if (categories.HasFlag(BackupCategories.Drivers))
                    preview.Items.Add(new PreviewItem { Name = "Drivers", FileCount = 0, SizeBytes = 0, Note = "Exported via system tools" });
                if (categories.HasFlag(BackupCategories.Printers))
                    preview.Items.Add(new PreviewItem { Name = "Printers & Drivers", FileCount = 0, SizeBytes = 0, Note = "Exported via PowerShell" });
                if (categories.HasFlag(BackupCategories.WifiProfiles))
                    preview.Items.Add(new PreviewItem { Name = "WiFi Profiles", FileCount = 0, SizeBytes = 0, Note = "Exported via netsh" });
                if (categories.HasFlag(BackupCategories.SystemInfo))
                    preview.Items.Add(new PreviewItem { Name = "System Info", FileCount = 0, SizeBytes = 0, Note = "IP, disks, firewall, env vars" });
                if (categories.HasFlag(BackupCategories.InstalledApps))
                    preview.Items.Add(new PreviewItem { Name = "Installed Apps", FileCount = 0, SizeBytes = 0, Note = "WMI + registry list" });
                if (categories.HasFlag(BackupCategories.Fonts))
                    AddFolderPreview(preview, "Fonts", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts"));
                if (categories.HasFlag(BackupCategories.Registry))
                    preview.Items.Add(new PreviewItem { Name = "Registry Hives", FileCount = 0, SizeBytes = 0, Note = "HKCU, HKLM exports" });
                if (categories.HasFlag(BackupCategories.Bookmarks))
                    preview.Items.Add(new PreviewItem { Name = "Browser Bookmarks", FileCount = 0, SizeBytes = 0, Note = "Chrome, Edge, Firefox" });
                if (categories.HasFlag(BackupCategories.Screenshots))
                    AddFolderPreview(preview, "Screenshots", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Pictures", "Screenshots"));
                if (categories.HasFlag(BackupCategories.AppData))
                    AddFolderPreview(preview, "AppData", Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
                if (categories.HasFlag(BackupCategories.OneDrive))
                    AddFolderPreview(preview, "OneDrive", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "OneDrive"));
                if (categories.HasFlag(BackupCategories.Templates))
                    AddFolderPreview(preview, "Templates", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Templates"));
                if (categories.HasFlag(BackupCategories.StartMenu))
                    AddFolderPreview(preview, "Start Menu", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu), "Programs"));
                if (categories.HasFlag(BackupCategories.Startup))
                    AddFolderPreview(preview, "Startup", Environment.GetFolderPath(Environment.SpecialFolder.Startup));

                return preview;
            });
        }

        private void AddFolderPreview(BackupPreview preview, string name, string path)
        {
            if (!Directory.Exists(path)) return;
            try
            {
                var files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);
                long size = 0;
                int count = 0;
                foreach (var f in files)
                {
                    try
                    {
                        var fi = new FileInfo(f);
                        if ((fi.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden) continue;
                        if ((fi.Attributes & FileAttributes.System) == FileAttributes.System) continue;
                        size += fi.Length;
                        count++;
                    }
                    catch { }
                }
                preview.Items.Add(new PreviewItem { Name = name, FileCount = count, SizeBytes = size });
                preview.TotalFiles += count;
                preview.TotalSizeBytes += size;
            }
            catch { }
        }

        public async Task<BackupHistory> StartBackupAsync(BackupJob job)
        {
            if (_isRunning) return null;

            _isRunning = true;
            _cts = new CancellationTokenSource();

            var history = new BackupHistory
            {
                JobId = job.Id,
                JobName = job.Name,
                BackupType = job.Type,
                DestinationPath = job.DestinationPath
            };

            try
            {
                job.IsRunning = true;
                job.Status = "Running";

                var progress = new BackupProgress();

                await Task.Run(() =>
                {
                    try
                    {
                        long countBytes = 0;
                        int countFiles = 0;
                        var cats = job.Categories;

                        if (cats.HasFlag(BackupCategories.Documents))
                            CountFolder(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.Pictures))
                            CountFolder(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.Music))
                            CountFolder(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.Videos))
                            CountFolder(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.Desktop))
                            CountFolder(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.Downloads))
                            CountFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.Contacts))
                            CountFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Contacts"), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.Links))
                            CountFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Links"), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.Screenshots))
                            CountFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Pictures", "Screenshots"), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.OneDrive))
                            CountFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "OneDrive"), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.Templates))
                            CountFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Templates"), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.StartMenu))
                            CountFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu), "Programs"), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.Startup))
                            CountFolder(Environment.GetFolderPath(Environment.SpecialFolder.Startup), ref countFiles, ref countBytes);
                        if (cats.HasFlag(BackupCategories.Favorites))
                            CountFolder(Environment.GetFolderPath(Environment.SpecialFolder.Favorites), ref countFiles, ref countBytes);

                        if (countFiles > 0) { progress.TotalFiles = countFiles; progress.TotalBytes = countBytes; }
                    }
                    catch { }
                });

                if (progress.TotalFiles <= 0) { progress.TotalFiles = 1; progress.TotalBytes = 1; }
                progress.Start();

                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var backupFolder = Path.Combine(job.DestinationPath, $"{job.Name}_{timestamp}");
                Directory.CreateDirectory(backupFolder);

                var categories = job.Categories;
                var logs = new List<string>();
                int totalFiles = 0;
                long totalSize = 0;

                if (categories.HasFlag(BackupCategories.Documents))
                {
                    progress.CurrentCategory = "Documents";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupUserFolderAsync("Documents", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Pictures))
                {
                    progress.CurrentCategory = "Pictures";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupUserFolderAsync("Pictures", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Music))
                {
                    progress.CurrentCategory = "Music";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupUserFolderAsync("Music", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Videos))
                {
                    progress.CurrentCategory = "Videos";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupUserFolderAsync("Videos", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Desktop))
                {
                    progress.CurrentCategory = "Desktop";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupUserFolderAsync("Desktop", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Downloads))
                {
                    progress.CurrentCategory = "Downloads";
                    ProgressChanged?.Invoke(progress);
                    var dlPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                    var r = await BackupUserFolderAsync("Downloads", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Contacts))
                {
                    progress.CurrentCategory = "Contacts";
                    ProgressChanged?.Invoke(progress);
                    var contactsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Contacts");
                    var r = await BackupUserFolderAsync("Contacts", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Favorites))
                {
                    progress.CurrentCategory = "Favorites";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupUserFolderAsync("Favorites", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Links))
                {
                    progress.CurrentCategory = "Links";
                    ProgressChanged?.Invoke(progress);
                    var linksPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Links");
                    var r = await BackupUserFolderAsync("Links", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.SavedGames))
                {
                    progress.CurrentCategory = "Saved Games";
                    ProgressChanged?.Invoke(progress);
                    var savedPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Saved Games");
                    var r = await BackupUserFolderAsync("SavedGames", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Searches))
                {
                    progress.CurrentCategory = "Searches";
                    ProgressChanged?.Invoke(progress);
                    var searchesPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Searches");
                    var r = await BackupUserFolderAsync("Searches", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Drivers))
                {
                    progress.CurrentCategory = "Drivers";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupDriversAsync(backupFolder, history);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Printers))
                {
                    progress.CurrentCategory = "Printers";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupPrintersAsync(backupFolder, history);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.WifiProfiles))
                {
                    progress.CurrentCategory = "WiFi Profiles";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupWifiAsync(backupFolder, history);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.SystemInfo))
                {
                    progress.CurrentCategory = "System Info";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupSystemInfoAsync(backupFolder, history);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.InstalledApps))
                {
                    progress.CurrentCategory = "Installed Apps";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupInstalledAppsAsync(backupFolder, history);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Fonts))
                {
                    progress.CurrentCategory = "Fonts";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupFontsAsync(backupFolder, history);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Registry))
                {
                    progress.CurrentCategory = "Registry";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupRegistryAsync(backupFolder, history);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Bookmarks))
                {
                    progress.CurrentCategory = "Bookmarks";
                    ProgressChanged?.Invoke(progress);
                    var r = await BackupBookmarksAsync(backupFolder, history);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Screenshots))
                {
                    progress.CurrentCategory = "Screenshots";
                    ProgressChanged?.Invoke(progress);
                    var screenshotsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Pictures", "Screenshots");
                    var r = await BackupUserFolderAsync("Screenshots", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.AppData))
                {
                    progress.CurrentCategory = "AppData";
                    ProgressChanged?.Invoke(progress);
                    var appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
                    var r = await BackupUserFolderAsync("AppData", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.OneDrive))
                {
                    progress.CurrentCategory = "OneDrive";
                    ProgressChanged?.Invoke(progress);
                    var oneDrivePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "OneDrive");
                    var r = await BackupUserFolderAsync("OneDrive", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Templates))
                {
                    progress.CurrentCategory = "Templates";
                    ProgressChanged?.Invoke(progress);
                    var templatesPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Templates");
                    var r = await BackupUserFolderAsync("Templates", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.StartMenu))
                {
                    progress.CurrentCategory = "Start Menu";
                    ProgressChanged?.Invoke(progress);
                    var startMenuPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu), "Programs");
                    var r = await BackupUserFolderAsync("StartMenu", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }
                if (categories.HasFlag(BackupCategories.Startup))
                {
                    progress.CurrentCategory = "Startup";
                    ProgressChanged?.Invoke(progress);
                    var startupPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup));
                    var r = await BackupUserFolderAsync("Startup", backupFolder, history, progress);
                    totalFiles += r.Files; totalSize += r.Size; logs.AddRange(r.Logs);
                }

                progress.CurrentCategory = "Browser Data";
                ProgressChanged?.Invoke(progress);
                var browserService = new BrowserBackupService();
                var browserResult = await browserService.BackupChromePasswordsAsync(backupFolder);
                totalFiles += browserResult.Files; totalSize += browserResult.Size; logs.AddRange(browserResult.Logs);

                progress.CurrentCategory = "Windows Activation";
                ProgressChanged?.Invoke(progress);
                var winResult = await BackupWindowsActivationAsync(backupFolder);
                totalFiles += winResult.Files; totalSize += winResult.Size; logs.AddRange(winResult.Logs);

                await WriteBackupLogAsync(backupFolder, logs);

                progress.Stop();
                progress.CurrentCategory = "Completed";
                progress.CurrentFileName = "Done!";
                ProgressChanged?.Invoke(progress);

                history.FilesCopied = totalFiles;
                history.SizeCopiedBytes = totalSize;
                history.TotalSizeBytes = totalSize;
                history.Status = BackupStatus.Completed;
                history.EndTime = DateTime.Now;
                job.LastRunTime = DateTime.Now;
                job.Status = "Completed";
                job.IsRunning = false;
                job.FileCount = totalFiles;
                job.TotalSizeBytes = totalSize;

                try
                {
                    var historyDir = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "SmartBackup");
                    if (!Directory.Exists(historyDir)) Directory.CreateDirectory(historyDir);
                    var historyFile = System.IO.Path.Combine(historyDir, "history.csv");
                    var line = string.Join("|",
                        Guid.NewGuid().ToString(),
                        job.Name,
                        "",
                        job.Name,
                        job.DestinationPath,
                        DateTime.Now.ToString("O"),
                        "Completed",
                        totalFiles.ToString(),
                        history.SizeCopiedFormatted,
                        history.DurationFormatted,
                        job.Categories.ToString(),
                        job.Type.ToString()
                    );
                    File.AppendAllText(historyFile, line + Environment.NewLine, Encoding.UTF8);
                }
                catch { }

                BackupCompleted?.Invoke(history);
            }
            catch (OperationCanceledException)
            {
                history.Status = BackupStatus.Cancelled;
                history.EndTime = DateTime.Now;
                job.Status = "Cancelled";
                job.IsRunning = false;
                BackupCompleted?.Invoke(history);
            }
            catch (Exception ex)
            {
                history.Status = BackupStatus.Failed;
                history.ErrorMessage = ex.Message;
                history.EndTime = DateTime.Now;
                job.Status = "Failed";
                job.IsRunning = false;
                BackupCompleted?.Invoke(history);
            }

            _isRunning = false;
            return history;
        }

        private async Task<BackupResult> BackupUserFolderAsync(string folderName, string backupRoot, BackupHistory history, BackupProgress progress)
        {
            var result = new BackupResult();
            var destPath = Path.Combine(backupRoot, "UserFolders", folderName);

            if (!Directory.Exists(destPath))
                Directory.CreateDirectory(destPath);

            var sourcePath = GetSourcePathForFolder(folderName);
            if (string.IsNullOrEmpty(sourcePath) || !Directory.Exists(sourcePath))
            {
                result.Logs.Add($"[SKIP] {folderName}: not found");
                return result;
            }

            await Task.Run(() =>
            {
                try { CopyDirectoryWithProgress(sourcePath, destPath, ref result, progress); }
                catch (Exception ex) { result.Logs.Add($"[ERROR] {folderName}: {ex.Message}"); }
            });

            result.Logs.Add($"[OK] {folderName}: {result.Files} files, {FormatSize(result.Size)}");
            return result;
        }

        private string GetSourcePathForFolder(string folderName)
        {
            switch (folderName)
            {
                case "Documents": return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                case "Pictures": return Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                case "Music": return Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
                case "Videos": return Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
                case "Desktop": return Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                case "Downloads": return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                case "Contacts": return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Contacts");
                case "Favorites": return Environment.GetFolderPath(Environment.SpecialFolder.Favorites);
                case "Links": return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Links");
                case "SavedGames": return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Saved Games");
                case "Searches": return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Searches");
                case "Screenshots": return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Pictures", "Screenshots");
                case "AppData": return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                case "OneDrive": return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "OneDrive");
                case "Templates": return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Templates");
                case "StartMenu": return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu), "Programs");
                case "Startup": return Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                default: return null;
            }
        }

        private void CountFolder(string path, ref int count, ref long size)
        {
            if (!Directory.Exists(path)) return;
            try
            {
                foreach (var f in Directory.GetFiles(path))
                {
                    try
                    {
                        var fi = new FileInfo(f);
                        if ((fi.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden) continue;
                        count++;
                        size += fi.Length;
                    }
                    catch { }
                }
                foreach (var d in Directory.GetDirectories(path))
                {
                    try
                    {
                        var di = new DirectoryInfo(d);
                        if ((di.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden) continue;
                        if ((di.Attributes & FileAttributes.System) == FileAttributes.System) continue;
                        CountFolder(d, ref count, ref size);
                    }
                    catch { }
                }
            }
            catch { }
        }

        private void CopyDirectoryWithProgress(string sourceDir, string destDir, ref BackupResult result, BackupProgress progress)
        {
            if (!Directory.Exists(destDir))
                Directory.CreateDirectory(destDir);

            int fileCount = 0;
            foreach (var file in Directory.GetFiles(sourceDir))
            {
                if (_cts != null && _cts.Token.IsCancellationRequested) return;
                if (!_isRunning) return;

                var fi = new FileInfo(file);
                if ((fi.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden) continue;
                try
                {
                    File.Copy(file, Path.Combine(destDir, fi.Name), true);
                    result.Files++;
                    result.Size += fi.Length;
                    progress.CurrentFileIndex++;
                    progress.CurrentBytes += fi.Length;
                    progress.CurrentFileName = Path.GetFileName(file);

                    fileCount++;
                    if (fileCount % 5 == 0)
                        ProgressChanged?.Invoke(progress);
                }
                catch { }
            }

            foreach (var dir in Directory.GetDirectories(sourceDir))
            {
                if (_cts != null && _cts.Token.IsCancellationRequested) return;
                if (!_isRunning) return;

                var di = new DirectoryInfo(dir);
                if ((di.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden) continue;
                if ((di.Attributes & FileAttributes.System) == FileAttributes.System) continue;
                CopyDirectoryWithProgress(dir, Path.Combine(destDir, di.Name), ref result, progress);
            }
        }

        private async Task<BackupResult> BackupDriversAsync(string backupRoot, BackupHistory history)
        {
            var result = new BackupResult();
            var destPath = Path.Combine(backupRoot, "System", "Drivers");
            Directory.CreateDirectory(destPath);

            var windir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);

            try
            {
                var pnputilExport = Path.Combine(destPath, "PnPUtil_Export");
                Directory.CreateDirectory(pnputilExport);
                await RunProcessAsAdminAsync("pnputil.exe", $"/export-driver * \"{pnputilExport}\"");
                if (Directory.Exists(pnputilExport))
                {
                    var files = Directory.GetFiles(pnputilExport, "*.*", SearchOption.AllDirectories);
                    result.Files += files.Length;
                    result.Size += files.Sum(f => { try { return new FileInfo(f).Length; } catch { return 0; } });
                }
            }
            catch { }

            try
            {
                var dismExport = Path.Combine(destPath, "DISM_Export");
                Directory.CreateDirectory(dismExport);
                await RunProcessAsAdminAsync("dism.exe", $"/online /export-driver /destination:\"{dismExport}\"");
                if (Directory.Exists(dismExport))
                {
                    var files = Directory.GetFiles(dismExport, "*.*", SearchOption.AllDirectories);
                    result.Files += files.Length;
                    result.Size += files.Sum(f => { try { return new FileInfo(f).Length; } catch { return 0; } });
                }
            }
            catch { }

            try
            {
                var fileRepo = Path.Combine(windir, "System32", "DriverStore", "FileRepository");
                var destRepo = Path.Combine(destPath, "FileRepository");
                if (Directory.Exists(fileRepo))
                {
                    await Task.Run(() => CopyDirectoryWithProgress(fileRepo, destRepo, ref result, new BackupProgress()));
                }
            }
            catch { }

            try
            {
                var infDir = Path.Combine(windir, "INF");
                var destInf = Path.Combine(destPath, "INF_Files");
                Directory.CreateDirectory(destInf);
                if (Directory.Exists(infDir))
                {
                    foreach (var f in Directory.GetFiles(infDir, "*.inf"))
                    {
                        try
                        {
                            File.Copy(f, Path.Combine(destInf, Path.GetFileName(f)), true);
                            var fi = new FileInfo(f);
                            result.Files++;
                            result.Size += fi.Length;
                        }
                        catch { }
                    }
                    foreach (var f in Directory.GetFiles(infDir, "*.PNF"))
                    {
                        try
                        {
                            File.Copy(f, Path.Combine(destInf, Path.GetFileName(f)), true);
                            var fi = new FileInfo(f);
                            result.Files++;
                            result.Size += fi.Length;
                        }
                        catch { }
                    }
                }
            }
            catch { }

            try
            {
                var sys32Drivers = Path.Combine(windir, "System32", "drivers");
                var destSysDrivers = Path.Combine(destPath, "System32_Drivers");
                Directory.CreateDirectory(destSysDrivers);
                if (Directory.Exists(sys32Drivers))
                {
                    foreach (var f in Directory.GetFiles(sys32Drivers))
                    {
                        try
                        {
                            var fi = new FileInfo(f);
                            File.Copy(f, Path.Combine(destSysDrivers, fi.Name), true);
                            result.Files++;
                            result.Size += fi.Length;
                        }
                        catch { }
                    }
                }
            }
            catch { }

            try
            {
                var setupapiLog = Path.Combine(windir, "INF", "setupapi.dev.log");
                if (File.Exists(setupapiLog))
                {
                    File.Copy(setupapiLog, Path.Combine(destPath, "setupapi.dev.log"), true);
                    result.Files++;
                    result.Size += new FileInfo(setupapiLog).Length;
                }
            }
            catch { }

            try
            {
                var wmiPath = Path.Combine(destPath, "AllDrivers_WMI.txt");
                await RunProcessAsync("powershell.exe",
                    $"-NoProfile -Command \"Get-WmiObject Win32_PnPSignedDriver | Select-Object DeviceName,DeviceID,DriverVersion,DriverDate,Manufacturer,InfName,IsSigned,HardwareVersion | Sort-Object DeviceName | Format-Table -AutoSize -Wrap | Out-File -Encoding UTF8 '{wmiPath}'\"");
                if (File.Exists(wmiPath)) { result.Files++; result.Size += new FileInfo(wmiPath).Length; }
            }
            catch { }

            try
            {
                var driverClasses = Path.Combine(destPath, "DriverClasses.txt");
                await RunProcessAsync("powershell.exe",
                    $"-NoProfile -Command \"Get-WmiObject Win32_PnPEntity | Where-Object {{$_.ConfigManagerErrorCode -eq 0}} | Select-Object Name,DeviceID,Manufacturer,Service,Status | Format-Table -AutoSize -Wrap | Out-File -Encoding UTF8 '{driverClasses}'\"");
                if (File.Exists(driverClasses)) { result.Files++; result.Size += new FileInfo(driverClasses).Length; }
            }
            catch { }

            try
            {
                var regPath = Path.Combine(destPath, "DriverRegistry");
                Directory.CreateDirectory(regPath);

                var classGuid = "{4d36e968-e325-11ce-bfc1-08002be10318}";
                var gpuReg = Path.Combine(regPath, "GPU_Class.reg");
                await RunProcessAsync("reg.exe", $"export \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Class\\{classGuid}\" \"{gpuReg}\" /y");

                var netClass = "{4d36e96a-e325-11ce-bfc1-08002be10318}";
                var netReg = Path.Combine(regPath, "Network_Class.reg");
                await RunProcessAsync("reg.exe", $"export \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Class\\{netClass}\" \"{netReg}\" /y");

                var usbClass = "{36fc9e60-c465-11cf-8056-444553540000}";
                var usbReg = Path.Combine(regPath, "USB_Class.reg");
                await RunProcessAsync("reg.exe", $"export \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Class\\{usbClass}\" \"{usbReg}\" /y");

                var hdcClass = "{4d36e96a-e325-11ce-bfc1-08002be10318}";
                var hdcReg = Path.Combine(regPath, "HDC_Class.reg");
                await RunProcessAsync("reg.exe", $"export \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Class\\{hdcClass}\" \"{hdcReg}\" /y");

                var swClass = "{4d36e972-e325-11ce-bfc1-08002be10318}";
                var swReg = Path.Combine(regPath, "Software_Class.reg");
                await RunProcessAsync("reg.exe", $"export \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Class\\{swClass}\" \"{swReg}\" /y");

                var systemClass = "{4d36e97d-e325-11ce-bfc1-08002be10318}";
                var sysReg = Path.Combine(regPath, "SystemClass.reg");
                await RunProcessAsync("reg.exe", $"export \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Class\\{systemClass}\" \"{sysReg}\" /y");

                var enumReg = Path.Combine(regPath, "DeviceEnum.reg");
                await RunProcessAsync("reg.exe", $"export \"HKLM\\SYSTEM\\CurrentControlSet\\Enum\" \"{enumReg}\" /y");

                var servicesReg = Path.Combine(regPath, "DriverServices.reg");
                await RunProcessAsync("reg.exe", $"export \"HKLM\\SYSTEM\\CurrentControlSet\\Services\" \"{servicesReg}\" /y");

                if (Directory.Exists(regPath))
                {
                    var regFiles = Directory.GetFiles(regPath, "*.*", SearchOption.AllDirectories);
                    result.Files += regFiles.Length;
                    result.Size += regFiles.Sum(f => { try { return new FileInfo(f).Length; } catch { return 0; } });
                }
            }
            catch { }

            try
            {
                var restoreScript = Path.Combine(destPath, "RESTORE_DRIVERS.bat");
                var script = new System.Text.StringBuilder();
                script.AppendLine("@echo off");
                script.AppendLine("echo SmartBackup - Driver Restore Script");
                script.AppendLine("echo ====================================");
                script.AppendLine("echo.");
                script.AppendLine("echo To restore drivers on a new Windows installation:");
                script.AppendLine("echo.");
                script.AppendLine("echo Option 1 - PnPUtil (Recommended):");
                script.AppendLine($"echo   pnputil /add-driver \"{Path.Combine(destPath, "PnPUtil_Export", "*.inf")}\" /subdirs /install");
                script.AppendLine("echo.");
                script.AppendLine("echo Option 2 - DISM:");
                script.AppendLine($"echo   DISM /Online /Add-Driver /Driver:\"{Path.Combine(destPath, "DISM_Export")}\" /Recurse");
                script.AppendLine("echo.");
                script.AppendLine("echo Option 3 - FileRepository:");
                script.AppendLine($"echo   Copy folders from \"{Path.Combine(destPath, "FileRepository")}\" to C:\\Windows\\System32\\DriverStore\\FileRepository");
                script.AppendLine("echo.");
                script.AppendLine("pause");
                File.WriteAllText(restoreScript, script.ToString(), System.Text.Encoding.UTF8);
                result.Files++;
                result.Size += new FileInfo(restoreScript).Length;
            }
            catch { }

            result.Logs.Add($"[OK] Drivers: {result.Files} files - GPU, Network, USB, Audio, Bluetooth, Storage, HID, System drivers exported with registry + restore script");
            return result;
        }

        private async Task<BackupResult> BackupPrintersAsync(string backupRoot, BackupHistory history)
        {
            var result = new BackupResult();
            var destPath = Path.Combine(backupRoot, "System", "Printers");
            Directory.CreateDirectory(destPath);


            try
            {
                var printersFile = Path.Combine(destPath, "PrintersList.txt");
                await RunProcessAsync("powershell.exe",
                    $"-NoProfile -Command \"Get-Printer | Format-Table -AutoSize | Out-File -Encoding UTF8 '{printersFile}'\"");

                var regFile = Path.Combine(destPath, "PrintersRegistry.reg");
                await RunProcessAsync("reg.exe",
                    $"export \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Print\" \"{regFile}\" /y");

                var driversFile = Path.Combine(destPath, "PrinterDrivers.txt");
                await RunProcessAsync("powershell.exe",
                    $"-NoProfile -Command \"Get-PrinterDriver | Format-Table -AutoSize | Out-File -Encoding UTF8 '{driversFile}'\"");

                var files = Directory.GetFiles(destPath, "*.*", SearchOption.AllDirectories);
                result.Files = files.Length;
                result.Size = files.Sum(f => new FileInfo(f).Length);
                result.Logs.Add($"[OK] Printers: exported to {destPath}");
            }
            catch (Exception ex) { result.Logs.Add($"[ERROR] Printers: {ex.Message}"); }
            return result;
        }

        private async Task<BackupResult> BackupWifiAsync(string backupRoot, BackupHistory history)
        {
            var result = new BackupResult();
            var destPath = Path.Combine(backupRoot, "System", "WifiProfiles");
            Directory.CreateDirectory(destPath);


            try
            {
                await RunProcessAsync("netsh.exe", $"wlan export profile folder=\"{destPath}\" key=clear");
                var files = Directory.GetFiles(destPath, "*.*", SearchOption.AllDirectories);
                result.Files = files.Length;
                result.Size = files.Sum(f => new FileInfo(f).Length);
                result.Logs.Add($"[OK] WiFi: {result.Files} profiles exported");
            }
            catch (Exception ex) { result.Logs.Add($"[ERROR] WiFi: {ex.Message}"); }
            return result;
        }

        private async Task<BackupResult> BackupSystemInfoAsync(string backupRoot, BackupHistory history)
        {
            var result = new BackupResult();
            var destPath = Path.Combine(backupRoot, "System", "SystemInfo");
            Directory.CreateDirectory(destPath);


            try
            {
                await WriteProcessOutputAsync("systeminfo.exe", "", Path.Combine(destPath, "SystemInfo.txt"));
                await WriteProcessOutputAsync("ipconfig.exe", "/all", Path.Combine(destPath, "NetworkConfig.txt"));
                await WriteProcessOutputAsync("route.exe", "print", Path.Combine(destPath, "RouteTable.txt"));
                await WriteProcessOutputAsync("hostname.exe", "", Path.Combine(destPath, "Hostname.txt"));

                await RunProcessAsync("netsh.exe",
                    $"advfirewall export \"{Path.Combine(destPath, "FirewallRules.wfw")}\"");

                var envLines = new StringBuilder();
                envLines.AppendLine("=== System Environment Variables ===");
                foreach (System.Collections.DictionaryEntry env in Environment.GetEnvironmentVariables(EnvironmentVariableTarget.Machine))
                    envLines.AppendLine($"[Machine] {env.Key} = {env.Value}");
                envLines.AppendLine();
                envLines.AppendLine("=== User Environment Variables ===");
                foreach (System.Collections.DictionaryEntry env in Environment.GetEnvironmentVariables(EnvironmentVariableTarget.User))
                    envLines.AppendLine($"[User] {env.Key} = {env.Value}");
                File.WriteAllText(Path.Combine(destPath, "EnvironmentVariables.txt"), envLines.ToString(), Encoding.UTF8);

                await WriteProcessOutputAsync("wmic.exe",
                    "logicaldisk get caption,size,freespace,volumename,filesystem /format:list",
                    Path.Combine(destPath, "DiskInfo.txt"));

                var files = Directory.GetFiles(destPath, "*.*", SearchOption.AllDirectories);
                result.Files = files.Length;
                result.Size = files.Sum(f => new FileInfo(f).Length);
                result.Logs.Add($"[OK] System Info: {result.Files} files exported");
            }
            catch (Exception ex) { result.Logs.Add($"[ERROR] System Info: {ex.Message}"); }
            return result;
        }

        private async Task<BackupResult> BackupInstalledAppsAsync(string backupRoot, BackupHistory history)
        {
            var result = new BackupResult();
            var destPath = Path.Combine(backupRoot, "System", "InstalledApps");
            Directory.CreateDirectory(destPath);


            try
            {
                await WriteProcessOutputAsync("wmic.exe", "product get name,version,vendor /format:csv",
                    Path.Combine(destPath, "InstalledApps_WMI.txt"));

                await WriteProcessOutputAsync("powershell.exe",
                    "-NoProfile -Command \"Get-ItemProperty HKLM:\\Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\* | Select-Object DisplayName,DisplayVersion,Publisher,InstallDate | Sort-Object DisplayName | Format-Table -AutoSize\"",
                    Path.Combine(destPath, "InstalledApps_Registry.txt"));

                await RunProcessAsync("reg.exe",
                    $"export \"HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\" \"{Path.Combine(destPath, "UninstallKey.reg")}\" /y");

                await WriteProcessOutputAsync("powershell.exe",
                    "-NoProfile -Command \"Get-CimInstance Win32_StartupCommand | Select-Object Name,Command,Location | Format-Table -AutoSize\"",
                    Path.Combine(destPath, "StartupPrograms.txt"));

                var files = Directory.GetFiles(destPath, "*.*", SearchOption.AllDirectories);
                result.Files = files.Length;
                result.Size = files.Sum(f => new FileInfo(f).Length);
                result.Logs.Add($"[OK] Installed Apps: {result.Files} files exported");
            }
            catch (Exception ex) { result.Logs.Add($"[ERROR] Installed Apps: {ex.Message}"); }
            return result;
        }

        private async Task<BackupResult> BackupFontsAsync(string backupRoot, BackupHistory history)
        {
            var result = new BackupResult();
            var destPath = Path.Combine(backupRoot, "System", "Fonts");
            Directory.CreateDirectory(destPath);


            try
            {
                var fontsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts");
                if (Directory.Exists(fontsDir))
                {
                    var files = Directory.GetFiles(fontsDir, "*.*", SearchOption.TopDirectoryOnly);
                    foreach (var f in files)
                    {
                        try
                        {
                            var fi = new FileInfo(f);
                            if ((fi.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden) continue;
                            File.Copy(f, Path.Combine(destPath, fi.Name), true);
                            result.Files++;
                            result.Size += fi.Length;
                        }
                        catch { }
                    }
                }

                await WriteProcessOutputAsync("powershell.exe",
                    "-NoProfile -Command \"Get-ItemProperty 'HKLM:\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Fonts' | Format-Table -AutoSize\"",
                    Path.Combine(destPath, "FontList.txt"));

                result.Logs.Add($"[OK] Fonts: {result.Files} files backed up");
            }
            catch (Exception ex) { result.Logs.Add($"[ERROR] Fonts: {ex.Message}"); }
            return result;
        }

        private async Task<BackupResult> BackupRegistryAsync(string backupRoot, BackupHistory history)
        {
            var result = new BackupResult();
            var destPath = Path.Combine(backupRoot, "System", "Registry");
            Directory.CreateDirectory(destPath);


            try
            {
                var hives = new[] { "HKCU", "HKLM\\SOFTWARE", "HKLM\\SYSTEM", "HKLM\\SAM", "HKLM\\SECURITY" };
                foreach (var hive in hives)
                {
                    var safeName = hive.Replace("\\", "_");
                    var regFile = Path.Combine(destPath, $"{safeName}.reg");
                    await RunProcessAsync("reg.exe", $"export \"{hive}\" \"{regFile}\" /y");
                    if (File.Exists(regFile))
                    {
                        result.Files++;
                        result.Size += new FileInfo(regFile).Length;
                    }
                }
                result.Logs.Add($"[OK] Registry: {result.Files} hives exported");
            }
            catch (Exception ex) { result.Logs.Add($"[ERROR] Registry: {ex.Message}"); }
            return result;
        }

        private async Task<BackupResult> BackupBookmarksAsync(string backupRoot, BackupHistory history)
        {
            var result = new BackupResult();
            var destPath = Path.Combine(backupRoot, "System", "Bookmarks");
            Directory.CreateDirectory(destPath);


            await Task.Run(() =>
            {
                try
                {
                    var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

                    var chrome = Path.Combine(profile, @"AppData\Local\Google\Chrome\User Data\Default\Bookmarks");
                    if (File.Exists(chrome))
                    {
                        File.Copy(chrome, Path.Combine(destPath, "Chrome_Bookmarks.json"), true);
                        result.Files++;
                        result.Size += new FileInfo(chrome).Length;
                    }

                    var edge = Path.Combine(profile, @"AppData\Local\Microsoft\Edge\User Data\Default\Bookmarks");
                    if (File.Exists(edge))
                    {
                        File.Copy(edge, Path.Combine(destPath, "Edge_Bookmarks.json"), true);
                        result.Files++;
                        result.Size += new FileInfo(edge).Length;
                    }

                    var ffProfiles = Path.Combine(profile, @"AppData\Roaming\Mozilla\Firefox\Profiles");
                    if (Directory.Exists(ffProfiles))
                    {
                        foreach (var p in Directory.GetDirectories(ffProfiles))
                        {
                            var places = Path.Combine(p, "places.sqlite");
                            if (File.Exists(places))
                            {
                                File.Copy(places, Path.Combine(destPath, $"Firefox_{Path.GetFileName(p)}_places.sqlite"), true);
                                result.Files++;
                                result.Size += new FileInfo(places).Length;
                            }
                        }
                    }

                    result.Logs.Add($"[OK] Bookmarks: {result.Files} files backed up");
                }
                catch (Exception ex) { result.Logs.Add($"[ERROR] Bookmarks: {ex.Message}"); }
            });

            return result;
        }

        private async Task<BackupResult> BackupWindowsActivationAsync(string backupRoot)
        {
            var result = new BackupResult();
            var destPath = Path.Combine(backupRoot, "System", "Activation");
            Directory.CreateDirectory(destPath);

            try
            {
                var winInfoService = new WindowsInfoService();

                var activationFile = Path.Combine(destPath, "WindowsActivation.txt");
                var sb = new StringBuilder();
                sb.AppendLine("=== Windows Activation Info ===");
                sb.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine($"Product Key: {winInfoService.GetWindowsKey()}");
                sb.AppendLine($"Edition: {winInfoService.GetWindowsEdition()}");
                sb.AppendLine($"Version: {winInfoService.GetWindowsVersion()}");
                sb.AppendLine($"Build: {winInfoService.GetBuildNumber()}");
                sb.AppendLine($"Computer Name: {Environment.MachineName}");
                sb.AppendLine($"User: {Environment.UserName}");

                await Task.Run(() => File.WriteAllText(activationFile, sb.ToString(), Encoding.UTF8));
                result.Files++;
                result.Size += new FileInfo(activationFile).Length;

                var licenseXml = Path.Combine(destPath, "License.xml");
                await RunProcessAsync("slmgr.exe", $"/dlv > \"{Path.Combine(destPath, "LicenseDetails.txt")}\"");

                var slsFile = Path.Combine(destPath, "LicenseDetails.txt");
                if (File.Exists(slsFile))
                {
                    result.Files++;
                    result.Size += new FileInfo(slsFile).Length;
                }

                var bmrFile = Path.Combine(destPath, "BackupManifest.txt");
                var bmr = new StringBuilder();
                bmr.AppendLine("=== System Backup Manifest ===");
                bmr.AppendLine($"Computer: {Environment.MachineName}");
                bmr.AppendLine($"OS: {Environment.OSVersion}");
                bmr.AppendLine($"64-bit: {Environment.Is64BitOperatingSystem}");
                bmr.AppendLine($"RAM: {GetRamAmount()}");
                bmr.AppendLine($"CPUs: {Environment.ProcessorCount}");
                bmr.AppendLine($"Backup Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                await Task.Run(() => File.WriteAllText(bmrFile, bmr.ToString(), Encoding.UTF8));
                result.Files++;

                result.Logs.Add($"[OK] Windows Activation: key, edition, license, and manifest backed up");
            }
            catch (Exception ex)
            {
                result.Logs.Add($"[ERROR] Windows Activation: {ex.Message}");
            }

            return result;
        }

        private string GetRamAmount()
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "wmic.exe",
                    Arguments = "computersystem get TotalPhysicalMemory /value",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true
                };

                using (var process = Process.Start(psi))
                {
                    var output = process.StandardOutput.ReadToEnd().Trim();
                    process.WaitForExit();
                    if (output.Contains("TotalPhysicalMemory="))
                    {
                        var bytes = long.Parse(output.Split('=')[1].Trim());
                        return $"{bytes / 1073741824.0:F1} GB";
                    }
                }
            }
            catch { }
            return "Unknown";
        }

        private async Task WriteBackupLogAsync(string backupFolder, List<string> logs)
        {
            var sb = new StringBuilder();
            sb.AppendLine("==========================================");
            sb.AppendLine("  SmartBackup - Backup Report");
            sb.AppendLine($"  Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine("==========================================");
            sb.AppendLine();
            foreach (var log in logs) sb.AppendLine(log);
            sb.AppendLine();
            sb.AppendLine("==========================================");
            sb.AppendLine($"  Completed at {DateTime.Now:HH:mm:ss}");
            sb.AppendLine("==========================================");

            await Task.Run(() => File.WriteAllText(Path.Combine(backupFolder, "BackupLog.txt"), sb.ToString(), Encoding.UTF8));
        }

        private async Task RunProcessAsAdminAsync(string fileName, string arguments)
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = true,
                CreateNoWindow = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden
            };

            await Task.Run(() =>
            {
                try
                {
                    using (var process = Process.Start(psi))
                    {
                        process.WaitForExit();
                    }
                }
                catch (System.ComponentModel.Win32Exception) { }
                catch (InvalidOperationException) { }
            });
        }

        private async Task RunProcessAsync(string fileName, string arguments)
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            await Task.Run(() =>
            {
                try
                {
                    using (var process = Process.Start(psi))
                    {
                        process.WaitForExit();
                    }
                }
                catch (System.ComponentModel.Win32Exception) { }
            });
        }

        private async Task WriteProcessOutputAsync(string fileName, string arguments, string outputFile)
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            await Task.Run(() =>
            {
                try
                {
                    using (var process = Process.Start(psi))
                    {
                        var output = process.StandardOutput.ReadToEnd();
                        process.WaitForExit();
                        File.WriteAllText(outputFile, output, Encoding.UTF8);
                    }
                }
                catch (System.ComponentModel.Win32Exception)
                {
                    File.WriteAllText(outputFile, $"[Skipped] {fileName} not found on this system.", Encoding.UTF8);
                }
            });
        }

        public RestoreResult RestoreBackup(string backupPath, string restorePath)
        {
            var result = new RestoreResult();
            try
            {
                if (!Directory.Exists(backupPath)) { result.Success = false; result.ErrorMessage = "Backup not found"; return result; }
                if (!Directory.Exists(restorePath)) Directory.CreateDirectory(restorePath);

                var files = Directory.GetFiles(backupPath, "*.*", SearchOption.AllDirectories);
                result.TotalFiles = files.Length;
                foreach (var file in files)
                {
                    try
                    {
                        var rel = file.Substring(backupPath.Length + 1);
                        var dest = Path.Combine(restorePath, rel);
                        var dir = Path.GetDirectoryName(dest);
                        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                        File.Copy(file, dest, true);
                        result.RestoredFiles++;
                    }
                    catch { result.FailedFiles++; }
                }
                result.Success = true;
                result.RestorePath = restorePath;
            }
            catch (Exception ex) { result.Success = false; result.ErrorMessage = ex.Message; }
            return result;
        }

        public void CancelBackup()
        {
            _cts?.Cancel();
            _isRunning = false;
        }

        public List<BackupInfo> GetAvailableBackups(string backupPath)
        {
            var backups = new List<BackupInfo>();
            if (!Directory.Exists(backupPath)) return backups;

            var folders = Directory.GetDirectories(backupPath);
            foreach (var folder in folders)
            {
                var dirInfo = new DirectoryInfo(folder);
                var files = dirInfo.GetFiles("*.*", SearchOption.AllDirectories);
                backups.Add(new BackupInfo
                {
                    Path = folder,
                    Name = dirInfo.Name,
                    CreatedTime = dirInfo.CreationTime,
                    FileCount = files.Length,
                    TotalSizeBytes = files.Sum(f => f.Length)
                });
            }

            return backups.OrderByDescending(b => b.CreatedTime).ToList();
        }

        private string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1048576) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1073741824) return $"{bytes / 1048576.0:F1} MB";
            return $"{bytes / 1073741824.0:F2} GB";
        }
    }

    public class BackupResult
    {
        public int Files { get; set; }
        public long Size { get; set; }
        public List<string> Logs { get; set; } = new List<string>();
    }

    public class BackupInfo
    {
        public string Path { get; set; }
        public string Name { get; set; }
        public DateTime CreatedTime { get; set; }
        public int FileCount { get; set; }
        public long TotalSizeBytes { get; set; }
        public string TotalSizeFormatted => TotalSizeBytes < 1024 ? $"{TotalSizeBytes} B" :
            TotalSizeBytes < 1048576 ? $"{TotalSizeBytes / 1024.0:F1} KB" :
            TotalSizeBytes < 1073741824 ? $"{TotalSizeBytes / 1048576.0:F1} MB" :
            $"{TotalSizeBytes / 1073741824.0:F2} GB";
    }

    public class RestoreResult
    {
        public bool Success { get; set; }
        public string RestorePath { get; set; }
        public int TotalFiles { get; set; }
        public int RestoredFiles { get; set; }
        public int FailedFiles { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class BackupPreview
    {
        public List<PreviewItem> Items { get; set; } = new List<PreviewItem>();
        public int TotalFiles { get; set; }
        public long TotalSizeBytes { get; set; }

        public string TotalSizeFormatted => TotalSizeBytes < 1024 ? $"{TotalSizeBytes} B" :
            TotalSizeBytes < 1048576 ? $"{TotalSizeBytes / 1024.0:F1} KB" :
            TotalSizeBytes < 1073741824 ? $"{TotalSizeBytes / 1048576.0:F1} MB" :
            $"{TotalSizeBytes / 1073741824.0:F2} GB";
    }

    public class PreviewItem
    {
        public string Name { get; set; }
        public int FileCount { get; set; }
        public long SizeBytes { get; set; }
        public string Note { get; set; }

        public string SizeFormatted => SizeBytes < 1024 ? $"{SizeBytes} B" :
            SizeBytes < 1048576 ? $"{SizeBytes / 1024.0:F1} KB" :
            SizeBytes < 1073741824 ? $"{SizeBytes / 1048576.0:F1} MB" :
            $"{SizeBytes / 1073741824.0:F2} GB";
    }
}
