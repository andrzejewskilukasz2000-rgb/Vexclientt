using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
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
            int ramMegabytes,
            bool useG1Gc,
            bool useAikar,
            CancellationToken cancellationToken = default)
        {
            if (session == null)
                throw new InvalidOperationException(
                    "Brak sesji Minecraft.");

            if (string.IsNullOrWhiteSpace(session.AccessToken) ||
                string.IsNullOrWhiteSpace(session.Username) ||
                string.IsNullOrWhiteSpace(session.Uuid))
            {
                throw new InvalidOperationException(
                    "Sesja Minecraft jest niekompletna.");
            }

            int safeRam = Math.Clamp(
                ramMegabytes,
                1024,
                16384);

            Directory.CreateDirectory(_gameFolder);
            Directory.CreateDirectory(
                Path.Combine(_gameFolder, "mods"));

            MinecraftPath minecraftPath =
                new MinecraftPath(_gameFolder);

            MinecraftLauncher launcher =
                new MinecraftLauncher(minecraftPath);

            string? fabricVersion =
                FindFabricVersion();

            if (string.IsNullOrWhiteSpace(fabricVersion))
                throw new InvalidOperationException(
                    "Nie znaleziono profilu Fabric.");

            MSession minecraftSession =
                new MSession
                {
                    Username = session.Username,
                    UUID = session.Uuid,
                    AccessToken = session.AccessToken
                };

            Type launcherType = typeof(MinecraftLauncher);

            MethodInfo[] methods =
                launcherType.GetMethods(
                    BindingFlags.Public |
                    BindingFlags.Instance);

            MethodInfo? buildMethod = methods
                .Where(method =>
                    method.Name == "BuildProcessAsync")
                .Where(method =>
                    method.GetParameters().Length >= 1)
                .FirstOrDefault();

            if (buildMethod == null)
                throw new InvalidOperationException(
                    "CmlLib nie udostępnia uruchamiania gry.");

            ParameterInfo[] parameters =
                buildMethod.GetParameters();

            object?[] arguments =
                new object?[parameters.Length];

            arguments[0] = fabricVersion;

            for (int index = 1;
                 index < parameters.Length;
                 index++)
            {
                Type parameterType =
                    parameters[index].ParameterType;

                object? options =
                    Activator.CreateInstance(parameterType);

                if (options == null)
                    continue;

                PropertyInfo? sessionProperty =
                    parameterType.GetProperty("Session");

                if (sessionProperty != null &&
                    sessionProperty.CanWrite &&
                    sessionProperty.PropertyType
                        .IsAssignableFrom(
                            minecraftSession.GetType()))
                {
                    sessionProperty.SetValue(
                        options,
                        minecraftSession);
                }

                PropertyInfo? maximumRam =
                    parameterType.GetProperty("MaximumRam");

                if (maximumRam != null &&
                    maximumRam.CanWrite &&
                    maximumRam.PropertyType == typeof(int))
                {
                    maximumRam.SetValue(
                        options,
                        safeRam);
                }

                PropertyInfo? minimumRam =
                    parameterType.GetProperty("MinimumRam");

                if (minimumRam != null &&
                    minimumRam.CanWrite &&
                    minimumRam.PropertyType == typeof(int))
                {
                    minimumRam.SetValue(
                        options,
                        Math.Min(1024, safeRam));
                }

                PropertyInfo? javaArguments =
                    parameterType.GetProperty("JavaArguments");

                if (javaArguments != null &&
                    javaArguments.CanWrite &&
                    javaArguments.PropertyType
                        == typeof(string[]))
                {
                    javaArguments.SetValue(
                        options,
                        CreateJvmArguments(
                            useG1Gc,
                            useAikar));
                }

                arguments[index] = options;
            }

            object? result =
                buildMethod.Invoke(
                    launcher,
                    arguments);

            if (result is not Task task)
                throw new InvalidOperationException(
                    "CmlLib nie zwrócił procesu gry.");

            await task.WaitAsync(cancellationToken);

            PropertyInfo? resultProperty =
                task.GetType().GetProperty("Result");

            if (resultProperty?.GetValue(task)
                is not ProcessStartInfo processInfo)
            {
                throw new InvalidOperationException(
                    "Nie udało się przygotować Minecrafta.");
            }

            using Process? process =
                Process.Start(processInfo);

            if (process == null)
                throw new InvalidOperationException(
                    "Nie udało się uruchomić Minecrafta.");

            await process.WaitForExitAsync(
                cancellationToken);
        }

        private static string[] CreateJvmArguments(
            bool useG1Gc,
            bool useAikar)
        {
            var arguments = new System.Collections.Generic.List<string>();

            if (useG1Gc)
            {
                arguments.Add("-XX:+UseG1GC");
                arguments.Add("-XX:+ParallelRefProcEnabled");
            }

            if (useAikar)
            {
                arguments.Add("-XX:+UnlockExperimentalVMOptions");
                arguments.Add("-XX:+DisableExplicitGC");
                arguments.Add("-XX:G1NewSizePercent=30");
                arguments.Add("-XX:G1MaxNewSizePercent=40");
                arguments.Add("-XX:G1HeapRegionSize=8M");
                arguments.Add("-XX:G1ReservePercent=20");
                arguments.Add("-XX:MaxGCPauseMillis=50");
            }

            return arguments.ToArray();
        }

        private string? FindFabricVersion()
        {
            string versionsFolder =
                Path.Combine(_gameFolder, "versions");

            if (!Directory.Exists(versionsFolder))
                return null;

            return Directory
                .GetDirectories(
                    versionsFolder,
                    "fabric-loader-*")
                .Select(Path.GetFileName)
                .Where(name =>
                    !string.IsNullOrWhiteSpace(name))
                .OrderByDescending(name => name)
                .FirstOrDefault();
        }
    }
}
