using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using SmartDesktopPet.Services;

namespace SmartDesktopPet;

public partial class ChatWindow : Window
{
    private readonly LocalPetAssistant _assistant = new();
    private readonly ComputerActionService _computerActions = new();
    private readonly ScreenshotService _screenshotService = new();
    private readonly List<DispatcherTimer> _reminders = [];
    private readonly Action _openSettings;
    private readonly Action _hidePet;
    private readonly Action _movePet;
    private string? _attachedImagePath;

    public ChatWindow(Action openSettings, Action hidePet, Action movePet)
    {
        InitializeComponent();
        _openSettings = openSettings;
        _hidePet = hidePet;
        _movePet = movePet;
        AddMessage("Pet", "Xin chào. Bạn có thể chat, gửi ảnh, điều khiển pet, mở app trên máy, hoặc nhờ mình nhắc việc.");
    }

    private void SendButton_Click(object sender, RoutedEventArgs e)
    {
        SendMessage();
    }

    private void MessageTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.Enter)
        {
            SendMessage();
            e.Handled = true;
        }
    }

    private void ImageButton_Click(object sender, RoutedEventArgs e)
    {
        Microsoft.Win32.OpenFileDialog dialog = new()
        {
            Title = "Chọn ảnh",
            Filter = "Tệp ảnh|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.webp|Tất cả tệp|*.*"
        };

        if (dialog.ShowDialog(this) == true)
        {
            AttachImage(dialog.FileName);
            AddMessage("Hệ thống", $"Đã đính kèm ảnh: {dialog.FileName}");
        }
    }

    private void ScreenshotButton_Click(object sender, RoutedEventArgs e)
    {
        string filePath = _screenshotService.CapturePrimaryScreenToTempFile();
        AttachImage(filePath);
        AddMessage("Hệ thống", $"Đã chụp màn hình và đính kèm: {filePath}");
    }

    private void SendMessage()
    {
        string message = MessageTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(message) && string.IsNullOrWhiteSpace(_attachedImagePath))
        {
            return;
        }

        MessageTextBox.Clear();

        if (!string.IsNullOrWhiteSpace(_attachedImagePath))
        {
            AddImageMessage("Bạn", _attachedImagePath, string.IsNullOrWhiteSpace(message) ? "Đã gửi một ảnh." : message);
        }
        else
        {
            AddMessage("Bạn", message);
        }

        if (string.IsNullOrWhiteSpace(_attachedImagePath) && TryRunLocalCommand(message))
        {
            ClearAttachment();
            return;
        }

        AddMessage("Pet", _assistant.Reply(message, _attachedImagePath));
        ClearAttachment();
    }

    private bool TryRunLocalCommand(string message)
    {
        string normalized = message.Trim().ToLowerInvariant();

        if (normalized.Contains("mở cài đặt") || normalized.Contains("mo cai dat") || normalized == "cài đặt" || normalized == "setting")
        {
            _openSettings();
            AddMessage("Pet", "Mình đã mở cửa sổ cài đặt.");
            return true;
        }

        if (normalized.Contains("ẩn pet") || normalized.Contains("an pet") || normalized.Contains("hide pet"))
        {
            _hidePet();
            AddMessage("Pet", "Mình đã ẩn xuống khay hệ thống.");
            return true;
        }

        if (normalized.Contains("di chuyển") || normalized.Contains("di chuyen") || normalized.Contains("move"))
        {
            _movePet();
            AddMessage("Pet", "Mình đang di chuyển ngay.");
            return true;
        }

        if (TryScheduleReminder(message))
        {
            return true;
        }

        if (_computerActions.TryRun(message, out string actionResponse))
        {
            AddMessage("Pet", actionResponse);
            return true;
        }

        return false;
    }

    private bool TryScheduleReminder(string message)
    {
        string normalized = message.Trim().ToLowerInvariant();
        if (!normalized.StartsWith("nhắc tôi ") && !normalized.StartsWith("nhac toi "))
        {
            return false;
        }

        string[] parts = message.Split(' ', 5, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 4 || !int.TryParse(parts[2], out int amount))
        {
            AddMessage("Pet", "Bạn có thể nói: nhắc tôi 5 phút uống nước, hoặc nhắc tôi 10 giây kiểm tra app.");
            return true;
        }

        string unit = parts[3].ToLowerInvariant();
        string reminderText = parts.Length >= 5 ? parts[4] : "đến giờ rồi.";
        TimeSpan delay = unit.Contains("giây") || unit.Contains("giay") || unit.Contains("second")
            ? TimeSpan.FromSeconds(amount)
            : TimeSpan.FromMinutes(amount);

        DispatcherTimer timer = new()
        {
            Interval = delay
        };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            _reminders.Remove(timer);
            AddMessage("Pet", $"Nhắc bạn: {reminderText}");
            Activate();
        };

        _reminders.Add(timer);
        timer.Start();
        AddMessage("Pet", $"Mình sẽ nhắc bạn sau {amount} {unit}: {reminderText}");
        return true;
    }

    private void AttachImage(string filePath)
    {
        _attachedImagePath = filePath;
        AttachmentPreview.Source = LoadBitmap(filePath);
        AttachmentPreview.Visibility = Visibility.Visible;
    }

    private void ClearAttachment()
    {
        _attachedImagePath = null;
        AttachmentPreview.Source = null;
        AttachmentPreview.Visibility = Visibility.Collapsed;
    }

    private void AddMessage(string sender, string message)
    {
        Border bubble = new()
        {
            Background = sender == "Bạn" ? System.Windows.Media.Brushes.AliceBlue : System.Windows.Media.Brushes.WhiteSmoke,
            BorderBrush = System.Windows.Media.Brushes.LightGray,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(8),
            Margin = new Thickness(0, 0, 0, 8),
            Child = new TextBlock
            {
                Text = $"{sender}: {message}",
                TextWrapping = TextWrapping.Wrap
            }
        };

        MessagesPanel.Children.Add(bubble);
    }

    private void AddImageMessage(string sender, string filePath, string caption)
    {
        StackPanel panel = new();
        panel.Children.Add(new TextBlock
        {
            Text = $"{sender}: {caption}",
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 6)
        });
        panel.Children.Add(new System.Windows.Controls.Image
        {
            Source = LoadBitmap(filePath),
            Height = 140,
            Stretch = System.Windows.Media.Stretch.Uniform,
            HorizontalAlignment = System.Windows.HorizontalAlignment.Left
        });

        Border bubble = new()
        {
            Background = System.Windows.Media.Brushes.AliceBlue,
            BorderBrush = System.Windows.Media.Brushes.LightGray,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(8),
            Margin = new Thickness(0, 0, 0, 8),
            Child = panel
        };

        MessagesPanel.Children.Add(bubble);
    }

    private static BitmapImage LoadBitmap(string filePath)
    {
        BitmapImage image = new();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.UriSource = new Uri(filePath);
        image.EndInit();
        image.Freeze();
        return image;
    }
}
