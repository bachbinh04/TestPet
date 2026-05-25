namespace SmartDesktopPet.Services;

public sealed class LocalPetAssistant
{
    private readonly ComputerKnowledgeService _computerKnowledge = new();

    public string Reply(string message, string? imagePath = null)
    {
        string normalized = message.Trim().ToLowerInvariant();

        if (!string.IsNullOrWhiteSpace(imagePath))
        {
            return $"Mình đã nhận ảnh: {imagePath}. Hiện tại mình lưu ngữ cảnh đường dẫn ảnh; bản AI thật sẽ phân tích nội dung ảnh bằng Bedrock sau khi nối backend.";
        }

        if (normalized.Contains("help") || normalized.Contains("trợ giúp") || normalized.Contains("tro giup") || normalized.Contains("hướng dẫn") || normalized.Contains("huong dan"))
        {
            return "Lệnh nhanh: máy/pc, ổ đĩa, ram/process, ảnh/chụp màn hình, cài đặt, di chuyển, ẩn pet, mở notepad, mở máy tính, mở downloads, nhắc tôi 5 phút uống nước.";
        }

        if (normalized.Contains("ổ đĩa") || normalized.Contains("o dia") || normalized.Contains("disk") || normalized.Contains("drive"))
        {
            return _computerKnowledge.GetStorageSummary();
        }

        if (normalized.Contains("ram") || normalized.Contains("memory") || normalized.Contains("process") || normalized.Contains("runtime"))
        {
            return _computerKnowledge.GetRuntimeSummary();
        }

        if (normalized.Contains("máy") || normalized.Contains("may") || normalized.Contains("pc") || normalized.Contains("computer"))
        {
            return _computerKnowledge.GetSummary();
        }

        if (normalized.Contains("screenshot") || normalized.Contains("màn hình") || normalized.Contains("man hinh") || normalized.Contains("ảnh") || normalized.Contains("anh"))
        {
            return "Bạn có thể bấm Chụp màn hình để chụp màn hình, hoặc bấm Ảnh để chọn ảnh bất kỳ trong máy.";
        }

        if (normalized.Contains("setting") || normalized.Contains("cài đặt") || normalized.Contains("cai dat"))
        {
            return "Bạn có thể mở Cài đặt bằng cách chuột phải lên pet rồi chọn Cài đặt.";
        }

        return "Mình đang ở chế độ local trước: trả lời dựa trên thông tin máy tính, trạng thái app và ảnh bạn đính kèm trong chat. Sau này phần này sẽ nối Amazon Bedrock qua backend.";
    }
}
