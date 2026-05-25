using System.Net.Http;
using System.Net.Http.Json;

namespace SmartDesktopPet.Services.Cloud;

public sealed class CloudPetApiClient
{
    private readonly HttpClient _httpClient = new();

    public CloudPetApiClient(string apiUrl, string? apiKey = null)
    {
        _httpClient.BaseAddress = new Uri(apiUrl.TrimEnd('/') + "/");

        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            _httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
        }
    }

    public async Task<CloudChatResponse?> ChatAsync(string message, string? imageS3Key = null, CancellationToken cancellationToken = default)
    {
        CloudChatRequest request = new(message, imageS3Key);
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("chat", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CloudChatResponse>(cancellationToken);
    }

    public async Task<CloudUploadResponse?> CreateUploadAsync(string extension, string contentType, CancellationToken cancellationToken = default)
    {
        CloudUploadRequest request = new(extension, contentType);
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("uploads", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CloudUploadResponse>(cancellationToken);
    }

    public async Task<Dictionary<string, object>?> GetStateAsync(CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<Dictionary<string, object>>("state", cancellationToken);
    }

    public async Task SaveStateAsync(Dictionary<string, object> state, CancellationToken cancellationToken = default)
    {
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("state", state, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}

public sealed record CloudChatRequest(string Message, string? ImageS3Key);

public sealed record CloudChatResponse(string Reply, string? Model);

public sealed record CloudUploadRequest(string Extension, string ContentType);

public sealed record CloudUploadResponse(string Key, string UploadUrl, int ExpiresInSeconds);
