using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace SpotifyControl
{
    internal class TrayAppContext : ApplicationContext
    {

        NotifyIcon notifyIcon = new NotifyIcon();
        private HotkeyWindows _hotkeyWindow = new HotkeyWindows();

        private readonly VolumeOsdForm osd = new VolumeOsdForm();

        private readonly System.Windows.Forms.Timer _spotifyTimer;
        private readonly ToolStripMenuItem _pauseItem;
        private bool _hotkeysRegistered = false;
        private bool _isPaused = false;



        //Costructor
        public TrayAppContext()
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            SetTrayIcon(false);
            notifyIcon.Text = "Spotify Control";
            notifyIcon.ContextMenuStrip = menu;
            notifyIcon.Visible = true;

            _hotkeyWindow.HotkeyPressed += OnHotkeyPressed;
            _pauseItem = new ToolStripMenuItem("Pause", null, OnTogglePause);
            menu.Items.Add(_pauseItem);
            menu.Items.Add("Reload", null, OnReload);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Exit", null, OnExit);

            _spotifyTimer = new System.Windows.Forms.Timer { Interval = 2000 };
            _spotifyTimer.Tick += (s, e) => UpdateHotkeysState();
            _spotifyTimer.Start();

            UpdateHotkeysState(); // controllo immediato all'avvio
        }

        //methods

        private void SetTrayIcon(bool active)
        {
            notifyIcon.Icon?.Dispose();
            notifyIcon.Icon = CreateTrayIcon(active);
        }

        private void OnExit(object? sender, EventArgs e)
        {
            _spotifyTimer.Stop();
            _spotifyTimer.Dispose();
            notifyIcon.Visible = false;
            UnregisterAllHotkeys();
            osd.Dispose();
            notifyIcon.Icon?.Dispose();
            Application.Exit();
        }

        private void OnHotkeyPressed(int id)
        {
            switch (id)
            {
                case 1:
                    if (AudioController.ChangeProcessVolume("Spotify", 5) is float volUp)
                        osd.ShowVolume((int)volUp);
                    break;
                case 2:
                    if (AudioController.ChangeProcessVolume("Spotify", -5) is float volDown)
                        osd.ShowVolume((int)volDown);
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
            _pauseItem.Text = _isPaused ? "Riprendi" : "Pausa";
            UpdateHotkeysState();
        }

        private void OnReload(object? sender, EventArgs e)
        {
            UnregisterAllHotkeys();
            _isPaused = false;
            _pauseItem.Text = "Pausa";
            UpdateHotkeysState();
        }

        private static Icon CreateTrayIcon(bool active)
        {
            using Bitmap bmp = new Bitmap(32, 32);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using SolidBrush bg = new SolidBrush(active ? Color.FromArgb(30, 215, 96) : Color.Gray);
            g.FillEllipse(bg, 1, 1, 30, 30);

            using SolidBrush bar = new SolidBrush(Color.FromArgb(24, 24, 24));
            g.FillRectangle(bar, 9, 14, 3, 9);
            g.FillRectangle(bar, 14, 10, 4, 13);
            g.FillRectangle(bar, 20, 16, 3, 7);

            IntPtr hIcon = bmp.GetHicon();
            Icon icon = (Icon)Icon.FromHandle(hIcon).Clone();
            DestroyIcon(hIcon);
            return icon;
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr handle);
    }
}
