namespace SmartDesktopPet.Services.Cloud;

public sealed class CloudSettings
{
    public bool Enabled { get; set; }
    public string ApiUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string AssetBucketName { get; set; } = string.Empty;
}
