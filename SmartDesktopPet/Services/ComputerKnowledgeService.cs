using System.Diagnostics;
using System.IO;

namespace SmartDesktopPet.Services;

public sealed class ComputerKnowledgeService
{
    public string GetSummary()
    {
        return
            $"Máy: {Environment.MachineName}\n" +
            $"Người dùng: {Environment.UserName}\n" +
            $"OS: {Environment.OSVersion}\n" +
            $"Số luồng CPU: {Environment.ProcessorCount}\n" +
            $".NET: {Environment.Version}\n" +
            $"Thư mục app: {AppContext.BaseDirectory}";
    }

    public string GetStorageSummary()
    {
        IEnumerable<string> lines = DriveInfo.GetDrives()
            .Where(drive => drive.IsReady)
            .Select(drive =>
            {
                double freeGb = drive.AvailableFreeSpace / 1024d / 1024d / 1024d;
                double totalGb = drive.TotalSize / 1024d / 1024d / 1024d;
                return $"{drive.Name} còn trống {freeGb:0.0} GB / tổng {totalGb:0.0} GB";
            });

        return "Ổ đĩa:\n" + string.Join('\n', lines);
    }

    public string GetRuntimeSummary()
    {
        using Process current = Process.GetCurrentProcess();
        double memoryMb = current.WorkingSet64 / 1024d / 1024d;
        TimeSpan uptime = DateTime.Now - current.StartTime;

        return
            $"RAM app đang dùng: {memoryMb:0.0} MB\n" +
            $"Thời gian app đã chạy: {uptime:hh\\:mm\\:ss}\n" +
            $"Số tiến trình đang chạy: {Process.GetProcesses().Length}\n" +
            $"Thời gian hiện tại: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
    }
}
