using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace VexClient;

internal sealed class MainForm : Form
{
    private readonly ModrinthApi _modrinth;
    private readonly string _modsDirectory;
    private readonly Label _status;

    public MainForm()
    {
        _modrinth = new ModrinthApi();
        _status = new Label();

        _modsDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
            ".vexclient",
            "instances",
            "fabric",
            "mods");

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

        Button play = NavigationButton("Graj");
        Button mods = NavigationButton("Mody (Modrinth)");
        Button optimization = NavigationButton("Optymalizacje");
        Button settings = NavigationButton("Ustawienia");

        mods.Click += OpenMods;
        optimization.Click += OpenOptimization;
        settings.Click += OpenSettings;

        sidebar.Controls.Add(settings);
        sidebar.Controls.Add(optimization);
        sidebar.Controls.Add(mods);
        sidebar.Controls.Add(play);
        sidebar.Controls.Add(logo);

        Panel content = new Panel();
        content.Dock = DockStyle.Fill;
        content.Padding = new Padding(34);

        Label title = new Label();
        title.Text = "Graj";
        title.Dock = DockStyle.Top;
        title.Height = 65;
        title.Font = new Font("Segoe UI", 24, FontStyle.Bold);

        Panel account = Card(82);

        Label accountText = new Label();
        accountText.Text = "Nie zalogowano";
        accountText.Location = new Point(20, 25);
        accountText.AutoSize = true;

        Button login = ActionButton("Zaloguj przez Microsoft", 210);
        login.Location = new Point(500, 22);
        login.Click += delegate
        {
            accountText.Text = "Logowanie Microsoft wymaga konfiguracji konta.";
        };

        account.Controls.Add(accountText);
        account.Controls.Add(login);

        Panel version = Card(112);

        Label versionText = new Label();
        versionText.Text = "Wersja Minecrafta";
        versionText.Location = new Point(20, 15);
        versionText.AutoSize = true;
        versionText.ForeColor = Color.LightGray;

        ComboBox versionBox = new ComboBox();
        versionBox.Location = new Point(20, 48);
        versionBox.Size = new Size(230, 30);
        versionBox.DropDownStyle = ComboBoxStyle.DropDownList;
        versionBox.Items.Add("1.21.11");
        versionBox.SelectedIndex = 0;

        Button loader = ActionButton("Fabric", 110);
        loader.Location = new Point(265, 47);
        loader.Click += delegate
       
