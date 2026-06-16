# Complete Feature List

## Backup Categories

### User Folders
| Category | Source Path | Hidden Files |
|----------|------------|--------------|
| Documents | My Documents | Excluded |
| Pictures | My Pictures | Excluded |
| Music | My Music | Excluded |
| Videos | My Videos | Excluded |
| Desktop | Desktop | Excluded |
| Downloads | Downloads | Excluded |
| Contacts | UserProfile\Contacts | Excluded |
| Favorites | Favorites | Excluded |
| Saved Games | UserProfile\Saved Games | Excluded |
| Links | UserProfile\Links | Excluded |
| Searches | UserProfile\Searches | Excluded |
| Screenshots | Pictures\Screenshots | Excluded |

### System & Configuration
| Category | Methods | Output |
|----------|---------|--------|
| Drivers | PnPUtil, DISM, FileRepository, INF, System32, Registry | 6 folders + restore script |
| Printers | PowerShell, Registry export | List + drivers + settings |
| WiFi Profiles | netsh wlan export | XML profiles with passwords |
| System Info | systeminfo, ipconfig, route, hostname, firewall, env, disk | 8+ text files |
| Registry | reg export (5 hives) | .reg files |
| Fonts | File copy + registry list | Font files + list |
| Installed Apps | WMI, PowerShell, Registry, Startup | 4 report files |

### Apps & Data
| Category | What It Backs Up |
|----------|-----------------|
| Browser Bookmarks | Chrome, Edge, Firefox bookmarks |
| Browser Passwords | Chrome, Edge, Firefox logins + cookies |
| Windows Activation | Product key, edition, license, build info |
| AppData | App settings and configurations |
| OneDrive | OneDrive cloud folder |
| Templates | Windows Templates |
| Start Menu | Start Menu shortcuts |
| Startup | Startup programs |

## Online Server (SSH/SFTP)

| Feature | Description |
|---------|-------------|
| Connect | IP, port, username, password |
| Server Info | Hostname, OS, kernel, disk, uptime |
| Zip & Upload | Compress and upload to ~/SmartBackups/ |
| List Backups | Show all backups on server |
| Delete Backups | Remove old backups |
| Network Backup | NAS/SMB with username/password |

## UI Features

| Feature | Description |
|---------|-------------|
| Dashboard | Stats cards, job list, storage overview |
| Customer Dialog | Name + device before backup |
| Progress Page | Percentage, speed, ETA, file count, spinner |
| Backup Verification | Auto-verify after completion |
| Disk Space Check | Warn before backup |
| Pre-Backup Preview | Show what will be backed up |
| Force Cancel | Immediately stops backup |
| Auto-Open Folder | Opens backup folder when done |
| Help Guide | Full usage instructions |
| About Page | Developer info, features list |
| Language Toggle | English/Farsi with RTL |
| Bloom Theme | Pink/purple gradient UI |
| Animations | Fade-in, bounce, page transitions |

## Settings

| Setting | Default | Description |
|---------|---------|-------------|
| Default Backup Location | Auto-detect | Best drive with most free space |
| Notifications | On | Backup completion alerts |
| Start with Windows | Off | Launch on startup |
| Minimize to Tray | On | Keep running in background |
| Compression | On | Reduce backup size |
| Log Retention | 30 days | Keep backup history |
