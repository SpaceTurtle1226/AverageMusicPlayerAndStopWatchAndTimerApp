using System.Drawing;
using System.Windows.Forms;

namespace GameHelper
{
    public static class Win10Theme
    {
        // Windows 10 Fluent Design Colors
        public static Color BgBase = Color.FromArgb(243, 243, 243);
        public static Color BgPanel = Color.FromArgb(249, 249, 249);
        public static Color BgCard = Color.White;
        public static Color BgHover = Color.FromArgb(230, 230, 230);
        public static Color Border = Color.FromArgb(210, 210, 210);
        public static Color TextPrimary = Color.FromArgb(32, 32, 32);
        public static Color TextSecond = Color.FromArgb(100, 100, 100);
        public static Color TextMuted = Color.FromArgb(160, 160, 160);
        public static Color Accent = Color.FromArgb(0, 120, 215);  // Windows Blue
        public static Color AccentHover = Color.FromArgb(0, 102, 180);
        public static Color AccentLight = Color.FromArgb(204, 228, 247);
        public static Color AccentRed = Color.FromArgb(196, 43, 28);
        public static Color AccentGreen = Color.FromArgb(16, 124, 16);
        public static Color AccentOrange = Color.FromArgb(202, 80, 16);

        // Fonts (Segoe UI - Windows 10 standard)
        public static Font FontTitle = new Font("Segoe UI Light", 20f, FontStyle.Regular);
        public static Font FontHeading = new Font("Segoe UI Semibold", 10f);
        public static Font FontBody = new Font("Segoe UI", 9f);
        public static Font FontMono = new Font("Consolas", 9f);
        public static Font FontMonoLg = new Font("Segoe UI Light", 36f, FontStyle.Regular);
        public static Font FontSmall = new Font("Segoe UI", 8f);
        public static Font FontBold = new Font("Segoe UI", 9f, FontStyle.Bold);

        // Windows 10 스타일 버튼
        public static Button MakeButton(string text, bool primary = false, int w = 120, int h = 32)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                Font = FontBody,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter,
                UseVisualStyleBackColor = false
            };
            if (primary)
            {
                btn.BackColor = Accent;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = Accent;
                btn.FlatAppearance.MouseOverBackColor = AccentHover;
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 84, 153);
            }
            else
            {
                btn.BackColor = BgCard;
                btn.ForeColor = TextPrimary;
                btn.FlatAppearance.BorderColor = Border;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.MouseOverBackColor = BgHover;
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 215, 215);
            }
            btn.FlatAppearance.BorderSize = 1;
            return btn;
        }

        // 카드 패널 (흰 배경 + 테두리)
        public static Panel Card(int x, int y, int w, int h)
        {
            return new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = BgCard,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(12)
            };
        }

        // 섹션 제목
        public static Label SectionHeader(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Accent,
                Font = FontHeading,
                BackColor = Color.Transparent
            };
        }

        public static Label BodyLabel(string text, int x, int y, int w = 0)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(x, y),
                ForeColor = TextPrimary,
                Font = FontBody,
                BackColor = Color.Transparent
            };
            if (w > 0) { lbl.Size = new Size(w, 20); } else { lbl.AutoSize = true; }
            return lbl;
        }

        public static void ApplyToForm(Form form)
        {
            form.BackColor = BgBase;
            form.ForeColor = TextPrimary;
            form.Font = FontBody;
        }

        public static TrackBar Slider(int x, int y, int w = 180)
        {
            return new TrackBar
            {
                Location = new Point(x, y),
                Size = new Size(w, 30),
                Minimum = 0,
                Maximum = 100,
                Value = 70,
                TickFrequency = 10,
                BackColor = BgCard
            };
        }
    }
}