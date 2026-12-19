using System;
using System.Collections.Generic;
using System.Text;

namespace SpotifyControl
{
    internal class TrayAppContext : ApplicationContext
    {
        //Costructor
        public TrayAppContext()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Exit", null);
            Icon = SystemIcons.Application;
        }
    }
}
