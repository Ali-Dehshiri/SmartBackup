# Changelog

All notable changes to SmartBackup.

## [1.0.0] - 2026-06-16

### Added
- Dashboard with stats cards and backup job list
- 25+ backup categories with checkboxes
- Comprehensive driver backup (6 methods)
- Browser password backup (Chrome, Edge, Firefox)
- Windows activation backup (product key, edition, license)
- WiFi profiles backup
- System info backup (IP, disks, firewall, env vars)
- Registry backup (HKCU, HKLM hives)
- Fonts backup
- Installed apps list backup
- Online server backup via SSH/SFTP
- Network backup support (NAS/SMB)
- System restore point creation
- Customer/device name dialog before backup
- Live progress with percentage, speed, ETA
- Spinner animation during backup
- Backup verification after completion
- Disk space check before backup
- Pre-backup preview log
- History storage (JSON)
- Restore from backup
- English/Farsi language toggle with RTL
- 200+ translations
- Settings persistence
- Auto-drive detection
- Backup All Images one-click button
- Help guide page
- About page with developer info
- Bloom theme (pink/purple gradient)
- Fade-in animations
- Page transition animations
- Bounce animation on completion
- Compact sidebar with 8 nav items

### Fixed
- Progress bar stuck at 0% — now shows real-time updates
- History not saving — now saves directly in BackupService
- Customer dialog buttons not rounded — fixed circular style
- Online Server button not visible — added pink border highlight
- Sidebar too crowded — compact layout with smaller elements
- Cancel button not styled — red rounded button
- Tags mismatch errors — fixed all XAML tag issues
- Variable name conflicts — renamed inner variables
- C# 7.3 compatibility — removed inline out declarations
