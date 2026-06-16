using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace SmartBackup.Services
{
    public class BrowserBackupService
    {
        public async Task<BackupResult> BackupChromePasswordsAsync(string backupRoot)
        {
            var result = new BackupResult();
            var destPath = Path.Combine(backupRoot, "System", "BrowserData");
            Directory.CreateDirectory(destPath);

            await Task.Run(() =>
            {
                try
                {
                    var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

                    var chromeLoginData = Path.Combine(userProfile, @"AppData\Local\Google\Chrome\User Data\Default\Login Data");
                    if (File.Exists(chromeLoginData))
                    {
                        File.Copy(chromeLoginData, Path.Combine(destPath, "Chrome_LoginData"), true);
                        result.Files++;
                        result.Size += new FileInfo(chromeLoginData).Length;
                    }

                    var chromeCookies = Path.Combine(userProfile, @"AppData\Local\Google\Chrome\User Data\Default\Cookies");
                    if (File.Exists(chromeCookies))
                    {
                        File.Copy(chromeCookies, Path.Combine(destPath, "Chrome_Cookies"), true);
                        result.Files++;
                        result.Size += new FileInfo(chromeCookies).Length;
                    }

                    var edgeLoginData = Path.Combine(userProfile, @"AppData\Local\Microsoft\Edge\User Data\Default\Login Data");
                    if (File.Exists(edgeLoginData))
                    {
                        File.Copy(edgeLoginData, Path.Combine(destPath, "Edge_LoginData"), true);
                        result.Files++;
                        result.Size += new FileInfo(edgeLoginData).Length;
                    }

                    var edgeCookies = Path.Combine(userProfile, @"AppData\Local\Microsoft\Edge\User Data\Default\Cookies");
                    if (File.Exists(edgeCookies))
                    {
                        File.Copy(edgeCookies, Path.Combine(destPath, "Edge_Cookies"), true);
                        result.Files++;
                        result.Size += new FileInfo(edgeCookies).Length;
                    }

                    var ffProfiles = Path.Combine(userProfile, @"AppData\Roaming\Mozilla\Firefox\Profiles");
                    if (Directory.Exists(ffProfiles))
                    {
                        foreach (var profile in Directory.GetDirectories(ffProfiles))
                        {
                            var logins = Path.Combine(profile, "logins.json");
                            var key4 = Path.Combine(profile, "key4.db");
                            var cookies = Path.Combine(profile, "cookies.sqlite");

                            if (File.Exists(logins))
                            {
                                File.Copy(logins, Path.Combine(destPath, $"Firefox_{Path.GetFileName(profile)}_logins.json"), true);
                                result.Files++;
                                result.Size += new FileInfo(logins).Length;
                            }
                            if (File.Exists(key4))
                            {
                                File.Copy(key4, Path.Combine(destPath, $"Firefox_{Path.GetFileName(profile)}_key4.db"), true);
                                result.Files++;
                                result.Size += new FileInfo(key4).Length;
                            }
                            if (File.Exists(cookies))
                            {
                                File.Copy(cookies, Path.Combine(destPath, $"Firefox_{Path.GetFileName(profile)}_cookies.sqlite"), true);
                                result.Files++;
                                result.Size += new FileInfo(cookies).Length;
                            }
                        }
                    }

                    var warningFile = Path.Combine(destPath, "WARNING.txt");
                    File.WriteAllText(warningFile,
                        "IMPORTANT: Browser password files are encrypted with your Windows login credentials.\n" +
                        "To use these on another PC, you must:\n" +
                        "1. Log in with the SAME Windows account\n" +
                        "2. Copy files to the exact same path\n" +
                        "3. Or use a password recovery tool that supports browser encryption\n\n" +
                        "For Chrome: Copy Login Data to AppData\\Local\\Google\\Chrome\\User Data\\Default\\\n" +
                        "For Edge: Copy Login Data to AppData\\Local\\Microsoft\\Edge\\User Data\\Default\\\n" +
                        "For Firefox: Copy logins.json and key4.db to the Firefox profile folder",
                        Encoding.UTF8);
                    result.Files++;

                    result.Logs.Add($"[OK] Browser Data: {result.Files} files backed up (Chrome, Edge, Firefox)");
                }
                catch (Exception ex)
                {
                    result.Logs.Add($"[ERROR] Browser Data: {ex.Message}");
                }
            });

            return result;
        }
    }
}
