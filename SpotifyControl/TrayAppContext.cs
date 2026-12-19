using System;
using System.Collections.Generic;
using System.Text;

namespace SpotifyControl
{
    internal class TrayAppContext : ApplicationContext
    {

        NotifyIcon notifyIcon = new NotifyIcon();
        private HotkeyWindows _hotkeyWindow = new HotkeyWindows();

        private readonly VolumeOsdForm osd = new VolumeOsdForm();

        //Costructor
        public TrayAppContext()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Exit", null, OnExit);

            notifyIcon.Icon = SystemIcons.Application;
            notifyIcon.Text = "Spotify Control";
            notifyIcon.ContextMenuStrip = menu;
            notifyIcon.Visible = true;

            _hotkeyWindow.HotkeyPressed += OnHotkeyPressed;
            _hotkeyWindow.Register(1, HotkeyWindows.MOD_SHIFT, Keys.Add);
            _hotkeyWindow.Register(2, HotkeyWindows.MOD_SHIFT, Keys.Subtract);
            _hotkeyWindow.Register(3, 0, Keys.NumPad6);
            _hotkeyWindow.Register(4, 0, Keys.NumPad4);
            _hotkeyWindow.Register(5, 0, Keys.NumPad5);
        }

        //methods
        private void OnExit(object? sender, EventArgs e)
        {
            notifyIcon.Visible = false;
            for (int id = 1; id <= 5; id++)
                _hotkeyWindow.Unregister(id);
            osd.Dispose();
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
    }
}
