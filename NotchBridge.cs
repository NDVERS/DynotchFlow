using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.Win32;
using Windows.Media.Control;
using Windows.Storage.Streams;

[assembly: AssemblyTitle("DynotchFlow Audio & Media Bridge")]
[assembly: AssemblyDescription("DynotchFlow Native WinRT Bridge")]
[assembly: AssemblyProduct("DynotchFlow")]
[assembly: AssemblyCompany("DynotchFlow")]
[assembly: AssemblyVersion("1.0.7.0")]
[assembly: AssemblyFileVersion("1.0.7.0")]

[Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface NFIAudioEndpointVolume {
    [PreserveSig] int RegisterControlChangeNotify(IntPtr pNotify);
    [PreserveSig] int UnregisterControlChangeNotify(IntPtr pNotify);
    [PreserveSig] int GetChannelCount(out uint pnChannelCount);
    [PreserveSig] int SetMasterVolumeLevel(float fLevelDB, ref Guid pguidEventContext);
    [PreserveSig] int SetMasterVolumeLevelScalar(float fLevel, ref Guid pguidEventContext);
    [PreserveSig] int GetMasterVolumeLevel(out float pfLevelDB);
    [PreserveSig] int GetMasterVolumeLevelScalar(out float pfLevel);
    [PreserveSig] int SetChannelVolumeLevel(uint nChannel, float fLevelDB, ref Guid pguidEventContext);
    [PreserveSig] int SetChannelVolumeLevelScalar(uint nChannel, float fLevel, ref Guid pguidEventContext);
    [PreserveSig] int GetChannelVolumeLevel(uint nChannel, out float pfLevelDB);
    [PreserveSig] int GetChannelVolumeLevelScalar(uint nChannel, out float pfLevel);
    [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, ref Guid pguidEventContext);
    [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool pbMute);
}

[Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface NFIMMDevice {
    [PreserveSig] int Activate(ref Guid iid, uint dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
    [PreserveSig] int OpenPropertyStore(int stgmAccess, out IntPtr ppProperties);
    [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string ppstrId);
    [PreserveSig] int GetState(out int pdwState);
}

[Guid("0BD7A1BE-7A1A-44DB-8397-CC539238726A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface NFIMMDeviceCollection {
    [PreserveSig] int GetCount(out uint pcDevices);
    [PreserveSig] int Item(uint nDevice, out NFIMMDevice ppDevice);
}

[Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface NFIPropertyStore {
    [PreserveSig] int GetCount(out uint cProps);
    [PreserveSig] int GetAt(uint iProp, out Program.PROPERTYKEY pkey);
    [PreserveSig] int GetValue(ref Program.PROPERTYKEY key, out Program.PROPVARIANT pv);
}

[Guid("f8679f50-850a-41cf-9c72-430f290290c8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface NFIPolicyConfig {
    [PreserveSig] int GetMixFormat(string pwstrDeviceId, out IntPtr ppFormat);
    [PreserveSig] int GetDeviceFormat(string pwstrDeviceId, int bDefault, out IntPtr ppFormat);
    [PreserveSig] int ResetDeviceFormat(string pwstrDeviceId);
    [PreserveSig] int SetDeviceFormat(string pwstrDeviceId, IntPtr pEndpointFormat, IntPtr MixFormat);
    [PreserveSig] int GetProcessingPeriod(string pwstrDeviceId, int bDefault, out long pmftDefaultPeriod, out long pmftMinimumPeriod);
    [PreserveSig] int SetProcessingPeriod(string pwstrDeviceId, long pmftPeriod);
    [PreserveSig] int GetShareMode(string pwstrDeviceId, out IntPtr pMode);
    [PreserveSig] int SetShareMode(string pwstrDeviceId, IntPtr mode);
    [PreserveSig] int GetPropertyValue(string pwstrDeviceId, int bFxStore, ref Program.PROPERTYKEY key, out Program.PROPVARIANT pv);
    [PreserveSig] int SetPropertyValue(string pwstrDeviceId, int bFxStore, ref Program.PROPERTYKEY key, ref Program.PROPVARIANT pv);
    [PreserveSig] int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string wszDeviceId, int eRole);
    [PreserveSig] int SetEndpointVisibility([MarshalAs(UnmanagedType.LPWStr)] string wszDeviceId, int bVisible);
}

[ComImport, Guid("870af99c-171d-4f9e-af0d-e63df40c2bc9")]
public class NFPolicyConfigClient {}

[Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface NFIMMDeviceEnumerator {
    [PreserveSig] int EnumAudioEndpoints(int dataFlow, int dwStateMask, out NFIMMDeviceCollection ppDevices);
    [PreserveSig] int GetDefaultAudioEndpoint(int dataFlow, int role, out NFIMMDevice ppEndpoint);
}

[ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
public class NFMMDeviceEnumerator {}

public static class Program {
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    public struct MONITORINFO {
        public int cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct PROPERTYKEY {
        public Guid fmtid;
        public uint pid;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct PROPVARIANT {
        [FieldOffset(0)] public ushort vt;
        [FieldOffset(8)] public IntPtr pwszVal;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT { public int X, Y; }

    [StructLayout(LayoutKind.Sequential)]
    public struct MSG {
        public IntPtr hwnd;
        public uint message;
        public IntPtr wParam;
        public IntPtr lParam;
        public uint time;
        public POINT pt;
    }

    public delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct WNDCLASSEX {
        public int cbSize;
        public uint style;
        public WndProcDelegate lpfnWndProc;
        public int cbClsExtra;
        public int cbWndExtra;
        public IntPtr hInstance;
        public IntPtr hIcon;
        public IntPtr hCursor;
        public IntPtr hbrBackground;
        public string lpszMenuName;
        public string lpszClassName;
        public IntPtr hIconSm;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern ushort RegisterClassEx(ref WNDCLASSEX lpwcx);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr CreateWindowEx(uint dwExStyle, string lpClassName, string lpWindowName, uint dwStyle, int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

    [DllImport("user32.dll")]
    public static extern IntPtr DefWindowProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern bool AddClipboardFormatListener(IntPtr hwnd);

    [DllImport("user32.dll")]
    public static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

    [DllImport("user32.dll")]
    public static extern int GetMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

    [DllImport("user32.dll")]
    public static extern bool TranslateMessage(ref MSG lpMsg);

    [DllImport("user32.dll")]
    public static extern IntPtr DispatchMessage(ref MSG lpMsg);

    [DllImport("user32.dll")]
    public static extern bool OpenClipboard(IntPtr hWndNewOwner);

    [DllImport("user32.dll")]
    public static extern bool CloseClipboard();

    [DllImport("user32.dll")]
    public static extern bool IsClipboardFormatAvailable(uint format);

    [DllImport("user32.dll")]
    public static extern IntPtr GetClipboardData(uint uFormat);

    [DllImport("kernel32.dll")]
    public static extern IntPtr GlobalLock(IntPtr hMem);

    [DllImport("kernel32.dll")]
    public static extern bool GlobalUnlock(IntPtr hMem);

    [DllImport("ole32.dll")]
    public static extern int PropVariantClear(ref PROPVARIANT pvar);

    [DllImport("user32.dll")]
    public static extern bool SetProcessDPIAware();

    [DllImport("user32.dll")]
    public static extern IntPtr SetProcessDpiAwarenessContext(IntPtr dpiContext);

    [DllImport("user32.dll")]
    public static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll")]
    public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [DllImport("user32.dll")]
    public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    [DllImport("user32.dll")]
    public static extern int GetSystemMetrics(int nIndex);

    [DllImport("user32.dll")]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll", EntryPoint = "GetWindowLong")]
    public static extern int GetWindowLong32(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", EntryPoint = "SetWindowLong")]
    public static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("dwmapi.dll")]
    public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    [DllImport("kernel32.dll")]
    public static extern bool K32EmptyWorkingSet(IntPtr hProcess);

    [DllImport("kernel32.dll")]
    public static extern bool SetProcessWorkingSetSize(IntPtr hProcess, IntPtr dwMinimumWorkingSetSize, IntPtr dwMaximumWorkingSetSize);

    // Built-in Windows 10/11 SQLite3 (System32\winsqlite3.dll) for zero-dependency read-only toast mirroring
    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_open_v2([MarshalAs(UnmanagedType.LPUTF8Str)] string filename, out IntPtr db, int flags, IntPtr zVfs);
    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_close(IntPtr db);
    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_prepare_v2(IntPtr db, [MarshalAs(UnmanagedType.LPUTF8Str)] string sql, int nByte, out IntPtr stmt, IntPtr tail);
    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_step(IntPtr stmt);
    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_finalize(IntPtr stmt);
    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern long sqlite3_column_int64(IntPtr stmt, int iCol);
    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr sqlite3_column_text(IntPtr stmt, int iCol);
    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr sqlite3_column_blob(IntPtr stmt, int iCol);
    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_column_bytes(IntPtr stmt, int iCol);

    private static string wpnDbPath = "";
    private static string wpnWalPath = "";
    private static string wpnShmPath = "";
    private static long lastWpnStamp = 0;
    private static long lastNotifId = -1;
    private static bool wpnAvailable = true;

    private static string ReadUtf8Ptr(IntPtr ptr, int len) {
        if (ptr == IntPtr.Zero || len <= 0) return "";
        int capped = Math.Min(len, 8192);
        byte[] buf = new byte[capped];
        Marshal.Copy(ptr, buf, 0, capped);
        return Encoding.UTF8.GetString(buf);
    }

    private static string DecodeXmlEntities(string s) {
        if (string.IsNullOrEmpty(s) || s.IndexOf('&') < 0) return s ?? "";
        var sb = new StringBuilder(s.Length);
        int i = 0;
        while (i < s.Length) {
            if (s[i] == '&') {
                int semi = s.IndexOf(';', i + 1);
                if (semi > i && semi - i <= 10) {
                    string ent = s.Substring(i + 1, semi - i - 1);
                    if (ent == "amp") { sb.Append('&'); i = semi + 1; continue; }
                    if (ent == "lt") { sb.Append('<'); i = semi + 1; continue; }
                    if (ent == "gt") { sb.Append('>'); i = semi + 1; continue; }
                    if (ent == "quot") { sb.Append('"'); i = semi + 1; continue; }
                    if (ent == "apos") { sb.Append('\''); i = semi + 1; continue; }
                    if (ent.Length > 1 && ent[0] == '#') {
                        int code;
                        bool ok = (ent[1] == 'x' || ent[1] == 'X')
                            ? int.TryParse(ent.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out code)
                            : int.TryParse(ent.Substring(1), NumberStyles.Integer, CultureInfo.InvariantCulture, out code);
                        if (ok && code > 0 && code <= 0xFFFF) {
                            sb.Append((char)code);
                            i = semi + 1;
                            continue;
                        }
                    }
                }
            }
            sb.Append(s[i++]);
        }
        return sb.ToString();
    }

    private static void ExtractToastTexts(string xml, out string t1, out string t2, out string t3) {
        t1 = ""; t2 = ""; t3 = "";
        if (string.IsNullOrEmpty(xml)) return;
        int pos = 0, found = 0;
        while (found < 3 && pos < xml.Length) {
            int open = xml.IndexOf("<text", pos, StringComparison.OrdinalIgnoreCase);
            if (open < 0) break;
            int gt = xml.IndexOf('>', open + 5);
            if (gt < 0) break;
            if (xml[gt - 1] == '/') { pos = gt + 1; continue; }
            string openTag = xml.Substring(open, gt - open + 1);
            int close = xml.IndexOf("</text>", gt + 1, StringComparison.OrdinalIgnoreCase);
            if (close < 0) break;
            pos = close + 7;
            if (openTag.IndexOf("attribution", StringComparison.OrdinalIgnoreCase) >= 0) continue;
            string val = DecodeXmlEntities(xml.Substring(gt + 1, close - gt - 1)).Replace('\r', ' ').Replace('\n', ' ').Trim();
            if (string.IsNullOrEmpty(val)) continue;
            found++;
            if (found == 1) t1 = val;
            else if (found == 2) t2 = val;
            else t3 = val;
        }
    }

    private static void ClassifyNotifApp(string rawAppId, string xml, out string appName, out string accentColor) {
        string hay = ((rawAppId ?? "") + " " + (xml ?? "")).ToLowerInvariant();
        if (hay.Contains("whatsapp")) { appName = "WhatsApp"; accentColor = "#25D366"; return; }
        if (hay.Contains("gemini.google") || hay.Contains("gemini")) { appName = "Gemini"; accentColor = "#8B5CF6"; return; }
        if (hay.Contains("antigravity")) { appName = "Antigravity"; accentColor = "#38BDF8"; return; }
        if (hay.Contains("chatgpt") || hay.Contains("openai")) { appName = "ChatGPT"; accentColor = "#10A37F"; return; }
        if (hay.Contains("telegram")) { appName = "Telegram"; accentColor = "#2AABEE"; return; }
        if (hay.Contains("discord")) { appName = "Discord"; accentColor = "#5865F2"; return; }
        if (hay.Contains("slack")) { appName = "Slack"; accentColor = "#E01E5A"; return; }
        if (hay.Contains("teams")) { appName = "Teams"; accentColor = "#6264A7"; return; }
        if (hay.Contains("mail.google") || hay.Contains("gmail")) { appName = "Gmail"; accentColor = "#EA4335"; return; }
        if (hay.Contains("outlook") || hay.Contains("windowscommunicationsapps")) { appName = "Mail"; accentColor = "#0078D4"; return; }
        if (hay.Contains("instagram")) { appName = "Instagram"; accentColor = "#E1306C"; return; }
        if (hay.Contains("youtube")) { appName = "YouTube"; accentColor = "#FF0033"; return; }
        if (hay.Contains("line.")) { appName = "LINE"; accentColor = "#06C755"; return; }
        if (hay.Contains("spotify")) { appName = "Spotify"; accentColor = "#1DB954"; return; }
        if (hay.Contains("msedge")) { appName = "Edge"; accentColor = "#0078D4"; return; }
        if (hay.Contains("chrome")) { appName = "Chrome"; accentColor = "#4285F4"; return; }
        if (hay.Contains("brave")) { appName = "Brave"; accentColor = "#FB542B"; return; }
        if (hay.Contains("firefox")) { appName = "Firefox"; accentColor = "#FF7139"; return; }
        string clean = (rawAppId ?? "Notification").Split('!')[0];
        int dot = clean.LastIndexOf('.');
        if (dot >= 0 && dot + 1 < clean.Length) clean = clean.Substring(dot + 1);
        int us = clean.IndexOf('_');
        if (us > 0) clean = clean.Substring(0, us);
        appName = string.IsNullOrEmpty(clean) ? "Notification" : clean;
        accentColor = "#38BDF8";
    }

    private static bool IsNoisySystemNotif(string rawAppId) {
        if (string.IsNullOrEmpty(rawAppId)) return true;
        string lo = rawAppId.ToLowerInvariant();
        return lo.Contains("dynotchflow")
            || lo.Contains("notchflow")
            || lo.Contains("screensketch")
            || lo.Contains("realtekaudio")
            || lo.Contains("windows.systemtoast.securityandmaintenance");
    }

    private static long GetWpnFileStamp() {
        try {
            long t1 = File.Exists(wpnDbPath) ? File.GetLastWriteTimeUtc(wpnDbPath).Ticks : 0;
            long t2 = File.Exists(wpnWalPath) ? File.GetLastWriteTimeUtc(wpnWalPath).Ticks : 0;
            long shmSig = 0;
            if (File.Exists(wpnShmPath)) {
                using (var fs = new FileStream(wpnShmPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) {
                    byte[] hdr = new byte[48];
                    if (fs.Read(hdr, 0, 48) >= 24) {
                        uint changeCtr = BitConverter.ToUInt32(hdr, 12);
                        uint mxFrame = BitConverter.ToUInt32(hdr, 16);
                        shmSig = ((long)changeCtr << 32) | mxFrame;
                    }
                }
            }
            return t1 ^ (t2 * 397) ^ (shmSig * 7919);
        } catch { return 0; }
    }

    private static void EnsureWinNotificationsEnabled() {
        try {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\PushNotifications")) {
                if (key != null) {
                    object val = key.GetValue("ToastEnabled");
                    if (val != null && Convert.ToInt32(val) == 0) {
                        key.SetValue("ToastEnabled", 1, RegistryValueKind.DWord);
                    }
                }
            }
        } catch {}
    }

    private static void InitNotifWatcher() {
        EnsureWinNotificationsEnabled();
        try {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Notifications");
            wpnDbPath = Path.Combine(dir, "wpndatabase.db");
            wpnWalPath = wpnDbPath + "-wal";
            wpnShmPath = wpnDbPath + "-shm";
            if (!File.Exists(wpnDbPath)) { wpnAvailable = false; return; }
            lastWpnStamp = GetWpnFileStamp();
            IntPtr db = IntPtr.Zero;
            string uri = "file:///" + wpnDbPath.Replace("\\", "/") + "?mode=ro&immutable=0";
            if (sqlite3_open_v2(uri, out db, 1 | 0x40, IntPtr.Zero) != 0) {
                if (db != IntPtr.Zero) sqlite3_close(db);
                wpnAvailable = false;
                return;
            }
            IntPtr stmt = IntPtr.Zero;
            if (sqlite3_prepare_v2(db, "SELECT COALESCE(MAX(Id), 0) FROM Notification WHERE Type = 'toast'", -1, out stmt, IntPtr.Zero) == 0) {
                if (sqlite3_step(stmt) == 100) lastNotifId = sqlite3_column_int64(stmt, 0);
                sqlite3_finalize(stmt);
            }
            sqlite3_close(db);
        } catch {
            wpnAvailable = false;
        }
    }

    private static void PollNewNotifications() {
        if (!wpnAvailable || lastNotifId < 0) return;
        long stamp = GetWpnFileStamp();
        if (stamp == 0 || stamp == lastWpnStamp) return;
        lastWpnStamp = stamp;

        IntPtr db = IntPtr.Zero;
        IntPtr stmt = IntPtr.Zero;
        try {
            string uri = "file:///" + wpnDbPath.Replace("\\", "/") + "?mode=ro&immutable=0";
            if (sqlite3_open_v2(uri, out db, 1 | 0x40, IntPtr.Zero) != 0) return;
            string sql = "SELECT n.Id, h.PrimaryId, n.Payload FROM Notification n LEFT JOIN NotificationHandler h ON n.HandlerId = h.RecordId WHERE n.Type = 'toast' AND n.Id > " + lastNotifId.ToString(CultureInfo.InvariantCulture) + " ORDER BY n.Id ASC LIMIT 4";
            if (sqlite3_prepare_v2(db, sql, -1, out stmt, IntPtr.Zero) != 0) return;
            while (sqlite3_step(stmt) == 100) {
                long id = sqlite3_column_int64(stmt, 0);
                if (id > lastNotifId) lastNotifId = id;
                string rawApp = ReadUtf8Ptr(sqlite3_column_text(stmt, 1), sqlite3_column_bytes(stmt, 1));
                if (IsNoisySystemNotif(rawApp)) continue;
                string xml = ReadUtf8Ptr(sqlite3_column_blob(stmt, 2), sqlite3_column_bytes(stmt, 2));
                string t1, t2, t3;
                ExtractToastTexts(xml, out t1, out t2, out t3);
                if (string.IsNullOrEmpty(t1) && string.IsNullOrEmpty(t2)) continue;
                string appName, color;
                ClassifyNotifApp(rawApp, xml, out appName, out color);
                string title = t1;
                string body = !string.IsNullOrEmpty(t2) ? (string.IsNullOrEmpty(t3) ? t2 : (t2 + " — " + t3)) : "";
                if (title.Length > 72) title = title.Substring(0, 72);
                if (body.Length > 140) body = body.Substring(0, 140);
                long ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                Console.Out.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "{{\"type\":\"notif\",\"id\":{0},\"app\":\"{1}\",\"title\":\"{2}\",\"body\":\"{3}\",\"color\":\"{4}\",\"ts\":{5}}}",
                    id, JsonEsc(appName), JsonEsc(title), JsonEsc(body), JsonEsc(color), ts
                ));
            }
        } catch {
        } finally {
            if (stmt != IntPtr.Zero) try { sqlite3_finalize(stmt); } catch {}
            if (db != IntPtr.Zero) try { sqlite3_close(db); } catch {}
        }
    }

    private static NFIMMDeviceEnumerator cachedEnum = null;
    private static NFIAudioEndpointVolume cachedEp = null;
    private static string cachedDevId = "";
    private static NFIAudioEndpointVolume cachedMicEp = null;
    private static string cachedMicDevId = "";
    private static IntPtr notchHwnd = IntPtr.Zero;

    private static void EnablePerMonitorDpi() {
        try {
            // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = -4
            SetProcessDpiAwarenessContext(new IntPtr(-4));
        } catch {
            try { SetProcessDPIAware(); } catch {}
        }
    }

    private static void ResetEndpoint(bool clearEnumerator) {
        if (cachedEp != null) {
            try { Marshal.ReleaseComObject(cachedEp); } catch {}
            cachedEp = null;
        }
        cachedDevId = "";
        if (clearEnumerator && cachedEnum != null) {
            try { Marshal.ReleaseComObject(cachedEnum); } catch {}
            cachedEnum = null;
        }
    }

    private static NFIAudioEndpointVolume GetEndpoint(bool verifyDevice) {
        if (cachedEp != null && !verifyDevice) return cachedEp;
        NFIMMDevice dev = null;
        try {
            if (cachedEnum == null) {
                cachedEnum = (NFIMMDeviceEnumerator)(new NFMMDeviceEnumerator());
            }
            int hr = cachedEnum.GetDefaultAudioEndpoint(0, 1, out dev); // eRender + eMultimedia
            if (hr < 0 || dev == null) {
                hr = cachedEnum.GetDefaultAudioEndpoint(0, 0, out dev); // fallback eConsole
            }
            if (hr < 0 || dev == null) {
                ResetEndpoint(true);
                return null;
            }
            string devId = null;
            int devState = 0;
            dev.GetId(out devId);
            dev.GetState(out devState);
            if (cachedEp != null && !string.IsNullOrEmpty(devId) && devId == cachedDevId && devState == 1) {
                return cachedEp;
            }
            ResetEndpoint(false);
            object epObj;
            Guid iid = typeof(NFIAudioEndpointVolume).GUID;
            hr = dev.Activate(ref iid, 23, IntPtr.Zero, out epObj);
            if (hr < 0 || epObj == null) return null;
            cachedEp = epObj as NFIAudioEndpointVolume;
            cachedDevId = devId ?? "";
            return cachedEp;
        } catch {
            ResetEndpoint(true);
            return null;
        } finally {
            if (dev != null) { try { Marshal.ReleaseComObject(dev); } catch {} }
        }
    }

    public static void GetVolume(out int pct, out bool mute, bool verifyDevice) {
        pct = -1; mute = false;
        for (int attempt = 0; attempt < 2; attempt++) {
            try {
                var ep = GetEndpoint(verifyDevice || attempt > 0);
                if (ep == null) return;
                float v; bool m;
                int hr1 = ep.GetMasterVolumeLevelScalar(out v);
                int hr2 = ep.GetMute(out m);
                if (hr1 < 0 || hr2 < 0) {
                    ResetEndpoint(attempt > 0);
                    continue;
                }
                pct = Math.Max(0, Math.Min(100, ((int)Math.Round((double)v * 50.0)) * 2));
                mute = m;
                return;
            } catch {
                ResetEndpoint(true);
            }
        }
    }

    public static void SetVolume(int pct) {
        int evenPct = Math.Max(0, Math.Min(100, ((int)Math.Round(pct / 2.0)) * 2));
        float v = evenPct / 100.0f;
        for (int attempt = 0; attempt < 2; attempt++) {
            try {
                var ep = GetEndpoint(true);
                if (ep == null) return;
                Guid ctx = Guid.Empty;
                int hr = ep.SetMasterVolumeLevelScalar(v, ref ctx);
                if (hr < 0) {
                    ResetEndpoint(attempt > 0);
                    continue;
                }
                if (evenPct > 0) ep.SetMute(false, ref ctx);
                return;
            } catch {
                ResetEndpoint(true);
            }
        }
    }

    public static void ToggleMute() {
        for (int attempt = 0; attempt < 2; attempt++) {
            try {
                var ep = GetEndpoint(true);
                if (ep == null) return;
                bool m;
                int hr = ep.GetMute(out m);
                if (hr < 0) {
                    ResetEndpoint(attempt > 0);
                    continue;
                }
                Guid ctx = Guid.Empty;
                hr = ep.SetMute(!m, ref ctx);
                if (hr < 0) {
                    ResetEndpoint(attempt > 0);
                    continue;
                }
                return;
            } catch {
                ResetEndpoint(true);
            }
        }
    }

    private static void ResetMicEndpoint() {
        if (cachedMicEp != null) {
            try { Marshal.ReleaseComObject(cachedMicEp); } catch {}
            cachedMicEp = null;
        }
        cachedMicDevId = "";
    }

    private static NFIAudioEndpointVolume GetMicEndpoint(bool verifyDevice) {
        if (cachedMicEp != null && !verifyDevice) return cachedMicEp;
        NFIMMDevice dev = null;
        try {
            if (cachedEnum == null) {
                cachedEnum = (NFIMMDeviceEnumerator)(new NFMMDeviceEnumerator());
            }
            int hr = cachedEnum.GetDefaultAudioEndpoint(1, 2, out dev); // eCapture + eCommunications
            if (hr < 0 || dev == null) {
                hr = cachedEnum.GetDefaultAudioEndpoint(1, 0, out dev); // fallback eConsole
            }
            if (hr < 0 || dev == null) {
                ResetMicEndpoint();
                return null;
            }
            string devId = null;
            int devState = 0;
            dev.GetId(out devId);
            dev.GetState(out devState);
            if (cachedMicEp != null && !string.IsNullOrEmpty(devId) && devId == cachedMicDevId && devState == 1) {
                return cachedMicEp;
            }
            ResetMicEndpoint();
            object epObj;
            Guid iid = typeof(NFIAudioEndpointVolume).GUID;
            hr = dev.Activate(ref iid, 23, IntPtr.Zero, out epObj);
            if (hr < 0 || epObj == null) return null;
            cachedMicEp = epObj as NFIAudioEndpointVolume;
            cachedMicDevId = devId ?? "";
            return cachedMicEp;
        } catch {
            ResetMicEndpoint();
            return null;
        } finally {
            if (dev != null) { try { Marshal.ReleaseComObject(dev); } catch {} }
        }
    }

    public static void GetMicMute(out bool available, out bool mute, bool verifyDevice) {
        available = false;
        mute = false;
        for (int attempt = 0; attempt < 2; attempt++) {
            try {
                var ep = GetMicEndpoint(verifyDevice || attempt > 0);
                if (ep == null) return;
                bool m;
                int hr = ep.GetMute(out m);
                if (hr < 0) {
                    ResetMicEndpoint();
                    continue;
                }
                available = true;
                mute = m;
                return;
            } catch {
                ResetMicEndpoint();
            }
        }
    }

    public static void ToggleMicMute(out bool available, out bool mute) {
        available = false;
        mute = false;
        for (int attempt = 0; attempt < 2; attempt++) {
            try {
                var ep = GetMicEndpoint(true);
                if (ep == null) return;
                bool m;
                int hr = ep.GetMute(out m);
                if (hr < 0) {
                    ResetMicEndpoint();
                    continue;
                }
                Guid ctx = Guid.Empty;
                hr = ep.SetMute(!m, ref ctx);
                if (hr < 0) {
                    ResetMicEndpoint();
                    continue;
                }
                available = true;
                mute = !m;
                return;
            } catch {
                ResetMicEndpoint();
            }
        }
    }

    public static void MoveWindowClean(long hwndVal, int x, int y) {
        try {
            IntPtr hWnd = new IntPtr(hwndVal);
            if (hWnd == IntPtr.Zero) return;
            notchHwnd = hWnd;
            SetWindowPos(hWnd, IntPtr.Zero, x, y, 0, 0, 0x0001 | 0x0004 | 0x0010);
        } catch {}
    }

    public static void MakeFramelessClean(long hwndVal) {
        try {
            IntPtr hWnd = new IntPtr(hwndVal);
            if (hWnd == IntPtr.Zero) return;
            notchHwnd = hWnd;

            const int GWL_STYLE = -16;
            const int GWL_EXSTYLE = -20;
            const int WS_CAPTION = 0x00C00000;
            const int WS_THICKFRAME = 0x00040000;
            const int WS_MINIMIZEBOX = 0x00020000;
            const int WS_MAXIMIZEBOX = 0x00010000;
            const int WS_SYSMENU = 0x00080000;
            const int WS_BORDER = 0x00800000;
            const int WS_DLGFRAME = 0x00400000;
            int wsPopup = unchecked((int)0x80000000);

            int style = GetWindowLong32(hWnd, GWL_STYLE);
            int strip = WS_CAPTION | WS_THICKFRAME | WS_MINIMIZEBOX | WS_MAXIMIZEBOX | WS_SYSMENU | WS_BORDER | WS_DLGFRAME;
            int newStyle = (style & ~strip) | wsPopup;
            if (newStyle != style) SetWindowLong32(hWnd, GWL_STYLE, newStyle);

            const int WS_EX_DLGMODALFRAME = 0x00000001;
            const int WS_EX_WINDOWEDGE = 0x00000100;
            const int WS_EX_CLIENTEDGE = 0x00000200;
            const int WS_EX_STATICEDGE = 0x00020000;
            const int WS_EX_TOOLWINDOW = 0x00000080;

            int exStyle = GetWindowLong32(hWnd, GWL_EXSTYLE);
            int exStrip = WS_EX_DLGMODALFRAME | WS_EX_WINDOWEDGE | WS_EX_CLIENTEDGE | WS_EX_STATICEDGE;
            int newExStyle = (exStyle & ~exStrip) | WS_EX_TOOLWINDOW;
            if (newExStyle != exStyle) SetWindowLong32(hWnd, GWL_EXSTYLE, newExStyle);

            try { int noRound = 1; DwmSetWindowAttribute(hWnd, 33, ref noRound, sizeof(int)); } catch {}
            try { int noBorder = unchecked((int)0xFFFFFFFE); DwmSetWindowAttribute(hWnd, 34, ref noBorder, sizeof(int)); } catch {}
            try { int noBackdrop = 1; DwmSetWindowAttribute(hWnd, 38, ref noBackdrop, sizeof(int)); } catch {}

            SetWindowPos(hWnd, IntPtr.Zero, 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0004 | 0x0010 | 0x0020);
        } catch {}
    }

    public static bool IsFullscreenApp() {
        try {
            IntPtr h = GetForegroundWindow();
            if (h == IntPtr.Zero || h == notchHwnd) return false;
            var sb = new StringBuilder(64);
            GetClassName(h, sb, sb.Capacity);
            string cls = sb.ToString();
            if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd") {
                return false;
            }
            RECT r;
            if (!GetWindowRect(h, out r)) return false;

            // Multi-monitor & DPI-aware check: only hide if foreground app is fullscreen on the same monitor as NotchFlow (or primary monitor)
            IntPtr fgMon = MonitorFromWindow(h, 2);
            IntPtr targetMon = notchHwnd != IntPtr.Zero ? MonitorFromWindow(notchHwnd, 2) : MonitorFromWindow(IntPtr.Zero, 1);
            if (fgMon != IntPtr.Zero && targetMon != IntPtr.Zero && fgMon != targetMon) {
                return false;
            }

            if (fgMon != IntPtr.Zero) {
                MONITORINFO mi = new MONITORINFO();
                mi.cbSize = Marshal.SizeOf(typeof(MONITORINFO));
                if (GetMonitorInfo(fgMon, ref mi)) {
                    return r.Left <= mi.rcMonitor.Left &&
                           r.Top <= mi.rcMonitor.Top &&
                           r.Right >= mi.rcMonitor.Right &&
                           r.Bottom >= mi.rcMonitor.Bottom;
                }
            }

            int sw = GetSystemMetrics(0);
            int sh = GetSystemMetrics(1);
            return r.Left <= 0 && r.Top <= 0 && r.Right >= sw && r.Bottom >= sh;
        } catch { return false; }
    }

    public static void TrimMemoryFootprint() {
        try {
            foreach (string pName in new string[] { "DynotchFlow", "NotchFlow", "electron" }) {
                Process[] procs = Process.GetProcessesByName(pName);
                foreach (Process p in procs) {
                    try {
                        K32EmptyWorkingSet(p.Handle);
                        SetProcessWorkingSetSize(p.Handle, new IntPtr(-1), new IntPtr(-1));
                    } catch {} finally {
                        p.Dispose();
                    }
                }
            }
            GC.Collect(2, GCCollectionMode.Forced, true);
            GC.WaitForPendingFinalizers();
            using (Process me = Process.GetCurrentProcess()) {
                K32EmptyWorkingSet(me.Handle);
                SetProcessWorkingSetSize(me.Handle, new IntPtr(-1), new IntPtr(-1));
            }
        } catch {}
    }

    private static System.Reflection.MethodInfo asTaskGeneric = null;
    private static System.Reflection.MethodInfo asStreamMethod = null;

    private static void InitWinRtHelpers() {
        if (asTaskGeneric != null) return;
        foreach (var m in typeof(System.WindowsRuntimeSystemExtensions).GetMethods()) {
            if (m.Name == "AsTask" && m.IsGenericMethod && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType.Name == "IAsyncOperation`1") {
                asTaskGeneric = m;
                break;
            }
        }
        foreach (var m in typeof(System.IO.WindowsRuntimeStreamExtensions).GetMethods()) {
            if (m.Name == "AsStreamForRead" && m.GetParameters().Length == 1) {
                asStreamMethod = m;
                break;
            }
        }
    }

    private static T AwaitWinRT<T>(Windows.Foundation.IAsyncOperation<T> op, int timeoutMs = 1500) {
        InitWinRtHelpers();
        var m = asTaskGeneric.MakeGenericMethod(typeof(T));
        var task = (System.Threading.Tasks.Task<T>)m.Invoke(null, new object[] { op });
        if (task.Wait(timeoutMs)) return task.Result;
        return default(T);
    }

    private static string ReadThumbBase64(IRandomAccessStreamReference thumbRef, ref ulong lastSig) {
        if (thumbRef == null) return null;
        Windows.Storage.Streams.IRandomAccessStreamWithContentType stream = null;
        try {
            stream = AwaitWinRT(thumbRef.OpenReadAsync(), 1200);
            if (stream == null) return null;
            using (var netStream = (Stream)asStreamMethod.Invoke(null, new object[] { stream }))
            using (var ms = new MemoryStream()) {
                netStream.CopyTo(ms);
                byte[] bytes = ms.ToArray();
                if (bytes == null || bytes.Length == 0 || bytes.Length > 2097152) return null;
                uint fnv = 2166136261u;
                for (int i = 0; i < bytes.Length; i++) {
                    fnv ^= bytes[i];
                    fnv *= 16777619u;
                }
                ulong sig = (((ulong)(uint)bytes.Length) << 32) | fnv;
                if (sig == lastSig) return null;
                lastSig = sig;
                string mime = "image/jpeg";
                if (bytes.Length >= 8 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47) mime = "image/png";
                else if (bytes.Length >= 12 && bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 && bytes[8] == 0x57 && bytes[9] == 0x45) mime = "image/webp";
                return "data:" + mime + ";base64," + Convert.ToBase64String(bytes);
            }
        } catch { return null; }
        finally {
            if (stream != null) { try { stream.Dispose(); } catch {} }
        }
    }

    private static string JsonEsc(string s) {
        if (string.IsNullOrEmpty(s)) return "";
        var sb = new StringBuilder(s.Length + 8);
        foreach (char c in s) {
            switch (c) {
                case '\\': sb.Append("\\\\"); break;
                case '"':  sb.Append("\\\""); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default:
                    if (c < 32) sb.AppendFormat("\\u{0:x4}", (int)c);
                    else sb.Append(c);
                    break;
            }
        }
        return sb.ToString();
    }

    private static readonly object consoleLock = new object();
    private static string lastClipboardText = "";
    private static WndProcDelegate clipWndProcRef = null;

    private static void EmitJsonLine(string line) {
        lock (consoleLock) {
            Console.Out.WriteLine(line);
            Console.Out.Flush();
        }
    }

    private static void StartClipboardListener() {
        Thread t = new Thread(() => {
            try {
                clipWndProcRef = (hWnd, msg, wParam, lParam) => {
                    if (msg == 0x031D) { // WM_CLIPBOARDUPDATE
                        try {
                            if (IsClipboardFormatAvailable(13) && OpenClipboard(hWnd)) {
                                try {
                                    IntPtr hData = GetClipboardData(13);
                                    if (hData != IntPtr.Zero) {
                                        IntPtr ptr = GlobalLock(hData);
                                        if (ptr != IntPtr.Zero) {
                                            try {
                                                string txt = Marshal.PtrToStringUni(ptr) ?? "";
                                                string trimmed = txt.Trim();
                                                if (!string.IsNullOrEmpty(trimmed) && txt.Length <= 4096 && txt != lastClipboardText) {
                                                    lastClipboardText = txt;
                                                    EmitJsonLine("{\"type\":\"clipboard\",\"text\":\"" + JsonEsc(txt) + "\"}");
                                                }
                                            } finally {
                                                GlobalUnlock(hData);
                                            }
                                        }
                                    }
                                } finally {
                                    CloseClipboard();
                                }
                            }
                        } catch {}
                        return IntPtr.Zero;
                    }
                    return DefWindowProc(hWnd, msg, wParam, lParam);
                };

                WNDCLASSEX wc = new WNDCLASSEX();
                wc.cbSize = Marshal.SizeOf(typeof(WNDCLASSEX));
                wc.lpfnWndProc = clipWndProcRef;
                wc.lpszClassName = "DynotchFlowClipMsg_" + Process.GetCurrentProcess().Id.ToString(CultureInfo.InvariantCulture);
                RegisterClassEx(ref wc);

                IntPtr msgHwnd = CreateWindowEx(0, wc.lpszClassName, "", 0, 0, 0, 0, 0, new IntPtr(-3), IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                if (msgHwnd == IntPtr.Zero) return;
                if (!AddClipboardFormatListener(msgHwnd)) return;

                MSG m;
                while (GetMessage(out m, IntPtr.Zero, 0, 0) > 0) {
                    TranslateMessage(ref m);
                    DispatchMessage(ref m);
                }
                RemoveClipboardFormatListener(msgHwnd);
            } catch {}
        });
        t.IsBackground = true;
        t.SetApartmentState(ApartmentState.STA);
        t.Start();
    }

    private static string ReadDeviceFriendlyName(NFIMMDevice dev) {
        IntPtr propPtr = IntPtr.Zero;
        try {
            if (dev.OpenPropertyStore(0, out propPtr) < 0 || propPtr == IntPtr.Zero) return "";
            var store = (NFIPropertyStore)Marshal.GetObjectForIUnknown(propPtr);
            var key = new PROPERTYKEY { fmtid = new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), pid = 14 };
            PROPVARIANT pv;
            if (store.GetValue(ref key, out pv) >= 0) {
                try {
                    if (pv.vt == 31 && pv.pwszVal != IntPtr.Zero) {
                        return Marshal.PtrToStringUni(pv.pwszVal) ?? "";
                    }
                } finally {
                    PropVariantClear(ref pv);
                }
            }
            Marshal.ReleaseComObject(store);
        } catch {}
        finally {
            if (propPtr != IntPtr.Zero) { try { Marshal.Release(propPtr); } catch {} }
        }
        return "";
    }

    private static void EmitAudioOutputDevices() {
        var sb = new StringBuilder();
        sb.Append("{\"type\":\"audio-devices\",\"devices\":[");
        NFIMMDeviceCollection col = null;
        NFIMMDevice defDev = null;
        try {
            if (cachedEnum == null) cachedEnum = (NFIMMDeviceEnumerator)(new NFMMDeviceEnumerator());
            string defId = "";
            if (cachedEnum.GetDefaultAudioEndpoint(0, 1, out defDev) >= 0 && defDev != null) {
                defDev.GetId(out defId);
            }
            if (cachedEnum.EnumAudioEndpoints(0, 1, out col) >= 0 && col != null) { // eRender, DEVICE_STATE_ACTIVE
                uint count = 0;
                col.GetCount(out count);
                bool first = true;
                for (uint i = 0; i < count; i++) {
                    NFIMMDevice dev = null;
                    try {
                        if (col.Item(i, out dev) < 0 || dev == null) continue;
                        string id = "";
                        dev.GetId(out id);
                        string name = ReadDeviceFriendlyName(dev);
                        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name)) continue;
                        if (!first) sb.Append(',');
                        first = false;
                        sb.Append("{\"id\":\"").Append(JsonEsc(id)).Append("\",\"name\":\"")
                          .Append(JsonEsc(name)).Append("\",\"isDefault\":")
                          .Append(string.Equals(id, defId, StringComparison.OrdinalIgnoreCase) ? "true" : "false")
                          .Append('}');
                    } finally {
                        if (dev != null) { try { Marshal.ReleaseComObject(dev); } catch {} }
                    }
                }
            }
        } catch {}
        finally {
            if (defDev != null) { try { Marshal.ReleaseComObject(defDev); } catch {} }
            if (col != null) { try { Marshal.ReleaseComObject(col); } catch {} }
        }
        sb.Append("]}");
        EmitJsonLine(sb.ToString());
    }

    private static void SetDefaultAudioOutput(string devId) {
        if (string.IsNullOrEmpty(devId)) return;
        NFIPolicyConfig cfg = null;
        try {
            cfg = (NFIPolicyConfig)(new NFPolicyConfigClient());
            cfg.SetDefaultEndpoint(devId, 0); // eConsole
            cfg.SetDefaultEndpoint(devId, 1); // eMultimedia
            cfg.SetDefaultEndpoint(devId, 2); // eCommunications
            ResetEndpoint(false);
        } catch {}
        finally {
            if (cfg != null) { try { Marshal.ReleaseComObject(cfg); } catch {} }
        }
        EmitAudioOutputDevices();
    }

    public static void Main(string[] args) {
        EnablePerMonitorDpi();
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding  = Encoding.UTF8;

        GlobalSystemMediaTransportControlsSessionManager mgr = null;
        try {
            mgr = AwaitWinRT(GlobalSystemMediaTransportControlsSessionManager.RequestAsync(), 3000);
        } catch {}

        var cmdQueue = new ConcurrentQueue<string>();
        var wakeEvent = new ManualResetEventSlim(false);

        var readerThread = new Thread(() => {
            try {
                while (true) {
                    string line = Console.In.ReadLine();
                    if (line == null) {
                        cmdQueue.Enqueue("__EXIT__");
                        wakeEvent.Set();
                        break;
                    }
                    cmdQueue.Enqueue(line);
                    wakeEvent.Set();
                }
            } catch {
                cmdQueue.Enqueue("__EXIT__");
                wakeEvent.Set();
            }
        });
        readerThread.IsBackground = true;
        readerThread.Start();

        string lastTrackKey = "";
        string cachedTitle  = "";
        string cachedArtist = "";
        string cachedAlbum  = "";
        string cachedAppId  = "";
        double cachedDur    = -1.0;
        bool forceMetaRefresh = true;
        int propTick = 0;
        int trimTick = 0;
        int lastVol = -1;
        bool lastMute = false;
        string lastMediaKey = "";
        string lastSentStatus = "";
        string lastSentTrack = "";
        bool lastSentFs = false;
        double lastSentPos = -999.0;
        bool isNotchExpanded = false;
        ulong lastThumbSig = 0;
        int thumbRetryTicks = 0;

        InitNotifWatcher();
        StartClipboardListener();
        TrimMemoryFootprint();

        bool initMicAvail; bool initMicMute;
        GetMicMute(out initMicAvail, out initMicMute, true);
        Console.Out.WriteLine(string.Format(
            CultureInfo.InvariantCulture,
            "{{\"type\":\"mic\",\"available\":{0},\"muted\":{1},\"initial\":true}}",
            initMicAvail ? "true" : "false", initMicMute ? "true" : "false"
        ));
        Console.Out.Flush();

        while (true) {
            wakeEvent.Reset();
            trimTick++;
            if (!isNotchExpanded && (trimTick == 15 || (lastSentStatus != "Playing" && trimTick % 450 == 0))) {
                TrimMemoryFootprint();
            }
            if (lastSentStatus == "Playing" ? (trimTick % 3 == 0) : true) {
                PollNewNotifications();
            }

            string cmdLine;
            int pendingVolSet = -1;
            bool volActionRan = false;
            while (cmdQueue.TryDequeue(out cmdLine)) {
                if (cmdLine == "__EXIT__") Environment.Exit(0);
                try {
                    if (cmdLine == "media:playpause") {
                        var cur = mgr != null ? mgr.GetCurrentSession() : null;
                        if (cur != null) AwaitWinRT(cur.TryTogglePlayPauseAsync(), 600);
                        lastSentStatus = "";
                    } else if (cmdLine == "media:next") {
                        var cur = mgr != null ? mgr.GetCurrentSession() : null;
                        if (cur != null) AwaitWinRT(cur.TrySkipNextAsync(), 600);
                        forceMetaRefresh = true;
                        lastSentStatus = "";
                    } else if (cmdLine == "media:prev") {
                        var cur = mgr != null ? mgr.GetCurrentSession() : null;
                        if (cur != null) AwaitWinRT(cur.TrySkipPreviousAsync(), 600);
                        forceMetaRefresh = true;
                        lastSentStatus = "";
                    } else if (cmdLine.StartsWith("media:seek:")) {
                        double sec = double.Parse(cmdLine.Substring(11), CultureInfo.InvariantCulture);
                        var cur = mgr != null ? mgr.GetCurrentSession() : null;
                        if (cur != null) {
                            long ticks = (long)(Math.Max(0.0, sec) * 10000000.0);
                            AwaitWinRT(cur.TryChangePlaybackPositionAsync(ticks), 600);
                        }
                        lastSentPos = -999.0;
                    } else if (cmdLine.StartsWith("vol:set:")) {
                        pendingVolSet = int.Parse(cmdLine.Substring(8), CultureInfo.InvariantCulture);
                    } else if (cmdLine == "vol:mute") {
                        if (pendingVolSet >= 0) {
                            SetVolume(pendingVolSet);
                            pendingVolSet = -1;
                        }
                        ToggleMute();
                        volActionRan = true;
                    } else if (cmdLine == "mic:toggle") {
                        bool micAvail; bool micMute;
                        ToggleMicMute(out micAvail, out micMute);
                        Console.Out.WriteLine(string.Format(
                            CultureInfo.InvariantCulture,
                            "{{\"type\":\"mic\",\"available\":{0},\"muted\":{1},\"initial\":false}}",
                            micAvail ? "true" : "false", micMute ? "true" : "false"
                        ));
                        Console.Out.Flush();
                    } else if (cmdLine == "mic:status") {
                        bool micAvail; bool micMute;
                        GetMicMute(out micAvail, out micMute, true);
                        Console.Out.WriteLine(string.Format(
                            CultureInfo.InvariantCulture,
                            "{{\"type\":\"mic\",\"available\":{0},\"muted\":{1},\"initial\":true}}",
                            micAvail ? "true" : "false", micMute ? "true" : "false"
                        ));
                        Console.Out.Flush();
                    } else if (cmdLine == "audio:list") {
                        EmitAudioOutputDevices();
                    } else if (cmdLine.StartsWith("audio:set:")) {
                        SetDefaultAudioOutput(cmdLine.Substring(10));
                    } else if (cmdLine.StartsWith("win:init:")) {
                        long hwnd = long.Parse(cmdLine.Substring(9), CultureInfo.InvariantCulture);
                        MakeFramelessClean(hwnd);
                    } else if (cmdLine.StartsWith("win:move:")) {
                        string[] parts = cmdLine.Substring(9).Split(':');
                        if (parts.Length >= 3) {
                            long hwnd = long.Parse(parts[0], CultureInfo.InvariantCulture);
                            int mx = int.Parse(parts[1], CultureInfo.InvariantCulture);
                            int my = int.Parse(parts[2], CultureInfo.InvariantCulture);
                            MoveWindowClean(hwnd, mx, my);
                        }
                    } else if (cmdLine.StartsWith("win:expanded:")) {
                        isNotchExpanded = cmdLine.EndsWith("1");
                    } else if (cmdLine == "notif:ensure") {
                        EnsureWinNotificationsEnabled();
                    } else if (cmdLine == "mem:trim" || cmdLine.StartsWith("mem:trim:")) {
                        if (!isNotchExpanded) TrimMemoryFootprint();
                    }
                } catch {}
            }
            if (pendingVolSet >= 0) {
                SetVolume(pendingVolSet);
                volActionRan = true;
            }

            int vol; bool mute;
            GetVolume(out vol, out mute, volActionRan || (trimTick % 4 == 0));
            if (vol >= 0 && (volActionRan || vol != lastVol || mute != lastMute)) {
                bool isInit = (lastVol < 0);
                lastVol = vol;
                lastMute = mute;
                Console.Out.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "{{\"type\":\"volume\",\"volume\":{0},\"muted\":{1},\"initial\":{2}}}",
                    vol, mute ? "true" : "false", isInit ? "true" : "false"
                ));
            }

            bool fs = IsFullscreenApp();
            GlobalSystemMediaTransportControlsSession s = null;
            try { if (mgr != null) s = mgr.GetCurrentSession(); } catch {}

            string statusStr = "Stopped";
            if (s != null) {
                try {
                    var pb = s.GetPlaybackInfo();
                    var tl = s.GetTimelineProperties();
                    string appId = s.SourceAppUserModelId ?? "";
                    statusStr = pb != null ? pb.PlaybackStatus.ToString() : "Stopped";
                    double dur = tl != null ? Math.Max(0.0, (tl.EndTime - tl.StartTime).TotalSeconds) : 0.0;

                    propTick++;
                    if (thumbRetryTicks > 0) thumbRetryTicks--;
                    bool checkDelayedThumb = (thumbRetryTicks > 0 && (thumbRetryTicks % 3 == 0));
                    bool needMeta = forceMetaRefresh || string.IsNullOrEmpty(cachedTitle) || (appId != cachedAppId) || (Math.Abs(dur - cachedDur) > 1.5) || (statusStr == "Playing" ? propTick % 15 == 0 : propTick % 30 == 0) || checkDelayedThumb;
                    string thumbOut = null;
                    if (needMeta) {
                        var props = AwaitWinRT(s.TryGetMediaPropertiesAsync(), 900);
                        if (props != null) {
                            cachedTitle  = props.Title ?? "";
                            cachedArtist = props.Artist ?? "";
                            cachedAlbum  = props.AlbumTitle ?? "";
                            cachedAppId  = appId;
                            cachedDur    = dur;
                            forceMetaRefresh = false;

                            string trackKey = cachedTitle + "||" + cachedArtist + "||" + cachedAlbum;
                            if (trackKey != lastTrackKey) {
                                lastTrackKey = trackKey;
                                lastThumbSig = 0;
                                thumbRetryTicks = 12;
                                thumbOut = ReadThumbBase64(props.Thumbnail, ref lastThumbSig) ?? "";
                            } else if (checkDelayedThumb || lastThumbSig == 0 || (propTick % 15 == 0)) {
                                thumbOut = ReadThumbBase64(props.Thumbnail, ref lastThumbSig);
                            }
                        }
                        try {
                            tl = s.GetTimelineProperties();
                            if (tl != null) dur = Math.Max(0.0, (tl.EndTime - tl.StartTime).TotalSeconds);
                        } catch {}
                    }

                    double pos = tl != null ? (tl.Position - tl.StartTime).TotalSeconds : 0.0;
                    if (statusStr == "Playing" && tl != null && tl.LastUpdatedTime != DateTimeOffset.MinValue) {
                        double delta = (DateTimeOffset.UtcNow - tl.LastUpdatedTime.ToUniversalTime()).TotalSeconds;
                        if (delta > 0 && delta < 7200) pos += delta;
                    }
                    if (dur > 0 && pos > dur) pos = dur;
                    if (pos < 0) pos = 0;

                    long ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                    bool active = !string.IsNullOrEmpty(cachedTitle);
                    bool shouldEmit = (statusStr == "Playing")
                        || (thumbOut != null)
                        || (statusStr != lastSentStatus)
                        || (lastTrackKey != lastSentTrack)
                        || (fs != lastSentFs)
                        || (Math.Abs(pos - lastSentPos) > 0.25);

                    if (shouldEmit) {
                        lastSentStatus = statusStr;
                        lastSentTrack  = lastTrackKey;
                        lastSentFs     = fs;
                        lastSentPos    = pos;
                        if (thumbOut != null) {
                            Console.Out.WriteLine(string.Format(
                                CultureInfo.InvariantCulture,
                                "{{\"type\":\"media\",\"active\":{0},\"title\":\"{1}\",\"artist\":\"{2}\",\"album\":\"{3}\",\"app\":\"{4}\",\"status\":\"{5}\",\"position\":{6:0.###},\"duration\":{7:0.##},\"fullscreen\":{8},\"ts\":{9},\"thumbnail\":\"{10}\"}}",
                                active ? "true" : "false",
                                JsonEsc(cachedTitle), JsonEsc(cachedArtist), JsonEsc(cachedAlbum), JsonEsc(appId),
                                JsonEsc(statusStr), pos, dur, fs ? "true" : "false", ts, JsonEsc(thumbOut)
                            ));
                        } else {
                            Console.Out.WriteLine(string.Format(
                                CultureInfo.InvariantCulture,
                                "{{\"type\":\"media\",\"active\":{0},\"title\":\"{1}\",\"artist\":\"{2}\",\"album\":\"{3}\",\"app\":\"{4}\",\"status\":\"{5}\",\"position\":{6:0.###},\"duration\":{7:0.##},\"fullscreen\":{8},\"ts\":{9}}}",
                                active ? "true" : "false",
                                JsonEsc(cachedTitle), JsonEsc(cachedArtist), JsonEsc(cachedAlbum), JsonEsc(appId),
                                JsonEsc(statusStr), pos, dur, fs ? "true" : "false", ts
                            ));
                        }
                    }
                    lastMediaKey = "active";
                } catch {}
            } else {
                if (lastMediaKey != "none" || fs != lastSentFs) {
                    long ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                    Console.Out.WriteLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "{{\"type\":\"media\",\"active\":false,\"title\":\"\",\"artist\":\"\",\"album\":\"\",\"app\":\"\",\"status\":\"Stopped\",\"position\":0,\"duration\":0,\"fullscreen\":{0},\"ts\":{1}}}",
                        fs ? "true" : "false", ts
                    ));
                    lastTrackKey = "";
                    lastThumbSig = 0;
                    thumbRetryTicks = 0;
                    cachedTitle = "";
                    lastSentTrack = "";
                    lastSentStatus = "none";
                    lastSentFs = fs;
                    lastMediaKey = "none";
                }
            }

            Console.Out.Flush();
            int waitMs = (s != null && statusStr == "Playing") ? 160 : 700;
            wakeEvent.Wait(waitMs);
        }
    }
}
