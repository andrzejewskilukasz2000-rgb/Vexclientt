using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace VexClient
{
    internal sealed class MainForm : Form
    {
        private const string ClientId = "570b2338-cd05-4f5d-98a2-94122d49c808";

        private readonly ModrinthApi _api = new ModrinthApi();
        private readonly FabricInstaller _fabric = new FabricInstaller();
        private readonly string _gameFolder;
        private readonly string _modsFolder;
        private readonly Label _status = new Label();
        private readonly Label _account = new Label();
        private readonly Button _login = new Button();
        private MinecraftSession? _session;

        public MainForm()
        {
            string appData = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData);

            _gameFolder = Path.Combine(
                appData, ".vexclient", "instances", "fabric");

            _modsFolder = Path.Combine(_gameFolder, "mods");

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

            Button playMenu = Menu("Graj");
            Button modsMenu = Menu("Mody (Modrinth)");
            Button optMenu = Menu("Optymalizacje");
            Button settingsMenu = Menu("Ustawienia");

            modsMenu.Click += OpenMods;
            optMenu.Click += OpenOptimization;
            settingsMenu.Click += OpenSettings;

            sidebar.Controls.Add(settingsMenu);
            sidebar.Controls.Add(optMenu);
            sidebar.Controls.Add(modsMenu);
            sidebar.Controls.Add(playMenu);
            sidebar.Controls.Add(logo);

            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(34)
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

            Button install = Action("ZAINSTALUJ FABRIC", 180);
            install.Location = new Point(20, 52);
            install.Click += (_, _) =>
            {
                using FabricInstallerForm form =
                    new FabricInstallerForm(_fabric, _gameFolder);
                form.ShowDialog(this);
            };

            Button modsFolder = Action("FOLDER MODÓW", 150);
            modsFolder.Location = new Point(215, 52);
            modsFolder.Click += (_, _) => OpenFolder(_modsFolder);

            versionCard.Controls.Add(version);
            versionCard.Controls.Add(install);
            versionCard.Controls.Add(modsFolder);

            Button play = Action("GRAJ", 240);
            play.Dock = DockStyle.Bottom;
            play.Height = 64;
            play.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            play.Click += (_, _) =>
            {
                _status.Text = _session == null
                    ? "Najpierw zaloguj konto Microsoft."
                    : "Konto posiada sesję Minecraft. Uruchamianie gry będzie następnym etapem.";
            };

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

        private async void LoginClick(object? sender, EventArgs e)
        {
            if (ClientId == "TU_WKLEJ_CLIENT_ID")
            {
                MessageBox.Show("Wpisz Client ID w pliku MainForm.cs.");
                return;
            }

            try
            {
                _login.Enabled = false;
                _login.Text = "LOGOWANIE...";
                _status.Text = "Zaloguj się w przeglądarce.";

                MicrosoftLoginResult microsoft =
                    await new MicrosoftLogin(ClientId).LoginAsync();

                _session = await new MinecraftAuthentication()
                    .AuthenticateAsync(microsoft.AccessToken);

                _account.Text = _session.Username;
                _login.Text = "ZALOGOWANO";
                _status.Text = "Minecraft Java został potwierdzony.";
            }
            catch (Exception error)
            {
                _login.Enabled = true;
                _login.Text = "ZALOGUJ PRZEZ MICROSOFT";
                _status.Text = "Błąd logowania.";
                MessageBox.Show(error.Message, "Vex Client");
            }
        }

        private void OpenMods(object? s, EventArgs e)
        {
            Directory.CreateDirectory(_modsFolder);
            using ModsForm form = new ModsForm(_api, "1.21.11", _modsFolder);
            form.ShowDialog(this);
        }

        private void OpenOptimization(object? s, EventArgs e)
        {
            using OptimizationForm form = new OptimizationForm();
            form.ShowDialog(this);
        }

        private void OpenSettings(object? s, EventArgs e)
        {
            using SettingsForm form = new SettingsForm();
            form.ShowDialog(this);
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

        private static Panel Card(int height) =>
            new Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                BackColor = Color.FromArgb(29, 29, 39)
            };

        private static Button Menu(string text) =>
            new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 48,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(24, 24, 32),
                ForeColor = Color.White
            };

        private static Button Action(string text, int width) =>
            new Button
            {
                Text = text,
                Width = width,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(132, 72, 210),
                ForeColor = Color.White
            };
    }
}
