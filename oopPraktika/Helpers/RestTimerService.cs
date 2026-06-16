using System.Media;
using System.Windows.Threading;

namespace oopPraktika.Helpers;

public class RestTimerService : IDisposable
{
    private readonly DispatcherTimer _timer;
    private int _secondsLeft;

    public event Action<int>? Tick;
    public event Action? Completed;

    public bool IsRunning => _timer.IsEnabled;
    public int SecondsLeft => _secondsLeft;

    public RestTimerService()
    {
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTick;
    }

    public void Start(int seconds)
    {
        _secondsLeft = seconds;
        Tick?.Invoke(_secondsLeft);
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
        _secondsLeft = 0;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _secondsLeft--;
        Tick?.Invoke(_secondsLeft);

        if (_secondsLeft <= 0)
        {
            _timer.Stop();
            SystemSounds.Beep.Play();
            Completed?.Invoke();
        }
    }

    public void Dispose() => _timer.Stop();
}
