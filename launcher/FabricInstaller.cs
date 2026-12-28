using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace VexClient
{
    internal sealed class FabricInstaller
    {
        private readonly HttpClient _client;

        public FabricInstaller()
        {
            _client = new HttpClient();
            _client.Timeout = TimeSpan.FromSeconds(60);
            _client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "VexClient/1.0");
        }

        public async Task<bool> IsInstalledAsync(
            string minecraftVersion,
            string gameDirectory,
            CancellationToken cancellationToken = default)
        {
            string versionDirectory =
                Path.Combine(
                    gameDirectory,
                    "versions",
                    "fabric-loader-" +
                    minecraftVersion);

            string profileFile =
                Path.Combine(
                    versionDirectory,
                    "fabric-loader-" +
                    minecraftVersion +
                    ".json");

            if (!File.Exists(profileFile))
                return false;

            string json =
                await File.ReadAllTextAsync(
                    profileFile,
                    cancellationToken);

            return json.Contains(
                minecraftVersion,
                StringComparison.OrdinalIgnoreCase);
        }

        public async Task InstallAsync(
            string minecraftVersion,
            string gameDirectory,
            CancellationToken cancellationToken = default)
        {
            Directory.CreateDirectory(gameDirectory);
            Directory.CreateDirectory(
                Path.Combine(gameDirectory, "versions"));

            string loaderVersion =
                await GetLoaderVersionAsync(
                    minecraftVersion,
                    cancellationToken);

            string versionName =
                "fabric-loader-" +
                loaderVersion +
                "-" +
                minecraftVersion;

            string versionDirectory =
                Path.Combine(
                    gameDirectory,
                    "versions",
                    versionName);

            Directory.CreateDirectory(versionDirectory);

            string profileUrl =
                "https://meta.fabricmc.net/v2/versions/loader/" +
                Uri.EscapeDataString(minecraftVersion) +
                "/" +
                Uri.EscapeDataString(loaderVersion) +
                "/profile/json";

            using HttpResponseMessage response =
                await _client.GetAsync(
                    profileUrl,
                    cancellationToken);

            response.EnsureSuccessStatusCode();

            string profile =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            string profileFile =
                Path.Combine(
                    versionDirectory,
                    versionName + ".json");

            await File.WriteAllTextAsync(
                profileFile,
                profile,
                cancellationToken);

            Directory.CreateDirectory(
                Path.Combine(gameDirectory, "mods"));
        }

        private async Task<string> GetLoaderVersionAsync(
            string minecraftVersion,
            CancellationToken cancellationToken)
        {
            string url =
                "https://meta.fabricmc.net/v2/versions/loader/" +
                Uri.EscapeDataString(minecraftVersion);

            using HttpResponseMessage response =
                await _client.GetAsync(
                    url,
                    cancellationToken);

            response.EnsureSuccessStatusCode();

            await using Stream stream =
                await response.Content.ReadAsStreamAsync(
                    cancellationToken);

            JsonDocument document =
                await JsonDocument.ParseAsync(
                    stream,
                    cancellationToken: cancellationToken);

            foreach (JsonElement item in document.RootElement.EnumerateArray())
            {
                if (item.TryGetProperty(
                    "loader",
                    out JsonElement loader) &&
                    loader.TryGetProperty(
                        "version",
                        out JsonElement version))
                {
                    return version.GetString()
                        ?? throw new InvalidOperationException(
                            "Fabric nie zwrócił numeru wersji.");
                }
            }

            throw new InvalidOperationException(
                "Fabric nie obsługuje wersji Minecrafta " +
                minecraftVersion +
                ".");
        }
    }
}
