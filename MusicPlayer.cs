using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace GameHelper
{
    public class MusicPlayer : IDisposable
    {
        // Windows Media Player via COM interop (shell approach - no extra DLL needed)
        [DllImport("winmm.dll")]
        private static extern int mciSendString(string command, System.Text.StringBuilder returnString, int returnLength, IntPtr hwndCallback);

        private List<string> _playlist = new List<string>();
        private int _currentIndex = 0;
        private bool _isShuffled = false;
        private bool _isLooping = true;
        private bool _isPlaying = false;
        private float _volume = 0.7f;
        private System.Windows.Forms.Timer _pollTimer;
        private List<int> _shuffleOrder = new List<int>();

        public event Action<string> TrackChanged;
        public event Action<bool> PlayStateChanged;

        public string CurrentTrack => _playlist.Count > 0 ? Path.GetFileNameWithoutExtension(_playlist[_currentIndex]) : "없음";
        public bool IsPlaying => _isPlaying;
        public int TrackCount => _playlist.Count;
        public int CurrentIndex => _currentIndex;
        public bool IsShuffled { get => _isShuffled; set { _isShuffled = value; if (value) GenerateShuffle(); } }
        public bool IsLooping { get => _isLooping; set => _isLooping = value; }
        public float Volume { get => _volume; set { _volume = Math.Max(0, Math.Min(1, value)); SetVolume(_volume); } }

        public MusicPlayer()
        {
            _pollTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _pollTimer.Tick += PollTimer_Tick;
        }

        public void LoadFolder(string folderPath)
        {
            var extensions = new[] { ".mp3", ".wav", ".wma", ".ogg", ".flac", ".aac", ".m4a" };
            _playlist = Directory.GetFiles(folderPath)
                .Where(f => extensions.Contains(Path.GetExtension(f).ToLower()))
                .OrderBy(f => f)
                .ToList();
            _currentIndex = 0;
            GenerateShuffle();
            TrackChanged?.Invoke(CurrentTrack);
        }

        public void AddFile(string filePath)
        {
            _playlist.Add(filePath);
            GenerateShuffle();
        }

        private void GenerateShuffle()
        {
            var rng = new Random();
            _shuffleOrder = Enumerable.Range(0, _playlist.Count).OrderBy(x => rng.Next()).ToList();
        }

        private int GetActualIndex(int logicalIndex)
        {
            if (!_isShuffled || _shuffleOrder.Count == 0) return logicalIndex;
            return _shuffleOrder[logicalIndex % _shuffleOrder.Count];
        }

        public void Play()
        {
            if (_playlist.Count == 0) return;
            int actual = GetActualIndex(_currentIndex);
            string path = _playlist[actual].Replace("\\", "/");

            mciSendString("close bgm", null, 0, IntPtr.Zero);
            mciSendString($"open \"{path}\" type mpegvideo alias bgm", null, 0, IntPtr.Zero);
            SetVolume(_volume);
            mciSendString("play bgm", null, 0, IntPtr.Zero);
            _isPlaying = true;
            _pollTimer.Start();
            PlayStateChanged?.Invoke(true);
            TrackChanged?.Invoke(CurrentTrack);
        }

        public void Pause()
        {
            if (!_isPlaying) return;
            mciSendString("pause bgm", null, 0, IntPtr.Zero);
            _isPlaying = false;
            PlayStateChanged?.Invoke(false);
        }

        public void Resume()
        {
            mciSendString("resume bgm", null, 0, IntPtr.Zero);
            _isPlaying = true;
            PlayStateChanged?.Invoke(true);
        }

        public void Stop()
        {
            mciSendString("stop bgm", null, 0, IntPtr.Zero);
            mciSendString("close bgm", null, 0, IntPtr.Zero);
            _isPlaying = false;
            _pollTimer.Stop();
            PlayStateChanged?.Invoke(false);
        }

        public void Next()
        {
            if (_playlist.Count == 0) return;
            _currentIndex = (_currentIndex + 1) % _playlist.Count;
            Play();
        }

        public void Previous()
        {
            if (_playlist.Count == 0) return;
            _currentIndex = (_currentIndex - 1 + _playlist.Count) % _playlist.Count;
            Play();
        }

        public void PlayAt(int index)
        {
            if (index < 0 || index >= _playlist.Count) return;
            _currentIndex = index;
            Play();
        }

        private void SetVolume(float vol)
        {
            int v = (int)(vol * 1000);
            mciSendString($"setaudio bgm volume to {v}", null, 0, IntPtr.Zero);
        }

        private void PollTimer_Tick(object sender, EventArgs e)
        {
            if (!_isPlaying) return;

            var sb = new System.Text.StringBuilder(128);
            mciSendString("status bgm mode", sb, 128, IntPtr.Zero);
            string status = sb.ToString().Trim().ToLower();

            if (status == "stopped" || status == "")
            {
                if (_isLooping)
                {
                    _currentIndex = (_currentIndex + 1) % _playlist.Count;
                    Play();
                }
                else
                {
                    _isPlaying = false;
                    PlayStateChanged?.Invoke(false);
                    _pollTimer.Stop();
                }
            }
        }

        public List<string> GetPlaylistNames() => _playlist.Select(p => Path.GetFileNameWithoutExtension(p)).ToList();

        public void Dispose()
        {
            _pollTimer?.Stop();
            _pollTimer?.Dispose();
            mciSendString("stop bgm", null, 0, IntPtr.Zero);
            mciSendString("close bgm", null, 0, IntPtr.Zero);
        }
    }
}
