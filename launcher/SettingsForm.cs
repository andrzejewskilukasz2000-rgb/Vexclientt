using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace VexClient
{
    internal sealed class SettingsForm : Form
    {
        private readonly TextBox _instanceFolder;
        private readonly CheckBox _minimizeOnPlay;
        private readonly string _settingsPath;

        public SettingsForm()
        {
            string appData = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData);

            _settingsPath = Path.Combine(
                appData,
                ".vexclient",
                "settings.json");

            Text = "Vex Client - Ustawienia";
            ClientSize = new Size(680, 430);
            MinimumSize = new Size(680, 430);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(18, 18, 24);
            ForeColor = Color.White;

            Label title = new Label();
            title.Text = "USTAWIENIA";
            title.Dock = DockStyle.Top;
            title.Height = 72;
            title.Padding = new Padding(25, 20, 0, 0);
            title.Font = new Font(
                "Segoe UI",
                20F,
                FontStyle.Bold);
            title.ForeColor = Color.FromArgb(190, 120, 255);

            Label folderLabel = new Label();
            folderLabel.Text = "Folder instancji Minecraft";
            folderLabel.Location = new Point(30, 100);
            folderLabel.AutoSize = true;
            folderLabel.ForeColor = Color.LightGray;

            _instanceFolder = new TextBox();
            _instanceFolder.Location = new Point(30, 128);
            _instanceFolder.Width = 590;
            _instanceFolder.Height = 32;
            _instanceFolder.BackColor = Color.FromArgb(40, 40, 52);
            _instanceFolder.ForeColor = Color.White;
            _instanceFolder.BorderStyle = BorderStyle.FixedSingle;

            _minimizeOnPlay = new CheckBox();
            _minimizeOnPlay.Text =
                "Minimalizuj launcher po uruchomieniu gry";
            _minimizeOnPlay.Location = new Point(30, 190);
            _minimizeOnPlay.AutoSize = true;
            _minimizeOnPlay.ForeColor = Color.White;

            Button save = new Button();
            save.Text = "ZAPISZ USTAWIENIA";
            save.Location = new Point(30, 255);
            save.Width = 190;
            save.Height = 42;
            save.FlatStyle = FlatStyle.Flat;
            save.FlatAppearance.BorderSize = 0;
            save.BackColor = Color.FromArgb(132, 72, 210);
            save.ForeColor = Color.White;
            save.Click += SaveSettings;

            Button openFolder = new Button();
            openFolder.Text = "OTWÓRZ FOLDER";
            openFolder.Location = new Point(235, 255);
            openFolder.Width = 160;
            openFolder.Height = 42;
            openFolder.FlatStyle = FlatStyle.Flat;
            openFolder.FlatAppearance.BorderSize = 0;
            openFolder.BackColor = Color.FromArgb(55, 55, 70);
            openFolder.ForeColor = Color.White;
            openFolder.Click += OpenFolder;

            Controls.Add(title);
            Controls.Add(folderLabel);
            Controls.Add(_instanceFolder);
            Controls.Add(_minimizeOnPlay);
            Controls.Add(save);
            Controls.Add(openFolder);

            LoadSettings();
        }

        private void LoadSettings()
        {
            string defaultFolder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                ".vexclient",
                "instances",
                "fabric");

            _instanceFolder.Text = defaultFolder;
            _minimizeOnPlay.Checked = false;

            if (!File.Exists(_settingsPath))
                return;

            try
            {
                string json = File.ReadAllText(_settingsPath);

                LauncherSettings? settings =
                    JsonSerializer.Deserialize<LauncherSettings>(
                        json);

                if (settings == null)
                    return;

                _minimizeOnPlay.Checked =
                    settings.MinimizeOnPlay;
            }
            catch
            {
                _minimizeOnPlay.Checked = false;
            }
        }

        private void SaveSettings(
            object? sender,
            EventArgs e)
        {
            string folder = _instanceFolder.Text.Trim();

            if (folder.Length == 0)
            {
                MessageBox.Show(
                    "Folder nie może być pusty.",
                    "Vex Client",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                Directory.CreateDirectory(folder);

                string settingsFolder =
                    Path.GetDirectoryName(_settingsPath)
                    ?? throw new InvalidOperationException(
                        "Nie można utworzyć folderu ustawień.");

                Directory.CreateDirectory(settingsFolder);

                LauncherSettings settings;

                if (File.Exists(_settingsPath))
                {
                    string oldJson =
                        File.ReadAllText(_settingsPath);

                    settings =
                        JsonSerializer.Deserialize<LauncherSettings>(
                            oldJson)
                        ?? new LauncherSettings();
                }
                else
                {
                    settings = new LauncherSettings();
                }

                settings.MinimizeOnPlay =
                    _minimizeOnPlay.Checked;

                JsonSerializerOptions options =
                    new JsonSerializerOptions();

                options.WriteIndented = true;

                string json =
                    JsonSerializer.Serialize(settings, options);

                File.WriteAllText(_settingsPath, json);

                MessageBox.Show(
                    "Ustawienia zapisane.",
                    "Vex Client",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (Exception error)
            {
                MessageBox.Show(
                    "Nie udało się zapisać ustawień:\n\n" +
                    error.Message,
                    "Vex Client",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OpenFolder(
            object? sender,
            EventArgs e)
        {
            string folder = _instanceFolder.Text.Trim();

            if (folder.Length == 0)
                return;

            Directory.CreateDirectory(folder);

            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = folder,
                    UseShellExecute = true
                });
        }
    }
}
