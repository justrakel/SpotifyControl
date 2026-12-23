using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SpotifyControl
{
    internal class TrayAppContext : ApplicationContext
    {
        private readonly NotifyIcon _notifyIcon = new NotifyIcon();
        private readonly HotkeyWindows _hotkeyWindow = new HotkeyWindows();
        private readonly VolumeOsdForm _osd = new VolumeOsdForm();

        private readonly Icon _iconActive;
        private readonly Icon _iconInactive;

        private readonly System.Windows.Forms.Timer _spotifyTimer;
        private readonly ToolStripMenuItem _pauseItem;
        private bool _hotkeysRegistered = false;
        private bool _isPaused = false;

        public TrayAppContext()
        {
            _iconActive = CreateTrayIcon(true);
            _iconInactive = CreateTrayIcon(false);

            ContextMenuStrip menu = new ContextMenuStrip();

            _notifyIcon.Icon = _iconInactive;
            _notifyIcon.Text = "Spotify Control";
            _notifyIcon.ContextMenuStrip = menu;
            _notifyIcon.Visible = true;

            _hotkeyWindow.HotkeyPressed += OnHotkeyPressed;
            _pauseItem = new ToolStripMenuItem("Pause", null, OnTogglePause);
            menu.Items.Add(_pauseItem);
            menu.Items.Add("Reload", null, OnReload);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Exit", null, OnExit);

            _spotifyTimer = new System.Windows.Forms.Timer { Interval = 5000 };
            _spotifyTimer.Tick += (s, e) => UpdateHotkeysState();
            _spotifyTimer.Start();

            UpdateHotkeysState();
            TrimMemory();
        }

        private void SetTrayIcon(bool active)
        {
            _notifyIcon.Icon = active ? _iconActive : _iconInactive;
        }

        private void OnExit(object? sender, EventArgs e)
        {
            _spotifyTimer.Stop();
            _spotifyTimer.Dispose();
            _notifyIcon.Visible = false;
            UnregisterAllHotkeys();
            _hotkeyWindow.Dispose();
            _osd.Dispose();
            _iconActive.Dispose();
            _iconInactive.Dispose();
            _notifyIcon.Dispose();
            Application.Exit();
        }

        private void OnHotkeyPressed(int id)
        {
            switch (id)
            {
                case 1:
                    if (AudioController.ChangeProcessVolume("Spotify", 5) is float volUp)
                        _osd.ShowVolume((int)volUp);
                    break;
                case 2:
                    if (AudioController.ChangeProcessVolume("Spotify", -5) is float volDown)
                        _osd.ShowVolume((int)volDown);
                    break;
                case 3:
                    HotkeyWindows.SendMediaKey(Keys.MediaNextTrack);
                    break;
                case 4:
                    HotkeyWindows.SendMediaKey(Keys.MediaPreviousTrack);
                    break;
                case 5:
                    HotkeyWindows.SendMediaKey(Keys.MediaPlayPause);
                    break;
            }
        }

        private void RegisterAllHotkeys()
        {
            if (_hotkeysRegistered) return;
            _hotkeyWindow.Register(1, HotkeyWindows.MOD_SHIFT, Keys.Add);
            _hotkeyWindow.Register(2, HotkeyWindows.MOD_SHIFT, Keys.Subtract);
            _hotkeyWindow.Register(3, 0, Keys.NumPad6);
            _hotkeyWindow.Register(4, 0, Keys.NumPad4);
            _hotkeyWindow.Register(5, 0, Keys.NumPad5);
            _hotkeysRegistered = true;
            SetTrayIcon(true);
        }

        private void UnregisterAllHotkeys()
        {
            if (!_hotkeysRegistered) return;
            for (int id = 1; id <= 5; id++)
                _hotkeyWindow.Unregister(id);
            _hotkeysRegistered = false;
            SetTrayIcon(false);
        }

        private bool IsSpotifyRunning()
        {
            var procs = Process.GetProcessesByName("Spotify");
            bool running = procs.Length > 0;
            foreach (var p in procs) p.Dispose();
            return running;
        }

        private void UpdateHotkeysState()
        {
            if (!_isPaused && IsSpotifyRunning())
                RegisterAllHotkeys();
            else
                UnregisterAllHotkeys();
        }

        private void OnTogglePause(object? sender, EventArgs e)
        {
            _isPaused = !_isPaused;
            _pauseItem.Text = _isPaused ? "Resume" : "Pause";
            UpdateHotkeysState();
        }

        private void OnReload(object? sender, EventArgs e)
        {
            UnregisterAllHotkeys();
            _isPaused = false;
            _pauseItem.Text = "Pause";
            UpdateHotkeysState();
            TrimMemory();
        }

        private static Icon CreateTrayIcon(bool active)
        {
            using Bitmap bmp = new Bitmap(32, 32);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using SolidBrush bg = new SolidBrush(active ? Color.FromArgb(30, 215, 96) : Color.Gray);
            g.FillEllipse(bg, 1, 1, 30, 30);

            using SolidBrush bar = new SolidBrush(Color.FromArgb(24, 24, 24));
            g.FillRectangle(bar, 9, 14, 3, 9);
            g.FillRectangle(bar, 14, 10, 4, 13);
            g.FillRectangle(bar, 20, 16, 3, 7);

            IntPtr hIcon = bmp.GetHicon();
            try
            {
                using var temp = Icon.FromHandle(hIcon);
                return (Icon)temp.Clone();
            }
            finally
            {
                DestroyIcon(hIcon);
            }
        }

        internal static void TrimMemory()
        {
            try
            {
                EmptyWorkingSet(Process.GetCurrentProcess().Handle);
            }
            catch { }
        }

        [DllImport("psapi.dll")]
        private static extern int EmptyWorkingSet(IntPtr hwProc);

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr handle);
    }
}