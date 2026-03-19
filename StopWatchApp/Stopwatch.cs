namespace StopWatchApp;

public class Stopwatch
{
    private DateTime? _startTime;
    private DateTime? _stopTime;
    private bool _isRunning;

    // Starts the stopwatch. Throws InvalidOperationException if already running.
    public void Start()
    {
        if (_isRunning)
        {
            throw new InvalidOperationException("Stopwatch already started. Call Stop() before starting again.");
        }

        _startTime = DateTime.Now;
        _stopTime = null;
        _isRunning = true;
    }

    // Stops the stopwatch and records the stop time.
    public void Stop()
    {
        if (!_isRunning)
        {
            throw new InvalidOperationException("Stopwatch is not running. Call Start() first.");
        }

        _stopTime = DateTime.Now;
        _isRunning = false;
    }

    // Gets the duration between Start and Stop as a TimeSpan.
    // Returns TimeSpan.Zero if stopwatch hasn't been stopped yet.
    public TimeSpan GetDuration()
    {
        if (_startTime == null || _stopTime == null)
        {
            return TimeSpan.Zero;
        }

        return _stopTime.Value - _startTime.Value;
    }
}
