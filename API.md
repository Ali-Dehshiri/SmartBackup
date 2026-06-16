# SmartBackup - API Reference

## BackupService

Core backup engine. Handles all backup operations.

### Methods

#### `StartBackupAsync(BackupJob job) → BackupHistory`
Main backup method. Runs all selected categories.

```csharp
var service = new BackupService();
service.ProgressChanged += OnProgress;
service.BackupCompleted += OnComplete;
var history = await service.StartBackupAsync(job);
```

#### `GetBackupPreviewAsync(BackupJob job) → BackupPreview`
Scans files before backup to show what will be backed up.

```csharp
var preview = await service.GetBackupPreviewAsync(job);
// preview.TotalFiles, preview.TotalSizeBytes, preview.Items
```

#### `CancelBackup()`
Immediately stops the running backup.

#### `VerifyBackupAsync(string path) → VerificationResult`
Verifies backup integrity after completion.

### Events

- `Action<BackupProgress> ProgressChanged` — Fires during file copy
- `Action<BackupHistory> BackupCompleted` — Fires when backup finishes

---

## SshService

SSH/SFTP operations for online server backup.

### Methods

#### `ConnectAsync(host, port, username, password) → bool`
Connects to remote server.

#### `TestConnectionAsync() → bool`
Tests if server is responding.

#### `GetServerInfoAsync() → string`
Returns server hostname, OS, kernel, disk, uptime.

#### `ZipAndUploadAsync(sourceFolder, customer, laptop, callback) → string`
Zips folder and uploads to server. Returns remote path.

#### `ListBackupsAsync(remotePath) → List<ServerFile>`
Lists all backups on server.

#### `DownloadAndExtractAsync(remotePath, localPath, callback)`
Downloads and extracts backup from server.

#### `DeleteBackupAsync(remotePath) → bool`
Deletes a backup from server.

---

## HistoryService

CSV-based history storage.

### Methods

#### `GetAll() → List<BackupRecord>`
Returns all backup records.

#### `Save(BackupRecord record)`
Appends a record to history file.

#### `Clear()`
Deletes all history.

---

## LanguageService (Static)

Handles English/Farsi translations.

### Methods

#### `T(string key) → string`
Translates a key to current language.

#### `ToggleLanguage()`
Switches between English and Farsi.

#### `IsRtl → bool`
Returns true if current language is RTL.

---

## DriveHelper (Static)

Auto-detects best backup drive.

### Methods

#### `GetBestBackupDrive() → DriveInfo`
Returns drive with most free space (excludes C:).

#### `GetDefaultBackupPath() → string`
Returns default backup directory path.

#### `FormatDriveSpace(DriveInfo) → string`
Returns formatted free space string.

---

## BackupVerifier (Static)

Verifies backup integrity.

### Methods

#### `VerifyBackupAsync(path, callback) → VerificationResult`
Checks all files exist and are readable.

#### `CheckDiskSpaceAsync(path, requiredBytes) → DiskSpaceCheck`
Checks if enough free space exists.

---

## BackupRecord

```csharp
public class BackupRecord {
    string Id;
    string CustomerName;
    string LaptopName;
    string JobName;
    string BackupPath;
    DateTime BackupDate;
    string Status;
    int FilesCopied;
    string SizeFormatted;
    string Duration;
    string Categories;
    string BackupType;
}
```

---

## BackupJob

```csharp
public class BackupJob {
    string Id;
    string Name;
    List<string> SourcePaths;
    string DestinationPath;
    BackupType Type;          // Full, Incremental, Differential, Mirror
    ScheduleFrequency Frequency;  // Manual, Daily, Weekly, Monthly
    BackupCategories Categories;  // Flags enum
    bool IsEnabled;
    DateTime? LastRunTime;
}
```

---

## BackupCategories (Flags Enum)

```csharp
[Flags]
public enum BackupCategories {
    None = 0,
    Documents = 1, Pictures = 2, Music = 4, Videos = 8,
    Desktop = 16, Downloads = 32, Drivers = 64, Printers = 128,
    WifiProfiles = 256, SystemInfo = 512, InstalledApps = 1024,
    Fonts = 2048, Contacts = 4096, Bookmarks = 8192,
    Email = 16384, Registry = 32768, Favorites = 65536,
    SavedGames = 131072, Links = 262144, Searches = 524284,
    Screenshots = 524288, AppData = 1048576, OneDrive = 2097152,
    PublicDesktop = 4194304, Templates = 8388608,
    StartMenu = 16777216, Startup = 33554432
}
```
