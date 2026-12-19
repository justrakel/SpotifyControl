using System;
using System.Collections.Generic;
using System.Text;

namespace SpotifyControl
{
    internal class TrayAppContext : ApplicationContext
    {

        NotifyIcon notifyIcon = new NotifyIcon();
        private HotkeyWindows hotkeyWindow = new HotkeyWindows();

        //Costructor
        public TrayAppContext()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Exit", null, OnExit);

            notifyIcon.Icon = SystemIcons.Application;
            notifyIcon.Text = "Spotify Control";
            notifyIcon.ContextMenuStrip = menu;
            notifyIcon.Visible = true;

            hotkeyWindow.HotkeyPressed += OnHotkeyPressed;
            hotkeyWindow.Register(1, HotkeyWindows.MOD_SHIFT, Keys.Add);
            hotkeyWindow.Register(2, HotkeyWindows.MOD_SHIFT, Keys.Subtract);
            hotkeyWindow.Register(3, 0, Keys.NumPad6);
            hotkeyWindow.Register(4, 0, Keys.NumPad4);
            hotkeyWindow.Register(5, 0, Keys.NumPad5);
        }

        //methods
        private void OnExit(object? sender, EventArgs e)
        {
            notifyIcon.Visible = false;
            for (int id = 1; id <= 5; id++)
                hotkeyWindow.Unregister(id);
            Application.Exit();
        }

        private void OnHotkeyPressed(int id)
        {
            switch (id)
            {
                case 1:
                    AudioController.ChangeProcessVolume("Spotify", 5);
                    break;
                case 2:
                    AudioController.ChangeProcessVolume("Spotify", -5);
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
