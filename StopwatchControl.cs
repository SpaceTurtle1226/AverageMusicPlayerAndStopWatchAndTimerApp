using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GameHelper
{
    // 스톱워치 + 랩 기록 컨트롤
    public class StopwatchControl : UserControl
    {
        private System.Diagnostics.Stopwatch _sw = new();
        private System.Windows.Forms.Timer _tick;
        private Label _display;
        private Label _statusLbl;
        private ListBox _lapList;
        private List<TimeSpan> _laps = new();
        private Button _btnStart, _btnLap, _btnReset;

        public StopwatchControl()
        {
            this.BackColor = Win10Theme.BgBase;
            this.Dock = DockStyle.Fill;
            Build();
        }

        private void Build()
        {
            // 시간 표시
            _display = new Label
            {
                Text = "00:00.000",
                ForeColor = Win10Theme.TextPrimary,
                Font = new Font("Segoe UI Light", 42f),
                Size = new Size(640, 80),
                Location = new Point(12, 16),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            _statusLbl = new Label
            {
                Text = "대기 중",
                ForeColor = Win10Theme.TextMuted,
                Font = Win10Theme.FontSmall,
                AutoSize = true,
                Location = new Point(290, 100),
                BackColor = Color.Transparent
            };

            // 버튼
            _btnStart = Win10Theme.MakeButton("▶  시작", true, 110, 36);
            _btnStart.Location = new Point(140, 120);
            _btnStart.Click += BtnStart_Click;

            _btnLap = Win10Theme.MakeButton("🏁  랩", false, 90, 36);
            _btnLap.Location = new Point(260, 120);
            _btnLap.Enabled = false;
            _btnLap.Click += BtnLap_Click;

            _btnReset = Win10Theme.MakeButton("↺  리셋", false, 90, 36);
            _btnReset.Location = new Point(360, 120);
            _btnReset.Click += BtnReset_Click;

            // 랩 기록
            var lapHeader = Win10Theme.SectionHeader("랩 기록", 12, 170);

            var lapCard = Win10Theme.Card(12, 192, 650, 200);
            _lapList = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = Win10Theme.BgCard,
                ForeColor = Win10Theme.TextPrimary,
                Font = Win10Theme.FontMono,
                BorderStyle = BorderStyle.None,
                IntegralHeight = false
            };
            lapCard.Controls.Add(_lapList);

            this.Controls.AddRange(new Control[] {
                _display, _statusLbl, _btnStart, _btnLap, _btnReset, lapHeader, lapCard
            });

            // 타이머
            _tick = new System.Windows.Forms.Timer { Interval = 16 };
            _tick.Tick += (s, e) => UpdateDisplay();
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            if (_sw.IsRunning)
            {
                _sw.Stop();
                _tick.Stop();
                _btnStart.Text = "▶  계속";
                _statusLbl.Text = "일시정지";
                _statusLbl.ForeColor = Win10Theme.AccentOrange;
            }
            else
            {
                _sw.Start();
                _tick.Start();
                _btnStart.Text = "⏸  정지";
                _btnLap.Enabled = true;
                _statusLbl.Text = "▶ 진행 중";
                _statusLbl.ForeColor = Win10Theme.AccentGreen;
            }
        }

        private void BtnLap_Click(object sender, EventArgs e)
        {
            if (!_sw.IsRunning) return;
            var lapTime = _sw.Elapsed;
            TimeSpan split = _laps.Count > 0 ? lapTime - _laps[_laps.Count - 1] : lapTime;
            _laps.Add(lapTime);

            int n = _laps.Count;
            string entry = $"  Lap {n,2}   {FormatTime(lapTime)}   +{FormatTime(split)}";
            _lapList.Items.Insert(0, entry);
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            _sw.Reset();
            _tick.Stop();
            _laps.Clear();
            _lapList.Items.Clear();
            _display.Text = "00:00.000";
            _display.ForeColor = Win10Theme.TextPrimary;
            _btnStart.Text = "▶  시작";
            _btnLap.Enabled = false;
            _statusLbl.Text = "대기 중";
            _statusLbl.ForeColor = Win10Theme.TextMuted;
        }

        private void UpdateDisplay()
        {
            var t = _sw.Elapsed;
            _display.Text = FormatTime(t);
            // 1분 이상이면 파란색
            _display.ForeColor = t.TotalMinutes >= 1 ? Win10Theme.Accent : Win10Theme.TextPrimary;
        }

        private string FormatTime(TimeSpan t)
        {
            if (t.TotalHours >= 1)
                return $"{(int)t.TotalHours:D2}:{t.Minutes:D2}:{t.Seconds:D2}.{t.Milliseconds / 10:D2}";
            return $"{t.Minutes:D2}:{t.Seconds:D2}.{t.Milliseconds / 10:D2}";
        }
    }
}