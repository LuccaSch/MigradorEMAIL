using System;

namespace MigradorEml.Contracts.Interfaces
{
    public interface ITempStorage : IDisposable
    {
        string BasePath { get; }
        string CreateFile(string fileName);
        void Cleanup();
    }
}
