using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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

            string appData = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData);

            modsFolder = Path.Combine(
                appData,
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
            sidebar.Padding = new Padding(18);
            sidebar.BackColor = Color.FromArgb(24, 24, 32);

            Label logo = new Label();
            logo.Text = "VEX CLIENT";
            logo.Dock = DockStyle.Top;
            logo.Height = 70;
            logo.TextAlign = ContentAlignment.MiddleCenter;
            logo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            logo.ForeColor = Color.FromArgb(190, 120, 255);

            Button playMenu = CreateMenuButton("Graj");
            Button modsMenu = CreateMenuButton("Mody (Modrinth)");
            Button optimizationMenu = CreateMenuButton("Optymalizacje");
            Button settingsMenu = CreateMenuButton("Ustawienia");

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

            Panel versionCard = new Panel();
            versionCard.Dock = DockStyle.Top;
            versionCard.Height = 115;
            versionCard.BackColor = Color.FromArgb(29, 29, 39);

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

            Button fabric = CreateActionButton("Fabric", 110);
            fabric.Location = new Point(265, 47);
            fabric.Click += delegate
            {
                if (fabric.Text == "Fabric")
                {
                    fabric.Text = "Vanilla";
                }
                else
                {
                    fabric.Text = "Fabric";
                }
            };

            Button folder = CreateActionButton("Folder gry", 120);
            folder.Location = new Point(390, 47);
            folder.Click += OpenFolder;

            versionCard.Controls.Add(versionLabel);
            versionCard.Controls.Add(versions);
            versionCard.Controls.Add(fabric);
            versionCard.Controls.Add(folder);

            Button play = CreateActionButton("GRAJ", 240);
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
            content.Controls.Add(versionCard);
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

            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = modsFolder;
            info.UseShellExecute = true;

            Process.Start(info);
        }

        private static Button CreateMenuButton(string text)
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

        private static Button CreateActionButton(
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
            return button;
        }
    }
}
