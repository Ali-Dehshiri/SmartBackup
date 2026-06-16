using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartBackup.Models;

namespace SmartBackup.Services
{
    public class BackupRecord
    {
        public string Id { get; set; }
        public string CustomerName { get; set; }
        public string LaptopName { get; set; }
        public string JobName { get; set; }
        public string BackupPath { get; set; }
        public DateTime BackupDate { get; set; }
        public string Status { get; set; }
        public int FilesCopied { get; set; }
        public string SizeFormatted { get; set; }
        public string Duration { get; set; }
        public string Categories { get; set; }
        public string BackupType { get; set; }

        public string DisplayName => $"{CustomerName} - {LaptopName}";
    }

    public class HistoryService
    {
        private string _historyDir;
        private string _historyFile;

        public HistoryService()
        {
            _historyDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SmartBackup");
            _historyFile = Path.Combine(_historyDir, "history.csv");

            if (!Directory.Exists(_historyDir))
                Directory.CreateDirectory(_historyDir);
        }

        public List<BackupRecord> GetAll()
        {
            var records = new List<BackupRecord>();
            if (!File.Exists(_historyFile)) return records;

            try
            {
                var lines = File.ReadAllLines(_historyFile, Encoding.UTF8);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var parts = line.Split('|');
                    if (parts.Length < 10) continue;

                    var record = new BackupRecord();
                    int idx = 0;
                    record.Id = GetPart(parts, ref idx);
                    record.CustomerName = GetPart(parts, ref idx);
                    record.LaptopName = GetPart(parts, ref idx);
                    record.JobName = GetPart(parts, ref idx);
                    record.BackupPath = GetPart(parts, ref idx);

                    DateTime dt;
                    if (DateTime.TryParse(GetPart(parts, ref idx), out dt))
                        record.BackupDate = dt;

                    record.Status = GetPart(parts, ref idx);

                    int fc;
                    if (int.TryParse(GetPart(parts, ref idx), out fc))
                        record.FilesCopied = fc;

                    record.SizeFormatted = GetPart(parts, ref idx);
                    record.Duration = GetPart(parts, ref idx);
                    record.Categories = GetPart(parts, ref idx);
                    record.BackupType = GetPart(parts, ref idx);

                    records.Add(record);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"History load error: {ex.Message}");
            }

            return records.OrderByDescending(r => r.BackupDate).ToList();
        }

        private string GetPart(string[] parts, ref int idx)
        {
            if (idx < parts.Length)
                return parts[idx++];
            return "";
        }

        public void Save(BackupRecord record)
        {
            try
            {
                var line = string.Join("|",
                    Escape(record.Id),
                    Escape(record.CustomerName),
                    Escape(record.LaptopName),
                    Escape(record.JobName),
                    Escape(record.BackupPath),
                    record.BackupDate.ToString("O"),
                    Escape(record.Status),
                    record.FilesCopied.ToString(),
                    Escape(record.SizeFormatted),
                    Escape(record.Duration),
                    Escape(record.Categories),
                    Escape(record.BackupType)
                );

                File.AppendAllText(_historyFile, line + Environment.NewLine, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"History save error: {ex.Message}");
            }
        }

        public void Clear()
        {
            try
            {
                if (File.Exists(_historyFile))
                    File.Delete(_historyFile);
            }
            catch { }
        }

        private string Escape(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("|", "-").Replace("\n", " ").Replace("\r", "");
        }
    }
}
