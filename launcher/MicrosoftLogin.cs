using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace VexClient
{
    internal sealed class MicrosoftLogin
    {
        private const string RedirectUri =
            "http://localhost:51234/";

        private readonly string _clientId;

        public MicrosoftLogin(string clientId)
        {
            _clientId = clientId;
        }

        public async Task<MicrosoftLoginResult> LoginAsync(
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_clientId))
            {
                throw new InvalidOperationException(
                    "Brak Client ID Microsoft.");
            }

            string state = Guid.NewGuid().ToString("N");

            string authorizeUrl =
                "https://login.microsoftonline.com/consumers/oauth2/v2.0/authorize" +
                "?client_id=" +
                Uri.EscapeDataString(_clientId) +
                "&response_type=code" +
                "&redirect_uri=" +
                Uri.EscapeDataString(RedirectUri) +
                "&response_mode=query" +
                "&scope=" +
                Uri.EscapeDataString(
                    "openid profile offline_access User.Read") +
                "&state=" +
                Uri.EscapeDataString(state);

            using HttpListener listener = new HttpListener();
            listener.Prefixes.Add(RedirectUri);
            listener.Start();

            Process.Start(new ProcessStartInfo
            {
                FileName = authorizeUrl,
                UseShellExecute = true
            });

            HttpListenerContext context =
                await listener.GetContextAsync();

            string? returnedState =
                context.Request.QueryString["state"];

            string? error =
                context.Request.QueryString["error"];

            string responseText;

            if (!string.IsNullOrWhiteSpace(error))
            {
                responseText =
                    "Logowanie anulowano. Możesz zamknąć tę kartę.";
            }
            else
            {
                responseText =
                    "Logowanie zakończone. Możesz zamknąć tę kartę.";
            }

            byte[] responseBytes =
                Encoding.UTF8.GetBytes(responseText);

            context.Response.ContentType =
                "text/plain; charset=utf-8";
            context.Response.ContentLength64 =
                responseBytes.Length;

            await context.Response.OutputStream.WriteAsync(
                responseBytes,
                cancellationToken);

            context.Response.Close();
            listener.Stop();

            if (!string.IsNullOrWhiteSpace(error))
            {
                throw new InvalidOperationException(
                    "Logowanie Microsoft anulowane: " + error);
            }

            if (!string.Equals(
                returnedState,
                state,
                StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Nieprawidłowa odpowiedź logowania.");
            }

            string? code =
                context.Request.QueryString["code"];

            if (string.IsNullOrWhiteSpace(code))
            {
                throw new InvalidOperationException(
                    "Microsoft nie zwrócił kodu logowania.");
            }

            using HttpClient client = new HttpClient();

            FormUrlEncodedContent form =
                new FormUrlEncodedContent(
                    new[]
                    {
                        new KeyValuePair<string, string>(
                            "client_id",
                            _clientId),

                        new KeyValuePair<string, string>(
                            "grant_type",
                            "authorization_code"),

                        new KeyValuePair<string, string>(
                            "code",
                            code),

                        new KeyValuePair<string, string>(
                            "redirect_uri",
                            RedirectUri),

                        new KeyValuePair<string, string>(
                            "scope",
                            "openid profile offline_access User.Read")
                    });

            using HttpResponseMessage response =
                await client.PostAsync(
                    "https://login.microsoftonline.com/consumers/oauth2/v2.0/token",
                    form,
                    cancellationToken);

            string json =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    "Microsoft odrzucił logowanie: " + json);
            }

            using JsonDocument document =
                JsonDocument.Parse(json);

            string accessToken =
                document.RootElement
                    .GetProperty("access_token")
                    .GetString()
                ?? throw new InvalidOperationException(
                    "Microsoft nie zwrócił tokenu.");

            string? refreshToken = null;

            if (document.RootElement.TryGetProperty(
                "refresh_token",
                out JsonElement refreshElement))
            {
                refreshToken = refreshElement.GetString();
            }

            return new MicrosoftLoginResult
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }
    }

    internal sealed class MicrosoftLoginResult
    {
        public string AccessToken { get; set; } = "";

        public string? RefreshToken { get; set; }
    }
}
