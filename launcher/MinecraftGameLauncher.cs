using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace VexClient
{
    internal sealed class MinecraftGameLauncher
    {
        private readonly string _gameFolder;

        public MinecraftGameLauncher(string gameFolder)
        {
            _gameFolder = gameFolder;
        }

        public Task LaunchAsync(
            MinecraftSession session,
            CancellationToken cancellationToken = default)
        {
            if (session == null)
            {
                throw new InvalidOperationException(
                    "Brak sesji Minecraft.");
            }

            if (string.IsNullOrWhiteSpace(session.AccessToken))
            {
                throw new InvalidOperationException(
                    "Sesja Minecraft nie zawiera tokenu.");
            }

            Directory.CreateDirectory(_gameFolder);
            Directory.CreateDirectory(
                Path.Combine(_gameFolder, "mods"));

            throw new InvalidOperationException(
                "Integracja z CmlLib 4 wymaga dostosowania do jego aktualnego API. " +
                "Nie uruchamiaj jeszcze przyciskiem GRAJ.");
        }
    }
}
