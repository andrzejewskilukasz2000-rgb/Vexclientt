using System.Net.Http.Headers;
using System.Text.Json;

namespace VexClient;

internal sealed class ModrinthApi
{
    private readonly HttpClient _http;

    public ModrinthApi()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri("https://api.modrinth.com/v2/"),
            Timeout = TimeSpan.FromSeconds(30)
        };

        _http.DefaultRequestHeaders.UserAgent.ParseAdd(
            "VexClient/1.0 contact@example.com");
    }

    public async Task<IReadOnlyList<ModrinthProject>> SearchAsync(
        string query,
        string version,
        CancellationToken cancellationToken = default)
    {
        var encodedQuery = Uri.EscapeDataString(query.Trim());

        var facets = Uri.EscapeDataString(
            $"[[\"project_type:mod\"],[\"versions:{version}\"],[\"categories:fabric\"]]");

        var url =
            $"search?query={encodedQuery}" +
            $"&facets={facets}" +
            "&limit=20";

        using var response = await _http.GetAsync(
            url,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var stream =
            await response.Content.ReadAsStreamAsync(
                cancellationToken);

        var result =
            await JsonSerializer.DeserializeAsync<SearchResponse>(
                stream,
                cancellationToken: cancellationToken);

        return result?.Hits ?? [];
    }

    public async Task<string> DownloadLatestAsync(
        string projectId,
        string version,
        string loader,
        string destinationDirectory,
        CancellationToken cancellationToken = default)
    {
        var url =
            $"project/{Uri.EscapeDataString(projectId)}/version";

        using var response = await _http.GetAsync(
            url,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var stream =
            await response.Content.ReadAsStreamAsync(
                cancellationToken);

        var versions =
            await JsonSerializer.DeserializeAsync<
                List<ModrinthVersion>>(
                stream,
                cancellationToken: cancellationToken) ?? [];

        var selected = versions
            .Where(item => item.GameVersions.Contains(version))
            .Where(item => item.Loaders.Contains(loader))
            .OrderByDescending(item => item.DatePublished)
            .FirstOrDefault();

        if (selected is null || selected.Files.Count == 0)
            throw new InvalidOperationException(
                "Nie znaleziono wersji moda dla wybranej wersji gry.");

        var file = selected.Files
            .FirstOrDefault(item => item.Primary)
            ?? selected.Files[0];

        Directory.CreateDirectory(destinationDirectory);

        var filePath = Path.Combine(
            destinationDirectory,
            Path.GetFileName(file.Filename));

        using var fileResponse = await _http.GetAsync(
            file.Url,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        fileResponse.EnsureSuccessStatusCode();

        await using var input =
            await fileResponse.Content.ReadAsStreamAsync(
                cancellationToken);

        await using var output = File.Create(filePath);

        await input.CopyToAsync(
            output,
            cancellationToken);

        return filePath;
    }

    public static void SetEnabled(string filePath, bool enabled)
    {
        if (enabled && filePath.EndsWith(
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

internal sealed class SearchResponse
{
    public List<ModrinthProject> Hits { get; set; } = [];
}

internal sealed class ModrinthProject
{
    public string ProjectId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string IconUrl { get; set; } = "";
    public int Downloads { get; set; }
}

internal sealed class ModrinthVersion
{
    public string DatePublished { get; set; } = "";
    public List<string> GameVersions { get; set; } = [];
    public List<string> Loaders { get; set; } = [];
    public List<ModrinthFile> Files { get; set; } = [];
}

internal sealed class ModrinthFile
{
    public string Filename { get; set; } = "";
    public string Url { get; set; } = "";
    public bool Primary { get; set; }
}
