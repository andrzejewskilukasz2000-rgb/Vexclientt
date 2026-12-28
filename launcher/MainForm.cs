using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace VexClient;

internal sealed class MainForm : Form
{
    private readonly ModrinthApi _modrinth = new();
    private readonly Label _statusLabel = new();
    private readonly ComboBox _versionBox = new();
    private readonly Button _loaderButton = new();

    private readonly string _modsDirectory = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.ApplicationData),
        ".vexclient", "instances", "fabric", "mods");

    public MainForm()
    {
        Text = "VEX CLIENT 1.0.0";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1050, 680);
        MinimumSize = new Size(900, 580);
        BackColor = Color.FromArgb(18, 18, 24);
        ForeColor = Color.White;

        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 220,
            BackColor = Color.FromArgb(24, 24, 32),
            Padding = new Padding(18)
        };

        var logo = new Label
        {
            Text = "VEX CLIENT",
            Dock = DockStyle.Top,
            Height = 70,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(190, 120, 255)
        };

        var play = NavButton("Graj");
        var mods = NavButton("Mody (Modrinth)");
        var optimization = NavButton("Optymalizacje");
        var settings = NavButton("Ustawienia");

        mods.Click += (_, _) =>
        {
            using var window = new ModsForm(
                _modrinth,
                "1.21.11",
                _modsDirectory);

            window.ShowDialog(this);
        };

        optimization.Click += (_, _) =>
            _statusLabel.Text = "Optymalizacje są jeszcze niedostępne.";

        settings.Click += (_, _) =>
            _statusLabel.Text = "Ustawienia są jeszcze niedostępne.";

        sidebar.Controls.Add(settings);
        sidebar.Controls.Add(optimization);
        sidebar.Controls.Add(mods);
        sidebar.Controls.Add(play);
        sidebar.Controls.Add(logo);

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(34),
            BackColor = Color.FromArgb(18, 18, 24)
        };

        var title = new Label
        {
            Text = "Graj",
            Dock = DockStyle.Top,
            Height = 65,
            Font = new Font("Segoe UI", 24, FontStyle.Bold)
        };

        var account = Card(82);
        var accountName = new Label
        {
            Text = "Nie zalogowano",
            Location = new Point(20, 25),
            AutoSize = true,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };

        var login = ActionButton(
            "Zaloguj przez Microsoft",
            210);

        login.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        login.Location = new Point(500, 22);
        login.Click += (_, _) =>
            accountName.Text = "Logowanie będzie dostępne w następnej wersji.";

        account.Controls.Add(accountName);
        account.Controls.Add(login);

        var version = Card(112);

        version.Controls.Add(new Label
        {
            Text = "Wersja Minecrafta",
            Location = new Point(20, 15),
            AutoSize = true,
            ForeColor = Color.LightGray
        });

        _versionBox.Location = new Point(20, 48);
        _versionBox.Size = new Size(230, 30);
        _versionBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _versionBox.Items.Add("1.21.11");
        _versionBox.SelectedIndex = 0;

        _loaderButton.Text = "Fabric";
        _loaderButton.Size = new Size(110, 34);
        _loaderButton.Location = new Point(265, 47);
        _loaderButton.Click += (_, _) =>
            _loaderButton.Text =
                _loaderButton.Text == "Fabric" ? "Vanilla" : "Fabric";

        var folder = ActionButton("Folder gry", 120);
        folder.Location = new Point(390, 47);
        folder.Click += (_, _) =>
        {
            Directory.CreateDirectory(_modsDirectory);
            Process.Start(new ProcessStartInfo
           _
