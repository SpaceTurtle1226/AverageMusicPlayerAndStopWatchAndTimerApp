using System;
using System.Collections.Generic;

namespace GameHelper
{
    public class SessionTracker
    {
        public DateTime SessionStart { get; private set; }
        public TimeSpan TotalTime => DateTime.Now - SessionStart;
        public int TimersCompleted { get; private set; }
        public int HotkeysTriggered { get; private set; }
        public int TracksPlayed { get; private set; }
        public List<string> EventLog { get; } = new List<string>();

        public SessionTracker()
        {
            SessionStart = DateTime.Now;
        }

        public void RecordTimerCompleted(string timerName)
        {
            TimersCompleted++;
            Log($"[타이머 완료] {timerName}");
        }

        public void RecordHotkeyTriggered(string hotkey)
        {
            HotkeysTriggered++;
            Log($"[핫키] {hotkey}");
        }

        public void RecordTrackPlayed(string trackName)
        {
            TracksPlayed++;
            Log($"[음악] {trackName}");
        }

        public void Log(string message)
        {
            string entry = $"{DateTime.Now:HH:mm:ss} {message}";
            EventLog.Add(entry);
            if (EventLog.Count > 200) EventLog.RemoveAt(0);
        }

        public void Reset()
        {
            SessionStart = DateTime.Now;
            TimersCompleted = 0;
            HotkeysTriggered = 0;
            TracksPlayed = 0;
            EventLog.Clear();
            Log("[세션 시작]");
        }
    }
}
