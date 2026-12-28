namespace VexClient;

internal sealed class MainForm : Form
{
    private readonly Label _title;
    private readonly Button _playButton;
    private readonly Label _status;

    public MainForm()
    {
        Text = "Vex Client";
        Width = 980;
        Height = 620;
        MinimumSize = new Size(820, 520);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 18, 24);
        ForeColor = Color.White;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        _title = new Label
        {
            Text = "VEX CLIENT",
            AutoSize = true,
            Font = new Font("Segoe UI", 26, FontStyle.Bold),
            ForeColor = Color.FromArgb(190, 120, 255),
            Location = new Point(42, 32)
        };

        _playButton = new Button
        {
            Text = "GRAJ",
            Width = 240,
            Height = 64,
            Location = new Point(42, 130),
            BackColor = Color.FromArgb(132, 72, 210),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 16, FontStyle.Bold)
        };

        _status = new Label
        {
            Text = "Launcher gotowy",
            AutoSize = true,
            Location = new Point(42, 215),
            ForeColor = Color.FromArgb(170, 170, 180)
        };

        _playButton.Click += (_, _) =>
        {
            _status.Text =
                "Instalacja Minecrafta i Fabric zostanie wykonana po dodaniu modułu uruchamiania.";
        };

        Controls.Add(_title);
        Controls.Add(_playButton);
        Controls.Add(_status);
    }
private readonly ModrinthApi _modrinth = new();
}var modsButton = new Button
{
    Text = "SZUKAJ MODÓW",
    Width = 240,
    Height = 44,
    Location = new Point(42, 280),
    BackColor = Color.FromArgb(60, 60, 80),
    ForeColor = Color.White,
    FlatStyle = FlatStyle.Flat
};

modsButton.Click += async (_, _) =>
{
    try
    {
        var mods = await _modrinth.SearchAsync(
            "sodium",
            "1.21.11");

        _status.Text =
            $"Znaleziono modów: {mods.Count}";
    }
    catch (Exception error)
    {
        _status.Text =
            "Błąd Modrinth: " + error.Message;
    }
};

Controls.Add(modsButton);private readonly ModrinthApi _modrinth = new();var modsButton = new Button
{
    Text = "MODY MODRINTH",
    Width = 240,
    Height = 46,
    Location = new Point(42, 220),
    BackColor = Color.FromArgb(60, 60, 80),
    ForeColor = Color.White,
    FlatStyle = FlatStyle.Flat,
    Font = new Font("Segoe UI", 10, FontStyle.Bold)
};

modsButton.Click += (_, _) =>
{
    var modsDirectory = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.ApplicationData),
        ".vexclient",
        "instances",
        "fabric",
        "mods");

    using var window = new ModsForm(
        _modrinth,
        "1.21.11",
        modsDirectory);

    window.ShowDialog(this);
};

Controls.Add(modsButton);



