using System.Drawing;
using System.Windows.Forms;

namespace VexClient;

internal sealed class ModsForm : Form
{
    private readonly ModrinthApi _api;
    private readonly string _gameVersion;
    private readonly string _modsDirectory;

    private readonly TextBox _searchBox;
    private readonly Button _searchButton;
    private readonly Button _installButton;
    private readonly ListView _results;
    private readonly Label _statusLabel;

    public ModsForm(
        ModrinthApi api,
        string gameVersion,
        string modsDirectory)
    {
        _api = api;
        _gameVersion = gameVersion;
        _modsDirectory = modsDirectory;

        Text = $"Vex Client — Mody Modrinth ({gameVersion})";
        StartPosition = FormStartPosition.CenterParent;
        Width = 920;
        Height = 620;
        MinimumSize = new Size(720, 480);
        BackColor = Color.FromArgb(18, 18, 24);
        ForeColor = Color.White;

        var titleLabel = new Label
        {
            Text = $"MODY MODRINTH  •  {_gameVersion}",
            Dock = DockStyle.Top,
            Height = 58,
            Padding = new Padding(20, 16, 0, 0),
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = Color.FromArgb(190, 120, 255)
        };

        var searchPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 62,
            Padding = new Padding(20, 10, 20, 10),
            BackColor = Color.FromArgb(25, 25, 33)
        };

        _searchButton = new Button
        {
            Text = "SZUKAJ",
            Dock = DockStyle.Right,
            Width = 120,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(132, 72, 210),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        _searchButton.FlatAppearance.BorderSize = 0;
        _searchButton.Click += async (_, _) => await SearchAsync();

        _searchBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 10, 0),
            Font = new Font("Segoe UI", 11F),
            BackColor = Color.FromArgb(39, 39, 50),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Wpisz nazwę moda..."
        };

        _searchBox.KeyDown += async (_, eventArgs) =>
        {
            if (eventArgs.KeyCode != Keys.Enter)
                return;

            eventArgs.SuppressKeyPress = true;
            await SearchAsync();
        };

        searchPanel.Controls.Add(_searchBox);
        searchPanel.Controls.Add(_searchButton);

        _results = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            MultiSelect = false,
            HideSelection = false,
            GridLines = false,
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(29, 29, 38),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5F)
        };

        _results.Columns.Add("Nazwa moda", 220);
        _results.Columns.Add("Opis", 430);
        _results.Columns.Add("Pobrania", 120);
        _results.Columns.Add("Status", 100);

        _results.DoubleClick += async (_, _) =>
        {
            await InstallSelectedAsync();
        };

        var bottomPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 68,
            Padding = new Padding(20, 12, 20, 12),
            BackColor = Color.FromArgb(25, 25, 33)
        };

        _installButton = new Button
        {
            Text = "POBIERZ WYBRANY",
            Dock = DockStyle.Right,
            Width = 180,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(132, 72, 210),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        _installButton.FlatAppearance.BorderSize = 0;
        _installButton.Click += async (_, _) =>
        {
            await InstallSelectedAsync();
        };

        _statusLabel = new Label
        {
            Text = "Wpisz nazwę moda i kliknij „SZUKAJ”.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(170, 170, 180),
            Padding = new Padding(0, 0, 15, 0)
        };

        bottomPanel.Controls.Add(_statusLabel);
        bottomPanel.Controls.Add(_installButton);

        Controls.Add(_results);
        Controls.Add(bottomPanel);
        Controls.Add(searchPanel);
        Controls.Add(titleLabel);
    }

    private async Task SearchAsync()
    {
        var query = _searchBox.Text.Trim();

        if (query.Length < 2)
        {
            _statusLabel.Text =
                "Wpisz co najmniej dwa znaki.";
            return;
        }

        try
        {
            SetBusy(true);
            _results.Items.Clear();
            _statusLabel.Text = "Wyszukiwanie modów Modrinth...";

            var mods = await _api.SearchAsync(
                query,
                _gameVersion);

            foreach (var mod in mods)
            {
                var description = mod.Description
                    .Replace("\r", " ")
                    .Replace("\n", " ")
                    .Trim();

                if (description.Length > 100)
                    description = description[..100] + "...";

                var item = new ListViewItem(mod.Title);
                item.SubItems.Add(description);
                item.SubItems.Add(mod.Downloads.ToString("N0"));
                item.SubItems.Add("Dostępny");
                item.Tag = mod;

                _results.Items.Add(item);
            }

            _statusLabel.Text
