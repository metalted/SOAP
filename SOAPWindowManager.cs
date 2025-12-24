using Imui.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOAP
{
    public class SOAPWindowManager
    {
        private List<SOAPWindow> windows = new List<SOAPWindow>();
        private Dictionary<string, SOAPWindow> windowsById = new Dictionary<string, SOAPWindow>();

        public int Count => windows.Count;

        public IEnumerable<SOAPWindow> Windows => windows;

        public bool Contains(string windowId)
        {
            return windowsById.ContainsKey(windowId);
        }

        public SOAPWindow Get(string windowId)
        {
            windowsById.TryGetValue(windowId, out var window);
            return window;
        }

        public void Add(SOAPWindow window)
        {
            if (window == null)
                return;

            // Enforce unique window IDs
            if (windowsById.ContainsKey(window.WindowId))
            {
                UnityEngine.Debug.LogError(
                    $"SOAPWindowManager: Duplicate WindowId '{window.WindowId}'");
                return;
            }

            windows.Add(window);
            windowsById.Add(window.WindowId, window);
        }

        public void Remove(string windowId)
        {
            if (!windowsById.TryGetValue(windowId, out var window))
                return;

            windows.Remove(window);
            windowsById.Remove(windowId);
        }

        public void Clear()
        {
            windows.Clear();
            windowsById.Clear();
        }

        public void Draw(ImGui gui)
        {
            // Iterate backwards so windows can close themselves safely
            for (int i = windows.Count - 1; i >= 0; i--)
            {
                var window = windows[i];

                if (!window.Open)
                {
                    windowsById.Remove(window.WindowId);
                    windows.RemoveAt(i);
                    continue;
                }

                window.Draw(gui);
            }
        }
    }
}
