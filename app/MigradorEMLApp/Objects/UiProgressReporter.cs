using MigradorEml.Contracts.Interfaces;
using System.Windows.Forms;

public class UiProgressReporter : IProgressReporter
{
    private readonly ProgressBar _progressBar;

    public UiProgressReporter(ProgressBar progressBar)
    {
        _progressBar = progressBar;
    }

    public void Start(int total)
    {
        _progressBar.Invoke(new MethodInvoker(() =>
        {
            _progressBar.Minimum = 0;
            _progressBar.Maximum = total;
            _progressBar.Value = 0;
        }));
    }

    public void Report(int processed)
    {
        _progressBar.Invoke(new MethodInvoker(() =>
        {
            if (processed <= _progressBar.Maximum)
                _progressBar.Value = processed;
        }));
    }

    public void Finish()
    {
        _progressBar.Invoke(new MethodInvoker(() =>
        {
            _progressBar.Value = _progressBar.Maximum;
        }));
    }
}
