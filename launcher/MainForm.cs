using System.Drawing;
using System.Windows.Forms;

namespace VexClient;

internal sealed partial class MainForm : Form
{
    private readonly ModrinthApi _modrinth;
    private readonly string _gameVersion;
    private readonly string _modsDirectory;

    private readonly Label _statusLabel;
    private readonly ComboBox _versionBox;
    private readonly Button _loaderButton;

    public MainForm()
    {
        _modrinth = new ModrinthApi();
        _gameVersion = "1.21.11";
        _modsDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
            ".vexclient",
            "instances",
            "fabric",
            "mods");

        Text = "VEX CLIENT 1.0.0";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 1050;
        Height = 680;
        MinimumSize = new Size(900, 580);
        BackColor = Color.FromArgb(18, 18, 24);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10F);

        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 220,
            BackColor = Color.FromArgb(24, 24, 32),
            Padding = new Padding(18, 24, 18, 18)
        };

        var logo = new Label
        {
            Text = "VEX CLIENT",
            Dock = DockStyle.Top,
            Height = 62,
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = Color.FromArgb(190, 120, 255),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var playNavigation = CreateNavigationButton(
            "Graj",
            true);

        var modsNavigation = CreateNavigationButton(
            "Mody (Modrinth)",
            false);

        var optimizationNavigation = CreateNavigationButton(
            "Optymalizacje",
            false);

        var settingsNavigation = CreateNavigationButton(
            "Ustawienia",
            false);

        playNavigation.Click += (_, _) =>
        {
            _statusLabel.Text = "Gotowy";
        };

        modsNavigation.Click += (_, _) =>
        {
            using var modsWindow = new ModsForm(
                _modrinth,
                _gameVersion,
                _modsDirectory);

            modsWindow.ShowDialog(this);
        };

        optimizationNavigation.Click += (_, _) =>
        {
            _statusLabel.Text =
                "Optymalizacje będą dostępne w kolejnym module.";
        };

        settingsNavigation.Click += (_, _) =>
        {
            _statusLabel.Text =
                "Ustawienia będą dostępne w kolejnym module.";
        };

        sidebar.Controls.Add(settingsNavigation);
        sidebar.Controls.Add(optimizationNavigation);
        sidebar.Controls.Add(modsNavigation);
        sidebar.Controls.Add(playNavigation);
        sidebar.Controls.Add(logo);

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(18, 18, 24),
            Padding = new Padding(34)
        };

        var heading = new Label
        {
            Text = "Graj",
            Dock = DockStyle.Top,
            Height = 58,
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            ForeColor = Color.White
        };

        var accountCard = CreateCard(82);

        var accountLabel = new Label
        {
            Text = "Nie zalogowano",
            AutoSize = true,
            Location = new Point(20, 25),
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.White
        };

        var loginButton = CreateActionButton(
            "Zaloguj przez Microsoft",
            210);

        loginButton.Anchor = AnchorStyles.Top | AnchorStyles.Right
