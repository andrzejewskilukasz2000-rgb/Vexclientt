using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace VexClient
{
    internal sealed class MinecraftAuthentication
    {
        private readonly HttpClient _http;

        public MinecraftAuthentication()
        {
            _http = new HttpClient();
            _http.Timeout = TimeSpan.FromSeconds(60);
        }

        public async Task<MinecraftSession> AuthenticateAsync(
            string microsoftAccessToken,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(microsoftAccessToken))
            {
                throw new InvalidOperationException(
                    "Brak tokenu Microsoft.");
            }

            string xboxToken =
                await GetXboxTokenAsync(
                    microsoftAccessToken,
                    cancellationToken);

            string xstsToken =
                await GetXstsTokenAsync(
                    xboxToken,
                    cancellationToken);

            string userHash =
                GetUserHash(xstsToken);

            string minecraftToken =
                await GetMinecraftTokenAsync(
                    userHash,
                    xstsToken,
                    cancellationToken);

            MinecraftEntitlements entitlements =
                await GetEntitlementsAsync(
                    minecraftToken,
                    cancellationToken);

            if (!entitlements.HasJava)
            {
                throw new InvalidOperationException(
                    "To konto nie posiada Minecraft Java Edition.");
            }

            MinecraftProfile profile =
                await GetProfileAsync(
                    minecraftToken,
                    cancellationToken);

            return new MinecraftSession
            {
                AccessToken = minecraftToken,
                Username = profile.Name,
                Uuid = profile.Id,
                UserHash = userHash
            };
        }

        private async Task<string> GetXboxTokenAsync(
            string microsoftToken,
            CancellationToken cancellationToken)
        {
            string body = JsonSerializer.Serialize(
                new
                {
                    Properties = new
                    {
                        AuthMethod = "RPS",
                        SiteName = "user.auth.xboxlive.com",
                        RpsTicket = "d=" + microsoftToken
                    },
                    RelyingParty =
                        "http://auth.xboxlive.com",
                    TokenType = "JWT"
                });

            using StringContent content =
                new StringContent(
                    body,
                    Encoding.UTF8,
                    "application/json");

            using HttpResponseMessage response =
                await _http.PostAsync(
                    "https://user.auth.xboxlive.com/user/authenticate",
                    content,
                    cancellationToken);

            string json =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    "Xbox Live odrzucił logowanie: " + json);
            }

            using JsonDocument document =
                JsonDocument.Parse(json);

            return document.RootElement
                .GetProperty("Token")
                .GetString()
                ?? throw new InvalidOperationException(
                    "Xbox Live nie zwrócił tokenu.");
        }

        private async Task<string> GetXstsTokenAsync(
            string xboxToken,
            CancellationToken cancellationToken)
        {
            string body = JsonSerializer.Serialize(
                new
                {
                    Properties = new
                    {
                        SandboxId = "RETAIL",
                        UserTokens = new[]
                        {
                            xboxToken
                        }
                    },
                    RelyingParty =
                        "rp://api.minecraftservices.com/",
                    TokenType = "JWT"
                });

            using StringContent content =
                new StringContent(
                    body,
                    Encoding.UTF8,
                    "application/json");

            using HttpResponseMessage response =
                await _http.PostAsync(
                    "https://xsts.auth.xboxlive.com/xsts/authorize",
                    content,
                    cancellationToken);

            string json =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    "Xbox XSTS odrzucił logowanie: " + json);
            }

            using JsonDocument document =
                JsonDocument.Parse(json);

            return document.RootElement
                .GetProperty("Token")
                .GetString()
                ?? throw new InvalidOperationException(
                    "XSTS nie zwrócił tokenu.");
        }

        private async Task<string> GetMinecraftTokenAsync(
            string userHash,
            string xstsToken,
            CancellationToken cancellationToken)
        {
            string body = JsonSerializer.Serialize(
                new
                {
                    identityToken =
                        "XBL3.0 x=" +
                        userHash +
                        ";" +
                        xstsToken
                });

            using StringContent content =
                new StringContent(
                    body,
                    Encoding.UTF8,
                    "application/json");

            using HttpResponseMessage response =
                await _http.PostAsync(
                    "https://api.minecraftservices.com/authentication/login_with_xbox",
                    content,
                    cancellationToken);

            string json =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    "Minecraft Services odrzucił logowanie: " +
                    json);
            }

            using JsonDocument document =
                JsonDocument.Parse(json);

            return document.RootElement
                .GetProperty("access_token")
                .GetString()
                ?? throw new InvalidOperationException(
                    "Minecraft Services nie zwrócił tokenu.");
        }

        private async Task<MinecraftEntitlements>
            GetEntitlementsAsync(
                string minecraftToken,
                CancellationToken cancellationToken)
        {
            using HttpRequestMessage request =
                new HttpRequestMessage(
                    HttpMethod.Get,
                    "https://api.minecraftservices.com/entitlements/mcstore");

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer",
                    minecraftToken);

            using HttpResponseMessage response =
                await _http.SendAsync(
                    request,
                    cancellationToken);

            string json =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    "Nie można sprawdzić uprawnień Minecrafta.");
            }

            using JsonDocument document =
                JsonDocument.Parse(json);

            bool hasJava = false;

            if (document.RootElement.TryGetProperty(
                "items",
                out JsonElement items))
            {
                foreach (JsonElement item in items.EnumerateArray())
                {
                    string? name = item
                        .GetProperty("name")
                        .GetString();

                    if (name == "game_minecraft")
                        hasJava = true;
                }
            }

            return new MinecraftEntitlements
            {
                HasJava = hasJava
            };
        }

        private async Task<MinecraftProfile> GetProfileAsync(
            string minecraftToken,
            CancellationToken cancellationToken)
        {
            using HttpRequestMessage request =
                new HttpRequestMessage(
                    HttpMethod.Get,
                    "https://api.minecraftservices.com/minecraft/profile");

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer",
                    minecraftToken);

            using HttpResponseMessage response =
                await _http.SendAsync(
                    request,
                    cancellationToken);

            string json =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    "Nie można pobrać profilu Minecraft.");
            }

            using JsonDocument document =
                JsonDocument.Parse(json);

            return new MinecraftProfile
            {
                Id = document.RootElement
                    .GetProperty("id")
                    .GetString() ?? "",

                Name = document.RootElement
                    .GetProperty("name")
                    .GetString() ?? ""
            };
        }

        private static string GetUserHash(string xstsToken)
        {
            throw new InvalidOperationException(
                "Brak identyfikatora użytkownika Xbox. " +
                "Następny krok wymaga aktualizacji modułu logowania.");
        }
    }

    internal sealed class MinecraftSession
    {
        public string AccessToken { get; set; } = "";
        public string Username { get; set; } = "";
        public string Uuid { get; set; } = "";
        public string UserHash { get; set; } = "";
    }

    internal sealed class MinecraftEntitlements
    {
        public bool HasJava { get; set; }
    }

    internal sealed class MinecraftProfile
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
    }
}

