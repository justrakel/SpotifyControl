using System;
using System.Collections.Generic;
using System.Text;

namespace SpotifyControl
{
    internal class TrayAppContext : ApplicationContext
    {

        NotifyIcon notifyIcon = new NotifyIcon();

        //Costructor
        public TrayAppContext()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Exit", null, OnExit);

            notifyIcon.Icon = SystemIcons.Application;
            notifyIcon.Text = "Spotify Control";
            notifyIcon.ContextMenuStrip = menu;
            notifyIcon.Visible = true;
        }

        //methods
        private void OnExit(object? sender, EventArgs e)
        {
            notifyIcon.Visible = false;
            Application.Exit();
        }
    }
}
