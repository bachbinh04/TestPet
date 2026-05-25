using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Forms = System.Windows.Forms;

namespace SmartDesktopPet.Services;

public sealed class ScreenshotService
{
    public string CapturePrimaryScreenToTempFile()
    {
        Rectangle bounds = Forms.Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1280, 720);
        using Bitmap bitmap = new(bounds.Width, bounds.Height);
        using Graphics graphics = Graphics.FromImage(bitmap);

        graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);

        string filePath = Path.Combine(Path.GetTempPath(), $"smart-pet-screenshot-{DateTime.Now:yyyyMMdd-HHmmss}.png");
        bitmap.Save(filePath, ImageFormat.Png);
        return filePath;
    }
}
