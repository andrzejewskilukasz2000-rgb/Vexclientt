using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CmlLib.Core;
using CmlLib.Core.Auth;

namespace VexClient
{
    internal sealed class MinecraftGameLauncher
    {
        private readonly string _gameFolder;

        public MinecraftGameLauncher(string gameFolder)
        {
            _gameFolder = gameFolder;
        }

        public async Task LaunchAsync(
            MinecraftSession session,
            CancellationToken cancellationToken = default)
        {
            if (session == null)
            {
                throw new InvalidOperationException(
                    "Brak sesji Minecraft.");
            }

            if (string.IsNullOrWhiteSpace(session.AccessToken) ||
                string.IsNullOrWhiteSpace(session.Username) ||
                string.IsNullOrWhiteSpace(session.Uuid))
            {
                throw new InvalidOperationException(
                    "Sesja Minecraft jest niekompletna.");
            }

            Directory.CreateDirectory(_gameFolder);
            Directory.CreateDirectory(
                Path.Combine(_gameFolder, "mods"));

            MinecraftPath minecraftPath =
                new MinecraftPath(_gameFolder);

            MinecraftLauncher launcher =
                new MinecraftLauncher(minecraftPath);

            await launcher.InstallVanillaVersionAsync(
                "1.21.11",
                cancellationToken);

            string? fabricVersion =
                FindFabricVersion();

            if (string.IsNullOrWhiteSpace(fabricVersion))
            {
                throw new InvalidOperationException(
                    "Nie znaleziono profilu Fabric. " +
                    "Najpierw zainstaluj Fabric.");
            }

            MSession minecraftSession = new MSession
            {
                Username = session.Username,
                UUID = session.Uuid,
                AccessToken = session.AccessToken,
                XUid = session.UserHash
            };

            MLaunchOption launchOptions = new MLaunchOption
            {
                Session = minecraftSession,
                MaximumRam = 4096,
                MinimumRam = 1024
            };

            ProcessStartInfo processInfo =
                await launcher.BuildProcessAsync(
                    fabricVersion,
                    launchOptions);

            cancellationToken.ThrowIfCancellationRequested();

            using Process? process =
                Process.Start(processInfo);

            if (process == null)
            {
                throw new InvalidOperationException(
                    "Nie udało się uruchomić Minecrafta.");
            }

            await process.WaitForExitAsync(
                cancellationToken);

            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    "Minecraft zakończył działanie z kodem " +
                    process.ExitCode +
                    ".");
            }
        }

        private string? FindFabricVersion()
        {
            string versionsFolder =
                Path.Combine(_gameFolder, "versions");

            if (!Directory.Exists(versionsFolder))
                return null;

            string[] profiles =
                Directory.GetDirectories(
                    versionsFolder,
                    "fabric-loader-*");

            return profiles
                .Select(Path.GetFileName)
                .Where(name =>
                    !string.IsNullOrWhiteSpace(name))
                .OrderByDescending(name => name)
                .FirstOrDefault();
        }
    }
}
