using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GameHelper
{
    public class MainForm : Form
    {
        // Core components
        private HotkeyManager _hotkeyManager;
        private MusicPlayer _music;
        private SessionTracker _session;
        private OverlayForm _overlay;
        private NotifyIcon _trayIcon;
        private ContextMenuStrip _trayMenu;

        // Timers
        private System.Windows.Forms.Timer _countdownTick;
        private System.Windows.Forms.Timer _sessionTick;
        private System.Windows.Forms.Timer _coolTimeTick;

        private int _countdownSeconds = 0;
        private bool _countdownRunning = false;
        private int _coolTimeSeconds = 0;
        private bool _coolTimeRunning = false;

        // UI
        private TabControl _tabs;

        // Timer tab
        private Label _cdDisplay, _ctDisplay;
        private ProgressBar _cdProgress;
        private int _cdTotal = 0;
        private NumericUpDown _cdMinutes, _cdSeconds, _ctMinutes, _ctSeconds;
        private Label _cdStatus, _ctStatus;

        // Music tab
        private ListBox _playlist;
        private Label _nowPlaying;
        private TrackBar _volSlider;
        private Button _btnPlay, _btnPause, _btnNext, _btnPrev;
        private Label _playIcon;
        private Label _folderPathLbl;
        private Label _trackCountLbl;

        // Session tab
        private Label _sessionTimeLabel;
        private ListBox _eventLog;
        private Label _statTimers, _statHotkeys, _statTracks;

        // Hotkey tab
        private ListBox _hotkeyList;
        private List<(int id, string desc)> _registeredHotkeys = new List<(int, string)>();

        // Settings
        private CheckBox _alwaysOnTopCheck;

        public MainForm()
        {
            InitializeComponent();
            InitializeLogic();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            Win10Theme.ApplyToForm(this);
            this.Text = "Game Helper";
            this.Size = new Size(720, 590);
            this.MinimumSize = new Size(720, 590);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ── 파란 타이틀바 ──
            var titlePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Win10Theme.Accent
            };

            var titleLabel = new Label
            {
                Text = "Game Helper",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Light", 16f, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(14, 12)
            };

            var versionLabel = new Label
            {
                Text = "게임 편의 도구",
                ForeColor = Color.FromArgb(180, 220, 255),
                Font = Win10Theme.FontSmall,
                AutoSize = true,
                Location = new Point(208, 18)
            };

            // 항상 위에 체크박스
            _alwaysOnTopCheck = new CheckBox
            {
                Text = "항상 위에",
                ForeColor = Color.White,
                Font = Win10Theme.FontBody,
                AutoSize = true,
                Location = new Point(520, 16),
                Checked = false,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            _alwaysOnTopCheck.CheckedChanged += (s, e) =>
            {
                this.TopMost = _alwaysOnTopCheck.Checked;
            };

            titlePanel.Controls.AddRange(new Control[] { titleLabel, versionLabel, _alwaysOnTopCheck });
            _tabs = new TabControl
            {
                Location = new Point(0, 52),   // 타이틀바 높이(52) 아래부터 시작
                Size = new Size(720, 510),     // 폼 크기에서 타이틀 높이 뺀 값
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.5f),
                Padding = new Point(14, 6),
                ItemSize = new Size(108, 34),
                DrawMode = TabDrawMode.OwnerDrawFixed
            };
            _tabs.DrawItem += Tabs_DrawItem;

            _tabs.TabPages.Add(BuildHomeTab());
            _tabs.TabPages.Add(BuildTimerTab());
            _tabs.TabPages.Add(BuildMusicTab());
            _tabs.TabPages.Add(BuildStopwatchTab());
            _tabs.TabPages.Add(BuildSessionTab());
            _tabs.TabPages.Add(BuildHotkeyTab());

            this.Controls.Add(titlePanel);  // 먼저
            this.Controls.Add(_tabs);       // 나중에

            this.ResumeLayout();
        }

        private void Tabs_DrawItem(object sender, DrawItemEventArgs e)
        {
            var g = e.Graphics;
            var tab = _tabs.TabPages[e.Index];
            var rect = _tabs.GetTabRect(e.Index);
            bool selected = e.Index == _tabs.SelectedIndex;

            g.FillRectangle(new SolidBrush(selected ? Color.White : Win10Theme.BgBase), rect);
            if (selected)
                g.DrawLine(new Pen(Win10Theme.Accent, 2), rect.Left, rect.Bottom - 2, rect.Right, rect.Bottom - 2);

            var color = selected ? Win10Theme.Accent : Win10Theme.TextSecond;
            TextRenderer.DrawText(g, tab.Text,
                new Font("Segoe UI", 9f, selected ? FontStyle.Bold : FontStyle.Regular),
                rect, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // ════════════════════════════════════════
        //  홈 탭
        // ════════════════════════════════════════
        private TabPage BuildHomeTab()
        {
            var page = new TabPage("🏠 홈") { BackColor = Win10Theme.BgBase };

            // 빠른 제어 카드
            var quickCard = Win10Theme.Card(12, 12, 674, 100);
            quickCard.Controls.Add(Win10Theme.SectionHeader("빠른 제어", 10, 8));

            var qPlay = Win10Theme.MakeButton("▶ 음악 재생", true, 120, 32);
            qPlay.Location = new Point(10, 36);
            qPlay.Click += (s, e) => { _music.Play(); _session.RecordTrackPlayed(_music.CurrentTrack); };

            var qStop = Win10Theme.MakeButton("■ 정지", false, 80, 32);
            qStop.Location = new Point(140, 36);
            qStop.Click += (s, e) => _music.Stop();

            var qt30 = Win10Theme.MakeButton("⏱ 30초", false, 80, 32);
            qt30.Location = new Point(240, 36);
            qt30.Click += (s, e) => QuickStartCountdown(30);

            var qt60 = Win10Theme.MakeButton("⏱ 1분", false, 80, 32);
            qt60.Location = new Point(330, 36);
            qt60.Click += (s, e) => QuickStartCountdown(60);

            var qt180 = Win10Theme.MakeButton("⏱ 3분", false, 80, 32);
            qt180.Location = new Point(420, 36);
            qt180.Click += (s, e) => QuickStartCountdown(180);

            quickCard.Controls.AddRange(new Control[] { qPlay, qStop, qt30, qt60, qt180 });
            page.Controls.Add(quickCard);

            // 상태 카드
            var stCard = Win10Theme.Card(12, 124, 674, 120);
            stCard.Controls.Add(Win10Theme.SectionHeader("현재 상태", 10, 8));

            stCard.Controls.Add(Win10Theme.BodyLabel("🎵 재생 중:", 10, 36));
            var nowPlayingHome = new Label
            {
                Name = "homeNowPlaying",
                Text = "없음",
                Location = new Point(95, 36),
                Size = new Size(565, 20),
                ForeColor = Win10Theme.Accent,
                Font = Win10Theme.FontBold,
                BackColor = Color.Transparent
            };

            stCard.Controls.Add(Win10Theme.BodyLabel("⏱ 타이머:", 10, 62));
            var timerHome = new Label
            {
                Name = "homeTimerVal",
                Text = "대기 중",
                Location = new Point(95, 62),
                Size = new Size(200, 20),
                ForeColor = Win10Theme.TextPrimary,
                Font = Win10Theme.FontMono,
                BackColor = Color.Transparent
            };

            stCard.Controls.Add(Win10Theme.BodyLabel("⏲ 세션:", 10, 88));
            var sessionHome = new Label
            {
                Name = "homeSessionVal",
                Text = "00:00:00",
                Location = new Point(95, 88),
                Size = new Size(200, 20),
                ForeColor = Win10Theme.AccentGreen,
                Font = Win10Theme.FontMono,
                BackColor = Color.Transparent
            };

            stCard.Controls.AddRange(new Control[] { nowPlayingHome, timerHome, sessionHome });
            page.Controls.Add(stCard);

            // 단축키 안내 카드
            var keyCard = Win10Theme.Card(12, 256, 674, 130);
            keyCard.Controls.Add(Win10Theme.SectionHeader("단축키 안내", 10, 8));
            keyCard.Controls.Add(Win10Theme.BodyLabel("Ctrl+Alt+M   →   음악 재생 / 일시정지", 10, 34));
            keyCard.Controls.Add(Win10Theme.BodyLabel("Ctrl+Alt+N   →   다음 곡", 10, 56));
            keyCard.Controls.Add(Win10Theme.BodyLabel("Ctrl+Alt+T   →   빠른 타이머 (60초)", 10, 78));
            keyCard.Controls.Add(Win10Theme.BodyLabel("Ctrl+Alt+O   →   오버레이 표시 / 숨기기", 10, 100));
            page.Controls.Add(keyCard);

            return page;
        }

        // ════════════════════════════════════════
        //  타이머 탭
        // ════════════════════════════════════════
        private TabPage BuildTimerTab()
        {
            var page = new TabPage("⏱ 타이머") { BackColor = Win10Theme.BgBase };

            // ── 카운트다운 ──
            var cdCard = Win10Theme.Card(12, 12, 332, 300);
            cdCard.Controls.Add(Win10Theme.SectionHeader("카운트다운", 10, 8));

            _cdDisplay = new Label
            {
                Text = "00:00",
                ForeColor = Win10Theme.Accent,
                Font = Win10Theme.FontMonoLg,
                Size = new Size(310, 70),
                Location = new Point(10, 32),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            _cdProgress = new ProgressBar
            {
                Location = new Point(10, 106),
                Size = new Size(308, 6),
                Style = ProgressBarStyle.Continuous,
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                BackColor = Win10Theme.BgBase,
                ForeColor = Win10Theme.Accent
            };

            _cdStatus = new Label
            {
                Text = "대기 중",
                ForeColor = Win10Theme.TextMuted,
                Font = Win10Theme.FontSmall,
                AutoSize = true,
                Location = new Point(10, 118),
                BackColor = Color.Transparent
            };

            var cdMinLbl = Win10Theme.BodyLabel("분", 10, 144);
            _cdMinutes = new NumericUpDown
            {
                Location = new Point(30, 140),
                Size = new Size(60, 26),
                Minimum = 0,
                Maximum = 99,
                Value = 1,
                BackColor = Color.White,
                ForeColor = Win10Theme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = Win10Theme.FontBody
            };
            var cdSecLbl = Win10Theme.BodyLabel("초", 100, 144);
            _cdSeconds = new NumericUpDown
            {
                Location = new Point(120, 140),
                Size = new Size(60, 26),
                Minimum = 0,
                Maximum = 59,
                Value = 0,
                BackColor = Color.White,
                ForeColor = Win10Theme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = Win10Theme.FontBody
            };

            var cdStart = Win10Theme.MakeButton("▶ 시작", true, 90, 32);
            cdStart.Location = new Point(10, 178);
            cdStart.Click += CdStart_Click;

            var cdPause = Win10Theme.MakeButton("⏸ 일시정지", false, 100, 32);
            cdPause.Location = new Point(110, 178);
            cdPause.Click += CdPause_Click;

            var cdReset = Win10Theme.MakeButton("↺ 리셋", false, 80, 32);
            cdReset.Location = new Point(220, 178);
            cdReset.Click += CdReset_Click;

            cdCard.Controls.Add(Win10Theme.SectionHeader("프리셋", 10, 222));
            int px = 10;
            foreach (var (lbl, sec) in new[] { ("30초", 30), ("1분", 60), ("3분", 180), ("5분", 300) })
            {
                var btn = Win10Theme.MakeButton(lbl, false, 68, 26);
                btn.Location = new Point(px, 244);
                btn.Font = Win10Theme.FontSmall;
                int s = sec;
                btn.Click += (sender, e) => QuickStartCountdown(s);
                cdCard.Controls.Add(btn);
                px += 74;
            }

            cdCard.Controls.AddRange(new Control[] {
                _cdDisplay, _cdProgress, _cdStatus,
                cdMinLbl, _cdMinutes, cdSecLbl, _cdSeconds,
                cdStart, cdPause, cdReset
            });
            page.Controls.Add(cdCard);

            // ── 쿨타임 ──
            var ctCard = Win10Theme.Card(356, 12, 332, 300);
            ctCard.Controls.Add(Win10Theme.SectionHeader("쿨타임", 10, 8));

            _ctDisplay = new Label
            {
                Text = "00:00",
                ForeColor = Win10Theme.AccentOrange,
                Font = Win10Theme.FontMonoLg,
                Size = new Size(310, 70),
                Location = new Point(10, 32),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            _ctStatus = new Label
            {
                Text = "대기 중",
                ForeColor = Win10Theme.TextMuted,
                Font = Win10Theme.FontSmall,
                AutoSize = true,
                Location = new Point(10, 108),
                BackColor = Color.Transparent
            };

            var ctMinLbl = Win10Theme.BodyLabel("분", 10, 132);
            _ctMinutes = new NumericUpDown
            {
                Location = new Point(30, 128),
                Size = new Size(60, 26),
                Minimum = 0,
                Maximum = 99,
                Value = 0,
                BackColor = Color.White,
                ForeColor = Win10Theme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = Win10Theme.FontBody
            };
            var ctSecLbl = Win10Theme.BodyLabel("초", 100, 132);
            _ctSeconds = new NumericUpDown
            {
                Location = new Point(120, 128),
                Size = new Size(60, 26),
                Minimum = 0,
                Maximum = 59,
                Value = 30,
                BackColor = Color.White,
                ForeColor = Win10Theme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = Win10Theme.FontBody
            };

            var ctStart = Win10Theme.MakeButton("▶ 시작", true, 90, 32);
            ctStart.Location = new Point(10, 166);
            ctStart.Click += CtStart_Click;

            var ctReset = Win10Theme.MakeButton("↺ 리셋", false, 80, 32);
            ctReset.Location = new Point(110, 166);
            ctReset.Click += CtReset_Click;

            ctCard.Controls.Add(Win10Theme.SectionHeader("쿨타임 프리셋", 10, 212));
            int cpx = 10;
            foreach (var (lbl, sec) in new[] { ("10초", 10), ("30초", 30), ("1분", 60), ("2분", 120) })
            {
                var btn = Win10Theme.MakeButton(lbl, false, 68, 26);
                btn.Location = new Point(cpx, 234);
                btn.Font = Win10Theme.FontSmall;
                int s = sec;
                btn.Click += (sender, e) => QuickStartCooltime(s);
                ctCard.Controls.Add(btn);
                cpx += 74;
            }

            ctCard.Controls.AddRange(new Control[] {
                _ctDisplay, _ctStatus,
                ctMinLbl, _ctMinutes, ctSecLbl, _ctSeconds,
                ctStart, ctReset
            });
            page.Controls.Add(ctCard);

            var tipCard = Win10Theme.Card(12, 324, 676, 44);
            tipCard.Controls.Add(Win10Theme.BodyLabel(
                "💡  Ctrl+Alt+T 단축키로 게임 중에도 즉시 60초 타이머를 시작할 수 있습니다.", 10, 12));
            page.Controls.Add(tipCard);

            return page;
        }

        // ════════════════════════════════════════
        //  음악 탭
        // ════════════════════════════════════════
        private TabPage BuildMusicTab()
        {
            var page = new TabPage("🎵 음악") { BackColor = Win10Theme.BgBase };

            // ── 컨트롤 카드 ──
            var ctrlCard = Win10Theme.Card(12, 12, 420, 220);
            ctrlCard.Controls.Add(Win10Theme.SectionHeader("음악 플레이어", 10, 8));

            _playIcon = new Label
            {
                Text = "⏸",
                ForeColor = Win10Theme.Accent,
                Font = new Font("Segoe UI", 28f),
                Size = new Size(50, 50),
                Location = new Point(360, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            _nowPlaying = new Label
            {
                Text = "재생 중인 곡 없음",
                ForeColor = Win10Theme.Accent,
                Font = Win10Theme.FontBold,
                Size = new Size(345, 40),
                Location = new Point(10, 34),
                BackColor = Color.Transparent
            };

            _btnPrev = Win10Theme.MakeButton("⏮ 이전", false, 86, 34);
            _btnPrev.Location = new Point(10, 82);
            _btnPrev.Click += (s, e) => { _music.Previous(); UpdateMusicUI(); };

            _btnPlay = Win10Theme.MakeButton("▶ 재생", true, 90, 34);
            _btnPlay.Location = new Point(106, 82);
            _btnPlay.Click += BtnPlay_Click;

            _btnPause = Win10Theme.MakeButton("⏸ 일시정지", false, 100, 34);
            _btnPause.Location = new Point(106, 82);
            _btnPause.Visible = false;
            _btnPause.Click += (s, e) => { _music.Pause(); UpdateMusicUI(); };

            _btnNext = Win10Theme.MakeButton("⏭ 다음", false, 86, 34);
            _btnNext.Location = new Point(216, 82);
            _btnNext.Click += (s, e) => { _music.Next(); UpdateMusicUI(); };

            var btnStop = Win10Theme.MakeButton("■ 정지", false, 76, 34);
            btnStop.Location = new Point(312, 82);
            btnStop.Click += (s, e) => { _music.Stop(); UpdateMusicUI(); };

            var btnShuffle = Win10Theme.MakeButton("🔀 셔플", false, 90, 28);
            btnShuffle.Location = new Point(10, 128);
            btnShuffle.Click += (s, e) =>
            {
                _music.IsShuffled = !_music.IsShuffled;
                btnShuffle.BackColor = _music.IsShuffled ? Win10Theme.AccentLight : Color.White;
                btnShuffle.ForeColor = _music.IsShuffled ? Win10Theme.Accent : Win10Theme.TextPrimary;
            };

            var btnLoop = Win10Theme.MakeButton("🔁 반복", true, 90, 28);
            btnLoop.Location = new Point(110, 128);
            btnLoop.Click += (s, e) =>
            {
                _music.IsLooping = !_music.IsLooping;
                btnLoop.BackColor = _music.IsLooping ? Win10Theme.Accent : Color.White;
                btnLoop.ForeColor = _music.IsLooping ? Color.White : Win10Theme.TextPrimary;
            };

            ctrlCard.Controls.Add(Win10Theme.BodyLabel("볼륨", 10, 168));
            _volSlider = Win10Theme.Slider(54, 163, 210);
            var volPct = new Label
            {
                Text = "70%",
                ForeColor = Win10Theme.TextSecond,
                Font = Win10Theme.FontSmall,
                AutoSize = true,
                Location = new Point(272, 170),
                BackColor = Color.Transparent
            };
            _volSlider.ValueChanged += (s, e) =>
            {
                _music.Volume = _volSlider.Value / 100f;
                volPct.Text = _volSlider.Value + "%";
            };

            ctrlCard.Controls.AddRange(new Control[] {
                _nowPlaying, _playIcon,
                _btnPrev, _btnPlay, _btnPause, _btnNext, btnStop,
                btnShuffle, btnLoop,
                _volSlider, volPct
            });
            page.Controls.Add(ctrlCard);

            // ── 폴더 카드 ──
            var folderCard = Win10Theme.Card(444, 12, 244, 220);
            folderCard.Controls.Add(Win10Theme.SectionHeader("음악 폴더", 10, 8));

            _folderPathLbl = new Label
            {
                Text = "폴더를 선택하세요",
                ForeColor = Win10Theme.TextMuted,
                Font = Win10Theme.FontSmall,
                Size = new Size(220, 40),
                Location = new Point(10, 36),
                BackColor = Color.Transparent
            };

            var btnBrowse = Win10Theme.MakeButton("📁 폴더 선택", true, 148, 34);
            btnBrowse.Location = new Point(10, 84);
            btnBrowse.Click += BtnBrowseFolder_Click;

            var btnAddFile = Win10Theme.MakeButton("🎵 파일 추가", false, 148, 34);
            btnAddFile.Location = new Point(10, 126);
            btnAddFile.Click += BtnAddFile_Click;

            _trackCountLbl = new Label
            {
                Text = "총 0곡",
                ForeColor = Win10Theme.TextSecond,
                Font = Win10Theme.FontSmall,
                AutoSize = true,
                Location = new Point(10, 174),
                BackColor = Color.Transparent
            };

            folderCard.Controls.AddRange(new Control[] {
                _folderPathLbl, btnBrowse, btnAddFile, _trackCountLbl
            });
            page.Controls.Add(folderCard);

            // ── 재생목록 ──
            var plCard = Win10Theme.Card(12, 244, 676, 202);
            plCard.Controls.Add(Win10Theme.SectionHeader("재생목록", 10, 8));

            _playlist = new ListBox
            {
                Location = new Point(10, 30),
                Size = new Size(654, 160),
                BackColor = Win10Theme.BgBase,
                ForeColor = Win10Theme.TextPrimary,
                Font = Win10Theme.FontBody,
                BorderStyle = BorderStyle.None,
                IntegralHeight = false
            };
            _playlist.DoubleClick += (s, e) =>
            {
                if (_playlist.SelectedIndex >= 0)
                {
                    _music.PlayAt(_playlist.SelectedIndex);
                    _session.RecordTrackPlayed(_music.CurrentTrack);
                    UpdateMusicUI();
                }
            };

            plCard.Controls.Add(_playlist);
            page.Controls.Add(plCard);

            return page;
        }

        // ════════════════════════════════════════
        //  스톱워치 탭
        // ════════════════════════════════════════
        private TabPage BuildStopwatchTab()
        {
            var page = new TabPage("⏱ 스톱워치") { BackColor = Win10Theme.BgBase };
            var sw = new StopwatchControl();
            page.Controls.Add(sw);
            return page;
        }

        // ════════════════════════════════════════
        //  세션 탭
        // ════════════════════════════════════════
        private TabPage BuildSessionTab()
        {
            var page = new TabPage("📊 세션") { BackColor = Win10Theme.BgBase };

            var statRow = Win10Theme.Card(12, 12, 676, 90);
            statRow.Controls.Add(Win10Theme.SectionHeader("세션 통계", 10, 8));

            (Label lbl, string name, Color color)[] stats = {
                (null, "homeSession", Win10Theme.AccentGreen),
                (null, "statTimers",  Win10Theme.Accent),
                (null, "statHotkeys", Win10Theme.AccentOrange),
                (null, "statTracks",  Win10Theme.AccentGreen)
            };
            string[] statTitles = { "세션 시간", "타이머 완료", "핫키 사용", "재생된 곡" };
            string[] statDefaults = { "00:00:00", "0", "0", "0" };
            int sx = 10;
            for (int i = 0; i < 4; i++)
            {
                var sc = Win10Theme.Card(sx, 30, 156, 52);
                sc.Controls.Add(Win10Theme.BodyLabel(statTitles[i], 8, 4, 140));
                var val = new Label
                {
                    Text = statDefaults[i],
                    ForeColor = stats[i].color,
                    Font = i == 0 ? new Font("Consolas", 13f, FontStyle.Bold) : new Font("Consolas", 18f, FontStyle.Bold),
                    Size = new Size(140, 28),
                    Location = new Point(8, 20),
                    BackColor = Color.Transparent
                };
                val.Name = stats[i].name;
                if (i == 0) _sessionTimeLabel = val;
                else if (i == 1) _statTimers = val;
                else if (i == 2) _statHotkeys = val;
                else _statTracks = val;
                sc.Controls.Add(val);
                statRow.Controls.Add(sc);
                sx += 162;
            }
            page.Controls.Add(statRow);

            var logCard = Win10Theme.Card(12, 114, 676, 310);
            logCard.Controls.Add(Win10Theme.SectionHeader("이벤트 로그", 10, 8));

            _eventLog = new ListBox
            {
                Location = new Point(10, 32),
                Size = new Size(582, 268),
                BackColor = Win10Theme.BgBase,
                ForeColor = Win10Theme.TextSecond,
                Font = Win10Theme.FontMono,
                BorderStyle = BorderStyle.None,
                IntegralHeight = false
            };

            var btnClear = Win10Theme.MakeButton("🗑 로그 지우기", false, 76, 52);
            btnClear.Location = new Point(600, 32);
            btnClear.Font = Win10Theme.FontSmall;
            btnClear.Click += (s, e) => { _session.EventLog.Clear(); _eventLog.Items.Clear(); };

            var btnReset = Win10Theme.MakeButton("↺ 세션 리셋", false, 76, 52);
            btnReset.Location = new Point(600, 94);
            btnReset.Font = Win10Theme.FontSmall;
            btnReset.Click += (s, e) =>
            {
                if (MessageBox.Show("세션을 리셋할까요?", "확인",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _session.Reset();
                    _eventLog.Items.Clear();
                    UpdateSessionStats();
                }
            };

            logCard.Controls.AddRange(new Control[] { _eventLog, btnClear, btnReset });
            page.Controls.Add(logCard);

            return page;
        }

        // ════════════════════════════════════════
        //  핫키 탭
        // ════════════════════════════════════════
        private TabPage BuildHotkeyTab()
        {
            var page = new TabPage("⌨ 핫키") { BackColor = Win10Theme.BgBase };

            var card = Win10Theme.Card(12, 12, 676, 400);
            card.Controls.Add(Win10Theme.SectionHeader("등록된 전역 단축키", 10, 8));

            _hotkeyList = new ListBox
            {
                Location = new Point(10, 36),
                Size = new Size(654, 180),
                BackColor = Win10Theme.BgBase,
                ForeColor = Win10Theme.TextPrimary,
                Font = Win10Theme.FontMono,
                BorderStyle = BorderStyle.None,
                IntegralHeight = false
            };

            card.Controls.Add(Win10Theme.BodyLabel(
                "위 단축키는 게임 실행 중에도 동작합니다. 일부 게임에서는 차단될 수 있습니다.", 10, 228));

            var noteCard = Win10Theme.Card(10, 252, 654, 90);
            noteCard.Controls.Add(Win10Theme.SectionHeader("커스터마이즈", 10, 8));
            noteCard.Controls.Add(Win10Theme.BodyLabel("HotkeyManager.cs의 RegisterHotkeys() 메서드에서 단축키를 변경할 수 있습니다.", 10, 34));
            noteCard.Controls.Add(Win10Theme.BodyLabel("Modifiers: Ctrl=2, Alt=1, Shift=4  |  키는 Keys enum 사용", 10, 56));

            card.Controls.AddRange(new Control[] { _hotkeyList, noteCard });
            page.Controls.Add(card);
            return page;
        }

        // ════════════════════════════════════════
        //  로직 초기화
        // ════════════════════════════════════════
        private void InitializeLogic()
        {
            _music = new MusicPlayer();
            _session = new SessionTracker();

            // 오버레이 — 자동으로 바로 표시
            _overlay = new OverlayForm();

            _music.TrackChanged += OnTrackChanged;
            _music.PlayStateChanged += OnPlayStateChanged;

            _countdownTick = new System.Windows.Forms.Timer { Interval = 1000 };
            _countdownTick.Tick += CountdownTick;

            _coolTimeTick = new System.Windows.Forms.Timer { Interval = 1000 };
            _coolTimeTick.Tick += CoolTimeTick;

            _sessionTick = new System.Windows.Forms.Timer { Interval = 500 };
            _sessionTick.Tick += SessionTick;
            _sessionTick.Start();
            _session.Log("[세션 시작]");

            this.Load += (s, e) =>
            {
                RegisterHotkeys();
                InitializeTray();
                _overlay.Show(this);   // ← 오버레이 자동 표시
            };

            this.FormClosing += (s, e) =>
            {
                _hotkeyManager?.Dispose();
                _music?.Dispose();
                _trayIcon?.Dispose();
                _overlay?.Dispose();
            };
        }

        private void InitializeTray()
        {
            _trayMenu = new ContextMenuStrip();
            _trayMenu.Items.Add("열기", null, (s, e) => { Show(); WindowState = FormWindowState.Normal; });
            _trayMenu.Items.Add("음악 재생/정지", null, (s, e) => ToggleMusic());
            _trayMenu.Items.Add("다음 곡", null, (s, e) => { _music.Next(); UpdateMusicUI(); });
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add("종료", null, (s, e) => Application.Exit());

            _trayIcon = new NotifyIcon
            {
                Icon = SystemIcons.Application,
                Text = "Game Helper",
                ContextMenuStrip = _trayMenu,
                Visible = true
            };
            _trayIcon.DoubleClick += (s, e) =>
            {
                Show();
                WindowState = FormWindowState.Normal;
                Activate();
            };

            this.Resize += (s, e) =>
            {
                if (WindowState == FormWindowState.Minimized)
                {
                    Hide();
                    _trayIcon.ShowBalloonTip(1500, "Game Helper",
                        "트레이에서 실행 중입니다.", ToolTipIcon.Info);
                }
            };
        }

        private void RegisterHotkeys()
        {
            _hotkeyManager = new HotkeyManager(this.Handle);
            var mod = HotkeyManager.Modifiers.Ctrl | HotkeyManager.Modifiers.Alt;

            var entries = new[]
            {
                (Keys.M, "Ctrl+Alt+M  →  음악 재생 / 일시정지", (Action)ToggleMusic),
                (Keys.N, "Ctrl+Alt+N  →  다음 곡",
                    (Action)(() => { _music.Next(); UpdateMusicUI(); _session.RecordHotkeyTriggered("다음 곡"); })),
                (Keys.T, "Ctrl+Alt+T  →  빠른 타이머 (60초)",
                    (Action)(() => { QuickStartCountdown(60); _session.RecordHotkeyTriggered("빠른 타이머"); })),
                (Keys.O, "Ctrl+Alt+O  →  오버레이 표시 / 숨기기",
                    (Action)ToggleOverlay),
            };

            _hotkeyList?.Items.Clear();
            _registeredHotkeys.Clear();

            foreach (var (key, desc, action) in entries)
            {
                int id = _hotkeyManager.Register(mod, key, action);
                string mark = id >= 0 ? "✔  " : "✗  ";
                _hotkeyList?.Items.Add(mark + desc);
                if (id >= 0) _registeredHotkeys.Add((id, desc));
            }
        }

        // ════════════════════════════════════════
        //  이벤트 핸들러
        // ════════════════════════════════════════
        private void ToggleMusic()
        {
            if (_music.IsPlaying) _music.Pause();
            else _music.Play();
            _session.RecordHotkeyTriggered("음악 토글");
            UpdateMusicUI();
        }

        private void ToggleOverlay()
        {
            if (_overlay.Visible) _overlay.Hide();
            else _overlay.Show(this);
            _session.RecordHotkeyTriggered("오버레이 토글");
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            _music.Play();
            _session.RecordTrackPlayed(_music.CurrentTrack);
            UpdateMusicUI();
        }

        private void BtnBrowseFolder_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "음악 폴더를 선택하세요",
                ShowNewFolderButton = false
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _music.LoadFolder(dialog.SelectedPath);
                RefreshPlaylist();
                string folderName = Path.GetFileName(dialog.SelectedPath);
                if (string.IsNullOrEmpty(folderName)) folderName = dialog.SelectedPath;
                _folderPathLbl.Text = $"📁 {folderName}";
                _folderPathLbl.ForeColor = Win10Theme.TextPrimary;
                _trackCountLbl.Text = $"총 {_music.TrackCount}곡";
                _session.Log($"[폴더] {dialog.SelectedPath} ({_music.TrackCount}곡)");
                ToastNotification.Show("음악 폴더 로드 완료",
                    $"{_music.TrackCount}개 곡을 불러왔습니다.",
                    ToastNotification.ToastType.Success);
            }
        }

        private void BtnAddFile_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "음악 파일|*.mp3;*.wav;*.wma;*.flac;*.aac;*.m4a|모든 파일|*.*",
                Multiselect = true,
                Title = "음악 파일 추가"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                foreach (var f in dialog.FileNames) _music.AddFile(f);
                RefreshPlaylist();
                _trackCountLbl.Text = $"총 {_music.TrackCount}곡";
            }
        }

        // ─── Countdown ───
        private void CdStart_Click(object sender, EventArgs e)
        {
            int total = (int)_cdMinutes.Value * 60 + (int)_cdSeconds.Value;
            if (total <= 0) return;
            _countdownSeconds = total;
            _cdTotal = total;
            _countdownRunning = true;
            _countdownTick.Start();
            _cdStatus.Text = "▶ 진행 중";
            _cdStatus.ForeColor = Win10Theme.AccentGreen;
            UpdateCdDisplay();
        }

        private void CdPause_Click(object sender, EventArgs e)
        {
            _countdownRunning = !_countdownRunning;
            if (_countdownRunning)
            {
                _countdownTick.Start();
                _cdStatus.Text = "▶ 진행 중";
                _cdStatus.ForeColor = Win10Theme.AccentGreen;
            }
            else
            {
                _countdownTick.Stop();
                _cdStatus.Text = "⏸ 일시정지";
                _cdStatus.ForeColor = Win10Theme.AccentOrange;
            }
        }

        private void CdReset_Click(object sender, EventArgs e)
        {
            _countdownTick.Stop();
            _countdownRunning = false;
            _countdownSeconds = 0;
            _cdTotal = 0;
            _cdProgress.Value = 0;
            _cdDisplay.Text = "00:00";
            _cdDisplay.ForeColor = Win10Theme.Accent;
            _cdStatus.Text = "대기 중";
            _cdStatus.ForeColor = Win10Theme.TextMuted;
            _overlay.UpdateTimer("--:--");
        }

        private void QuickStartCountdown(int seconds)
        {
            _countdownSeconds = seconds;
            _cdTotal = seconds;
            _countdownRunning = true;
            _countdownTick.Start();
            _cdMinutes.Value = seconds / 60;
            _cdSeconds.Value = seconds % 60;
            _cdStatus.Text = "▶ 진행 중";
            _cdStatus.ForeColor = Win10Theme.AccentGreen;
            UpdateCdDisplay();
        }

        private void CountdownTick(object sender, EventArgs e)
        {
            if (!_countdownRunning) return;
            _countdownSeconds--;
            UpdateCdDisplay();
            if (_countdownSeconds <= 0)
            {
                _countdownTick.Stop();
                _countdownRunning = false;
                _cdDisplay.Text = "완료!";
                _cdDisplay.ForeColor = Win10Theme.AccentGreen;
                _cdStatus.Text = "✔ 완료";
                _cdStatus.ForeColor = Win10Theme.AccentGreen;
                _cdProgress.Value = 100;
                _overlay.UpdateTimer("완료!", Win10Theme.AccentGreen);
                _overlay.UpdateStatus("● 타이머 완료", Win10Theme.AccentGreen);
                _session.RecordTimerCompleted("카운트다운");
                System.Media.SystemSounds.Asterisk.Play();
                ToastNotification.Show("⏱ 타이머 완료", "카운트다운이 끝났습니다!",
                    ToastNotification.ToastType.Success);
                UpdateSessionStats();
            }
        }

        private void UpdateCdDisplay()
        {
            int m = _countdownSeconds / 60, s = _countdownSeconds % 60;
            string txt = $"{m:D2}:{s:D2}";
            _cdDisplay.Text = txt;
            Color c = _countdownSeconds <= 10 ? Win10Theme.AccentRed :
                      _countdownSeconds <= 30 ? Win10Theme.AccentOrange : Win10Theme.Accent;
            _cdDisplay.ForeColor = c;
            if (_cdTotal > 0)
                _cdProgress.Value = Math.Max(0, Math.Min(100, 100 - (_countdownSeconds * 100 / _cdTotal)));
            _overlay.UpdateTimer(txt, c);
        }

        // ─── Cooltime ───
        private void CtStart_Click(object sender, EventArgs e)
        {
            int total = (int)_ctMinutes.Value * 60 + (int)_ctSeconds.Value;
            if (total <= 0) return;
            _coolTimeSeconds = total;
            _coolTimeRunning = true;
            _coolTimeTick.Start();
            _ctStatus.Text = "🔄 쿨타임 진행 중";
            _ctStatus.ForeColor = Win10Theme.AccentOrange;
            UpdateCtDisplay();
        }

        private void CtReset_Click(object sender, EventArgs e)
        {
            _coolTimeTick.Stop();
            _coolTimeRunning = false;
            _coolTimeSeconds = 0;
            _ctDisplay.Text = "00:00";
            _ctDisplay.ForeColor = Win10Theme.AccentOrange;
            _ctStatus.Text = "대기 중";
            _ctStatus.ForeColor = Win10Theme.TextMuted;
        }

        private void QuickStartCooltime(int seconds)
        {
            _coolTimeSeconds = seconds;
            _coolTimeRunning = true;
            _coolTimeTick.Start();
            _ctStatus.Text = "🔄 쿨타임 진행 중";
            _ctStatus.ForeColor = Win10Theme.AccentOrange;
            UpdateCtDisplay();
        }

        private void CoolTimeTick(object sender, EventArgs e)
        {
            if (!_coolTimeRunning) return;
            _coolTimeSeconds--;
            UpdateCtDisplay();
            if (_coolTimeSeconds <= 0)
            {
                _coolTimeTick.Stop();
                _coolTimeRunning = false;
                _ctDisplay.Text = "사용 가능!";
                _ctDisplay.ForeColor = Win10Theme.AccentGreen;
                _ctStatus.Text = "✔ 쿨타임 완료";
                _ctStatus.ForeColor = Win10Theme.AccentGreen;
                _overlay.UpdateStatus("● 쿨타임 완료", Win10Theme.AccentGreen);
                _session.RecordTimerCompleted("쿨타임");
                System.Media.SystemSounds.Beep.Play();
                ToastNotification.Show("🔄 쿨타임 완료", "스킬을 사용할 수 있습니다!",
                    ToastNotification.ToastType.Info);
                UpdateSessionStats();
            }
        }

        private void UpdateCtDisplay()
        {
            int m = _coolTimeSeconds / 60, s = _coolTimeSeconds % 60;
            _ctDisplay.Text = $"{m:D2}:{s:D2}";
            _ctDisplay.ForeColor = _coolTimeSeconds <= 5
                ? Win10Theme.AccentGreen : Win10Theme.AccentOrange;
        }

        // ─── 음악 이벤트 ───
        private void OnTrackChanged(string track)
        {
            if (InvokeRequired) { Invoke(new Action(() => OnTrackChanged(track))); return; }
            if (_nowPlaying != null) _nowPlaying.Text = track;
            _overlay.UpdateTrack(track);
            UpdateHomeStatus();
        }

        private void OnPlayStateChanged(bool playing)
        {
            if (InvokeRequired) { Invoke(new Action(() => OnPlayStateChanged(playing))); return; }
            UpdateMusicUI();
        }

        private void UpdateMusicUI()
        {
            bool playing = _music.IsPlaying;
            if (_btnPlay != null) _btnPlay.Visible = !playing;
            if (_btnPause != null) _btnPause.Visible = playing;
            if (_playIcon != null) _playIcon.Text = playing ? "▶" : "⏸";
            if (_nowPlaying != null) _nowPlaying.Text = _music.CurrentTrack;
            _overlay.UpdateTrack(_music.CurrentTrack);
            _overlay.UpdateStatus(
                playing ? "● 재생 중" : "⏸ 일시정지",
                playing ? Win10Theme.Accent : Win10Theme.TextSecond);
            UpdateHomeStatus();
            RefreshPlaylist();
        }

        private void RefreshPlaylist()
        {
            if (_playlist == null) return;
            _playlist.Items.Clear();
            var names = _music.GetPlaylistNames();
            for (int i = 0; i < names.Count; i++)
            {
                string prefix = (i == _music.CurrentIndex && _music.IsPlaying) ? "▶ " : "   ";
                _playlist.Items.Add(prefix + names[i]);
            }
            if (_trackCountLbl != null) _trackCountLbl.Text = $"총 {_music.TrackCount}곡";
        }

        // ─── 세션 ───
        private void SessionTick(object sender, EventArgs e)
        {
            if (_sessionTimeLabel != null)
            {
                var ts = _session.TotalTime;
                _sessionTimeLabel.Text =
                    $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
            }
            if (_eventLog != null && _eventLog.Items.Count != _session.EventLog.Count)
            {
                _eventLog.Items.Clear();
                foreach (var entry in _session.EventLog) _eventLog.Items.Add(entry);
                if (_eventLog.Items.Count > 0)
                    _eventLog.SelectedIndex = _eventLog.Items.Count - 1;
            }
            UpdateHomeStatus();
        }

        private void UpdateSessionStats()
        {
            if (_statTimers != null) _statTimers.Text = _session.TimersCompleted.ToString();
            if (_statHotkeys != null) _statHotkeys.Text = _session.HotkeysTriggered.ToString();
            if (_statTracks != null) _statTracks.Text = _session.TracksPlayed.ToString();
        }

        private void UpdateHomeStatus()
        {
            foreach (TabPage page in _tabs.TabPages)
                foreach (Control c in page.Controls)
                {
                    if (c.Name == "homeNowPlaying") c.Text = _music.CurrentTrack;
                    if (c.Name == "homeSessionVal")
                    {
                        var ts = _session.TotalTime;
                        c.Text = $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
                    }
                }
        }
    }
}