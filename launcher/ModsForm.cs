using System.Drawing;
using System.Windows.Forms;

namespace VexClient;

internal sealed class ModsForm : Form
{
    private readonly ModrinthApi _api;
    private readonly string _version;
    private readonly string _folder;
    private readonly TextBox _search;
    private readonly ListView _list;
    private readonly Label _status;
    private readonly Button _find;
    private readonly Button _install;
    private readonly Button _toggle;

    public ModsForm(ModrinthApi api, string gameVersion, string modsDirectory)
    {
        _api = api;
        _version = gameVersion;
        _folder = modsDirectory;

        Text = "Vex Client - Mody";
        ClientSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(18, 18, 24);
        ForeColor = Color.White;

        _search = new TextBox
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(40, 40, 52),
            ForeColor = Color.White,
            PlaceholderText = "Wpisz nazwę moda..."
        };

        _find = Button("SZUKAJ", 110);
        _find.Dock = DockStyle.Right;
        _find.Click += async (_, _) => await FindAsync();

        Panel top = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            Padding = new Padding(18, 10, 18, 10)
        };
        top.Controls.Add(_search);
        top.Controls.Add(_find);

        _list = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            MultiSelect = false,
            BackColor = Color.FromArgb(29, 29, 38),
            ForeColor = Color.White
        };
        _list.Columns.Add("Nazwa", 230);
        _list.Columns.Add("Opis", 440);
        _list.Columns.Add("Pobrania", 120);

        _install = Button("POBIERZ", 130);
        _install.Dock = DockStyle.Right;
        _install.Click += async (_, _) => await InstallAsync();

        _toggle = Button("WŁĄCZ/WYŁĄCZ", 140);
        _toggle.Dock = DockStyle.Right;
        _toggle.Click += (_, _) => ToggleSelected();

        _status = new Label
        {
            Text = "Wyszukaj mod albo sprawdź folder mods.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.LightGray
        };

        Panel bottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 62,
            Padding = new Padding(18, 12, 18, 12)
        };
        bottom.Controls.Add(_status);
        bottom.Controls.Add(_toggle);
        bottom.Controls.Add(_install);

        Controls.Add(_list);
        Controls.Add(bottom);
        Controls.Add(top);

        _search.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await FindAsync();
            }
        };
    }

    private async Task FindAsync()
    {
        if (_search.Text.Trim().Length < 2)
        {
            _status.Text = "Wpisz co najmniej dwa znaki.";
            return;
        }

        try
        {
            Busy(true);
            _list.Items.Clear();
            _status.Text = "Wyszukiwanie...";
            IReadOnlyList<ModrinthProject> mods =
                await _api.SearchAsync(_search.Text, _version);

            foreach (ModrinthProject mod in mods)
            {
                string text = mod.Description.Replace("\r", " ")
                    .Replace("\n", " ");

                if (text.Length > 100)
                    text = text.Substring(0, 100) + "...";

                ListViewItem item = new ListViewItem(mod.Title);
                item.SubItems.Add(text);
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
            Busy(false);
        }
    }

    private async Task InstallAsync()
    {
        if (_list.SelectedItems.Count == 0 ||
            _list.SelectedItems[0].Tag is not ModrinthProject mod)
        {
            _status.Text = "Wybierz mod z listy.";
            return;
        }

        try
        {
            Busy(true);
            string file = await _api.DownloadLatestAsync(
                mod.ProjectId, _version, "fabric", _folder);

            _status.Text = "Zainstalowano: " + Path.GetFileName(file);
        }
        catch (Exception error)
        {
            _status.Text = "Błąd pobierania: " + error.Message;
        }
        finally
        {
            Busy(false);
        }
    }

    private void ToggleSelected()
    {
        if (_list.SelectedItems.Count == 0)
        {
            _status.Text = "Wybierz pobrany plik .jar.";
            return;
        }

        using OpenFileDialog dialog = new OpenFileDialog();
        dialog.InitialDirectory = _folder;
        dialog.Filter = "Mody (*.jar;*.jar.disabled)|*.jar;*.jar.disabled";

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        bool enable = dialog.FileName.EndsWith(
            ".disabled",
            StringComparison.OrdinalIgnoreCase);

        ModrinthApi.SetEnabled(dialog.FileName, enable);
        _status.Text = enable ? "Mod włączony." : "Mod wyłączony.";
    }

    private void Busy(bool value)
    {
        _find.Enabled = !value;
        _install.Enabled = !value;
        _search.Enabled = !value;
        Cursor = value ? Cursors.WaitCursor : Cursors.Default;
    }

    private static Button Button(string text, int width)
    {
        Button button = new Button
        {
            Text = text,
            Width = width,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(132, 72, 210),
            ForeColor = Color.White
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }
}
