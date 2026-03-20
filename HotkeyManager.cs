using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GameHelper
{
    public class HotkeyManager : IMessageFilter, IDisposable
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int WM_HOTKEY = 0x0312;
        private readonly IntPtr _handle;
        private readonly Dictionary<int, Action> _hotkeys = new Dictionary<int, Action>();
        private int _nextId = 1;

        [Flags]
        public enum Modifiers : uint
        {
            None = 0,
            Alt = 1,
            Ctrl = 2,
            Shift = 4,
            Win = 8
        }

        public HotkeyManager(IntPtr windowHandle)
        {
            _handle = windowHandle;
            Application.AddMessageFilter(this);
        }

        public int Register(Modifiers mod, Keys key, Action action)
        {
            int id = _nextId++;
            if (RegisterHotKey(_handle, id, (uint)mod, (uint)key))
            {
                _hotkeys[id] = action;
                return id;
            }
            return -1;
        }

        public void Unregister(int id)
        {
            if (_hotkeys.ContainsKey(id))
            {
                UnregisterHotKey(_handle, id);
                _hotkeys.Remove(id);
            }
        }

        public void UnregisterAll()
        {
            foreach (var id in _hotkeys.Keys)
                UnregisterHotKey(_handle, id);
            _hotkeys.Clear();
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (_hotkeys.TryGetValue(id, out Action action))
                {
                    action?.Invoke();
                    return true;
                }
            }
            return false;
        }

        public void Dispose()
        {
            UnregisterAll();
            Application.RemoveMessageFilter(this);
        }
    }
}
