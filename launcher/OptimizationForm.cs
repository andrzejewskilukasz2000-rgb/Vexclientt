using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace VexClient
{
    internal sealed class OptimizationForm : Form
    {
        private readonly TrackBar _ramBar;
        private readonly Label _ramLabel;
        private readonly ComboBox _profileBox;
        private readonly CheckBox _g1Check;
        private readonly CheckBox _aikarCheck;
        private readonly CheckBox _vulkanCheck;
        private readonly string _settingsPath;

        public OptimizationForm()
        {
            string appData = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData);

            _settingsPath = Path.Combine(
                appData,
                ".vexclient",
                "settings.json");

            Text = "Vex Client - Optymalizacje";
            ClientSize = new Size(620, 520);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(18, 18, 24);
            ForeColor = Color.White;

            Label title = new Label();
            title.Text = "OPTYMALIZACJE";
            title.Dock = DockStyle.Top;
            title.Height = 70;
            title.Padding = new Padding(25, 20, 0, 0);
            title.Font = new Font(
                "Segoe UI",
                20F,
                FontStyle.Bold);
            title.ForeColor = Color.FromArgb(190, 120, 255);

            Label profileLabel = new Label();
            profileLabel.Text = "Profil wydajności";
            profileLabel.Location = new Point(28, 90);
            profileLabel.AutoSize = true;
            profileLabel.ForeColor = Color.LightGray;

            _profileBox = new ComboBox();
            _profileBox.Location = new Point(28, 117);
            _profileBox.Width = 250;
            _profileBox.DropDownStyle =
                ComboBoxStyle.DropDownList;

            _profileBox.Items.Add("Max FPS");
            _profileBox.Items.Add("Balans");
            _profileBox.SelectedIndex = 0;
            _profileBox.SelectedIndexChanged +=
                ProfileChanged;

            _ramLabel = new Label();
            _ramLabel.Text = "Pamięć RAM: 4096 MB";
            _ramLabel.Location = new Point(28, 175);
            _ramLabel.AutoSize = true;
            _ramLabel.ForeColor = Color.LightGray;

            _ramBar = new TrackBar();
            _ramBar.Location = new Point(24, 202);
            _ramBar.Width = 520;
            _ramBar.Minimum = 1024;
            _ramBar.Maximum = 16384;
            _ramBar.Value = 4096;
            _ramBar.TickFrequency = 1024;
            _ramBar.SmallChange = 512;
            _ramBar.LargeChange = 1024;
            _ramBar.Scroll += RamChanged;

            _g1Check = CreateCheckBox(
                "G1 Garbage Collector",
                28,
                270);

            _aikarCheck = CreateCheckBox(
                "Flagi Aikar",
                28,
                310);

            _vulkanCheck = CreateCheckBox(
                "VulkanMod, jeśli jest zainstalowany",
                28,
                350);

            Button save = new Button();
            save.Text = "ZAPISZ USTAWIENIA";
            save.Location = new Point(28, 410);
            save.Width = 230;
            save.Height = 42;
            save.FlatStyle = FlatStyle.Flat;
            save.FlatAppearance.BorderSize = 0;
            save.BackColor = Color.FromArgb(132, 72, 210);
            save.ForeColor = Color.White;
            save.Click += SaveSettings;

            Controls.Add(title);
            Controls.Add(profileLabel);
            Controls.Add(_profileBox);
            Controls.Add(_ramLabel);
            Controls.Add(_ramBar);
            Controls.Add(_g1Check);
            Controls.Add(_aikarCheck);
            Controls.Add(_vulkanCheck);
            Controls.Add(save);

            LoadSettings();
        }

        private CheckBox CreateCheckBox(
            string text,
            int left,
            int top)
        {
            CheckBox checkBox = new CheckBox();
            checkBox.Text = text;
            checkBox.Location = new Point(left, top);
            checkBox.AutoSize = true;
            checkBox.ForeColor = Color.White;
            checkBox.Checked = true;
            return checkBox;
        }

        private void ProfileChanged(
            object? sender,
            EventArgs e)
        {
            if (_profileBox.SelectedItem == null)
                return;

            string profile =
                _profileBox.SelectedItem.ToString()
                ?? "Max FPS";

            if (profile == "Max FPS")
            {
                _ramBar.Value = 4096;
                _g1Check.Checked = true;
                _aikarCheck.Checked = true;
                _vulkanCheck.Checked = true;
            }
            else
            {
                _ramBar.Value = 3072;
                _g1Check.Checked = true;
                _aikarCheck.Checked = false;
                _vulkanCheck.Checked = false;
            }

            UpdateRamLabel();
        }

        private void RamChanged(
            object? sender,
            EventArgs e)
        {
            UpdateRamLabel();
        }

        private void UpdateRamLabel()
        {
            _ramLabel.Text =
                "Pamięć RAM: " +
                _ramBar.Value +
                " MB";
        }

        private void SaveSettings(
            object? sender,
            EventArgs e)
        {
            string folder =
                Path.GetDirectoryName(_settingsPath)
                ?? throw new InvalidOperationException(
                    "Nie można utworzyć folderu ustawień.");

            Directory.CreateDirectory(folder);

            LauncherSettings settings =
                ReadSettings();

            settings.RamMb = _ramBar.Value;
            settings.Profile =
                _profileBox.SelectedItem?.ToString()
                ?? "Max FPS";
            settings.UseG1Gc = _g1Check.Checked;
            settings.UseAikar = _aikarCheck.Checked;
            settings.UseVulkan = _vulkanCheck.Checked;

            JsonSerializerOptions options =
                new JsonSerializerOptions();

            options.WriteIndented = true;

            string json =
                JsonSerializer.Serialize(settings, options);

            File.WriteAllText(_settingsPath, json);

            MessageBox.Show(
                "Ustawienia zostały zapisane.",
                "Vex Client",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private LauncherSettings ReadSettings()
        {
            if (!File.Exists(_settingsPath))
                return new LauncherSettings();

            try
            {
                string json =
                    File.ReadAllText(_settingsPath);

                return JsonSerializer.Deserialize<LauncherSettings>(
                    json)
                    ?? new LauncherSettings();
            }
            catch
            {
                return new LauncherSettings();
            }
        }

        private void LoadSettings()
        {
            LauncherSettings settings = ReadSettings();

            _ramBar.Value = Math.Clamp(
                settings.RamMb,
                _ramBar.Minimum,
                _ramBar.Maximum);

            _profileBox.SelectedItem = settings.Profile;

            if (_profileBox.SelectedIndex < 0)
                _profileBox.SelectedIndex = 0;

            _g1Check.Checked = settings.UseG1Gc;
            _aikarCheck.Checked = settings.UseAikar;
            _vulkanCheck.Checked = settings.UseVulkan;

            UpdateRamLabel();
        }
    }

    internal sealed class LauncherSettings
    {
        public int RamMb { get; set; } = 4096;

        public string Profile { get; set; } =
            "Max FPS";

        public bool UseG1Gc { get; set; } = true;

        public bool UseAikar { get; set; } = true;

        public bool UseVulkan { get; set; } = false;

        public bool MinimizeOnPlay { get; set; } = false;
    }
}
