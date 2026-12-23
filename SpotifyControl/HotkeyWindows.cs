using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SpotifyControl
{
    internal class HotkeyWindows : NativeWindow, IDisposable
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

        public HotkeyWindows()
        {
            CreateHandle(new CreateParams());
        }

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
                HotkeyPressed?.Invoke(m.WParam.ToInt32());
            }
            base.WndProc(ref m);
        }

        public static void SendMediaKey(Keys key)
        {
            keybd_event((byte)key, 0, 0, UIntPtr.Zero);               // press
            keybd_event((byte)key, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // release
        }

        public void Dispose()
        {
            if (Handle != IntPtr.Zero)
                DestroyHandle();
        }
    }
}