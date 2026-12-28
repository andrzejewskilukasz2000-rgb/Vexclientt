using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VexClient
{
    internal sealed class FabricInstallerForm : Form
    {
        private readonly FabricInstaller _installer;
        private readonly string _gameDirectory;
        private readonly ComboBox _versionBox;
        private readonly Button _installButton;
        private readonly Label _status;

        public FabricInstallerForm(
            FabricInstaller installer,
            string gameDirectory)
        {
            _installer = installer;
            _gameDirectory = gameDirectory;

            Text = "Vex Client - Instalacja Fabric";
            ClientSize = new Size(520, 280);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(18, 18, 24);
            ForeColor = Color.White;

            Label title = new Label();
            title.Text = "INSTALACJA FABRIC";
            title.Location = new Point(28, 24);
            title.AutoSize = true;
            title.Font = new Font(
                "Segoe UI",
                18F,
                FontStyle.Bold);
            title.ForeColor = Color.FromArgb(190, 120, 255);

            Label versionLabel = new Label();
            versionLabel.Text = "Wersja Minecrafta";
            versionLabel.Location = new Point(30, 82);
            versionLabel.AutoSize = true;
            versionLabel.ForeColor = Color.LightGray;

            _versionBox = new ComboBox();
            _versionBox.Location = new Point(30, 110);
            _versionBox.Width = 230;
            _versionBox.DropDownStyle =
                ComboBoxStyle.DropDownList;
            _versionBox.Items.Add("1.21.11");
            _versionBox.SelectedIndex = 0;

            _installButton = new Button();
            _installButton.Text = "ZAINSTALUJ FABRIC";
            _installButton.Location = new Point(280, 108);
            _installButton.Width = 190;
            _installButton.Height = 36;
            _installButton.FlatStyle = FlatStyle.Flat;
            _installButton.FlatAppearance.BorderSize = 0;
            _installButton.BackColor =
                Color.FromArgb(132, 72, 210);
            _installButton.ForeColor = Color.White;
            _installButton.Click += InstallButtonClick;

            _status = new Label();
            _status.Text = "Gotowy.";
            _status.Location = new Point(30, 175);
            _status.Width = 440;
            _status.Height = 55;
            _status.ForeColor = Color.LightGray;

            Controls.Add(title);
            Controls.Add(versionLabel);
            Controls.Add(_versionBox);
            Controls.Add(_installButton);
            Controls.Add(_status);
        }

        private async void InstallButtonClick(
            object? sender,
            EventArgs e)
        {
            if (_versionBox.SelectedItem is not string version)
                return;

            try
            {
                SetBusy(true);
                _status.Text = "Sprawdzanie instalacji Fabric...";

                bool installed =
                    await _installer.IsInstalledAsync(
                        version,
                        _gameDirectory);

                if (installed)
                {
                    _status.Text =
                        "Fabric dla tej wersji jest już zainstalowany.";
                    return;
                }

                _status.Text =
                    "Pobieranie profilu Fabric...";

                await _installer.InstallAsync(
                    version,
                    _gameDirectory);

                _status.Text =
                    "Fabric został zainstalowany.";
            }
            catch (Exception error)
            {
                _status.Text =
                    "Błąd instalacji: " + error.Message;
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            _versionBox.Enabled = !busy;
            _installButton.Enabled = !busy;
            Cursor = busy
                ? Cursors.WaitCursor
                : Cursors.Default;
        }
    }
}
