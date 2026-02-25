using MigradorEml.Model.Data;

namespace MigradorEml.Contracts.Interfaces
{
    public interface IMailReader
    {
        MailData Read(string source);
    }
}
