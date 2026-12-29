using System;
using System.Diagnostics;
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
                    "Brak zalogowanej sesji Minecraft.");
            }

            if (string.IsNullOrWhiteSpace(session.Username))
            {
                throw new InvalidOperationException(
                    "Sesja Minecraft nie zawiera nazwy gracza.");
            }

            cancellationToken.ThrowIfCancellationRequested();

            Directory.CreateDirectory(_gameFolder);
            Directory.CreateDirectory(
                Path.Combine(_gameFolder, "mods"));

            string? launcherPath = FindOfficialLauncher();

            if (launcherPath == null)
            {
                throw new FileNotFoundException(
                    "Nie znaleziono oficjalnego Minecraft Launchera. " +
                    "Zainstaluj go ze strony minecraft.net.");
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = launcherPath,
                UseShellExecute = true
            });

            return Task.CompletedTask;
        }

        private static string? FindOfficialLauncher()
        {
            string[] paths =
            {
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.ProgramFiles),
                    "Minecraft Launcher",
                    "MinecraftLauncher.exe"),

                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.ProgramFilesX86),
                    "Minecraft Launcher",
                    "MinecraftLauncher.exe"),

                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "Programs",
                    "Minecraft Launcher",
                    "MinecraftLauncher.exe")
            };

            foreach (string path in paths)
            {
                if (File.Exists(path))
                    return path;
            }

            return FindFromPath();
        }

        private static string? FindFromPath()
        {
            string pathValue =
                Environment.GetEnvironmentVariable("PATH") ?? "";

            string[] folders =
                pathValue.Split(
                    Path.PathSeparator,
                    StringSplitOptions.RemoveEmptyEntries);

            foreach (string folder in folders)
            {
                string candidate = Path.Combine(
                    folder,
                    "MinecraftLauncher.exe");

                if (File.Exists(candidate))
                    return candidate;
            }

            return null;
        }
    }
}
