using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace VexClient;

internal sealed class MainForm : Form
{
    private readonly ModrinthApi _modrinth;
    private readonly Label _statusLabel;
    private readonly ComboBox _versionBox;
    private readonly Button _loaderButton;
    private readonly string _modsDirectory;

    public MainForm()
    {
        _modrinth = new ModrinthApi();
        _statusLabel = new Label();
        _versionBox = new ComboBox();
        _loaderButton = new Button();

        _modsDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
            ".vexclient",
            "instances",
            "fabric",
            "mods");

        Text = "VEX CLIENT 1.0.0";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1050, 680);
        MinimumSize = new Size(900, 580);
        BackColor = Color.FromArgb(18, 18, 24);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10F);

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
        logo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        logo.ForeColor = Color.FromArgb(190, 120, 255);

        Button playNavigation = CreateNavigationButton("Graj");
        Button modsNavigation = CreateNavigationButton("Mody (Modrinth)");
        Button optimizationNavigation = CreateNavigationButton("Optymalizacje");
        Button settingsNavigation = CreateNavigationButton("Ustawienia");

        modsNavigation.Click += OpenMods;
        optimizationNavigation.Click += delegate
        {
            _statusLabel.Text = "Optymalizacje będą dostępne później.";
        };
        settingsNavigation.Click += delegate
        {
            _statusLabel.Text = "Ustawienia będą dostępne później.";
        };

        sidebar.Controls.Add(settingsNavigation);
        sidebar.Controls.Add(optimizationNavigation);
        sidebar.Controls.Add(modsNavigation);
        sidebar.Controls.Add(playNavigation);
        sidebar.Controls.Add(logo);

        Panel content = new Panel();
        content.Dock = DockStyle.Fill;
        content.Padding = new Padding(34);
        content.BackColor = Color.FromArgb(18, 18, 24);

        Label title = new Label();
        title.Text = "Graj";
        title.Dock = DockStyle.Top;
        title.Height = 65;
        title.Font = new Font("Segoe UI", 24F, FontStyle.Bold);

        Panel account = CreateCard(82);

        Label accountName = new Label();
        accountName.Text = "Nie zalogowano";
        accountName.Location = new Point(20, 25);
        accountName.AutoSize = true;
        accountName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

        Button login = CreateActionButton(
            "Zaloguj przez Microsoft",
            210);

        login.Location = new Point(500, 22);
        login.Click += delegate
        {
            accountName.Text = "Logowanie będzie dostępne później.";
        };

        account.Controls.Add(accountName);
        account.Controls.Add(login);

        Panel version = CreateCard(112);

        Label versionTitle = new Label();
        versionTitle.Text = "Wersja Minecrafta";
        versionTitle.Location = new Point(20, 15);
        versionTitle.AutoSize = true;
        versionTitle.ForeColor = Color.LightGray;

        _versionBox.Location = new Point(20, 48);
        _versionBox.Size = new Size(230, 30);
        _versionBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _versionBox.Items.Add("1.21.11");
        _versionBox.SelectedIndex = 0;
        _versionBox.BackColor = Color.FromArgb(40, 40, 52);
        _versionBox.ForeColor = Color.White;

        _loaderButton.Text = "Fabric";
        _loaderButton.Size = new Size(110, 34);
        _loaderButton.Location = new Point(265, 47);
        _loaderButton.FlatStyle = FlatStyle.Flat;
        _loaderButton.BackColor = Color.FromArgb(55, 55, 70);
        _loaderButton.ForeColor = Color.White;
        _loaderButton.Click += delegate
        {
            _loaderButton.Text =
                _loaderButton.Text == "Fabric"
                    ? "Vanilla"
                    : "Fabric";
        };

        Button folder = CreateActionButton("Folder gry", 120);
        folder.Location = new Point(390, 47);
        folder.Click += OpenModsFolder;

        version.Controls.Add(versionTitle);
        version.Controls.Add(_versionBox);
        version.Controls.Add(_loaderButton);
        version.Controls.Add(folder);

        Button playButton = CreateActionButton("GRAJ", 240);
        playButton.Height = 64;
        playButton.Dock = DockStyle.Bottom;
        playButton.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        playButton.Click += delegate
        {
            _statusLabel.Text = "Uruchamianie gry będzie dostępne później.";
        };

        _statusLabel.Text = "Gotowy";
        _statusLabel.Dock = DockStyle.Bottom;
        _statusLabel.Height = 38;
        _statusLabel.ForeColor = Color.LightGray;

        content.Controls.Add(playButton);
        content.Controls.Add(_statusLabel);
        content.Controls.Add(version);
        content.Controls.Add(account);
        content.Controls.Add(title);

        Controls.Add(content);
        Controls.Add(sidebar);
    }

    private void OpenMods(object? sender, EventArgs e)
    {
        using (ModsForm window = new ModsForm(
            _modrinth,
            "1.21.11",
            _modsDirectory))
        {
            window.ShowDialog(this);
        }
    }

    private void OpenModsFolder(object? sender, EventArgs e)
    {
        Directory.CreateDirectory(_modsDirectory);

        Process.Start(new ProcessStartInfo
        {
            FileName = _modsDirectory,
            UseShellExecute = true
        });
    }

    private static Panel CreateCard(int height)
    {
        Panel panel = new Panel();
        panel.Dock = DockStyle.Top;
        panel.Height = height;
        panel.BackColor = Color.FromArgb(29, 29, 39);
        return panel;
    }

    private static Button CreateNavigationButton(string text)
    {
        Button button = new Button();
        button.Text = text;
        button.Dock = DockStyle.Top;
        button.Height = 48;
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = Color.FromArgb(24, 24, 32);
        button.ForeColor = Color.White;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.FlatAppearance.BorderSize = 0;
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
        button.BackColor = Color.FromArgb(132, 72, 210);
        button.ForeColor = Color.White;
        button.FlatAppearance.BorderSize = 0;
        return button;
    }
}
