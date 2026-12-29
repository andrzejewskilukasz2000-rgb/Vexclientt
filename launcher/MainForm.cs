using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace VexClient
{
    internal sealed class MainForm : Form
    {
        private const string ClientId =
            "570b2338-cd05-4f5d-98a2-94122d49c808";

        private readonly ModrinthApi _api;
        private readonly FabricInstaller _fabric;
        private readonly MinecraftGameLauncher _gameLauncher;
        private readonly string _gameFolder;
        private readonly string _modsFolder;
        private readonly Label _status;
        private readonly Label _account;
        private readonly Button _login;
        private readonly Button _playButton;

        private MinecraftSession? _session;

        public MainForm()
        {
            _api = new ModrinthApi();
            _fabric = new FabricInstaller();

            string appData = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData);

            _gameFolder = Path.Combine(
                appData,
                ".vexclient",
                "instances",
                "fabric");

            _modsFolder = Path.Combine(
                _gameFolder,
                "mods");

            _gameLauncher =
                new MinecraftGameLauncher(_gameFolder);

            _status = new Label();
            _account = new Label();
            _login = new Button();
            _playButton = new Button();

            Text = "VEX CLIENT 1.0.0";
            ClientSize = new Size(1050, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(18, 18, 24);
            ForeColor = Color.White;

            Panel sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                Padding = new Padding(18),
                BackColor = Color.FromArgb(24, 24, 32)
            };

            Label logo = new Label
            {
                Text = "VEX CLIENT",
                Dock = DockStyle.Top,
                Height = 70,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(190, 120, 255)
            };

            Button playMenu = MenuButton("Graj");
            Button modsMenu = MenuButton("Mody (Modrinth)");
            Button optimizationMenu = MenuButton("Optymalizacje");
            Button settingsMenu = MenuButton("Ustawienia");

            modsMenu.Click += OpenMods;
            optimizationMenu.Click += OpenOptimization;
            settingsMenu.Click += OpenSettings;

            sidebar.Controls.Add(settingsMenu);
            sidebar.Controls.Add(optimizationMenu);
            sidebar.Controls.Add(modsMenu);
            sidebar.Controls.Add(playMenu);
            sidebar.Controls.Add(logo);

            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(34),
                BackColor = Color.FromArgb(18, 18, 24)
            };

            Label title = new Label
            {
                Text = "Graj",
                Dock = DockStyle.Top,
                Height = 65,
                Font = new Font("Segoe UI", 24, FontStyle.Bold)
            };

            Panel accountCard = Card(82);

            _account.Text = "Nie zalogowano";
            _account.Location = new Point(20, 25);
            _account.AutoSize = true;
            _account.Font = new Font(
                "Segoe UI",
                11,
                FontStyle.Bold);

            _login.Text = "ZALOGUJ PRZEZ MICROSOFT";
            _login.Location = new Point(500, 22);
            _login.Width = 230;
            _login.Height = 36;
            _login.FlatStyle = FlatStyle.Flat;
            _login.BackColor = Color.FromArgb(132, 72, 210);
            _login.ForeColor = Color.White;
            _login.Click += LoginClick;

            accountCard.Controls.Add(_account);
            accountCard.Controls.Add(_login);

            Panel versionCard = Card(130);

            Label version = new Label
            {
                Text = "Fabric 1.21.11",
                Location = new Point(20, 18),
                AutoSize = true
            };

            Button installFabric = ActionButton(
                "ZAINSTALUJ FABRIC",
                180);

            installFabric.Location = new Point(20, 52);
            installFabric.Click += OpenFabricInstaller;

            Button modsFolder = ActionButton(
                "FOLDER MODÓW",
                150);

            modsFolder.Location = new Point(215, 52);
            modsFolder.Click += OpenModsFolder;

            versionCard.Controls.Add(version);
            versionCard.Controls.Add(installFabric);
            versionCard.Controls.Add(modsFolder);

            _playButton.Text = "GRAJ";
            _playButton.Dock = DockStyle.Bottom;
            _playButton.Height = 64;
            _playButton.FlatStyle = FlatStyle.Flat;
            _playButton.BackColor = Color.FromArgb(132, 72, 210);
            _playButton.ForeColor = Color.White;
            _playButton.Font = new Font(
                "Segoe UI",
                16,
                FontStyle.Bold);

            _playButton.Click += PlayClick;

            _status.Text = "Gotowy";
            _status.Dock = DockStyle.Bottom;
            _status.Height = 38;
            _status.ForeColor = Color.LightGray;

            content.Controls.Add(_playButton);
            content.Controls.Add(_status);
            content.Controls.Add(versionCard);
            content.Controls.Add(accountCard);
            content.Controls.Add(title);

            Controls.Add(content);
            Controls.Add(sidebar);
        }

        private async void LoginClick(
            object? sender,
            EventArgs e)
        {
            try
            {
                _login.Enabled = false;
                _login.Text = "LOGOWANIE...";
                _status.Text =
                    "Dokończ logowanie w przeglądarce.";

                MicrosoftLoginResult microsoft =
                    await new MicrosoftLogin(ClientId)
                        .LoginAsync();

                _session =
                    await new MinecraftAuthentication()
                        .AuthenticateAsync(
                            microsoft.AccessToken);

                _account.Text =
                    _session.Username;

                _login.Text =
                    "ZALOGOWANO";

                _status.Text =
                    "Minecraft Java został potwierdzony.";
            }
            catch (Exception error)
            {
                _session = null;
                _login.Enabled = true;
                _login.Text =
                    "ZALOGUJ PRZEZ MICROSOFT";

                _status.Text =
                    "Błąd logowania.";

                MessageBox.Show(
                    error.Message,
                    "Błąd logowania",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void PlayClick(
            object? sender,
            EventArgs e)
        {
            if (_session == null)
            {
                _status.Text =
                    "Najpierw zaloguj się przez Microsoft.";

                return;
            }

            try
            {
                _playButton.Enabled = false;
                _playButton.Text = "URUCHAMIANIE...";
                _status.Text =
                    "Otwieranie oficjalnego launchera Minecraft...";

                await _gameLauncher.LaunchAsync(_session);

                _status.Text =
                    "Oficjalny launcher został uruchomiony.";
            }
            catch (Exception error)
            {
                _status.Text =
                    "Nie udało się uruchomić launchera.";

                MessageBox.Show(
                    error.Message,
                    "Błąd uruchamiania",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _playButton.Enabled = true;
                _playButton.Text = "GRAJ";
            }
        }

        private void OpenMods(
            object? sender,
            EventArgs e)
        {
            Directory.CreateDirectory(_modsFolder);

            using ModsForm form = new ModsForm(
                _api,
                "1.21.11",
                _modsFolder);

            form.ShowDialog(this);
        }

        private void OpenOptimization(
            object? sender,
            EventArgs e)
        {
            using OptimizationForm form =
                new OptimizationForm();

            form.ShowDialog(this);
        }

        private void OpenSettings(
            object? sender,
            EventArgs e)
        {
            using SettingsForm form =
                new SettingsForm();

            form.ShowDialog(this);
        }

        private void OpenFabricInstaller(
            object? sender,
            EventArgs e)
        {
            Directory.CreateDirectory(_gameFolder);

            using FabricInstallerForm form =
                new FabricInstallerForm(
                    _fabric,
                    _gameFolder);

            form.ShowDialog(this);
        }

        private void OpenModsFolder(
            object? sender,
            EventArgs e)
        {
            OpenFolder(_modsFolder);
        }

        private static void OpenFolder(string folder)
        {
            Directory.CreateDirectory(folder);

            Process.Start(new ProcessStartInfo
            {
                FileName = folder,
                UseShellExecute = true
            });
        }

        private static Panel Card(int height)
        {
            return new Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                BackColor = Color.FromArgb(29, 29, 39)
            };
        }

        private static Button MenuButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 48,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(24, 24, 32),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };

            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private static Button ActionButton(
            string text,
            int width)
        {
            Button button = new Button
            {
                Text = text,
                Width = width,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(132, 72, 210),
                ForeColor = Color.White
            };

            button.FlatAppearance.BorderSize = 0;
            return button;
        }
    }
}
