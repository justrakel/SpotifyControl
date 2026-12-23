using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpotifyControl
{
    internal class VolumeOsdForm : Form
    {
        private readonly Panel _barFill;
        private readonly Label _percentLabel;
        private readonly System.Windows.Forms.Timer _hideTimer;

        private const int BarWidth = 200;

        public VolumeOsdForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(220, 46);

            UpdatePosition();

            Panel barBackground = new Panel
            {
                BackColor = Color.Gray,
                Location = new Point(10, 10),
                Size = new Size(BarWidth, 12)
            };

            _barFill = new Panel
            {
                BackColor = Color.Lime,
                Location = new Point(0, 0),
                Size = new Size(0, 12)
            };

            barBackground.Controls.Add(_barFill);
            Controls.Add(barBackground);

            _percentLabel = new Label
            {
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(10, 26),
                Size = new Size(BarWidth, 16)
            };
            Controls.Add(_percentLabel);

            _hideTimer = new System.Windows.Forms.Timer { Interval = 800 };
            _hideTimer.Tick += (s, e) =>
            {
                _hideTimer.Stop();
                Hide();
                TrayAppContext.TrimMemory();
            };
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x20 | 0x80 | 0x08000000; // click-through, toolwindow, no-activate
                return cp;
            }
        }

        private void UpdatePosition()
        {
            var screen = Screen.PrimaryScreen!.Bounds;
            var target = new Point(screen.Right - Width - 20, screen.Top + 20);
            if (Location != target)
                Location = target;
        }

        public void ShowVolume(int volume)
        {
            int clamped = Math.Clamp(volume, 0, 100);
            _barFill.Width = (int)Math.Round(BarWidth * clamped / 100.0);
            _percentLabel.Text = $"{clamped}%";

            UpdatePosition();

            if (!Visible)
                Show();

            _hideTimer.Stop();
            _hideTimer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _hideTimer.Stop();
                _hideTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}