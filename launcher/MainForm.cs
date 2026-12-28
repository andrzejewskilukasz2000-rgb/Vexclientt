using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace VexClient
{
    internal sealed class MainForm : Form
    {
        private readonly ModrinthApi api;
        private readonly string modsFolder;
        private readonly Label status;

        public MainForm()
        {
            api = new ModrinthApi();

            modsFolder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                ".vexclient",
                "instances",
                "fabric",
                "mods");

            Text = "VEX CLIENT 1.0.0";
            ClientSize = new Size(1050, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(18, 18, 24);
            ForeColor = Color.White;

            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 220;
            sidebar.BackColor = Color.FromArgb(24, 24, 32);
            sidebar.Padding = new Padding(18);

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

            Panel card = new Panel();
            card.Dock = DockStyle.Top;
            card.Height = 115;
            card.BackColor = Color.FromArgb(29, 29, 39);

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

            Button fabric = ActionButton("Fabric", 110);
            fabric.Location = new Point(265, 47);
            fabric.Click += delegate
            {
                fabric.Text = fabric.Text == "Fabric"
                    ? "Vanilla"
                    : "Fabric";
            };

            Button folder = ActionButton("Folder gry", 120);
            folder.Location = new Point(390, 47);
            folder.Click += OpenFolder;

            card.Controls.Add(versionLabel);
            card.Controls.Add(versions);
            card.Controls.Add(fabric);
            card.Controls.Add(folder);

            Button play = ActionButton("GRAJ", 240);
            play.Dock = DockStyle.Bottom;
            play.Height = 64;
            play.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            play.Click += delegate
            {
                status.Text =
                    "Do uruchomienia gry potrzebne jest legalne konto Microsoft.";
            };

            status = new Label();
            status.Text = "Gotowy";
            status.Dock = DockStyle.Bottom;
            status.Height = 38;
            status.ForeColor = Color.LightGray;

            content.Controls.Add(play);
            content.Controls.Add(status);
            content.Controls.Add(card);
            content.Controls.Add(title);

            Controls.Add(content);
            Controls.Add(sidebar);
        }

        private void OpenMods(object sender, EventArgs e)
        {
            using (ModsForm form = new ModsForm(
                api,
                "1.21.11",
                modsFolder))
            {
                form.ShowDialog(this);
            }
        }

        private void OpenOptimization(object sender, EventArgs e)
        {
            using (OptimizationForm form = new OptimizationForm())
            {
                form.ShowDialog(this);
            }
        }

        private void OpenSettings(object sender, EventArgs e)
        {
            using (SettingsForm form = new SettingsForm())
            {
                form.ShowDialog(this);
            }
        }

        private void OpenFolder(object sender, EventArgs e)
        {
            Directory.CreateDirectory(modsFolder);

            Process.Start(new ProcessStartInfo
            {
                FileName = modsFolder,
                UseShellExecute = true
            });
        }

        private static Button MenuButton(string text)
       
