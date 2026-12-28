using System.Drawing;
using System.Windows.Forms;

namespace VexClient;

internal sealed class ModsForm : Form
{
    private readonly ModrinthApi _api;
    private readonly string _version;
    private readonly string _directory;
    private readonly TextBox _search;
    private readonly Button _searchButton;
    private readonly Button _downloadButton;
    private readonly ListView _list;
    private readonly Label _status;

    public ModsForm(
        ModrinthApi api,
        string gameVersion,
        string modsDirectory)
    {
        _api = api;
        _version = gameVersion;
        _directory = modsDirectory;

        Text = "Vex Client - Mody Modrinth";
        Width = 900;
        Height = 600;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(18, 18, 24);
        ForeColor = Color.White;

        Label title = new Label
        {
            Text = "MODY MODRINTH - " + _version,
            Dock = DockStyle.Top,
            Height = 55,
            Padding = new Padding(20, 15, 0, 0),
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(190, 120, 255)
        };

        Panel top = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            Padding = new Padding(20, 10, 20, 10)
        };

        _searchButton = Button("SZUKAJ", 120);
        _searchButton.Dock = DockStyle.Right;
        _searchButton.Click += async delegate
        {
            await SearchAsync();
        };

        _search = new TextBox
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(40, 40, 52),
            ForeColor = Color.White,
            PlaceholderText = "Wpisz nazwę moda..."
        };

        _search.KeyDown += async delegate(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SearchAsync();
            }
        };

        top.Controls.Add(_search);
        top.Controls.Add(_searchButton);

        _list = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            MultiSelect = false,
            BackColor = Color.FromArgb(29, 29, 38),
            ForeColor = Color.White
        };

        _list.Columns.Add("Nazwa", 220);
        _list.Columns.Add("Opis", 450);
        _list.Columns.Add("Pobrania", 120);

        Panel bottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 65,
            Padding = new Padding(20, 12, 20, 12)
        };

        _downloadButton = Button("POBIERZ", 150);
        _downloadButton.Dock = DockStyle.Right;
        _downloadButton.Click += async delegate
        {
            await DownloadAsync();
        };

        _status = new Label
        {
            Text = "Wyszukaj mod.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.LightGray
        };

        bottom.Controls.Add(_status);
        bottom.Controls.Add(_downloadButton);

        Controls.Add(_list);
        Controls.Add(bottom);
        Controls.Add(top);
        Controls.Add(title);
    }

    private async Task SearchAsync()
    {
        if (_search.Text.Trim().Length < 2)
        {
            _status.Text = "Wpisz co najmniej dwa znaki.";
            return;
        }

        try
        {
            SetBusy(true);
            _list.Items.Clear();
            _status.Text = "Wyszukiwanie...";

            IReadOnlyList<ModrinthProject> mods =
                await _api.SearchAsync(_search.Text, _version);

            foreach (ModrinthProject mod in mods)
            {
                string description = mod.Description
                    .Replace("\r", " ")
                    .Replace("\n", " ");

                if (description.Length > 100)
                    description = description.Substring(0, 100) + "...";

                ListViewItem item = new ListViewItem(mod.Title);
                item.SubItems.Add(description);
                item.SubItems.Add(mod.Downloads.ToString("N0"));
                item.Tag = mod;
                _list.Items.Add(item);
            }

            _status.Text = "Znaleziono: " + mods.Count;
        }
        catch (Exception error)
        {
            _status.Text = "Błąd: " + error.Message;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task DownloadAsync()
    {
        if (_list.SelectedItems.Count == 0 ||
            _list.SelectedItems[0].Tag is not ModrinthProject mod)
        {
            _status.Text = "Wybierz mod z listy.";
            return;
        }

        try
        {
            SetBusy(true);
            _status.Text = "Pobieranie...";

            string file = await _api.DownloadLatestAsync(
                mod.ProjectId,
                _version,
                "fabric",
                _directory);

            _status.Text = "Zainstalowano: " + Path.GetFileName(file);
        }
        catch (Exception error)
        {
            _status.Text = "Błąd: " + error.Message;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        _search.Enabled = !busy;
        _searchButton.Enabled = !busy;
        _downloadButton.Enabled = !busy;
        _list.Enabled = !busy;
    }

    private static Button Button(string text, int width)
    {
        Button button = new Button
        {
            Text = text,
            Width = width,
            Height = 35,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(132, 72, 210),
            ForeColor = Color.White
        };

        button.FlatAppearance.BorderSize = 0;
        return button;
    }
}
