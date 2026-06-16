# Installation Guide

## Requirements

- **OS**: Windows 7/8/10/11
- **Runtime**: .NET Framework 4.7.2
- **IDE**: Visual Studio 2019/2022 (for building)
- **Admin Rights**: Required for driver backup and system restore point

## Building from Source

### Step 1: Clone or Download
```
E:\codes\BackupApp\
```

### Step 2: Open in Visual Studio
- Open `SmartBackup.csproj`
- Visual Studio will restore NuGet packages automatically

### Step 3: Build
- Press `Ctrl+Shift+B` or Build → Build Solution
- Output: `bin\Debug\SmartBackup.exe`

### Step 4: Run
- Press `F5` or Debug → Start Debugging
- Or run `bin\Debug\SmartBackup.exe` directly

## Dependencies

All included in the project:
- `Renci.SshNet.dll` — SSH.NET for online server
- `Microsoft.Bcl.AsyncInterfaces.dll` — Async support
- `System.Threading.Tasks.Extensions.dll` — Task extensions
- `System.Runtime.CompilerServices.Unsafe.dll` — Runtime support

## First Run

1. App auto-detects best drive for backups
2. Sidebar shows all 8 navigation items
3. Click **Backups** to configure backup categories
4. Click **Start Smart Backup** to run first backup

## Admin Features

Some features require admin elevation:
- Driver backup (pnputil/dism)
- System restore point creation
- Network drive mapping

Windows UAC will prompt for admin when needed.

## Troubleshooting

| Issue | Solution |
|-------|----------|
| Build fails | Ensure .NET Framework 4.7.2 is installed |
| SSH connection fails | Check server IP, port, credentials |
| Driver backup empty | Run as administrator |
| History not showing | Check %LocalAppData%\SmartBackup\ |
