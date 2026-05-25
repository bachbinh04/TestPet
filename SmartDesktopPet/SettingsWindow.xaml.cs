using System.Windows;
using SmartDesktopPet.Models;

namespace SmartDesktopPet;

public partial class SettingsWindow : Window
{
    public AppSettings Settings { get; private set; }

    public SettingsWindow(AppSettings settings)
    {
        InitializeComponent();
        Settings = new AppSettings
        {
            AutoMoveEnabled = settings.AutoMoveEnabled,
            ProactiveMessagesEnabled = settings.ProactiveMessagesEnabled,
            Topmost = settings.Topmost,
            PetSize = settings.PetSize,
            MovementSeconds = settings.MovementSeconds,
            MoveIntervalSeconds = settings.MoveIntervalSeconds,
            ProactiveMessageIntervalSeconds = settings.ProactiveMessageIntervalSeconds
        };

        AutoMoveCheckBox.IsChecked = Settings.AutoMoveEnabled;
        ProactiveMessagesCheckBox.IsChecked = Settings.ProactiveMessagesEnabled;
        TopmostCheckBox.IsChecked = Settings.Topmost;
        PetSizeSlider.Value = Settings.PetSize;
        MovementSecondsSlider.Value = Settings.MovementSeconds;
        MoveIntervalSlider.Value = Settings.MoveIntervalSeconds;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        Settings.AutoMoveEnabled = AutoMoveCheckBox.IsChecked == true;
        Settings.ProactiveMessagesEnabled = ProactiveMessagesCheckBox.IsChecked == true;
        Settings.Topmost = TopmostCheckBox.IsChecked == true;
        Settings.PetSize = Math.Round(PetSizeSlider.Value);
        Settings.MovementSeconds = Math.Round(MovementSecondsSlider.Value, 1);
        Settings.MoveIntervalSeconds = (int)Math.Round(MoveIntervalSlider.Value);

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
