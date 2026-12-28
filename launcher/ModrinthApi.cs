using System.Text.Json;
using System.Text.Json.Serialization;

namespace VexClient;

internal sealed class ModrinthApi
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _options;

    public ModrinthApi()
    {
        _client = new HttpClient();
        _client.BaseAddress = new Uri("https://api.modrinth.com/v2/");
        _client.Timeout = TimeSpan.FromSeconds(60);

        _options = new JsonSerializerOptions();
        _options.PropertyNameCaseInsensitive = true;
    }

    public async Task<IReadOnlyList<ModrinthProject>> SearchAsync(
        string query,
        string gameVersion,
        CancellationToken cancellationToken = default)
    {
        string encodedQuery =
            Uri.EscapeDataString(query.Trim());

        string url =
            "search?query=" +
            encodedQuery +
            "&limit=30";

        using HttpResponseMessage response =
            await _client.GetAsync(url, cancellationToken);

        response.EnsureSuccessStatusCode();

        await using Stream stream =
            await response.Content.ReadAsStreamAsync(
                cancellationToken);

        ModrinthSearchResponse? result =
            await JsonSerializer.DeserializeAsync<
                ModrinthSearchResponse>(
                stream,
                _options,
                cancellationToken);

        if (result == null || result.Hits == null)
            return new List<ModrinthProject>();

        return result.Hits;
    }

    public async Task<string> DownloadLatestAsync(
        string projectId,
        string gameVersion,
        string loader,
        string destinationDirectory,
        CancellationToken cancellationToken = default)
    {
        string projectUrl =
            "project/" +
            Uri.EscapeDataString(projectId) +
            "/version";

        using HttpResponseMessage response =
            await _client.GetAsync(
                projectUrl,
                cancellationToken);

        response.EnsureSuccessStatusCode();

        await using Stream stream =
            await response.Content.ReadAsStreamAsync(
                cancellationToken);

        List<ModrinthVersion>? versions =
            await JsonSerializer.DeserializeAsync<
                List<ModrinthVersion>>(
                stream,
                _options,
                cancellationToken);

        if (versions == null)
            versions = new List<ModrinthVersion>();

        ModrinthVersion? selectedVersion = versions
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

        if (selectedVersion == null)
        {
            throw new InvalidOperationException(
                "Nie znaleziono moda dla wybranej wersji gry.");
        }

        ModrinthFile? selectedFile =
            selectedVersion.Files.FirstOrDefault(
                file => file.Primary);

        if (selectedFile == null)
            selectedFile = selectedVersion.Files.FirstOrDefault();

        if (selectedFile == null ||
            string.IsNullOrWhiteSpace(selectedFile.Url))
        {
            throw new InvalidOperationException(
                "Mod nie ma dostępnego pliku.");
        }

        Directory.CreateDirectory(destinationDirectory);

        string fileName =
            Path.GetFileName(selectedFile.Filename);

        string filePath =
            Path.Combine(destinationDirectory, fileName);

        using HttpResponseMessage fileResponse =
            await _client.GetAsync(
                selectedFile.Url,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

        fileResponse.EnsureSuccessStatusCode();

        await using Stream input =
            await fileResponse.Content.ReadAsStreamAsync(
                cancellationToken);

        await using FileStream output =
            File.Create(filePath);

        await input.CopyToAsync(output, cancellationToken);

        return filePath;
    }

    public static void SetEnabled(
        string filePath,
        bool enabled)
    {
        if (enabled &&
            filePath.EndsWith(
                ".jar.disabled",
                StringComparison.OrdinalIgnoreCase))
        {
            string newPath =
                filePath.Substring(
                    0,
                    filePath.Length - ".disabled".Length);

            File.Move(filePath, newPath, true);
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
    public List<ModrinthProject> Hits { get; set; } =
        new List<ModrinthProject>();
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
    public List<string> GameVersions { get; set; } =
        new List<string>();

    [JsonPropertyName("loaders")]
    public List<string> Loaders { get; set; } =
        new List<string>();

    [JsonPropertyName("files")]
    public List<ModrinthFile> Files { get; set; } =
        new List<ModrinthFile>();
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
