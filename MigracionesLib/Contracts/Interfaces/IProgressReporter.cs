namespace MigradorEml.Contracts.Interfaces
{
    public interface IProgressReporter
    {
        void Start(int total);
        void Report(int processed);
        void Finish();
    }
}
