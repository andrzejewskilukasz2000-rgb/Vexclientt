using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace VexClient
{
    internal sealed class MainForm : Form
    {
        private readonly ModrinthApi _api;
        private readonly FabricInstaller _fabricInstaller;
        private readonly string _gameFolder;
        private readonly string _modsFolder;
        private readonly Label _status;
        private readonly Label _accountLabel;
        private readonly Button _loginButton;

        private const string ClientId =
            "570b2338-cd05-4f5d-98a2-94122d49c808";

        public MainForm()
        {
            _api = new ModrinthApi();
            _fabricInstaller = new FabricInstaller();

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

            _status = new Label();
            _accountLabel = new Label();
            _loginButton = new Button();

            Text = "VEX CLIENT 1.0.0";
            ClientSize = new Size(1050, 680);
            MinimumSize = new Size(900, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(18, 18, 24);
            ForeColor = Color.White;

            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 220;
            sidebar.Padding = new Padding(18);
            sidebar.BackColor = Color.FromArgb(24, 24, 32);

            Label logo = new Label();
            logo.Text = "VEX CLIENT";
            logo.Dock = DockStyle.Top;
            logo.Height = 70;
            logo.TextAlign = ContentAlignment.MiddleCenter;
            logo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            logo.ForeColor = Color.FromArgb(190, 120, 255);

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

            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(34);
            content.BackColor = Color.FromArgb(18, 18, 24);

            Label title = new Label();
            title.Text = "Graj";
            title.Dock = DockStyle.Top;
            title.Height = 65;
            title.Font = new Font("Segoe UI", 24, FontStyle.Bold);

            Panel accountCard = Card(82);

            _accountLabel.Text = "Nie zalogowano";
            _accountLabel.Location = new Point(20, 25);
            _accountLabel.AutoSize = true;
            _accountLabel.Font = new Font(
                "Segoe UI",
                11,
                FontStyle.Bold);

            _loginButton.Text = "ZALOGUJ PRZEZ MICROSOFT";
            _loginButton.Width = 230;
            _loginButton.Height = 36;
            _loginButton.Location = new Point(500, 22);
            _loginButton.FlatStyle = FlatStyle.Flat;
            _loginButton.BackColor = Color.FromArgb(132, 72, 210);
            _loginButton.ForeColor = Color.White;
            _loginButton.Click += LoginClick;

            accountCard.Controls.Add(_accountLabel);
            accountCard.Controls.Add(_loginButton);

            Panel versionCard = Card(185);

            Label versionLabel = new Label();
            versionLabel.Text = "Wersja Minecrafta";
            versionLabel.Location = new Point(20, 15);
            versionLabel.AutoSize = true;

            ComboBox versions = new ComboBox();
            versions.Location = new Point(20, 48);
            versions.Width = 230;
            versions.DropDownStyle = ComboBoxStyle.DropDownList;
            versions.Items.Add("1.21.11");
            versions.SelectedIndex = 0;

            Button installFabric = ActionButton(
                "ZAINSTALUJ FABRIC",
                180);
            installFabric.Location = new Point(20, 94);
            installFabric.Click += OpenFabricInstaller;

            Button modsFolder = ActionButton(
                "FOLDER MODÓW",
                150);
            modsFolder.Location = new Point(215, 94);
            modsFolder.Click += OpenModsFolder;

            Button gameFolder = ActionButton(
                "FOLDER GRY",
                120);
            gameFolder.Location = new Point(380, 94);
            gameFolder.Click += OpenGameFolder;

            versionCard.Controls.Add(versionLabel);
            versionCard.Controls.Add(versions);
            versionCard.Controls.Add(installFabric);
            versionCard.Controls.Add(modsFolder);
            versionCard.Controls.Add(gameFolder);

            Button play = ActionButton("GRAJ", 240);
            play.Dock = DockStyle.Bottom;
            play.Height = 64;
            play.Font = new Font(
                "Segoe UI",
                16,
                FontStyle.Bold);

            play.Click += PlayClick;

            _status.Text = "Gotowy";
            _status.Dock = DockStyle.Bottom;
            _status.Height = 38;
            _status.ForeColor = Color.LightGray;

            content.Controls.Add(play);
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
            if (ClientId == "WSTAW_TUTAJ_CLIENT_ID")
            {
                MessageBox.Show(
                    "Najpierw wpisz Client ID z Azure w pliku MainForm.cs.",
                    "Vex Client",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                _loginButton.Enabled = false;
                _loginButton.Text = "LOGOWANIE...";
                _status.Text =
                    "Dokończ logowanie w przeglądarce.";

                MicrosoftLogin login =
                    new MicrosoftLogin(ClientId);

                MicrosoftLoginResult result =
                    await login.LoginAsync();

                _accountLabel.Text = "Microsoft: zalogowano";
                _loginButton.Text = "ZALOGOWANO";
                _status.Text =
                    "Zalogowano do konta Microsoft.";
            }
            catch (Exception error)
            {
                _loginButton.Enabled = true;
                _loginButton.Text =
                    "ZALOGUJ PRZEZ MICROSOFT";

                _status.Text =
                    "Błąd logowania: " + error.Message;

                MessageBox.Show(
                    error.Message,
                    "Błąd logowania",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
                    _fabricInstaller,
                    _gameFolder);

            form.ShowDialog(this);
        }

        private void OpenModsFolder(
            object? sender,
            EventArgs e)
        {
            Directory.CreateDirectory(_modsFolder);
            OpenDirectory(_modsFolder);
        }

        private void OpenGameFolder(
            object? sender,
            EventArgs e)
        {
            Directory.CreateDirectory(_gameFolder);
            OpenDirectory(_gameFolder);
        }

        private void OpenDirectory(string folder)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = folder,
                UseShellExecute = true
            });
        }

        private void PlayClick(
            object? sender,
            EventArgs e)
        {
            if (_accountLabel.Text == "Nie zalogowano")
            {
                _status.Text =
                    "Najpierw zaloguj się przez Microsoft.";
                return;
            }

            _status.Text =
                "Logowanie działa. Następny etap to autoryzacja Minecraft Services.";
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
            Button button = new Button();
            button.Text = text;
            button.Dock = DockStyle.Top;
            button.Height = 48;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(24, 24, 32);
            button.ForeColor = Color.White;
            button.TextAlign = ContentAlignment.MiddleLeft;
            return button;
        }

        private static Button ActionButton(
            string text,
            int width)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = width;
            button.Height = 36;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(132, 72, 210);
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderSize = 0;
            return button;
        }
    }
}
