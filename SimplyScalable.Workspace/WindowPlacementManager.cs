using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;

namespace SimplyScalable.Workspace
{
    /// <summary>
    /// Lightweight manager to persist and restore window placements.
    /// Stores placements in %APPDATA%\{AppName}\WindowPlacements.json keyed by window name.
    /// Extracted from the InterviewAssistant product to be reused by multiple copilots.
    /// </summary>
    public static class WindowPlacementManager
    {
        private const string FileName = "WindowPlacements.json";

        private static string GetPath(string appName = "SimplyScalable")
        {
            var dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), appName);
            try { Directory.CreateDirectory(dir); } catch { }
            return System.IO.Path.Combine(dir, FileName);
        }

        public static void Restore(Window window, string windowName)
        {
            if (window == null) return;

            var path = GetPath("InterviewAssistant");
            if (!File.Exists(path))
            {
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                window.WindowState = WindowState.Maximized;
                return;
            }

            try
            {
                var json = File.ReadAllText(path);
                var doc = JsonDocument.Parse(json);
                if (!doc.RootElement.TryGetProperty(windowName, out var el))
                {
                    window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    window.WindowState = WindowState.Maximized;
                    return;
                }

                double left = el.GetProperty("Left").GetDouble();
                double top = el.GetProperty("Top").GetDouble();
                double width = el.GetProperty("Width").GetDouble();
                double height = el.GetProperty("Height").GetDouble();
                var stateStr = el.GetProperty("WindowState").GetString() ?? "Normal";

                var savedRect = new Rect(left, top, width, height);

                bool visible = false;
                var screens = GetSystemScreens();
                foreach (var s in screens)
                {
                    var wa = s.WorkingArea;
                    var r = new Rect(wa.Left, wa.Top, wa.Width, wa.Height);
                    if (r.IntersectsWith(savedRect)) { visible = true; break; }
                }

                if (!visible)
                {
                    window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    window.WindowState = WindowState.Normal;
                    return;
                }

                window.WindowStartupLocation = WindowStartupLocation.Manual;
                window.Left = left;
                window.Top = top;
                window.Width = Math.Max(100, width);
                window.Height = Math.Max(100, height);

                if (string.Equals(stateStr, "Maximized", StringComparison.OrdinalIgnoreCase))
                    window.WindowState = WindowState.Maximized;
                else
                    window.WindowState = WindowState.Normal;
            }
            catch
            {
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                window.WindowState = WindowState.Maximized;
            }
        }

        public static void Save(Window window, string windowName)
        {
            if (window == null) return;

            try
            {
                var state = window.WindowState;
                Rect bounds = (state == WindowState.Normal) ? new Rect(window.Left, window.Top, window.Width, window.Height) : window.RestoreBounds;

                Dictionary<string, JsonElement> root = new();
                var path = GetPath("InterviewAssistant");
                if (File.Exists(path))
                {
                    try
                    {
                        var existing = JsonDocument.Parse(File.ReadAllText(path));
                        foreach (var p in existing.RootElement.EnumerateObject())
                        {
                            root[p.Name] = p.Value.Clone();
                        }
                    }
                    catch { }
                }

                var obj = new Dictionary<string, object>
                {
                    ["Left"] = bounds.Left,
                    ["Top"] = bounds.Top,
                    ["Width"] = bounds.Width,
                    ["Height"] = bounds.Height,
                    ["WindowState"] = (state == WindowState.Maximized) ? "Maximized" : "Normal"
                };

                var outDict = new Dictionary<string, object>();
                foreach (var kv in root)
                {
                    try
                    {
                        outDict[kv.Key] = JsonSerializer.Deserialize<object>(kv.Value.GetRawText()) ?? new object();
                    }
                    catch { }
                }

                outDict[windowName] = obj;

                var outJson = JsonSerializer.Serialize(outDict, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, outJson);
            }
            catch
            {
                // ignore save errors
            }
        }

        private record ScreenInfo(double Left, double Top, double Width, double Height)
        {
            public Rect WorkingArea => new Rect(Left, Top, Width, Height);
        }

        private static IEnumerable<ScreenInfo> GetSystemScreens()
        {
            var list = new List<ScreenInfo>();

            bool MonitorEnum(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData)
            {
                var mi = new MONITORINFO();
                mi.cbSize = Marshal.SizeOf<MONITORINFO>();
                if (GetMonitorInfo(hMonitor, ref mi))
                {
                    var wa = mi.rcWork;
                    var left = wa.left;
                    var top = wa.top;
                    var right = wa.right;
                    var bottom = wa.bottom;
                    list.Add(new ScreenInfo(left, top, right - left, bottom - top));
                }
                return true;
            }

            EnumDelegate del = MonitorEnum;
            EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, del, IntPtr.Zero);

            return list;
        }

        private delegate bool EnumDelegate(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData);

        [DllImport("user32.dll")]
        private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, EnumDelegate lpfnEnum, IntPtr dw);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [StructLayout(LayoutKind.Sequential)]
        private struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public int dwFlags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int left;
            public int top;
            public int right;
            public int bottom;
        }
    }
}
