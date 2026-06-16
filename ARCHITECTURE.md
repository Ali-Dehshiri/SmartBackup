# Architecture

## Project Structure

```
E:\codes\BackupApp\
├── SmartBackup.csproj          # Project file (.NET Framework 4.7.2)
├── App.xaml / App.xaml.cs      # Application entry point
├── Renci.SshNet.dll            # SSH.NET library
├── Microsoft.Bcl.AsyncInterfaces.dll
├── System.Threading.Tasks.Extensions.dll
├── System.Runtime.CompilerServices.Unsafe.dll
│
├── Models/
│   ├── BackupJob.cs            # Backup job model + categories enum
│   ├── BackupHistory.cs        # History model with status
│   └── AppSettings.cs          # App settings model
│
├── Services/
│   ├── BackupService.cs        # Core backup engine (1200+ lines)
│   ├── BackupProgress.cs       # Progress tracking with ETA
│   ├── BackupVerifier.cs       # Verification + disk space check
│   ├── BrowserBackupService.cs # Chrome/Edge/Firefox backup
│   ├── DriveHelper.cs          # Auto-detect best drive
│   ├── Extras.cs               # UpdateService, WindowsInfoService, NetworkBackupService
│   ├── HistoryService.cs       # CSV-based history storage
│   ├── LanguageService.cs      # English/Farsi translations
│   ├── SshService.cs           # SSH/SFTP for online server
│   └── SchedulerService.cs     # Auto-scheduling service
│
├── ViewModels/
│   ├── BaseViewModel.cs        # MVVM base class (INotifyPropertyChanged)
│   ├── MainViewModel.cs        # Main navigation + data management
│   └── DashboardViewModel.cs   # Dashboard stats computation
│
├── Views/
│   ├── MainWindow.xaml/.cs     # Main window + sidebar navigation
│   ├── DashboardView.xaml/.cs  # Stats cards + backup job list
│   ├── BackupView.xaml/.cs     # Category selection + config
│   ├── BackupProgressView.xaml/.cs  # Full-screen progress page
│   ├── RestoreView.xaml/.cs    # Restore from backup
│   ├── HistoryView.xaml/.cs    # Backup history
│   ├── SettingsView.xaml/.cs   # App settings + drive info
│   ├── OnlineServerView.xaml/.cs    # SSH server features
│   ├── AboutView.xaml/.cs      # About page + developer info
│   ├── HelpView.xaml/.cs       # Help guide
│   └── CustomerInfoDialog.xaml/.cs  # Customer info popup
│
├── Converters/
│   └── BoolToVisibilityConverter.cs
│
└── Resources/
    └── Styles.xaml             # Bloom theme styles + colors
```

## Design Patterns

### MVVM (Model-View-ViewModel)
- **Models**: Data structures (BackupJob, BackupHistory, AppSettings)
- **Views**: XAML UI with code-behind for event handling
- **ViewModels**: Business logic and data binding

### Service Layer
- `BackupService` — Core backup engine
- `SshService` — SSH/SFTP operations
- `HistoryService` — Data persistence
- `LanguageService` — Localization
- `BackupVerifier` — Integrity checks

## Data Flow

```
User clicks "Start Backup"
    ↓
CustomerInfoDialog opens
    ↓
User enters name + device
    ↓
MainWindow.ShowBackupProgress()
    ↓
BackupProgressView.StartBackup()
    ↓
BackupService.StartBackupAsync()
    ↓
For each selected category:
    ├── CountFolder() — count files first
    ├── BackupUserFolderAsync() — copy files
    ├── BackupDriversAsync() — 6 methods
    ├── BackupBrowserPasswordsAsync() — Chrome/Edge/Firefox
    ├── BackupWindowsActivationAsync() — key + license
    └── ProgressChanged event — update UI
    ↓
BackupVerifier.VerifyBackupAsync()
    ↓
Save to HistoryService (CSV)
    ↓
Auto-open backup folder
```

## Technology Stack

| Technology | Version | Purpose |
|-----------|---------|---------|
| .NET Framework | 4.7.2 | Runtime |
| WPF | - | UI Framework |
| C# | 7.3 | Programming Language |
| SSH.NET | 2024.1.0 | SSH/SFTP |
| XAML | - | UI Markup |

## File Formats

- **History**: CSV (pipe-delimited) at `%LocalAppData%\SmartBackup\history.csv`
- **Settings**: Key=value text at `%LocalAppData%\SmartBackup\settings.txt`
- **Language**: Text file at `%LocalAppData%\SmartBackup\language.txt`
- **Backup Logs**: Plain text `BackupLog.txt` in each backup folder
