using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using SmartDesktopPet.Models;
using SmartDesktopPet.Services;
using Forms = System.Windows.Forms;

namespace SmartDesktopPet;

public partial class MainWindow : Window
{
    private readonly SettingsStore _settingsStore = new();
    private readonly DispatcherTimer _speechTimer = new();
    private readonly DispatcherTimer _hideSpeechTimer = new();
    private readonly Forms.NotifyIcon _notifyIcon;
    private readonly string[] _proactiveMessages =
    [
        "Muốn chat với mình thì double click nhé.",
        "Mình có thể tự di chuyển, chụp màn hình và mở cài đặt.",
        "Chuột phải lên mình để mở Trò chuyện, Cài đặt, Di chuyển ngay hoặc Thoát."
    ];

    private AppSettings _settings;
    private PetMovementController? _movementController;
    private ChatWindow? _chatWindow;
    private int _messageIndex;
    private bool _isExitRequested;

    public MainWindow()
    {
        InitializeComponent();
        _settings = _settingsStore.Load();
        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;

        _speechTimer.Tick += (_, _) => ShowNextProactiveMessage();
        _hideSpeechTimer.Interval = TimeSpan.FromSeconds(6);
        _hideSpeechTimer.Tick += (_, _) =>
        {
            _hideSpeechTimer.Stop();
            SpeechBubble.Visibility = Visibility.Collapsed;
        };

        _notifyIcon = CreateNotifyIcon();
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        ApplySettings();
        Left = SystemParameters.WorkArea.Right - Width - 24;
        Top = SystemParameters.WorkArea.Bottom - Height - 24;

        _movementController = new PetMovementController(this, _settings);
        ConfigureSpeechTimer();
        ShowSpeech("Xin chào, mình là SmartDesktopPet.");
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
        {
            _movementController?.PauseBriefly();
            DragMove();
        }
    }

    private void Window_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        OpenChatWindow();
    }

    private void ChatMenuItem_Click(object sender, RoutedEventArgs e)
    {
        OpenChatWindow();
    }

    private void SettingsMenuItem_Click(object sender, RoutedEventArgs e)
    {
        OpenSettingsWindow();
    }

    private void MoveNowMenuItem_Click(object sender, RoutedEventArgs e)
    {
        MovePetNow();
    }

    private void HidePetMenuItem_Click(object sender, RoutedEventArgs e)
    {
        HidePet();
    }

    private void OpenSettingsWindow()
    {
        SettingsWindow settingsWindow = new(_settings)
        {
            Owner = this
        };

        if (settingsWindow.ShowDialog() == true)
        {
            _settings = settingsWindow.Settings;
            _settingsStore.Save(_settings);
            ApplySettings();
            _movementController?.ApplySettings(_settings);
            ConfigureSpeechTimer();
            ShowSpeech("Đã lưu cài đặt.");
        }
    }

    private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
    {
        ExitApplication();
    }

    private void OpenChatWindow()
    {
        if (_chatWindow is { IsVisible: true })
        {
            _chatWindow.Activate();
            return;
        }

        _chatWindow = new ChatWindow(OpenSettingsWindow, HidePet, MovePetNow)
        {
            Owner = this
        };
        _chatWindow.Closed += (_, _) => _chatWindow = null;
        _chatWindow.Show();
        ShowSpeech("Chat đang mở.");
    }

    private void MovePetNow()
    {
        ShowPet();
        _movementController?.MoveNow();
        ShowSpeech("Mình đi đây.");
    }

    private void ShowPet()
    {
        Show();
        Activate();
        WindowState = WindowState.Normal;
        ShowSpeech("Mình đây.");
    }

    private void HidePet()
    {
        Hide();
        _notifyIcon.ShowBalloonTip(1500, "SmartDesktopPet", "Pet đang chạy trong khay hệ thống.", Forms.ToolTipIcon.Info);
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_isExitRequested)
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            return;
        }

        e.Cancel = true;
        HidePet();
    }

    private Forms.NotifyIcon CreateNotifyIcon()
    {
        Forms.ContextMenuStrip menu = new();
        menu.Items.Add("Hiện pet", null, (_, _) => Dispatcher.Invoke(ShowPet));
        menu.Items.Add("Ẩn pet", null, (_, _) => Dispatcher.Invoke(HidePet));
        menu.Items.Add("Di chuyển ngay", null, (_, _) => Dispatcher.Invoke(MovePetNow));
        menu.Items.Add("Trò chuyện", null, (_, _) => Dispatcher.Invoke(OpenChatWindow));
        menu.Items.Add("Cài đặt", null, (_, _) => Dispatcher.Invoke(OpenSettingsWindow));
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Thoát", null, (_, _) => Dispatcher.Invoke(ExitApplication));

        Forms.NotifyIcon notifyIcon = new()
        {
            Icon = System.Drawing.SystemIcons.Application,
            Text = "SmartDesktopPet",
            Visible = true,
            ContextMenuStrip = menu
        };
        notifyIcon.DoubleClick += (_, _) => Dispatcher.Invoke(ShowPet);
        return notifyIcon;
    }

    private void ExitApplication()
    {
        _isExitRequested = true;
        System.Windows.Application.Current.Shutdown();
    }

    private void ApplySettings()
    {
        Width = _settings.PetSize;
        Height = _settings.PetSize;
        Topmost = _settings.Topmost;
    }

    private void ConfigureSpeechTimer()
    {
        _speechTimer.Stop();
        if (!_settings.ProactiveMessagesEnabled)
        {
            return;
        }

        _speechTimer.Interval = TimeSpan.FromSeconds(Math.Max(8, _settings.ProactiveMessageIntervalSeconds));
        _speechTimer.Start();
    }

    private void ShowNextProactiveMessage()
    {
        string message = _proactiveMessages[_messageIndex % _proactiveMessages.Length];
        _messageIndex++;
        ShowSpeech(message);
    }

    private void ShowSpeech(string message)
    {
        SpeechText.Text = message;
        SpeechBubble.Visibility = Visibility.Visible;
        _hideSpeechTimer.Stop();
        _hideSpeechTimer.Start();
    }
}
