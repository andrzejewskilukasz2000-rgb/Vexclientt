namespace VexClient;

internal sealed class ModsForm : Form
{
    private readonly ModrinthApi _api;
    private readonly string _gameVersion;
    private readonly string _modsDirectory;

    private readonly TextBox _searchBox;
    private readonly Button _searchButton;
    private readonly ListView _results;
    private readonly Label _status;

    public ModsForm(
        ModrinthApi api,
        string gameVersion,
        string modsDirectory)
    {
        _api = api;
        _gameVersion = gameVersion;
        _modsDirectory = modsDirectory;

        Text = "Vex Client — Modrinth";
        Width = 900;
        Height = 620;
        MinimumSize = new Size(700, 450);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(18, 18, 24);
        ForeColor = Color.White;

        var title = new Label
        {
            Text = $"Mody Modrinth — Minecraft {_gameVersion}",
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(20, 14, 0, 0),
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(190, 120, 255)
        };

        var top = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            Padding = new Padding(20, 8, 20, 8),
            BackColor = Color.FromArgb(24, 24, 32)
        };

        _searchBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11),
            BackColor = Color.FromArgb(38, 38, 48),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Wpisz nazwę moda..."
        };

        _searchButton = new Button
        {
            Text = "SZUKAJ",
            Dock = DockStyle.Right,
            Width = 120,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(132, 72, 210),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        _searchButton.Click += async (_, _) => await SearchAsync();
        _searchBox.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SearchAsync();
            }
        };

        top.Controls.Add(_searchBox);
        top.Controls.Add(_searchButton);

        _results = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = false,
            MultiSelect = false,
            BackColor = Color.FromArgb(28, 28, 36),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.None
        };

        _results.Columns.Add("Mod", 220);
        _results.Columns.Add("Opis", 430);
        _results.Columns.Add("Pobrania", 110);
        _results.Columns.Add("Akcja", 100);

        _results.DoubleClick += async (_, _) => await InstallSelectedAsync();

        var bottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 58,
            Padding = new Padding(20, 8, 20, 8),
            BackColor = Color.FromArgb(24, 24, 32)
        };

        var installButton = new Button
        {
            Text = "POBIERZ WYBRANY",
            Dock = DockStyle.Right,
            Width = 170,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(132, 72, 210),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        installButton.Click += async (_, _) => await InstallSelectedAsync();

        _status = new Label
        {
            Text = "Wpisz nazwę moda i kliknij „Szukaj”.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(170, 170, 180)
        };

        bottom.Controls.Add(installButton);
        bottom.Controls.Add(_status);

        Controls.Add(_results);
        Controls.Add(bottom);
        Controls.Add(top);
        Controls.Add(title);
    }

    private async Task SearchAsync()
    {
        var query = _searchBox.Text.Trim();

        if (query.Length < 2)
        {
            _status.Text = "Wpisz co najmniej dwa znaki.";
            return;
        }

        try
        {
            SetBusy(true);
            _status.Text = "Wyszukiwanie modów...";
            _results.Items.Clear();

            var mods = await _api.SearchAsync(
                query,
                _gameVersion);

            foreach (var mod in mods)
            {
                var item = new ListViewItem(mod.Title);
                item.SubItems.Add(mod.Description);
                item.SubItems.Add(mod.Downloads.ToString("N0"));
                item.SubItems.Add("Pobierz");
                item.Tag = mod;
                _results.Items.Add(item);
            }

            _status.Text = $"Znaleziono: {mods.Count}";
        }
        catch (Exception error)
        {
            _status.Text = "Błąd Modrinth: " + error.Message;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task InstallSelectedAsync()
    {
        if (_results.SelectedItems.Count == 0)
        {
            _status.Text = "Najpierw wybierz mod z listy.";
            return;
        }

        if (_results.SelectedItems[0].Tag is not ModrinthProject mod)
            return;

        try
        {
            SetBusy(true);
            _status.Text = $"Pobieranie: {mod.Title}...";

            var path = await _api.DownloadLatestAsync(
                mod.ProjectId,
                _gameVersion,
                "fabric",
                _modsDirectory);

            _status.Text =
                "Zainstalowano: " + Path.GetFileName(path);
        }
        catch (Exception error)
        {
            _status.Text = "Nie udało się pobrać moda: " +
                           error.Message;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        _searchButton.Enabled = !busy;
        _results.Enabled = !busy;
        Cursor = busy
            ? Cursors.WaitCursor
            : Cursors.Default;
    }
}
