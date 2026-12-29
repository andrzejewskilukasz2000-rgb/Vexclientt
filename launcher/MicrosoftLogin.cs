using System;
using System.Diagnostics;
using System.IO;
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
        private readonly string _clientId;
        private const string RedirectUri =
            "https://login.microsoftonline.com/common/oauth2/nativeclient";

        public MicrosoftLogin(string clientId)
        {
            _clientId = clientId;
        }

        public async Task<string> LoginAsync(
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_clientId))
                throw new InvalidOperationException(
                    "Brak Client ID Microsoft.");

            string state = Guid.NewGuid().ToString("N");

            string authorizeUrl =
                "https://login.microsoftonline.com/consumers/oauth2/v2.0/authorize" +
                "?client_id=" + Uri.EscapeDataString(_clientId) +
                "&response_type=code" +
                "&redirect_uri=" + Uri.EscapeDataString(RedirectUri) +
                "&response_mode=query" +
                "&scope=" + Uri.EscapeDataString(
                    "openid profile offline_access XboxLive.signin") +
                "&state=" + Uri.EscapeDataString(state);

            Process.Start(new ProcessStartInfo
            {
                FileName = authorizeUrl,
                UseShellExecute = true
            });

            using HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:51234/");
            listener.Start();

            HttpListenerContext context =
                await listener.GetContextAsync();

            string? error =
                context.Request.QueryString["error"];

            if (!string.IsNullOrWhiteSpace(error))
                throw new InvalidOperationException(
                    "Logowanie Microsoft anulowane: " + error);

            string? returnedState =
                context.Request.QueryString["state"];

            if (returnedState != state)
                throw new InvalidOperationException(
                    "Nieprawidłowa odpowiedź logowania.");

            string? code =
                context.Request.QueryString["code"];

            if (string.IsNullOrWhiteSpace(code))
                throw new InvalidOperationException(
                    "Microsoft nie zwrócił kodu logowania.");

            byte[] responseBytes = Encoding.UTF8.GetBytes(
                "Logowanie zakończone. Możesz zamknąć tę kartę.");

            context.Response.ContentType = "text/plain; charset=utf-8";
            context.Response.ContentLength64 = responseBytes.Length;

            await context.Response.OutputStream.WriteAsync(
                responseBytes,
                cancellationToken);

            context.Response.Close();

            using HttpClient http = new HttpClient();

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
                            "openid profile offline_access XboxLive.signin")
                    });

            using HttpResponseMessage tokenResponse =
                await http.PostAsync(
                    "https://login.microsoftonline.com/consumers/oauth2/v2.0/token",
                    form,
                    cancellationToken);

            string tokenJson =
                await tokenResponse.Content.ReadAsStringAsync(
                    cancellationToken);

            if (!tokenResponse.IsSuccessStatusCode)
                throw new InvalidOperationException(
                    "Microsoft odrzucił logowanie: " + tokenJson);

            using JsonDocument document =
                JsonDocument.Parse(tokenJson);

            if (!document.RootElement.TryGetProperty(
                "access_token",
                out JsonElement token))
            {
                throw new InvalidOperationException(
                    "Brak tokenu Microsoft.");
            }

            return token.GetString()
                ?? throw new InvalidOperationException(
                    "Token Microsoft jest pusty.");
        }
    }
}
