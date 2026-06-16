using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using SmartBackup.Models;

namespace SmartBackup.Services
{
    public class SchedulerService
    {
        private Timer _checkTimer;
        private BackupService _backupService;
        private List<BackupJob> _jobs;
        private DateTime _lastCheck;

        public event Action<BackupJob> BackupTriggered;

        public SchedulerService(BackupService backupService)
        {
            _backupService = backupService;
            _jobs = new List<BackupJob>();
            _lastCheck = DateTime.Now;

            _checkTimer = new Timer(60000);
            _checkTimer.Elapsed += CheckSchedule;
            _checkTimer.AutoReset = true;
        }

        public void Start()
        {
            _checkTimer.Start();
            _lastCheck = DateTime.Now;
        }

        public void Stop()
        {
            _checkTimer.Stop();
        }

        public void UpdateJobs(List<BackupJob> jobs)
        {
            _jobs = jobs;
        }

        private void CheckSchedule(object sender, ElapsedEventArgs e)
        {
            var now = DateTime.Now;

            foreach (var job in _jobs.Where(j => j.IsEnabled && !j.IsRunning))
            {
                if (ShouldRun(job, now))
                {
                    BackupTriggered?.Invoke(job);
                }
            }

            _lastCheck = now;
        }

        private bool ShouldRun(BackupJob job, DateTime now)
        {
            if (job.Frequency == ScheduleFrequency.Manual)
                return false;

            if (job.LastRunTime.HasValue)
            {
                switch (job.Frequency)
                {
                    case ScheduleFrequency.Daily:
                        if (job.LastRunTime.Value.Date == now.Date)
                            return false;
                        break;
                    case ScheduleFrequency.Weekly:
                        if ((now - job.LastRunTime.Value).TotalDays < 7)
                            return false;
                        break;
                    case ScheduleFrequency.Monthly:
                        if ((now - job.LastRunTime.Value).TotalDays < 28)
                            return false;
                        break;
                }
            }

            var scheduledDateTime = now.Date + job.ScheduledTime;
            return now >= scheduledDateTime && now < scheduledDateTime.AddMinutes(1);
        }
    }
}
