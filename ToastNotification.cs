using System;
using System.Drawing;
using System.Windows.Forms;

namespace GameHelper
{
	// 우하단에 잠깐 떴다 사라지는 Windows 10 스타일 토스트
	public class ToastNotification : Form
	{
		private System.Windows.Forms.Timer _fadeTimer;
		private float _opacity = 0f;
		private bool _fadingOut = false;
		private int _displayMs;

		public ToastNotification(string title, string message,
			ToastType type = ToastType.Info, int displayMs = 3000)
		{
			_displayMs = displayMs;
			InitToast(title, message, type);
		}

		public enum ToastType { Info, Success, Warning, Error }

		private void InitToast(string title, string message, ToastType type)
		{
			this.FormBorderStyle = FormBorderStyle.None;
			this.TopMost = true;
			this.ShowInTaskbar = false;
			this.Size = new Size(300, 80);
			this.Opacity = 0;
			this.BackColor = Color.White;

			// 우하단 위치
			var screen = Screen.PrimaryScreen.WorkingArea;
			this.Location = new Point(screen.Right - 316, screen.Bottom - 96);

			// 왼쪽 컬러 바
			Color accent = type switch
			{
				ToastType.Success => Win10Theme.AccentGreen,
				ToastType.Warning => Win10Theme.AccentOrange,
				ToastType.Error => Win10Theme.AccentRed,
				_ => Win10Theme.Accent
			};

			var bar = new Panel
			{
				Location = new Point(0, 0),
				Size = new Size(4, 80),
				BackColor = accent
			};

			var titleLbl = new Label
			{
				Text = title,
				Location = new Point(14, 10),
				Size = new Size(276, 20),
				ForeColor = Color.FromArgb(32, 32, 32),
				Font = new Font("Segoe UI Semibold", 9f),
				BackColor = Color.Transparent
			};

			var msgLbl = new Label
			{
				Text = message,
				Location = new Point(14, 32),
				Size = new Size(276, 36),
				ForeColor = Color.FromArgb(100, 100, 100),
				Font = new Font("Segoe UI", 8.5f),
				BackColor = Color.Transparent
			};

			var border = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = Color.Transparent
			};

			this.Controls.AddRange(new Control[] { bar, titleLbl, msgLbl });

			// 테두리
			this.Paint += (s, e) =>
			{
				using var pen = new Pen(Color.FromArgb(200, 200, 200), 1);
				e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
			};

			// 페이드 타이머
			_fadeTimer = new System.Windows.Forms.Timer { Interval = 16 };
			_fadeTimer.Tick += FadeTimer_Tick;
		}

		private void FadeTimer_Tick(object sender, EventArgs e)
		{
			if (!_fadingOut)
			{
				_opacity = Math.Min(1f, _opacity + 0.08f);
				this.Opacity = _opacity;
				if (_opacity >= 1f)
				{
					_fadeTimer.Stop();
					// 일정 시간 후 페이드아웃
					var wait = new System.Windows.Forms.Timer { Interval = _displayMs };
					wait.Tick += (s, ev) => { wait.Stop(); _fadingOut = true; _fadeTimer.Start(); };
					wait.Start();
				}
			}
			else
			{
				_opacity = Math.Max(0f, _opacity - 0.05f);
				this.Opacity = _opacity;
				if (_opacity <= 0f)
				{
					_fadeTimer.Stop();
					this.Close();
				}
			}
		}

		public static void Show(string title, string message,
			ToastType type = ToastType.Info, int ms = 3000)
		{
			var toast = new ToastNotification(title, message, type, ms);
			toast.Show();
			toast._fadeTimer.Start();
		}

		protected override CreateParams CreateParams
		{
			get
			{
				var cp = base.CreateParams;
				cp.ExStyle |= 0x80; // WS_EX_TOOLWINDOW
				return cp;
			}
		}
	}
}