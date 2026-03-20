using System;
using System.Drawing;
using System.Windows.Forms;

namespace GameHelper
{
    public class OverlayForm : Form
    {
        private Label _timerLabel;
        private Label _trackLabel;
        private Label _statusLabel;
        private Panel _dragPanel;
        private bool _isDragging;
        private Point _dragStart;

        public OverlayForm()
        {
            InitializeOverlay();
        }

        private void InitializeOverlay()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.BackColor = Color.FromArgb(15, 15, 20);
            this.TransparencyKey = Color.Magenta;
            this.Opacity = 0.85;
            this.Size = new Size(260, 110);
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(
                Screen.PrimaryScreen.WorkingArea.Right - 270,
                Screen.PrimaryScreen.WorkingArea.Top + 20
            );

            // Rounded border panel
            _dragPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 18, 26),
                Cursor = Cursors.SizeAll
            };
            _dragPanel.MouseDown += (s, e) => { _isDragging = true; _dragStart = e.Location; };
            _dragPanel.MouseMove += (s, e) =>
            {
                if (_isDragging)
                    Location = new Point(Left + e.X - _dragStart.X, Top + e.Y - _dragStart.Y);
            };
            _dragPanel.MouseUp += (s, e) => _isDragging = false;

            // Close button
            var closeBtn = new Label
            {
                Text = "✕",
                ForeColor = Color.FromArgb(120, 120, 130),
                Font = new Font("Segoe UI", 9f),
                Size = new Size(20, 20),
                Location = new Point(235, 5),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            closeBtn.Click += (s, e) => Hide();
            closeBtn.MouseEnter += (s, e) => closeBtn.ForeColor = Color.FromArgb(255, 60, 80);
            closeBtn.MouseLeave += (s, e) => closeBtn.ForeColor = Color.FromArgb(120, 120, 130);

            // Title bar
            var titleLabel = new Label
            {
                Text = "⚡ GAME HELPER",
                ForeColor = Color.FromArgb(0, 220, 120),
                Font = new Font("Consolas", 8f, FontStyle.Bold),
                Size = new Size(230, 18),
                Location = new Point(8, 6),
                BackColor = Color.Transparent
            };

            // Divider
            var divider = new Panel
            {
                Location = new Point(0, 24),
                Size = new Size(260, 1),
                BackColor = Color.FromArgb(40, 40, 55)
            };

            // Timer label
            _timerLabel = new Label
            {
                Text = "⏱  --:--",
                ForeColor = Color.FromArgb(0, 200, 255),
                Font = new Font("Consolas", 18f, FontStyle.Bold),
                Size = new Size(250, 40),
                Location = new Point(8, 30),
                BackColor = Color.Transparent
            };

            // Track label
            _trackLabel = new Label
            {
                Text = "♪  대기 중...",
                ForeColor = Color.FromArgb(180, 130, 255),
                Font = new Font("Segoe UI", 8f),
                Size = new Size(250, 18),
                Location = new Point(8, 72),
                BackColor = Color.Transparent
            };

            // Status
            _statusLabel = new Label
            {
                Text = "● READY",
                ForeColor = Color.FromArgb(0, 220, 120),
                Font = new Font("Consolas", 7f),
                Size = new Size(250, 15),
                Location = new Point(8, 90),
                BackColor = Color.Transparent
            };

            _dragPanel.Controls.AddRange(new Control[] {
                titleLabel, divider, _timerLabel, _trackLabel, _statusLabel, closeBtn
            });
            Controls.Add(_dragPanel);
        }

        public void UpdateTimer(string text, Color? color = null)
        {
            if (InvokeRequired) { Invoke(new Action(() => UpdateTimer(text, color))); return; }
            _timerLabel.Text = "⏱  " + text;
            _timerLabel.ForeColor = color ?? Color.FromArgb(0, 200, 255);
        }

        public void UpdateTrack(string trackName)
        {
            if (InvokeRequired) { Invoke(new Action(() => UpdateTrack(trackName))); return; }
            string display = trackName.Length > 28 ? trackName.Substring(0, 25) + "..." : trackName;
            _trackLabel.Text = "♪  " + display;
        }

        public void UpdateStatus(string status, Color? color = null)
        {
            if (InvokeRequired) { Invoke(new Action(() => UpdateStatus(status, color))); return; }
            _statusLabel.Text = status;
            _statusLabel.ForeColor = color ?? Color.FromArgb(0, 220, 120);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using var pen = new Pen(Color.FromArgb(0, 220, 120), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x80; // WS_EX_TOOLWINDOW - hide from Alt+Tab
                return cp;
            }
        }
    }
}
