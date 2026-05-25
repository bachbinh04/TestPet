using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using SmartDesktopPet.Models;

namespace SmartDesktopPet.Services;

public sealed class PetMovementController
{
    private readonly Window _window;
    private readonly DispatcherTimer _timer;
    private readonly Random _random = new();
    private AppSettings _settings;
    private bool _isPaused;

    public PetMovementController(Window window, AppSettings settings)
    {
        _window = window;
        _settings = settings;
        _timer = new DispatcherTimer();
        _timer.Tick += (_, _) => MoveRandomly();
        ApplySettings(settings);
    }

    public void ApplySettings(AppSettings settings)
    {
        _settings = settings;
        _timer.Interval = TimeSpan.FromSeconds(Math.Max(2, settings.MoveIntervalSeconds));

        if (settings.AutoMoveEnabled)
        {
            Start();
        }
        else
        {
            Stop();
        }
    }

    public void Start()
    {
        if (!_timer.IsEnabled)
        {
            _timer.Start();
        }
    }

    public void Stop()
    {
        _timer.Stop();
    }

    public void PauseBriefly()
    {
        _isPaused = true;
        _window.Dispatcher.InvokeAsync(async () =>
        {
            await Task.Delay(2500);
            _isPaused = false;
        });
    }

    public void MoveNow()
    {
        MoveRandomly(force: true);
    }

    private void MoveRandomly()
    {
        MoveRandomly(force: false);
    }

    private void MoveRandomly(bool force)
    {
        if (_isPaused || (!_settings.AutoMoveEnabled && !force))
        {
            return;
        }

        Rect workArea = SystemParameters.WorkArea;
        double maxLeft = Math.Max(workArea.Left, workArea.Right - _window.Width);
        double maxTop = Math.Max(workArea.Top, workArea.Bottom - _window.Height);
        double targetLeft = workArea.Left + _random.NextDouble() * (maxLeft - workArea.Left);
        double targetTop = workArea.Top + _random.NextDouble() * (maxTop - workArea.Top);
        TimeSpan duration = TimeSpan.FromSeconds(Math.Clamp(_settings.MovementSeconds, 0.4, 8));

        Animate(Window.LeftProperty, targetLeft, duration);
        Animate(Window.TopProperty, targetTop, duration);
    }

    private void Animate(DependencyProperty property, double value, TimeSpan duration)
    {
        DoubleAnimation animation = new(value, duration)
        {
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
        };

        _window.BeginAnimation(property, animation);
    }
}
