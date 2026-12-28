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
}
