using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace SpotifyControl
{
    internal class HotkeyWindows : NativeWindow
    {
        private const int WM_HOTKEY = 0x0312;
        public const uint MOD_SHIFT = 0x0004;
        private const uint KEYEVENTF_KEYUP = 0x0002;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        public event Action<int>? HotkeyPressed;

        //constructor
        public HotkeyWindows()
        {
            CreateHandle(new CreateParams());
        }

        //methods
        public void Register(int id, uint modifiers, Keys key)
        {
            RegisterHotKey(Handle, id, modifiers, (uint)key);
        }

        public void Unregister(int id)
        {
            UnregisterHotKey(Handle, id);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                HotkeyPressed?.Invoke(id);
            }
            base.WndProc(ref m);
        }

        public static void SendMediaKey(Keys key)
        {
            keybd_event((byte)key, 0, 0, UIntPtr.Zero);               // press
            keybd_event((byte)key, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // release
        }
    }
}
