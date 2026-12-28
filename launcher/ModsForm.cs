using System.Text.Json;
using System.Text.Json.Serialization;

namespace VexClient;

internal sealed class ModrinthApi
{
    private readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("https://api.modrinth.com/v2/"),
        Timeout = TimeSpan.FromSeconds(60)
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ModrinthApi()
    {
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "VexClient/1.0");
    }

    public async Task<IReadOnlyList<ModrinthProject>> SearchAsync(
        string query,
        string gameVersion,
        CancellationToken cancellationToken = default)
    {
        var encodedQuery = Uri.EscapeDataString(query.Trim());
        var facets = Uri.EscapeDataString(
            $"[[\"project_type:mod\"],[\"versions:{gameVersion}\"],[\"categories:fabric\"]]");

        var requestUrl =
            $"search?query={encodedQuery}&facets={facets}&limit=30";

        using var response = await _httpClient.GetAsync(
            requestUrl,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var stream =
            await response.Content.ReadAsStreamAsync(cancellationToken);

        var result =
            await JsonSerializer.DeserializeAsync<ModrinthSearchResponse>(
                stream,
                JsonOptions,
                cancellationToken);

        return result?.Hits ?? [];
    }

    public async Task<string> DownloadLatestAsync(
        string projectId,
        string gameVersion,
        string loader,
        string destinationDirectory,
        CancellationToken cancellationToken = default)
    {
        var requestUrl =
            $"project/{Uri.EscapeDataString(projectId)}/version";

        using var response = await _httpClient.GetAsync(
            requestUrl,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var stream =
            await response.Content.ReadAsStreamAsync(cancellationToken);

        var versions =
            await JsonSerializer.DeserializeAsync<List<ModrinthVersion>>(
                stream,
                JsonOptions,
                cancellationToken) ?? [];

        var selectedVersion = versions
            .Where(version =>
                version.GameVersions.Contains(
                    gameVersion,
                    StringComparer.OrdinalIgnoreCase))
            .Where(version =>
                version.Loaders.Contains(
                    loader,
                    StringComparer.OrdinalIgnoreCase))
            .OrderByDescending(version => version.DatePublished)
            .FirstOrDefault();

        if (selectedVersion is null)
        {
            throw new InvalidOperationException(
                "Nie znaleziono wersji moda dla wybranej wersji Minecrafta.");
        }

        var file = selectedVersion.Files
            .FirstOrDefault(item => item.Primary)
            ?? selectedVersion.Files.FirstOrDefault();

        if (file is null || string.IsNullOrWhiteSpace(file.Url))
        {
            throw new InvalidOperationException(
                "Wybrany mod nie ma dostępnego pliku do pobrania.");
        }

        Directory.CreateDirectory(destinationDirectory);

        var safeFileName = Path.GetFileName(file.Filename);
        var filePath = Path.Combine(
            destinationDirectory,
            safeFileName);

        using var fileResponse = await _httpClient.GetAsync(
            file.Url,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        fileResponse.EnsureSuccessStatusCode();

        await using var input =
            await fileResponse.Content.ReadAsStreamAsync(cancellationToken);

        await using var output = File.Create(filePath);
        await input.CopyToAsync(output, cancellationToken);

        return filePath;
    }

    public static void SetEnabled(string filePath, bool enabled)
    {
        if (enabled &&
            filePath.EndsWith(
                ".jar.disabled",
                StringComparison.OrdinalIgnoreCase))
        {
            File.Move(
                filePath,
                filePath[..^".disabled".Length],
                true);

            return;
        }

        if (!enabled &&
            filePath.EndsWith(
                ".jar",
                StringComparison.OrdinalIgnoreCase))
        {
            File.Move(
                filePath,
                filePath + ".disabled",
                true);
        }
    }
}

internal sealed class ModrinthSearchResponse
{
    [JsonPropertyName("hits")]
    public List<ModrinthProject> Hits { get; set; } = [];
}

internal sealed class ModrinthProject
{
    [JsonPropertyName("project_id")]
    public string ProjectId { get; set; } = "";

    [JsonPropertyName("title")]
    public string Title { get; set; } = "";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    [JsonPropertyName("downloads")]
    public int Downloads { get; set; }
}

internal sealed class ModrinthVersion
{
    [JsonPropertyName("date_published")]
    public DateTime DatePublished { get; set; }

    [JsonPropertyName("game_versions")]
    public List<string> GameVersions { get; set; } = [];

    [JsonPropertyName("loaders")]
    public List<string> Loaders { get; set; } = [];

    [JsonPropertyName("files")]
    public List<ModrinthFile> Files { get; set; } = [];
}

internal sealed class ModrinthFile
{
    [JsonPropertyName("filename")]
    public string Filename { get; set; } = "";

    [JsonPropertyName("url")]
    public string Url { get; set; } = "";

    [JsonPropertyName("primary")]
    public bool Primary { get; set; }
}
