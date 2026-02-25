using MigradorEml.Model.Data;

namespace MigradorEml.Contracts.Interfaces
{
    public interface IMailTarget
    {
        void Initialize();
        void SaveMail(MailData mail);
        void FinalizeTarget();
    }
}
