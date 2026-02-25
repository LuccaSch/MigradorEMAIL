using System;
using System.IO;
using MigradorEml.Contracts.Interfaces;

namespace MigradorEml.Infrastructure
{
    public class FileSystemTempStorage : ITempStorage
    {
        public string BasePath { get; }

        public FileSystemTempStorage()
        {
            BasePath = Path.Combine(
                Path.GetTempPath(),
                ".MigradorEml");

            Directory.CreateDirectory(BasePath);
        }

        public string CreateFile(string fileName)
        {
            return Path.Combine(BasePath, fileName);
        }

        public void Cleanup()
        {
            if (!Directory.Exists(BasePath))
                return;

            try
            {
                Directory.Delete(BasePath, recursive: true);
            }
            catch
            {
                // Outlook puede seguir usando handles
            }
        }

        public void Dispose()
        {
            Cleanup();
        }
    }
}
