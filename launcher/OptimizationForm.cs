using System.Drawing;
using System.Text.Json;
using System.Windows.Forms;

namespace VexClient;

internal sealed class OptimizationForm : Form
{
    private readonly TrackBar _ramBar;
    private readonly Label _ramLabel;
    private readonly ComboBox _profileBox;
    private readonly CheckBox _g1Check;
    private readonly CheckBox _aikarCheck;
    private readonly CheckBox _vulkanCheck;
    private readonly string _configPath;

    public OptimizationForm()
    {
        _configPath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
            ".vexclient",
            "settings.json");

        Text = "Vex Client - Optymalizacje";
        ClientSize = new Size(620, 520);
        MinimumSize = new Size(620, 520);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(18, 18, 24);
        ForeColor = Color.White;

        Label title = new Label
        {
            Text = "OPTYMALIZACJE",
            Dock = DockStyle.Top,
            Height = 65,
            Padding = new Padding(24, 20, 0, 0),
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.FromArgb(190, 120, 255)
        };

        Label profileLabel = new Label
        {
            Text = "Profil wydajności",
            Location = new Point(28, 88),
            AutoSize = true,
            ForeColor = Color.LightGray
        };

        _profileBox = new ComboBox
        {
            Location = new Point(28, 115),
            Width = 250,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = Color.FromArgb(40, 40, 52),
            ForeColor = Color.White
        };

        _profileBox.Items.Add("Max FPS");
        _profileBox.Items.Add("Balans");
        _profileBox.SelectedIndex = 0;
        _profileBox.SelectedIndexChanged += (_, _) => ApplyProfile();

        _ramLabel = new Label
        {
            Text = "Pamięć RAM: 4096 MB",
            Location = new Point(28, 175),
            AutoSize = true,
            ForeColor = Color.LightGray
        };

        _ramBar = new TrackBar
        {
            Location = new Point(24, 202),
            Width = 520,
            Minimum = 1024,
            Maximum = 16384,
            Value = 4096,
            TickFrequency = 1024,
            SmallChange = 512,
            LargeChange = 1024
        };

        _ramBar.Scroll += (_, _) =>
        {
            _ramLabel.Text =
                "Pamięć RAM: " + _ramBar.Value + " MB";
        };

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

        Button save = new Button
        {
            Text = "ZAPISZ USTAWIENIA",
            Location = new Point(28, 410),
            Width = 230,
            Height = 42,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(132, 72, 210),
            ForeColor = Color.White
        };

        save.FlatAppearance.BorderSize = 0;
        save.Click += (_, _) => SaveSettings();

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
        return new CheckBox
        {
            Text = text,
            Location = new Point(left, top),
            AutoSize = true,
            ForeColor = Color.White,
            Checked = true
        };
    }

    private void ApplyProfile()
    {
        if (_profileBox.SelectedItem is not string profile)
            return;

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

        _ramLabel.Text =
            "Pamięć RAM: " + _ramBar.Value + " MB";
    }

    private void SaveSettings()
    {
        Directory.CreateDirectory(
            Path.GetDirectoryName(_configPath)!);

        LauncherSettings settings = new LauncherSettings
        {
            RamMb = _ramBar.Value,
            Profile = _profileBox.SelectedItem?.ToString() ?? "Max FPS",
            UseG1Gc = _g1Check.Checked,
            UseAikar = _aikarCheck.Checked,
            UseVulkan = _vulkanCheck.Checked
        };

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        File.WriteAllText(
            _configPath,
            JsonSerializer.Serialize(settings, options));

        MessageBox.Show(
            "Ustawienia zostały zapisane.",
            "Vex Client",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void LoadSettings()
    {
        if (!File.Exists(_configPath))
            return;

        try
        {
            string json = File.ReadAllText(_configPath);
            LauncherSettings? settings =
                JsonSerializer.Deserialize<LauncherSettings>(json);

            if (settings == null)
                return;

            _ramBar.Value = Math.Clamp(
                settings.RamMb,
                _ramBar.Minimum,
                _ramBar.Maximum);

            _profileBox.SelectedItem = settings.Profile;
            _g1Check.Checked = settings.UseG1Gc;
            _aikarCheck.Checked = settings.UseAikar;
            _vulkanCheck.Checked = settings.UseVulkan;

            _ramLabel.Text =
                "Pamięć RAM: " + _ramBar.Value + " MB";
        }
        catch
        {
            ApplyProfile();
        }
    }
}

internal sealed class LauncherSettings
{
    public int RamMb { get; set; } = 4096;
    public string Profile { get; set; } = "Max FPS";
    public bool UseG1Gc { get; set; } = true;
    public bool UseAikar { get; set; } = true;
    public bool UseVulkan { get; set; } = false;
}
