using System.Collections.Generic;
using MigradorEml.Model;

namespace MigradorEml.Contracts.Interfaces
{
    public interface IMailSource
    {
        IEnumerable<string> GetMails();
    }
}
