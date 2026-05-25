using System.Diagnostics;
using System.IO;

namespace SmartDesktopPet.Services;

public sealed class ComputerActionService
{
    public bool TryRun(string message, out string response)
    {
        string normalized = message.Trim().ToLowerInvariant();

        if (ContainsAny(normalized, "mở notepad", "mo notepad", "notepad"))
        {
            Start("notepad.exe");
            response = "Mình đã mở Notepad.";
            return true;
        }

        if (ContainsAny(normalized, "mở máy tính", "mo may tinh", "calculator", "calc"))
        {
            Start("calc.exe");
            response = "Mình đã mở Calculator.";
            return true;
        }

        if (ContainsAny(normalized, "mở paint", "mo paint", "mspaint"))
        {
            Start("mspaint.exe");
            response = "Mình đã mở Paint.";
            return true;
        }

        if (ContainsAny(normalized, "mở explorer", "mo explorer", "file explorer"))
        {
            Start("explorer.exe");
            response = "Mình đã mở File Explorer.";
            return true;
        }

        if (ContainsAny(normalized, "mở downloads", "mo downloads", "thư mục tải xuống", "thu muc tai xuong"))
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            Start(path);
            response = "Mình đã mở thư mục Downloads.";
            return true;
        }

        if (ContainsAny(normalized, "mở documents", "mo documents", "thư mục tài liệu", "thu muc tai lieu"))
        {
            Start(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
            response = "Mình đã mở thư mục Documents.";
            return true;
        }

        if (ContainsAny(normalized, "mở cài đặt windows", "mo cai dat windows", "windows settings"))
        {
            Start("ms-settings:");
            response = "Mình đã mở Windows Settings.";
            return true;
        }

        if (ContainsAny(normalized, "mở google", "mo google"))
        {
            Start("https://www.google.com");
            response = "Mình đã mở Google.";
            return true;
        }

        response = string.Empty;
        return false;
    }

    private static bool ContainsAny(string value, params string[] tokens)
    {
        return tokens.Any(value.Contains);
    }

    private static void Start(string target)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = target,
            UseShellExecute = true
        });
    }
}
