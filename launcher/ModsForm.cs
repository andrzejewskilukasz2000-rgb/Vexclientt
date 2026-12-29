using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace VexClient
{
    internal sealed class ModsForm : Form
    {
        private readonly ModrinthApi _api;
        private readonly string _version;
        private readonly string _folder;

        private readonly TextBox _search;
        private readonly ListView _results;
        private readonly ListView _installed;
        private readonly Label _status;
        private readonly Button _find;
        private readonly Button _install;
        private readonly Button _enable;
        private readonly Button _disable;
        private readonly Button _remove;
        private readonly Button _refresh;

        public ModsForm(
            ModrinthApi api,
            string gameVersion,
            string modsDirectory)
        {
            _api = api;
            _version = gameVersion;
            _folder = modsDirectory;

            Text = "Vex Client - Mody";
            ClientSize = new Size(1000, 680);
            MinimumSize = new Size(850, 560);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(18, 18, 24);
            ForeColor = Color.White;

            Label title = new Label();
            title.Text = "MODY MODRINTH - " + _version;
            title.Dock = DockStyle.Top;
            title.Height = 55;
            title.Padding = new Padding(20, 15, 0, 0);
            title.Font = new Font(
                "Segoe UI",
                15F,
                FontStyle.Bold);
            title.ForeColor = Color.FromArgb(190, 120, 255);

            Panel searchPanel = new Panel();
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Height = 58;
            searchPanel.Padding = new Padding(20, 10, 20, 10);

            _search = new TextBox();
            _search.Dock = DockStyle.Fill;
            _search.BackColor = Color.FromArgb(40, 40, 52);
            _search.ForeColor = Color.White;
            _search.PlaceholderText = "Wpisz nazwę moda...";

            _find = CreateButton("SZUKAJ", 110);
            _find.Dock = DockStyle.Right;
            _find.Click += SearchClick;

            searchPanel.Controls.Add(_search);
            searchPanel.Controls.Add(_find);

            _search.KeyDown += SearchKeyDown;

            _results = CreateList();
            _results.Columns.Add("Nazwa moda", 210);
            _results.Columns.Add("Opis", 420);
            _results.Columns.Add("Pobrania", 120);
            _results.Columns.Add("Status", 100);

            _installed = CreateList();
            _installed.Columns.Add("Zainstalowany mod", 300);
            _installed.Columns.Add("Stan", 130);
            _installed.View = View.Details;

            Label resultsLabel = CreateSectionLabel(
                "Wyniki Modrinth");

            Label installedLabel = CreateSectionLabel(
                "Zainstalowane mody");

            Panel resultsPanel = new Panel();
            resultsPanel.Dock = DockStyle.Fill;
            resultsPanel.Padding = new Padding(20, 0, 10, 0);
            resultsPanel.Controls.Add(_results);
            resultsPanel.Controls.Add(resultsLabel);

            Panel installedPanel = new Panel();
            installedPanel.Dock = DockStyle.Right;
            installedPanel.Width = 390;
            installedPanel.Padding = new Padding(10, 0, 20, 0);
            installedPanel.Controls.Add(_installed);
            installedPanel.Controls.Add(installedLabel);

            Panel lists = new Panel();
            lists.Dock = DockStyle.Fill;
            lists.Controls.Add(resultsPanel);
            lists.Controls.Add(installedPanel);

            _install = CreateButton("POBIERZ", 120);
            _install.Click += InstallClick;

            _enable = CreateButton("WŁĄCZ", 100);
            _enable.Click += EnableClick;

            _disable = CreateButton("WYŁĄCZ", 100);
            _disable.Click += DisableClick;

            _remove = CreateButton("USUŃ", 100);
            _remove.Click += RemoveClick;

            _refresh = CreateButton("ODŚWIEŻ", 110);
            _refresh.Click += RefreshClick;

            _status = new Label();
            _status.Text = "Wyszukaj mod lub odśwież listę.";
            _status.Dock = DockStyle.Fill;
            _status.TextAlign = ContentAlignment.MiddleLeft;
            _status.ForeColor = Color.LightGray;

            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = 68;
            bottom.Padding = new Padding(20, 12, 20, 12);

            bottom.Controls.Add(_status);
            bottom.Controls.Add(_refresh);
            bottom.Controls.Add(_remove);
            bottom.Controls.Add(_disable);
            bottom.Controls.Add(_enable);
            bottom.Controls.Add(_install);

            Controls.Add(lists);
            Controls.Add(bottom);
            Controls.Add(searchPanel);
            Controls.Add(title);

            LoadInstalledMods();
        }

        private async void SearchClick(
            object? sender,
            EventArgs e)
        {
            string query = _search.Text.Trim();

            if (query.Length < 2)
            {
                _status.Text =
                    "Wpisz co najmniej dwa znaki.";
                return;
            }

            try
            {
                SetBusy(true);
                _results.Items.Clear();
                _status.Text = "Wyszukiwanie modów...";

                IReadOnlyList<ModrinthProject> mods =
                    await _api.SearchAsync(
                        query,
                        _version);

                foreach (ModrinthProject mod in mods)
                {
                    string description =
                        mod.Description
                            .Replace("\r", " ")
                            .Replace("\n", " ")
                            .Trim();

                    if (description.Length > 100)
                    {
                        description =
                            description.Substring(0, 100) +
                            "...";
                    }

                    ListViewItem item =
                        new ListViewItem(mod.Title);

                    item.SubItems.Add(description);
                    item.SubItems.Add(
                        mod.Downloads.ToString("N0"));
                    item.SubItems.Add("Dostępny");
                    item.Tag = mod;

                    _results.Items.Add(item);
                }

                _status.Text =
                    "Znaleziono: " + mods.Count;
            }
            catch (Exception error)
            {
                _status.Text =
                    "Błąd wyszukiwania: " +
                    error.Message;
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void InstallClick(
            object? sender,
            EventArgs e)
        {
            if (_results.SelectedItems.Count == 0)
            {
                _status.Text =
                    "Wybierz mod z wyników.";
                return;
            }

            ModrinthProject? mod =
                _results.SelectedItems[0].Tag
                as ModrinthProject;

            if (mod == null)
            {
                _status.Text =
                    "Nieprawidłowy wybrany mod.";
                return;
            }

            try
            {
                SetBusy(true);
                _status.Text =
                    "Pobieranie: " + mod.Title;

                string file =
                    await _api.DownloadLatestAsync(
                        mod.ProjectId,
                        _version,
                        "fabric",
                        _folder);

                _status.Text =
                    "Zainstalowano: " +
                    Path.GetFileName(file);

                LoadInstalledMods();
            }
            catch (Exception error)
            {
                _status.Text =
                    "Błąd pobierania: " +
                    error.Message;
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void EnableClick(
            object? sender,
            EventArgs e)
        {
            string? file = SelectedInstalledFile();

            if (file == null)
                return;

            if (file.EndsWith(
                ".jar.disabled",
                StringComparison.OrdinalIgnoreCase))
            {
                ModrinthApi.SetEnabled(file, true);
                _status.Text = "Mod został włączony.";
                LoadInstalledMods();
            }
        }

        private void DisableClick(
            object? sender,
            EventArgs e)
        {
            string? file = SelectedInstalledFile();

            if (file == null)
                return;

            if (file.EndsWith(
                ".jar",
                StringComparison.OrdinalIgnoreCase))
            {
                ModrinthApi.SetEnabled(file, false);
                _status.Text = "Mod został wyłączony.";
                LoadInstalledMods();
            }
        }

        private void RemoveClick(
            object? sender,
            EventArgs e)
        {
            string? file = SelectedInstalledFile();

            if (file == null)
                return;

            DialogResult answer = MessageBox.Show(
                "Czy na pewno usunąć ten mod?",
                "Vex Client",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            File.Delete(file);
            _status.Text = "Mod został usunięty.";
            LoadInstalledMods();
        }

        private void RefreshClick(
            object? sender,
            EventArgs e)
        {
            LoadInstalledMods();
            _status.Text = "Lista modów odświeżona.";
        }

        private void SearchKeyDown(
            object? sender,
            KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            SearchClick(sender, e);
        }

        private void LoadInstalledMods()
        {
            Directory.CreateDirectory(_folder);
            _installed.Items.Clear();

            string[] files = Directory.GetFiles(
                _folder,
                "*.jar*",
                SearchOption.TopDirectoryOnly);

            foreach (string file in files)
            {
                bool enabled = file.EndsWith(
                    ".jar",
                    StringComparison.OrdinalIgnoreCase);

                ListViewItem item =
                    new ListViewItem(
                        Path.GetFileName(file));

                item.SubItems.Add(
                    enabled ? "Włączony" : "Wyłączony");

                item.Tag = file;
                _installed.Items.Add(item);
            }
        }

        private string? SelectedInstalledFile()
        {
            if (_installed.SelectedItems.Count == 0)
            {
                _status.Text =
                    "Wybierz mod z listy zainstalowanych.";
                return null;
            }

            return _installed.SelectedItems[0].Tag as string;
        }

        private void SetBusy(bool busy)
        {
            _find.Enabled = !busy;
            _install.Enabled = !busy;
            _refresh.Enabled = !busy;
            _search.Enabled = !busy;
            Cursor = busy
                ? Cursors.WaitCursor
                : Cursors.Default;
        }

        private static ListView CreateList()
        {
            ListView list = new ListView();
            list.Dock = DockStyle.Fill;
            list.View = View.Details;
            list.FullRowSelect = true;
            list.MultiSelect = false;
            list.HideSelection = false;
            list.BackColor = Color.FromArgb(29, 29, 38);
            list.ForeColor = Color.White;
            return list;
        }

        private static Label CreateSectionLabel(
            string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Top;
            label.Height = 30;
            label.ForeColor = Color.LightGray;
            label.Padding = new Padding(0, 5, 0, 0);
            return label;
        }

        private static Button CreateButton(
            string text,
            int width)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = width;
            button.Height = 36;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(132, 72, 210);
            button.ForeColor = Color.White;
            return button;
        }
    }
}
