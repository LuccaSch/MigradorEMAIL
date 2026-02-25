using System.Collections.Generic;
using System.IO;
using MigradorEml.Contracts.Interfaces;

namespace MigradorEml.Adapters.Sources
{
    public class EmlMailSource : IMailSource
    {
        private readonly string _directory;
        private readonly bool _recursive;

        public EmlMailSource(string directory, bool recursive = false)
        {
            _directory = directory;
            _recursive = recursive;
        }

        public IEnumerable<string> GetMails()
        {
            if (!Directory.Exists(_directory))
                throw new DirectoryNotFoundException(
                    $"El directorio no existe: {_directory}");

            SearchOption option = _recursive
                ? SearchOption.AllDirectories
                : SearchOption.TopDirectoryOnly;

            foreach (string file in Directory.EnumerateFiles(_directory, "*.eml", option))
            {
                yield return file;
            }
        }
    }
}
