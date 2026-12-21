using System.Globalization;
using Clicker.Core;

namespace Clicker.App;

internal sealed class MainForm : Form
{
    private readonly ClickSession _session = new();
    private readonly ClickLoop _loop;
    private readonly GlobalHotkey _hotkey = new();
    private readonly NotifyIcon _tray = new();
    private readonly Label _stateLabel = new();
    private readonly TextBox _intervalBox = new();
    private readonly Label _intervalError = new();
    private readonly Button _toggleButton = new();
    private readonly CheckBox _alwaysOnTop = new();
    private readonly Label _hotkeyHint = new();
    private bool _allowClose;
    private bool _syncingUi;

    public MainForm()
    {
        _loop = new ClickLoop(_session, new WindowsMouseClicker());

        Text = "Clicker";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = true;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(340, 250);
        TopMost = true;
        Font = new Font("Segoe UI", 10F);
        ShowInTaskbar = true;

        BuildLayout();
        ConfigureTray();

        _hotkey.Pressed += (_, _) => BeginInvoke(ToggleFromHotkey);
        Load += OnLoad;
        FormClosing += OnFormClosing;
        Resize += OnResize;

        RefreshUi();
    }

    private void BuildLayout()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 8,
            Padding = new Padding(16)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var title = new Label
        {
            Text = "Otomatik tıklayıcı",
            AutoSize = true,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 8)
        };

        _stateLabel.AutoSize = true;
        _stateLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _stateLabel.Margin = new Padding(0, 0, 0, 12);

        var intervalLabel = new Label
        {
            Text = "Aralık (saniye)",
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4)
        };

        _intervalBox.Width = 120;
        _intervalBox.Text = ClickInterval.DefaultSeconds.ToString("0.###", CultureInfo.GetCultureInfo("tr-TR"));
        _intervalBox.Margin = new Padding(0, 0, 0, 4);
        _intervalBox.Leave += (_, _) => ApplyIntervalFromUi();
        _intervalBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                ApplyIntervalFromUi();
                e.SuppressKeyPress = true;
            }
        };

        _intervalError.AutoSize = true;
        _intervalError.ForeColor = Color.Firebrick;
        _intervalError.Margin = new Padding(0, 0, 0, 8);

        _toggleButton.AutoSize = true;
        _toggleButton.Padding = new Padding(12, 4, 12, 4);
        _toggleButton.Margin = new Padding(0, 4, 0, 8);
        _toggleButton.Click += (_, _) => ToggleFromUi();

        _alwaysOnTop.Text = "Her zaman üstte";
        _alwaysOnTop.AutoSize = true;
        _alwaysOnTop.Checked = true;
        _alwaysOnTop.CheckedChanged += (_, _) => TopMost = _alwaysOnTop.Checked;

        _hotkeyHint.AutoSize = true;
        _hotkeyHint.Text = "Kısayol: F6  —  başlat / durdur";
        _hotkeyHint.ForeColor = Color.DimGray;
        _hotkeyHint.Margin = new Padding(0, 8, 0, 0);

        layout.Controls.Add(title);
        layout.Controls.Add(_stateLabel);
        layout.Controls.Add(intervalLabel);
        layout.Controls.Add(_intervalBox);
        layout.Controls.Add(_intervalError);
        layout.Controls.Add(_toggleButton);
        layout.Controls.Add(_alwaysOnTop);
        layout.Controls.Add(_hotkeyHint);
        Controls.Add(layout);
    }

    private void ConfigureTray()
    {
        _tray.Icon = SystemIcons.Application;
        _tray.Visible = true;
        _tray.Text = "Clicker — Durdu";
        _tray.DoubleClick += (_, _) => RestoreFromTray();

        var menu = new ContextMenuStrip();
        menu.Items.Add("Göster", null, (_, _) => RestoreFromTray());
        menu.Items.Add("Başlat / Durdur", null, (_, _) => ToggleFromUi());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Çıkış", null, (_, _) => ExitApplication());
        _tray.ContextMenuStrip = menu;
    }

    private void OnLoad(object? sender, EventArgs e)
    {
        if (!_hotkey.RegisterF6())
        {
            MessageBox.Show(
                this,
                "F6 kısayolu kaydedilemedi. Başka bir uygulama F6 kullanıyor olabilir. Penceredeki düğmeyle başlatıp durdurabilirsiniz.",
                "Clicker",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void ToggleFromHotkey() => ToggleFromUi();

    private void ToggleFromUi()
    {
        if (!_session.IsRunning && !ApplyIntervalFromUi())
        {
            return;
        }

        if (_session.IsRunning)
        {
            StopClicking();
        }
        else
        {
            StartClicking();
        }

        RefreshUi();
    }

    private bool ApplyIntervalFromUi()
    {
        if (_syncingUi)
        {
            return true;
        }

        if (!_session.TrySetInterval(_intervalBox.Text, out var error))
        {
            _intervalError.Text = ClickInterval.Describe(error);
            return false;
        }

        _intervalError.Text = string.Empty;
        _syncingUi = true;
        _intervalBox.Text = _session.Interval.ToString();
        _syncingUi = false;
        return true;
    }

    private void StartClicking()
    {
        _session.Start();
        DisplayWake.KeepAwake();
        _loop.Start();
    }

    private void StopClicking()
    {
        _loop.Stop();
        _session.Stop();
        DisplayWake.AllowSleep();
    }

    private void RefreshUi()
    {
        var running = _session.IsRunning;
        _stateLabel.Text = running ? "Durum: Çalışıyor" : "Durum: Durdu";
        _stateLabel.ForeColor = running ? Color.ForestGreen : Color.DimGray;
        _toggleButton.Text = running ? "Durdur" : "Başlat";
        _tray.Text = running ? "Clicker — Çalışıyor" : "Clicker — Durdu";
        var trayToggle = _tray.ContextMenuStrip?.Items[1];
        if (trayToggle is not null)
        {
            trayToggle.Text = running ? "Durdur" : "Başlat";
        }
    }

    private void OnResize(object? sender, EventArgs e)
    {
        if (WindowState == FormWindowState.Minimized)
        {
            Hide();
            ShowInTaskbar = false;
        }
    }

    private void RestoreFromTray()
    {
        Show();
        ShowInTaskbar = true;
        WindowState = FormWindowState.Normal;
        Activate();
    }

    private void ExitApplication()
    {
        _allowClose = true;
        Close();
    }

    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_allowClose && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            WindowState = FormWindowState.Minimized;
            return;
        }

        StopClicking();
        _hotkey.Dispose();
        _tray.Visible = false;
        _tray.Dispose();
        _loop.Dispose();
    }
}
