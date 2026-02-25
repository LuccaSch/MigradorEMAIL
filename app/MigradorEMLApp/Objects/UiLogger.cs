using MigradorEml.Contracts.Interfaces;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace MigradorEMLApp.Objects
{
    public class UiLogger : ILogger
    {
        private readonly object _lock = new object();
        private int _errorCount;

        public string LogPath { get; private set; }

        public int ErrorCount
        {
            get { return _errorCount; }
        }

        public event EventHandler<int> ErrorCountChanged;

        public UiLogger()
        {
        }

        public void NewLog(string directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
                throw new ArgumentException("El directorio no puede ser nulo o vacío.", nameof(directoryPath));

            if (!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);

            LogPath = Path.Combine(directoryPath, "migracionLog.log");

            lock (_lock)
            {
                File.WriteAllText(LogPath, string.Empty);
                Interlocked.Exchange(ref _errorCount, 0);
            }

            OnErrorCountChanged(0);
        }

        public void Info(string message)
        {
            Write("INFO", message);
        }

        public void Warning(string message)
        {
            Write("WARNING", message);
        }

        public void Error(string message)
        {
            int newCount = Interlocked.Increment(ref _errorCount);
            Write("ERROR", message);
            OnErrorCountChanged(newCount);
        }

        public void Error(string message, Exception ex)
        {
            int newCount = Interlocked.Increment(ref _errorCount);
            Write("ERROR", string.Format("{0} - {1}", message, ex));
            OnErrorCountChanged(newCount);
        }

        private void Write(string type, string message)
        {
            if (string.IsNullOrEmpty(LogPath))
                return;

            string line = string.Format(
                "{0:yyyy-MM-dd HH:mm:ss} [{1}] {2}",
                DateTime.Now,
                type,
                message);

            lock (_lock)
            {
                File.AppendAllText(LogPath, line + Environment.NewLine);
            }
        }

        protected virtual void OnErrorCountChanged(int count)
        {
            var handler = ErrorCountChanged;
            if (handler != null)
                handler(this, count);
        }

        public void OpenLog()
        {
            if (!string.IsNullOrEmpty(LogPath) && File.Exists(LogPath))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = LogPath,
                    UseShellExecute = true
                });
            }
        }

        public void CleanLog()
        {
            if (string.IsNullOrEmpty(LogPath))
                return;

            lock (_lock)
            {
                File.WriteAllText(LogPath, string.Empty);
                Interlocked.Exchange(ref _errorCount, 0);
            }

            OnErrorCountChanged(0);
        }
    }
}
