using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Win32;

namespace ThinkTX16TControl
{
    public class ResolutionOption
    {
        public int width { get; set; }
        public int height { get; set; }
        public string label { get; set; }
        public List<int> refreshRates { get; set; }
    }

    public class MonitorSnapshot
    {
        public string id { get; set; }
        public string deviceName { get; set; }
        public string hardwareId { get; set; }
        public string modelName { get; set; }
        public string resolution { get; set; }
        public int width { get; set; }
        public int height { get; set; }
        public int refreshRate { get; set; }
        public int orientation { get; set; } // 0=0°, 1=90°, 2=180°, 3=270°
        public int dpiScale { get; set; }
        public List<int> availableDpiScales { get; set; }
        public List<int> availableRefreshRates { get; set; }
        public List<ResolutionOption> availableResolutions { get; set; }
        public bool isPrimary { get; set; }
        public bool isTX16T { get; set; }
        public bool ddcSupported { get; set; }

        public int brightness { get; set; }
        public int brightnessMax { get; set; }
        public int contrast { get; set; }
        public int contrastMax { get; set; }
        public int speakerVolume { get; set; }
        public int speakerVolumeMax { get; set; }
        public int sharpness { get; set; }
        public int sharpnessMax { get; set; }
        public int colorPreset { get; set; }
        public int redGain { get; set; }
        public int greenGain { get; set; }
        public int blueGain { get; set; }
        public int redBlackLevel { get; set; }
        public int greenBlackLevel { get; set; }
        public int blueBlackLevel { get; set; }
        public int inputSource { get; set; }
        public int osdLock { get; set; }
        public int powerMode { get; set; }

        public MonitorSnapshot Clone()
        {
            var copy = (MonitorSnapshot)this.MemberwiseClone();
            if (availableDpiScales != null) copy.availableDpiScales = availableDpiScales.ToList();
            if (availableRefreshRates != null) copy.availableRefreshRates = availableRefreshRates.ToList();
            if (availableResolutions != null) copy.availableResolutions = availableResolutions.ToList();
            return copy;
        }
    }

    public class AudioEndpointSnapshot
    {
        public string id { get; set; }
        public string name { get; set; }
        public int volume { get; set; }
        public bool muted { get; set; }
        public bool isDefault { get; set; }
        public bool isTX16T { get; set; }
    }

    public class SystemStateSnapshot
    {
        public List<MonitorSnapshot> monitors { get; set; }
        public string activeMonitorId { get; set; }
        public MonitorSnapshot activeMonitor { get; set; }
        public AudioEndpointSnapshot activeAudio { get; set; }
        public AudioEndpointSnapshot tx16tAudio { get; set; }
        public AudioEndpointSnapshot defaultAudio { get; set; }
        public List<AudioEndpointSnapshot> audioEndpoints { get; set; }
        public List<ScenePreset> presets { get; set; }
        public string activePresetId { get; set; }
        public int softwareDimmer { get; set; }
        public int warmFilter { get; set; }
        public int gpuColorTempK { get; set; }
        public int gpuGamma { get; set; }
        public bool autoStart { get; set; }
        public bool hotkeysEnabled { get; set; }
        public bool allowLan { get; set; }
        public bool darkTheme { get; set; }
        public bool windowPinned { get; set; }
        public int idleSleepMinutes { get; set; }
        public bool sleepOnLock { get; set; }
        public bool idleSkipFullscreen { get; set; }
        public bool touchSupported { get; set; }
        public bool touchEnabled { get; set; }
        public string touchDeviceId { get; set; }
        public string touchDeviceName { get; set; }
        public int webPort { get; set; }
        public string localWebUrl { get; set; }
        public List<string> webUrls { get; set; }
        public long timestamp { get; set; }
    }

    public class HardwareController : IDisposable
    {
        private static readonly int[] WindowsDpiSteps = new[] { 100, 125, 150, 175, 200, 225, 250, 300, 350, 400, 450, 500 };

        #region Win32 DDC/CI, DisplayMode & DisplayConfig P/Invoke
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct PHYSICAL_MONITOR
        {
            public IntPtr hPhysicalMonitor;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szPhysicalMonitorDescription;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct MONITORINFOEX
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string szDevice;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int left, top, right, bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct DISPLAY_DEVICE
        {
            public int cb;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string DeviceName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceString;
            public int StateFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceID;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceKey;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct DEVMODE
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmDeviceName;
            public short dmSpecVersion;
            public short dmDriverVersion;
            public short dmSize;
            public short dmDriverExtra;
            public int dmFields;
            public int dmPositionX;
            public int dmPositionY;
            public int dmDisplayOrientation;
            public int dmDisplayFixedOutput;
            public short dmColor;
            public short dmDuplex;
            public short dmYResolution;
            public short dmTTOption;
            public short dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmFormName;
            public short dmLogPixels;
            public int dmBitsPerPel;
            public int dmPelsWidth;
            public int dmPelsHeight;
            public int dmDisplayFlags;
            public int dmDisplayFrequency;
            public int dmICMMethod;
            public int dmICMIntent;
            public int dmMediaType;
            public int dmDitherType;
            public int dmReserved1;
            public int dmReserved2;
            public int dmPanningWidth;
            public int dmPanningHeight;
        }

        private const int DM_DISPLAYORIENTATION = 0x00000080;
        private const int DM_PELSWIDTH = 0x00080000;
        private const int DM_PELSHEIGHT = 0x00100000;
        private const int DM_DISPLAYFREQUENCY = 0x00400000;

        private const uint CDS_UPDATEREGISTRY = 0x00000001;
        private const uint CDS_TEST = 0x00000002;
        private const int DISP_CHANGE_SUCCESSFUL = 0;

        [StructLayout(LayoutKind.Sequential)]
        private struct LUID
        {
            public uint LowPart;
            public int HighPart;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DISPLAYCONFIG_PATH_SOURCE_INFO
        {
            public LUID adapterId;
            public uint id;
            public uint modeInfoIdx;
            public uint statusFlags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DISPLAYCONFIG_PATH_TARGET_INFO
        {
            public LUID adapterId;
            public uint id;
            public uint modeInfoIdx;
            public uint outputTechnology;
            public uint rotation;
            public uint scaling;
            public ulong refreshRate;
            public uint scanLineOrdering;
            public bool targetAvailable;
            public uint statusFlags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DISPLAYCONFIG_PATH_INFO
        {
            public DISPLAYCONFIG_PATH_SOURCE_INFO sourceInfo;
            public DISPLAYCONFIG_PATH_TARGET_INFO targetInfo;
            public uint flags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DISPLAYCONFIG_MODE_INFO
        {
            public uint infoType;
            public uint id;
            public LUID adapterId;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
            public byte[] modeInfo;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DISPLAYCONFIG_SOURCE_DEVICE_NAME
        {
            public int type; // 1 = DISPLAYCONFIG_DEVICE_INFO_GET_SOURCE_NAME
            public uint size;
            public LUID adapterId;
            public uint id;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string viewGdiDeviceName;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DISPLAYCONFIG_SOURCE_DPI_SCALE_GET
        {
            public int type; // -3
            public uint size;
            public LUID adapterId;
            public uint sourceId;
            public int minScaleRel;
            public int curScaleRel;
            public int maxScaleRel;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DISPLAYCONFIG_SOURCE_DPI_SCALE_SET
        {
            public int type; // -4
            public uint size;
            public LUID adapterId;
            public uint sourceId;
            public int scaleRel;
        }

        private delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, IntPtr lprcMonitor, IntPtr dwData);

        [DllImport("user32.dll")]
        private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFOEX lpmi);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool EnumDisplayDevices(string lpDevice, uint iDevNum, ref DISPLAY_DEVICE lpDisplayDevice, uint dwFlags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool EnumDisplaySettingsEx(string lpszDeviceName, int iModeNum, ref DEVMODE lpDevMode, int dwFlags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int ChangeDisplaySettingsEx(string lpszDeviceName, ref DEVMODE lpDevMode, IntPtr hwnd, uint dwflags, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern int GetDisplayConfigBufferSizes(uint flags, out uint numPathArrayElements, out uint numModeInfoArrayElements);

        [DllImport("user32.dll")]
        private static extern int QueryDisplayConfig(uint flags, ref uint numPathArrayElements, [Out] DISPLAYCONFIG_PATH_INFO[] pathArray, ref uint numModeInfoArrayElements, [Out] DISPLAYCONFIG_MODE_INFO[] modeInfoArray, IntPtr currentTopologyId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int DisplayConfigGetDeviceInfo(ref DISPLAYCONFIG_SOURCE_DEVICE_NAME requestPacket);

        [DllImport("user32.dll")]
        private static extern int DisplayConfigGetDeviceInfo(ref DISPLAYCONFIG_SOURCE_DPI_SCALE_GET requestPacket);

        [DllImport("user32.dll")]
        private static extern int DisplayConfigSetDeviceInfo(ref DISPLAYCONFIG_SOURCE_DPI_SCALE_SET setPacket);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("dxva2.dll", SetLastError = true)]
        private static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr hMonitor, out uint pdwNumberOfPhysicalMonitors);

        [DllImport("dxva2.dll", SetLastError = true)]
        private static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr hMonitor, uint dwPhysicalMonitorArraySize, [Out] PHYSICAL_MONITOR[] pPhysicalMonitorArray);

        [DllImport("dxva2.dll", SetLastError = true)]
        private static extern bool DestroyPhysicalMonitors(uint dwPhysicalMonitorArraySize, PHYSICAL_MONITOR[] pPhysicalMonitorArray);

        [DllImport("dxva2.dll", SetLastError = true)]
        private static extern bool GetVCPFeatureAndVCPFeatureReply(IntPtr hMonitor, byte bVCPCode, out uint pvct, out uint pdwCurrentValue, out uint pdwMaximumValue);

        [DllImport("dxva2.dll", SetLastError = true)]
        private static extern bool SetVCPFeature(IntPtr hMonitor, byte bVCPCode, uint dwNewValue);

        [StructLayout(LayoutKind.Sequential)]
        private struct GAMMARAMP
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
            public ushort[] Red;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
            public ushort[] Green;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
            public ushort[] Blue;
        }

        [DllImport("gdi32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr CreateDC(string lpszDriver, string lpszDevice, string lpszOutput, IntPtr lpInitData);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        private static extern bool SetDeviceGammaRamp(IntPtr hdc, ref GAMMARAMP lpRamp);
        #endregion

        #region CoreAudio COM Interop
        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
        private class MMDeviceEnumeratorComObject { }

        [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            int EnumAudioEndpoints(int dataFlow, int dwStateMask, out IMMDeviceCollection ppDevices);
            int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppEndpoint);
        }

        [Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceCollection
        {
            int GetCount(out uint pcDevices);
            int Item(uint nDevice, out IMMDevice ppDevice);
        }

        [Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
            int OpenPropertyStore(int stgmAccess, out IPropertyStore ppProperties);
            int GetId([MarshalAs(UnmanagedType.LPWStr)] out string ppstrId);
            int GetState(out int pdwState);
        }

        [Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPropertyStore
        {
            int GetCount(out uint cProps);
            int GetAt(uint iProp, out PROPERTYKEY pkey);
            int GetValue(ref PROPERTYKEY key, out PROPVARIANT pv);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PROPERTYKEY
        {
            public Guid fmtid;
            public uint pid;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PROPVARIANT
        {
            public ushort vt;
            public ushort wReserved1, wReserved2, wReserved3;
            public IntPtr p;
            public int p2;
        }

        [Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioEndpointVolume
        {
            int RegisterControlChangeNotify(IntPtr pNotify);
            int UnregisterControlChangeNotify(IntPtr pNotify);
            int GetChannelCount(out uint pnChannelCount);
            int SetMasterVolumeLevel(float fLevelDB, ref Guid pguidEventContext);
            int SetMasterVolumeLevelScalar(float fLevel, ref Guid pguidEventContext);
            int GetMasterVolumeLevel(out float pfLevelDB);
            int GetMasterVolumeLevelScalar(out float pfLevel);
            int SetChannelVolumeLevel(uint nChannel, float fLevelDB, ref Guid pguidEventContext);
            int SetChannelVolumeLevelScalar(uint nChannel, float fLevel, ref Guid pguidEventContext);
            int GetChannelVolumeLevel(uint nChannel, out float pfLevelDB);
            int GetChannelVolumeLevelScalar(uint nChannel, out float pfLevel);
            int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, ref Guid pguidEventContext);
            int GetMute([MarshalAs(UnmanagedType.Bool)] out bool pbMute);
        }
        #endregion

        // VCP Feature Codes
        public const byte VCP_RESET_ALL = 0x04;
        public const byte VCP_RESET_LUM = 0x05;
        public const byte VCP_RESET_COLOR = 0x08;
        public const byte VCP_BRIGHTNESS = 0x10;
        public const byte VCP_CONTRAST = 0x12;
        public const byte VCP_COLOR_PRESET = 0x14;
        public const byte VCP_RED_GAIN = 0x16;
        public const byte VCP_GREEN_GAIN = 0x18;
        public const byte VCP_BLUE_GAIN = 0x1A;
        public const byte VCP_INPUT_SOURCE = 0x60;
        public const byte VCP_SPEAKER_VOLUME = 0x62;
        public const byte VCP_RED_BLACK = 0x6C;
        public const byte VCP_GREEN_BLACK = 0x6E;
        public const byte VCP_BLUE_BLACK = 0x70;
        public const byte VCP_SHARPNESS = 0x87;
        public const byte VCP_OSD_LOCK = 0xCA;
        public const byte VCP_POWER_MODE = 0xD6;

        private class ManagedMonitor
        {
            public IntPtr PhysicalHandle;
            public MonitorSnapshot Snapshot;
            public RECT Bounds;
        }

        private readonly object _lock = new object();
        private readonly object _refreshLock = new object();
        private readonly AppConfig _config;
        private readonly string _exePath;
        private readonly List<ManagedMonitor> _monitors = new List<ManagedMonitor>();
        private string _activeMonitorId = "";

        private int _softwareDimmer = 0; // 0..75
        private int _warmFilter = 0;     // 0..60
        private int _gpuColorTempK = 6500; // 3500..9300
        private int _gpuGamma = 100;       // 72..150 (100 = 1.00)
        private int _refreshPendingFlag = 0;

        private readonly Dictionary<string, Tuple<string, byte, uint>> _pendingVcpWrites = new Dictionary<string, Tuple<string, byte, uint>>();
        private readonly AutoResetEvent _queueSignal = new AutoResetEvent(false);
        private volatile bool _disposed;
        private readonly Thread _workerThread;

        private static readonly Guid GUID_DEVCLASS_HIDCLASS = new Guid("745a17a0-74d3-11d0-b6fe-00a0c90f57da");
        private const uint DIGCF_PRESENT = 0x00000002;
        private const uint SPDRP_DEVICEDESC = 0x00000000;
        private const uint SPDRP_HARDWAREID = 0x00000001;
        private const uint SPDRP_FRIENDLYNAME = 0x0000000C;
        private const uint DN_HAS_PROBLEM = 0x00000400;
        private const uint CM_PROB_DISABLED = 22;

        [StructLayout(LayoutKind.Sequential)]
        private struct SP_DEVINFO_DATA
        {
            public int cbSize;
            public Guid ClassGuid;
            public uint DevInst;
            public IntPtr Reserved;
        }

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr SetupDiGetClassDevs(ref Guid classGuid, string enumerator, IntPtr hwndParent, uint flags);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiEnumDeviceInfo(IntPtr deviceInfoSet, uint memberIndex, ref SP_DEVINFO_DATA deviceInfoData);

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SetupDiGetDeviceRegistryProperty(
            IntPtr deviceInfoSet,
            ref SP_DEVINFO_DATA deviceInfoData,
            uint property,
            out uint propertyRegDataType,
            byte[] propertyBuffer,
            uint propertyBufferSize,
            out uint requiredSize);

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SetupDiGetDeviceInstanceId(
            IntPtr deviceInfoSet,
            ref SP_DEVINFO_DATA deviceInfoData,
            StringBuilder deviceInstanceId,
            int deviceInstanceIdSize,
            out int requiredSize);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);

        [DllImport("cfgmgr32.dll")]
        private static extern uint CM_Get_DevNode_Status(out uint status, out uint problemNumber, uint devInst, uint ulFlags);

        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        private readonly Timer _idleTimer;
        private uint _lastTriggeredInputTick = 0;
        private volatile bool _isSessionLocked = false;
        private volatile bool _displayStandbyActive = false;
        private uint _standbyInputTick = 0;

        private List<AudioEndpointSnapshot> _cachedAudio = new List<AudioEndpointSnapshot>();
        private DateTime _lastAudioRefresh = DateTime.MinValue;
        private List<string> _webUrls = new List<string>();
        private int _actualWebPort;
        private bool _touchSupported;
        private bool _touchEnabled;
        private string _touchDeviceId = "";
        private string _touchDeviceName = "";

        public event Action<SystemStateSnapshot> StateChanged;

        public HardwareController(AppConfig config, string exePath)
        {
            _config = config;
            _exePath = exePath;
            _actualWebPort = config.webPort;

            RefreshMonitorsInternal();
            RefreshAudioCache();
            RefreshTouchState();

            try { SystemEvents.SessionSwitch += OnSessionSwitch; } catch { }
            _idleTimer = new Timer(IdleTimerTick, null, 2000, 500);

            _workerThread = new Thread(VcpWorkerLoop)
            {
                IsBackground = true,
                Name = "DDC-CI-Worker"
            };
            _workerThread.Start();
        }

        public AppConfig Config { get { return _config; } }

        public void SetWebServerInfo(int port, List<string> urls)
        {
            lock (_lock)
            {
                _actualWebPort = port;
                _webUrls = urls ?? new List<string>();
            }
            NotifyStateChanged();
        }

        public RECT GetActiveMonitorBounds()
        {
            lock (_lock)
            {
                var m = _monitors.FirstOrDefault(x => x.Snapshot.id == _activeMonitorId) ?? _monitors.FirstOrDefault();
                if (m != null) return m.Bounds;
                return new RECT { left = 0, top = 0, right = 1920, bottom = 1080 };
            }
        }

        public void RefreshAll(int delayMs = 0)
        {
            if (Interlocked.Exchange(ref _refreshPendingFlag, 1) == 1 && delayMs > 0)
            {
                return;
            }
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    if (delayMs > 0) Thread.Sleep(delayMs);
                    RefreshMonitorsInternal();
                    RefreshAudioCache();
                    RefreshTouchState();
                    NotifyStateChanged();
                }
                finally
                {
                    Interlocked.Exchange(ref _refreshPendingFlag, 0);
                }
            });
        }

        private void RefreshMonitorsInternal()
        {
            lock (_refreshLock)
            {
                var discovered = new List<ManagedMonitor>();
                var edidNames = ReadAllEdidMonitorNames();

            EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (IntPtr hMon, IntPtr hdc, IntPtr rect, IntPtr data) =>
            {
                var mi = new MONITORINFOEX();
                mi.cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
                if (!GetMonitorInfo(hMon, ref mi)) return true;

                string hwId = "";
                string devStr = "Generic Monitor";
                var dd = new DISPLAY_DEVICE();
                dd.cb = Marshal.SizeOf(typeof(DISPLAY_DEVICE));
                if (EnumDisplayDevices(mi.szDevice, 0, ref dd, 0))
                {
                    devStr = dd.DeviceString;
                    if (!string.IsNullOrEmpty(dd.DeviceID))
                    {
                        var parts = dd.DeviceID.Split('\\');
                        if (parts.Length >= 2) hwId = parts[1];
                    }
                }

                int curW = mi.rcMonitor.right - mi.rcMonitor.left;
                int curH = mi.rcMonitor.bottom - mi.rcMonitor.top;
                int curHz = 60;
                int curOrient = 0;

                var dm = new DEVMODE();
                dm.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
                if (EnumDisplaySettingsEx(mi.szDevice, -1, ref dm, 0) && dm.dmPelsWidth > 0)
                {
                    curW = dm.dmPelsWidth;
                    curH = dm.dmPelsHeight;
                    curHz = NormalizeHzDisplay(dm.dmDisplayFrequency);
                    curOrient = dm.dmDisplayOrientation;
                }

                List<int> dpiOptions;
                int curDpi = ReadMonitorDpiScale(mi.szDevice, curW, mi.rcMonitor.right - mi.rcMonitor.left, out dpiOptions);

                List<int> curResHz;
                var resOptions = EnumerateMonitorResolutions(mi.szDevice, curW, curH, out curResHz);

                string resolutionLabel = string.Format("{0}×{1} @{2}Hz", curW, curH, curHz);

                string modelName = "";
                if (!string.IsNullOrEmpty(hwId) && edidNames.ContainsKey(hwId))
                {
                    modelName = edidNames[hwId];
                }

                uint count = 0;
                if (GetNumberOfPhysicalMonitorsFromHMONITOR(hMon, out count) && count > 0)
                {
                    var phys = new PHYSICAL_MONITOR[count];
                    if (GetPhysicalMonitorsFromHMONITOR(hMon, count, phys))
                    {
                        for (int i = 0; i < count; i++)
                        {
                            IntPtr ph = phys[i].hPhysicalMonitor;
                            string name = !string.IsNullOrWhiteSpace(modelName)
                                ? modelName
                                : (!string.IsNullOrWhiteSpace(phys[i].szPhysicalMonitorDescription) ? phys[i].szPhysicalMonitorDescription : devStr);

                            bool isTx16t = (name != null && name.IndexOf("TX16T", StringComparison.OrdinalIgnoreCase) >= 0)
                                           || string.Equals(hwId, "MLJ1600", StringComparison.OrdinalIgnoreCase);

                            if (isTx16t && (string.IsNullOrWhiteSpace(name) || name == "Generic PnP Monitor"))
                            {
                                name = "Lenovo TX16T";
                            }

                            var snap = new MonitorSnapshot
                            {
                                id = string.Format("{0}_{1}", mi.szDevice.Replace("\\", "").Replace(".", ""), i),
                                deviceName = mi.szDevice,
                                hardwareId = string.IsNullOrEmpty(hwId) ? "PNP" : hwId,
                                modelName = name,
                                resolution = resolutionLabel,
                                width = curW,
                                height = curH,
                                refreshRate = curHz,
                                orientation = curOrient,
                                dpiScale = curDpi,
                                availableDpiScales = dpiOptions,
                                availableRefreshRates = curResHz,
                                availableResolutions = resOptions,
                                isPrimary = (mi.dwFlags & 1) != 0,
                                isTX16T = isTx16t,
                                brightness = 50,
                                brightnessMax = 100,
                                contrast = 50,
                                contrastMax = 100,
                                speakerVolume = 50,
                                speakerVolumeMax = 100,
                                sharpness = 2,
                                sharpnessMax = 4,
                                colorPreset = 5,
                                redGain = 50,
                                greenGain = 50,
                                blueGain = 50,
                                redBlackLevel = 80,
                                greenBlackLevel = 80,
                                blueBlackLevel = 80,
                                inputSource = 15,
                                osdLock = 1,
                                powerMode = 1
                            };

                            ReadMonitorVcpValues(ph, snap);

                            discovered.Add(new ManagedMonitor
                            {
                                PhysicalHandle = ph,
                                Snapshot = snap,
                                Bounds = mi.rcMonitor
                            });
                        }
                    }
                }
                return true;
            }, IntPtr.Zero);

                lock (_lock)
                {
                    ReleaseMonitorsLocked();
                    _monitors.AddRange(discovered);

                    ManagedMonitor chosen = null;
                    if (!string.IsNullOrEmpty(_config.preferredMonitorId))
                    {
                        chosen = _monitors.FirstOrDefault(m => m.Snapshot.id == _config.preferredMonitorId);
                    }
                    if (chosen == null)
                    {
                        chosen = _monitors.FirstOrDefault(m => m.Snapshot.isTX16T);
                    }
                    if (chosen == null)
                    {
                        chosen = _monitors.FirstOrDefault(m => m.Snapshot.ddcSupported) ?? _monitors.FirstOrDefault();
                    }
                    _activeMonitorId = chosen != null ? chosen.Snapshot.id : "";
                }
            }
        }

        private static int NormalizeHzDisplay(int rawHz)
        {
            if (rawHz == 59) return 60;
            if (rawHz == 119) return 120;
            if (rawHz == 29) return 30;
            return rawHz;
        }

        private static List<ResolutionOption> EnumerateMonitorResolutions(string deviceName, int curW, int curH, out List<int> curRefreshRates)
        {
            var map = new Dictionary<string, HashSet<int>>();
            int i = 0;
            var dm = new DEVMODE();
            dm.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));

            while (EnumDisplaySettingsEx(deviceName, i++, ref dm, 0))
            {
                if (dm.dmBitsPerPel < 32) continue;
                int w = dm.dmPelsWidth;
                int h = dm.dmPelsHeight;
                // Keep practical modern resolutions (plus current resolution even if smaller)
                bool isCurrent = (w == curW && h == curH);
                if (!isCurrent && Math.Max(w, h) < 1024) continue;

                int hz = NormalizeHzDisplay(dm.dmDisplayFrequency);
                if (hz < 50) continue;

                string key = w + "x" + h;
                HashSet<int> hzSet;
                if (!map.TryGetValue(key, out hzSet))
                {
                    hzSet = new HashSet<int>();
                    map[key] = hzSet;
                }
                hzSet.Add(hz);
            }

            var list = new List<ResolutionOption>();
            int maxPixels = 0;
            foreach (var kv in map)
            {
                var parts = kv.Key.Split('x');
                int w = int.Parse(parts[0]);
                int h = int.Parse(parts[1]);
                if (w * h > maxPixels) maxPixels = w * h;

                list.Add(new ResolutionOption
                {
                    width = w,
                    height = h,
                    refreshRates = kv.Value.OrderBy(x => x).ToList()
                });
            }

            list = list
                .OrderByDescending(r => r.width * r.height)
                .ThenByDescending(r => r.width)
                .ToList();

            foreach (var r in list)
            {
                string aspect = GetAspectTag(r.width, r.height);
                bool isNative = (r.width * r.height == maxPixels);
                r.label = string.Format("{0} × {1}{2}{3}",
                    r.width, r.height,
                    string.IsNullOrEmpty(aspect) ? "" : (" (" + aspect + ")"),
                    isNative ? " · 原生推荐" : "");
            }

            var curEntry = list.FirstOrDefault(r => r.width == curW && r.height == curH);
            curRefreshRates = curEntry != null ? curEntry.refreshRates.ToList() : new List<int> { 60 };
            return list;
        }

        private static string GetAspectTag(int w, int h)
        {
            int a = Math.Max(w, h);
            int b = Math.Min(w, h);
            if (b == 0) return "";
            double ratio = (double)a / b;
            if (Math.Abs(ratio - 1.6) < 0.02) return "16:10";
            if (Math.Abs(ratio - 16.0 / 9.0) < 0.02) return "16:9";
            if (Math.Abs(ratio - 4.0 / 3.0) < 0.02) return "4:3";
            if (Math.Abs(ratio - 3.0 / 2.0) < 0.02) return "3:2";
            return "";
        }

        #region Display Mode (Resolution / Hz / Orientation) & Per-Monitor DPI Scaling
        public bool ApplyDisplayMode(int? targetWidth, int? targetHeight, int? targetHz, int? targetOrientation, out string message)
        {
            string devName = null;
            lock (_lock)
            {
                var mon = _monitors.FirstOrDefault(m => m.Snapshot.id == _activeMonitorId);
                if (mon != null) devName = mon.Snapshot.deviceName;
            }

            if (string.IsNullOrEmpty(devName))
            {
                message = "未找到活动的显示器设备";
                return false;
            }

            var dm = new DEVMODE();
            dm.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
            if (!EnumDisplaySettingsEx(devName, -1, ref dm, 0))
            {
                message = "无法读取当前显示模式";
                return false;
            }

            int oldOrient = dm.dmDisplayOrientation;
            int newOrient = targetOrientation.HasValue ? Clamp(targetOrientation.Value, 0, 3) : oldOrient;

            int newW = targetWidth.HasValue && targetWidth.Value > 0 ? targetWidth.Value : dm.dmPelsWidth;
            int newH = targetHeight.HasValue && targetHeight.Value > 0 ? targetHeight.Value : dm.dmPelsHeight;

            // Swap width & height if rotating between landscape (0/2) and portrait (1/3) without explicit new dimensions
            if (!targetWidth.HasValue && !targetHeight.HasValue && (oldOrient % 2) != (newOrient % 2))
            {
                int tmp = newW;
                newW = newH;
                newH = tmp;
            }

            int desiredHz = targetHz.HasValue && targetHz.Value > 0 ? targetHz.Value : dm.dmDisplayFrequency;

            // Candidate frequencies (e.g. if user selects 60Hz, try 60 then 59; if 120Hz, try 120 then 119)
            var hzCandidates = new List<int> { desiredHz };
            if (desiredHz == 60) hzCandidates.Add(59);
            if (desiredHz == 120) hzCandidates.Add(119);

            foreach (int candHz in hzCandidates)
            {
                var testDm = dm;
                testDm.dmPelsWidth = newW;
                testDm.dmPelsHeight = newH;
                testDm.dmDisplayFrequency = candHz;
                testDm.dmDisplayOrientation = newOrient;
                testDm.dmFields = DM_PELSWIDTH | DM_PELSHEIGHT | DM_DISPLAYFREQUENCY | DM_DISPLAYORIENTATION;

                int testRc = ChangeDisplaySettingsEx(devName, ref testDm, IntPtr.Zero, CDS_TEST, IntPtr.Zero);
                if (testRc == DISP_CHANGE_SUCCESSFUL)
                {
                    int applyRc = ChangeDisplaySettingsEx(devName, ref testDm, IntPtr.Zero, CDS_UPDATEREGISTRY, IntPtr.Zero);
                    if (applyRc == DISP_CHANGE_SUCCESSFUL)
                    {
                        // Give Type-C DP Alt-Mode / DDC I2C channel time to finish link training before reopening handle
                        RefreshAll(700);
                        string orientStr = newOrient == 0 ? "横屏" : (newOrient == 1 ? "竖屏 90°" : (newOrient == 2 ? "横屏翻转 180°" : "竖屏 270°"));
                        message = string.Format("已切换显示模式: {0}×{1} @ {2}Hz ({3})", newW, newH, NormalizeHzDisplay(candHz), orientStr);
                        return true;
                    }
                }
            }

            message = string.Format("显卡不支持该显示组合 ({0}×{1} @{2}Hz)", newW, newH, desiredHz);
            return false;
        }

        private static bool TryFindDisplayConfigSource(string gdiDeviceName, out LUID adapterId, out uint sourceId)
        {
            adapterId = new LUID();
            sourceId = 0;
            try
            {
                uint numPath, numMode;
                if (GetDisplayConfigBufferSizes(2, out numPath, out numMode) != 0) return false;
                var paths = new DISPLAYCONFIG_PATH_INFO[numPath];
                var modes = new DISPLAYCONFIG_MODE_INFO[numMode];
                if (QueryDisplayConfig(2, ref numPath, paths, ref numMode, modes, IntPtr.Zero) != 0) return false;

                for (int i = 0; i < numPath; i++)
                {
                    var nameReq = new DISPLAYCONFIG_SOURCE_DEVICE_NAME
                    {
                        type = 1,
                        size = (uint)Marshal.SizeOf(typeof(DISPLAYCONFIG_SOURCE_DEVICE_NAME)),
                        adapterId = paths[i].sourceInfo.adapterId,
                        id = paths[i].sourceInfo.id
                    };
                    if (DisplayConfigGetDeviceInfo(ref nameReq) == 0 &&
                        string.Equals(nameReq.viewGdiDeviceName, gdiDeviceName, StringComparison.OrdinalIgnoreCase))
                    {
                        adapterId = paths[i].sourceInfo.adapterId;
                        sourceId = paths[i].sourceInfo.id;
                        return true;
                    }
                }
            }
            catch
            {
            }
            return false;
        }

        private static int ReadMonitorDpiScale(string gdiDeviceName, int physWidth, int logicalWidth, out List<int> availableScales)
        {
            availableScales = new List<int> { 100, 125, 150, 175, 200 };
            try
            {
                LUID adapterId;
                uint sourceId;
                if (TryFindDisplayConfigSource(gdiDeviceName, out adapterId, out sourceId))
                {
                    var req = new DISPLAYCONFIG_SOURCE_DPI_SCALE_GET
                    {
                        type = -3,
                        size = (uint)Marshal.SizeOf(typeof(DISPLAYCONFIG_SOURCE_DPI_SCALE_GET)),
                        adapterId = adapterId,
                        sourceId = sourceId
                    };
                    if (DisplayConfigGetDeviceInfo(ref req) == 0)
                    {
                        int recIdx = -req.minScaleRel;
                        if (recIdx >= 0 && recIdx < WindowsDpiSteps.Length)
                        {
                            var opts = new List<int>();
                            int maxIdx = Math.Min(WindowsDpiSteps.Length - 1, recIdx + req.maxScaleRel);
                            for (int idx = 0; idx <= maxIdx && idx <= 6; idx++)
                            {
                                opts.Add(WindowsDpiSteps[idx]);
                            }
                            if (opts.Count > 0) availableScales = opts;

                            int curIdx = Clamp(recIdx + req.curScaleRel, 0, WindowsDpiSteps.Length - 1);
                            return WindowsDpiSteps[curIdx];
                        }
                    }
                }
            }
            catch
            {
            }

            if (logicalWidth > 0 && physWidth > 0)
            {
                int approx = (int)(Math.Round((double)physWidth / logicalWidth * 4.0) * 25);
                if (approx >= 100 && approx <= 300) return approx;
            }
            return 100;
        }

        public bool SetDpiScale(int targetPercent, out string message)
        {
            string devName = null;
            lock (_lock)
            {
                var mon = _monitors.FirstOrDefault(m => m.Snapshot.id == _activeMonitorId);
                if (mon != null) devName = mon.Snapshot.deviceName;
            }
            if (string.IsNullOrEmpty(devName))
            {
                message = "未找到目标显示器";
                return false;
            }

            int targetIdx = Array.IndexOf(WindowsDpiSteps, targetPercent);
            if (targetIdx < 0)
            {
                message = "不支持该缩放比例: " + targetPercent + "%";
                return false;
            }

            try
            {
                LUID adapterId;
                uint sourceId;
                if (TryFindDisplayConfigSource(devName, out adapterId, out sourceId))
                {
                    var getReq = new DISPLAYCONFIG_SOURCE_DPI_SCALE_GET
                    {
                        type = -3,
                        size = (uint)Marshal.SizeOf(typeof(DISPLAYCONFIG_SOURCE_DPI_SCALE_GET)),
                        adapterId = adapterId,
                        sourceId = sourceId
                    };
                    if (DisplayConfigGetDeviceInfo(ref getReq) == 0)
                    {
                        int recIdx = -getReq.minScaleRel;
                        int rel = targetIdx - recIdx;
                        rel = Clamp(rel, getReq.minScaleRel, getReq.maxScaleRel);

                        var setReq = new DISPLAYCONFIG_SOURCE_DPI_SCALE_SET
                        {
                            type = -4,
                            size = (uint)Marshal.SizeOf(typeof(DISPLAYCONFIG_SOURCE_DPI_SCALE_SET)),
                            adapterId = adapterId,
                            sourceId = sourceId,
                            scaleRel = rel
                        };
                        if (DisplayConfigSetDeviceInfo(ref setReq) == 0)
                        {
                            RefreshAll(450);
                            message = "已将屏幕缩放比例切换为 " + targetPercent + "%";
                            return true;
                        }
                    }
                }
            }
            catch
            {
            }

            message = "系统缩放切换失败，请检查 Windows 显示设置";
            return false;
        }

        public void SetSoftwareOverlay(int? dimmer, int? warm)
        {
            lock (_lock)
            {
                if (dimmer.HasValue) _softwareDimmer = Clamp(dimmer.Value, 0, 75);
                if (warm.HasValue) _warmFilter = Clamp(warm.Value, 0, 60);
            }
            NotifyStateChanged();
        }

        public bool SetGpuColorLut(int? colorTempK, int? gammaPercent, bool reset = false)
        {
            string devName = null;
            int k, g;
            lock (_lock)
            {
                if (reset)
                {
                    _gpuColorTempK = 6500;
                    _gpuGamma = 100;
                }
                else
                {
                    if (colorTempK.HasValue) _gpuColorTempK = Clamp(colorTempK.Value, 3600, 9300);
                    if (gammaPercent.HasValue) _gpuGamma = Clamp(gammaPercent.Value, 72, 145);
                }
                k = _gpuColorTempK;
                g = _gpuGamma;
                var mon = _monitors.FirstOrDefault(m => m.Snapshot.id == _activeMonitorId) ?? _monitors.FirstOrDefault();
                if (mon != null) devName = mon.Snapshot.deviceName;
            }

            bool ok = ApplyDeviceGammaRampToDisplay(devName, k, g);
            NotifyStateChanged();
            return ok;
        }

        private static bool ApplyDeviceGammaRampToDisplay(string gdiDeviceName, int kelvin, int gammaPercent)
        {
            if (string.IsNullOrEmpty(gdiDeviceName)) return false;

            double rMul, gMul, bMul;
            KelvinToRgbMultipliers(kelvin, out rMul, out gMul, out bMul);
            double gamma = Math.Max(0.72, Math.Min(1.45, gammaPercent / 100.0));
            double invGamma = 1.0 / gamma;

            var ramp = new GAMMARAMP
            {
                Red = new ushort[256],
                Green = new ushort[256],
                Blue = new ushort[256]
            };

            for (int i = 0; i < 256; i++)
            {
                double norm = i / 255.0;
                double curved = Math.Pow(norm, invGamma);
                int rv = (int)Math.Round(curved * rMul * 65535.0);
                int gv = (int)Math.Round(curved * gMul * 65535.0);
                int bv = (int)Math.Round(curved * bMul * 65535.0);
                ramp.Red[i] = (ushort)Clamp(rv, 0, 65535);
                ramp.Green[i] = (ushort)Clamp(gv, 0, 65535);
                ramp.Blue[i] = (ushort)Clamp(bv, 0, 65535);
            }

            IntPtr hdc = !string.IsNullOrEmpty(gdiDeviceName)
                ? CreateDC(null, gdiDeviceName, null, IntPtr.Zero)
                : CreateDC("DISPLAY", null, null, IntPtr.Zero);
            if (hdc == IntPtr.Zero)
            {
                hdc = CreateDC("DISPLAY", null, null, IntPtr.Zero);
            }
            try
            {
                return SetDeviceGammaRamp(hdc, ref ramp);
            }
            finally
            {
                DeleteDC(hdc);
            }
        }

        private static void KelvinToRgbMultipliers(int kelvin, out double r, out double g, out double b)
        {
            if (Math.Abs(kelvin - 6500) <= 60)
            {
                r = 1.0; g = 1.0; b = 1.0;
                return;
            }

            double temp = kelvin / 100.0;
            double red, green, blue;

            if (temp <= 66.0)
            {
                red = 255.0;
                green = 99.4708025861 * Math.Log(temp) - 161.1195681661;
                blue = temp <= 19.0 ? 0.0 : (138.5177312231 * Math.Log(temp - 10.0) - 305.0447927307);
            }
            else
            {
                red = 329.698727446 * Math.Pow(temp - 60.0, -0.1332047592);
                green = 288.1221695283 * Math.Pow(temp - 60.0, -0.0755148492);
                blue = 255.0;
            }

            // Keep multipliers >= 0.58 so Windows GDI SetDeviceGammaRamp sanity check always accepts the LUT
            r = Math.Max(0.58, Math.Min(1.0, red / 255.0));
            g = Math.Max(0.58, Math.Min(1.0, green / 255.0));
            b = Math.Max(0.58, Math.Min(1.0, blue / 255.0));
        }
        #endregion

        private static void ReadMonitorVcpValues(IntPtr handle, MonitorSnapshot snap)
        {
            uint cur, max;
            if (TryGetVcp(handle, VCP_BRIGHTNESS, out cur, out max))
            {
                snap.ddcSupported = true;
                snap.brightness = (int)cur;
                snap.brightnessMax = max > 0 ? (int)max : 100;
            }
            if (TryGetVcp(handle, VCP_CONTRAST, out cur, out max))
            {
                snap.ddcSupported = true;
                snap.contrast = (int)cur;
                snap.contrastMax = max > 0 ? (int)max : 100;
            }
            if (TryGetVcp(handle, VCP_SPEAKER_VOLUME, out cur, out max))
            {
                snap.ddcSupported = true;
                snap.speakerVolume = (int)cur;
                snap.speakerVolumeMax = max > 0 ? (int)max : 100;
            }
            if (TryGetVcp(handle, VCP_SHARPNESS, out cur, out max))
            {
                snap.sharpness = (int)cur;
                snap.sharpnessMax = max > 0 ? (int)max : 4;
            }
            if (TryGetVcp(handle, VCP_COLOR_PRESET, out cur, out max)) { snap.ddcSupported = true; snap.colorPreset = (int)cur; }
            if (TryGetVcp(handle, VCP_RED_GAIN, out cur, out max)) snap.redGain = (int)cur;
            if (TryGetVcp(handle, VCP_GREEN_GAIN, out cur, out max)) snap.greenGain = (int)cur;
            if (TryGetVcp(handle, VCP_BLUE_GAIN, out cur, out max)) snap.blueGain = (int)cur;
            if (TryGetVcp(handle, VCP_RED_BLACK, out cur, out max)) snap.redBlackLevel = (int)cur;
            if (TryGetVcp(handle, VCP_GREEN_BLACK, out cur, out max)) snap.greenBlackLevel = (int)cur;
            if (TryGetVcp(handle, VCP_BLUE_BLACK, out cur, out max)) snap.blueBlackLevel = (int)cur;
            if (TryGetVcp(handle, VCP_INPUT_SOURCE, out cur, out max)) snap.inputSource = (int)cur;
            if (TryGetVcp(handle, VCP_OSD_LOCK, out cur, out max)) snap.osdLock = (int)cur;
            if (TryGetVcp(handle, VCP_POWER_MODE, out cur, out max)) snap.powerMode = (int)cur;
        }

        private static bool TryGetVcp(IntPtr handle, byte code, out uint cur, out uint max)
        {
            uint pvct;
            if (GetVCPFeatureAndVCPFeatureReply(handle, code, out pvct, out cur, out max))
            {
                return true;
            }
            Thread.Sleep(35);
            return GetVCPFeatureAndVCPFeatureReply(handle, code, out pvct, out cur, out max);
        }

        private static Dictionary<string, string> ReadAllEdidMonitorNames()
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (var displayKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\DISPLAY", false))
                {
                    if (displayKey == null) return result;
                    foreach (string hwId in displayKey.GetSubKeyNames())
                    {
                        using (var hwKey = displayKey.OpenSubKey(hwId, false))
                        {
                            if (hwKey == null) continue;
                            foreach (string instName in hwKey.GetSubKeyNames())
                            {
                                using (var paramKey = hwKey.OpenSubKey(instName + @"\Device Parameters", false))
                                {
                                    if (paramKey == null) continue;
                                    byte[] edid = paramKey.GetValue("EDID") as byte[];
                                    string parsed = ParseEdidMonitorName(edid);
                                    if (!string.IsNullOrWhiteSpace(parsed))
                                    {
                                        result[hwId] = parsed;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
            }
            return result;
        }

        private static string ParseEdidMonitorName(byte[] edid)
        {
            if (edid == null || edid.Length < 128) return null;
            for (int offset = 54; offset <= 108; offset += 18)
            {
                if (edid[offset] == 0x00 && edid[offset + 1] == 0x00 && edid[offset + 2] == 0x00 && edid[offset + 3] == 0xFC)
                {
                    var sb = new StringBuilder();
                    for (int i = 5; i < 18; i++)
                    {
                        byte b = edid[offset + i];
                        if (b == 0x0A || b == 0x00) break;
                        if (b >= 32 && b <= 126) sb.Append((char)b);
                    }
                    string name = sb.ToString().Trim();
                    if (!string.IsNullOrEmpty(name)) return name;
                }
            }
            return null;
        }

        public void SelectMonitor(string monitorId)
        {
            bool changed = false;
            lock (_lock)
            {
                if (_monitors.Any(m => m.Snapshot.id == monitorId))
                {
                    _activeMonitorId = monitorId;
                    _config.preferredMonitorId = monitorId;
                    _config.Save();
                    changed = true;
                }
            }
            if (changed) NotifyStateChanged();
        }

        public void SelectAudioDevice(string audioId)
        {
            lock (_lock)
            {
                _config.preferredAudioId = audioId ?? "";
                _config.Save();
            }
            NotifyStateChanged();
        }

        public void SetVcp(byte code, int value, string monitorId = null)
        {
            bool notify = false;
            lock (_lock)
            {
                string targetId = string.IsNullOrEmpty(monitorId) ? _activeMonitorId : monitorId;
                var mon = _monitors.FirstOrDefault(m => m.Snapshot.id == targetId);
                if (mon == null) return;

                int clamped = ClampVcpValue(mon.Snapshot, code, value);
                ApplyOptimisticVcpUpdate(mon.Snapshot, code, clamped);

                if (code == VCP_BRIGHTNESS || code == VCP_CONTRAST || code == VCP_COLOR_PRESET)
                {
                    _config.activePresetId = "";
                }

                // When editing RGB gain manually, automatically activate User RGB preset (11) first
                if ((code == VCP_RED_GAIN || code == VCP_GREEN_GAIN || code == VCP_BLUE_GAIN) && mon.Snapshot.colorPreset != 11)
                {
                    mon.Snapshot.colorPreset = 11;
                    _pendingVcpWrites[targetId + ":" + VCP_COLOR_PRESET] = Tuple.Create(targetId, VCP_COLOR_PRESET, (uint)11);
                }

                string key = targetId + ":" + code;
                _pendingVcpWrites[key] = Tuple.Create(targetId, code, (uint)clamped);
                _queueSignal.Set();
                notify = true;
            }
            if (notify) NotifyStateChanged();
        }

        public int AdjustVcpDelta(byte code, int delta)
        {
            int newVal = 0;
            lock (_lock)
            {
                var mon = _monitors.FirstOrDefault(m => m.Snapshot.id == _activeMonitorId);
                if (mon == null) return 0;
                int cur = GetCachedVcpValue(mon.Snapshot, code);
                newVal = ClampVcpValue(mon.Snapshot, code, cur + delta);
            }
            SetVcp(code, newVal);
            return newVal;
        }

        public bool ApplyPreset(string presetId)
        {
            lock (_lock)
            {
                var preset = _config.presets.FirstOrDefault(p => p.id == presetId);
                if (preset == null) return false;
                var mon = _monitors.FirstOrDefault(m => m.Snapshot.id == _activeMonitorId);
                if (mon == null) return false;
                string targetId = mon.Snapshot.id;

                mon.Snapshot.brightness = Clamp(preset.brightness, 0, mon.Snapshot.brightnessMax);
                mon.Snapshot.contrast = Clamp(preset.contrast, 0, mon.Snapshot.contrastMax);
                mon.Snapshot.sharpness = Clamp(preset.sharpness, 0, mon.Snapshot.sharpnessMax);
                mon.Snapshot.colorPreset = preset.colorPreset;

                _pendingVcpWrites[targetId + ":" + VCP_COLOR_PRESET] = Tuple.Create(targetId, VCP_COLOR_PRESET, (uint)preset.colorPreset);
                _pendingVcpWrites[targetId + ":" + VCP_BRIGHTNESS] = Tuple.Create(targetId, VCP_BRIGHTNESS, (uint)mon.Snapshot.brightness);
                _pendingVcpWrites[targetId + ":" + VCP_CONTRAST] = Tuple.Create(targetId, VCP_CONTRAST, (uint)mon.Snapshot.contrast);
                _pendingVcpWrites[targetId + ":" + VCP_SHARPNESS] = Tuple.Create(targetId, VCP_SHARPNESS, (uint)mon.Snapshot.sharpness);

                if (preset.colorPreset == 11)
                {
                    mon.Snapshot.redGain = Clamp(preset.redGain, 0, 100);
                    mon.Snapshot.greenGain = Clamp(preset.greenGain, 0, 100);
                    mon.Snapshot.blueGain = Clamp(preset.blueGain, 0, 100);
                    _pendingVcpWrites[targetId + ":" + VCP_RED_GAIN] = Tuple.Create(targetId, VCP_RED_GAIN, (uint)mon.Snapshot.redGain);
                    _pendingVcpWrites[targetId + ":" + VCP_GREEN_GAIN] = Tuple.Create(targetId, VCP_GREEN_GAIN, (uint)mon.Snapshot.greenGain);
                    _pendingVcpWrites[targetId + ":" + VCP_BLUE_GAIN] = Tuple.Create(targetId, VCP_BLUE_GAIN, (uint)mon.Snapshot.blueGain);
                }

                _config.activePresetId = preset.id;
                _config.Save();
                _queueSignal.Set();
            }
            NotifyStateChanged();
            return true;
        }

        public ScenePreset SaveCurrentAsPreset(string name, string subtitle)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            ScenePreset created;
            lock (_lock)
            {
                var mon = _monitors.FirstOrDefault(m => m.Snapshot.id == _activeMonitorId);
                if (mon == null) return null;
                created = new ScenePreset
                {
                    id = "custom_" + DateTime.UtcNow.Ticks,
                    name = name.Trim(),
                    subtitle = string.IsNullOrWhiteSpace(subtitle)
                        ? string.Format("亮度 {0}% · 对比度 {1}%", mon.Snapshot.brightness, mon.Snapshot.contrast)
                        : subtitle.Trim(),
                    brightness = mon.Snapshot.brightness,
                    contrast = mon.Snapshot.contrast,
                    sharpness = mon.Snapshot.sharpness,
                    colorPreset = mon.Snapshot.colorPreset,
                    redGain = mon.Snapshot.redGain,
                    greenGain = mon.Snapshot.greenGain,
                    blueGain = mon.Snapshot.blueGain,
                    builtIn = false
                };
                _config.presets.Add(created);
                _config.activePresetId = created.id;
                _config.Save();
            }
            NotifyStateChanged();
            return created;
        }

        public bool DeleteCustomPreset(string presetId)
        {
            bool removed = false;
            lock (_lock)
            {
                var p = _config.presets.FirstOrDefault(x => x.id == presetId && !x.builtIn);
                if (p != null)
                {
                    _config.presets.Remove(p);
                    if (_config.activePresetId == presetId) _config.activePresetId = "";
                    _config.Save();
                    removed = true;
                }
            }
            if (removed) NotifyStateChanged();
            return removed;
        }

        public void TriggerMonitorAction(string actionType)
        {
            if (actionType == "proj_extend" || actionType == "proj_clone" || actionType == "proj_internal" || actionType == "proj_external")
            {
                string arg = "/extend";
                if (actionType == "proj_clone") arg = "/clone";
                else if (actionType == "proj_internal") arg = "/internal";
                else if (actionType == "proj_external") arg = "/external";
                try { Process.Start("DisplaySwitch.exe", arg); } catch { }
                return;
            }

            if (actionType == "open_win_display")
            {
                try { Process.Start(new ProcessStartInfo("ms-settings:display") { UseShellExecute = true }); } catch { }
                return;
            }

            if (actionType == "open_win_sound")
            {
                try { Process.Start(new ProcessStartInfo("ms-settings:sound") { UseShellExecute = true }); } catch { }
                return;
            }

            if (actionType == "power_standby")
            {
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    // Delay 500ms so mouse button release doesn't immediately wake the display
                    Thread.Sleep(500);
                    SendDisplayStandbyNow();
                });
                return;
            }

            byte code = 0;
            uint val = 1;
            switch (actionType)
            {
                case "power_on": code = VCP_POWER_MODE; val = 1; break;
                case "reset_lum": code = VCP_RESET_LUM; val = 1; break;
                case "reset_color": code = VCP_RESET_COLOR; val = 1; break;
                case "reset_all": code = VCP_RESET_ALL; val = 1; break;
                default: return;
            }

            ThreadPool.QueueUserWorkItem(_ =>
            {
                IntPtr handle = IntPtr.Zero;
                lock (_lock)
                {
                    var mon = _monitors.FirstOrDefault(m => m.Snapshot.id == _activeMonitorId);
                    if (mon != null) handle = mon.PhysicalHandle;
                }
                if (handle != IntPtr.Zero)
                {
                    SetVCPFeature(handle, code, val);
                    Thread.Sleep(450);
                    RefreshMonitorsInternal();
                    NotifyStateChanged();
                }
            });
        }

        private void VcpWorkerLoop()
        {
            while (!_disposed)
            {
                _queueSignal.WaitOne(1000);
                if (_disposed) break;

                while (!_disposed)
                {
                    List<Tuple<string, byte, uint>> batch = null;
                    lock (_lock)
                    {
                        if (_pendingVcpWrites.Count == 0) break;
                        // Ensure VCP_COLOR_PRESET (0x14) executes BEFORE RGB Gain (0x16/0x18/0x1A) or Brightness!
                        batch = _pendingVcpWrites.Values
                            .OrderBy(cmd => cmd.Item2 == VCP_COLOR_PRESET ? 0 : 1)
                            .ToList();
                        _pendingVcpWrites.Clear();
                    }

                    if (batch != null)
                    {
                        foreach (var cmd in batch)
                        {
                            if (_disposed) break;
                            WriteVcpWithAutoRecovery(cmd.Item1, cmd.Item2, cmd.Item3);
                        }
                    }
                }
            }
        }

        private void WriteVcpWithAutoRecovery(string monitorId, byte code, uint value)
        {
            try
            {
                IntPtr handle = IntPtr.Zero;
                lock (_lock)
                {
                    var mon = _monitors.FirstOrDefault(m => m.Snapshot.id == monitorId)
                              ?? _monitors.FirstOrDefault(m => m.Snapshot.id == _activeMonitorId)
                              ?? _monitors.FirstOrDefault();
                    if (mon != null) handle = mon.PhysicalHandle;
                }

                bool ok = (handle != IntPtr.Zero) && SetVCPFeature(handle, code, value);
                if (!ok)
                {
                    // Stale physical monitor handle after Hz/Resolution/DPI switch -> reacquire handle and retry!
                    RefreshMonitorsInternal();
                    lock (_lock)
                    {
                        var mon = _monitors.FirstOrDefault(m => m.Snapshot.id == monitorId)
                                  ?? _monitors.FirstOrDefault(m => m.Snapshot.id == _activeMonitorId)
                                  ?? _monitors.FirstOrDefault();
                        handle = mon != null ? mon.PhysicalHandle : IntPtr.Zero;
                        if (mon != null) ApplyOptimisticVcpUpdate(mon.Snapshot, code, (int)value);
                    }
                    if (handle != IntPtr.Zero)
                    {
                        SetVCPFeature(handle, code, value);
                    }
                }

                // Realtek scalar needs ~350ms to load color bank when VCP 0x14 (Color Preset) changes
                Thread.Sleep(code == VCP_COLOR_PRESET ? 350 : 50);
            }
            catch
            {
            }
        }

        #region Audio Control
        private static void SafeReleaseCom(object obj)
        {
            if (obj != null && Marshal.IsComObject(obj))
            {
                try { Marshal.ReleaseComObject(obj); } catch { }
            }
        }

        public void RefreshAudioCache()
        {
            var list = new List<AudioEndpointSnapshot>();
            IMMDeviceEnumerator enumerator = null;
            IMMDevice defDev = null;
            IMMDeviceCollection col = null;
            try
            {
                enumerator = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
                string defaultId = "";
                if (enumerator.GetDefaultAudioEndpoint(0, 1, out defDev) == 0 && defDev != null)
                {
                    defDev.GetId(out defaultId);
                }

                if (enumerator.EnumAudioEndpoints(0, 1, out col) == 0 && col != null)
                {
                    uint count;
                    col.GetCount(out count);
                    for (uint i = 0; i < count; i++)
                    {
                        IMMDevice dev = null;
                        object volObj = null;
                        try
                        {
                            if (col.Item(i, out dev) == 0 && dev != null)
                            {
                                string id;
                                dev.GetId(out id);
                                string name = GetAudioDeviceFriendlyName(dev);
                                Guid iid = typeof(IAudioEndpointVolume).GUID;
                                if (dev.Activate(ref iid, 23, IntPtr.Zero, out volObj) == 0 && volObj != null)
                                {
                                    var epVol = (IAudioEndpointVolume)volObj;
                                    float scalar;
                                    bool mute;
                                    epVol.GetMasterVolumeLevelScalar(out scalar);
                                    epVol.GetMute(out mute);

                                    bool isTx = name != null && (
                                        name.IndexOf("TX16T", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                        name.IndexOf("MLJ1600", StringComparison.OrdinalIgnoreCase) >= 0);

                                    list.Add(new AudioEndpointSnapshot
                                    {
                                        id = id,
                                        name = name,
                                        volume = (int)Math.Round(scalar * 100.0f),
                                        muted = mute,
                                        isDefault = (id == defaultId),
                                        isTX16T = isTx
                                    });
                                }
                            }
                        }
                        finally
                        {
                            SafeReleaseCom(volObj);
                            SafeReleaseCom(dev);
                        }
                    }
                }
            }
            catch
            {
            }
            finally
            {
                SafeReleaseCom(col);
                SafeReleaseCom(defDev);
                SafeReleaseCom(enumerator);
            }

            lock (_lock)
            {
                _cachedAudio = list;
                _lastAudioRefresh = DateTime.UtcNow;
            }
        }

        private string ResolvePreferredAudioTargetLocked()
        {
            if (!string.IsNullOrEmpty(_config.preferredAudioId) && _cachedAudio.Any(a => a.id == _config.preferredAudioId))
            {
                return _config.preferredAudioId;
            }
            var tx = _cachedAudio.FirstOrDefault(a => a.isTX16T);
            if (tx != null) return tx.id;
            var def = _cachedAudio.FirstOrDefault(a => a.isDefault);
            if (def != null) return def.id;
            return "tx16t";
        }

        public AudioEndpointSnapshot SetAudioVolume(string target, int? volume, bool? mute, int? delta = null)
        {
            AudioEndpointSnapshot updated = null;
            if (string.IsNullOrEmpty(target) || target == "active")
            {
                lock (_lock) { target = ResolvePreferredAudioTargetLocked(); }
            }

            IMMDeviceEnumerator enumerator = null;
            IMMDevice defDev = null;
            IMMDeviceCollection col = null;
            IMMDevice chosen = null;
            object volObj = null;
            try
            {
                enumerator = (IMMDeviceEnumerator)(new MMDeviceEnumeratorComObject());
                string defaultId = "";
                if (enumerator.GetDefaultAudioEndpoint(0, 1, out defDev) == 0 && defDev != null)
                {
                    defDev.GetId(out defaultId);
                }

                if (enumerator.EnumAudioEndpoints(0, 1, out col) == 0 && col != null)
                {
                    uint count;
                    col.GetCount(out count);
                    string chosenName = "";
                    string chosenId = "";

                    for (uint i = 0; i < count; i++)
                    {
                        IMMDevice dev = null;
                        if (col.Item(i, out dev) != 0 || dev == null)
                        {
                            SafeReleaseCom(dev);
                            continue;
                        }
                        string id;
                        dev.GetId(out id);
                        string name = GetAudioDeviceFriendlyName(dev);
                        bool isTx = name != null && name.IndexOf("TX16T", StringComparison.OrdinalIgnoreCase) >= 0;

                        if ((string.Equals(target, "tx16t", StringComparison.OrdinalIgnoreCase) && isTx) ||
                            (string.Equals(target, "default", StringComparison.OrdinalIgnoreCase) && id == defaultId) ||
                            (id == target))
                        {
                            chosen = dev;
                            chosenName = name;
                            chosenId = id;
                            break;
                        }
                        SafeReleaseCom(dev);
                    }

                    if (chosen == null && defDev != null)
                    {
                        chosen = defDev;
                        chosenId = defaultId;
                        chosenName = GetAudioDeviceFriendlyName(defDev);
                    }

                    if (chosen != null)
                    {
                        Guid iid = typeof(IAudioEndpointVolume).GUID;
                        if (chosen.Activate(ref iid, 23, IntPtr.Zero, out volObj) == 0 && volObj != null)
                        {
                            var epVol = (IAudioEndpointVolume)volObj;
                            Guid ctx = Guid.Empty;
                            float curScalar;
                            bool curMute;
                            epVol.GetMasterVolumeLevelScalar(out curScalar);
                            epVol.GetMute(out curMute);

                            int newVol = (int)Math.Round(curScalar * 100.0f);
                            if (volume.HasValue) newVol = Clamp(volume.Value, 0, 100);
                            if (delta.HasValue) newVol = Clamp(newVol + delta.Value, 0, 100);

                            if (volume.HasValue || delta.HasValue)
                            {
                                epVol.SetMasterVolumeLevelScalar(newVol / 100.0f, ref ctx);
                                if (newVol > 0 && curMute && !mute.HasValue)
                                {
                                    epVol.SetMute(false, ref ctx);
                                    curMute = false;
                                }
                            }

                            if (mute.HasValue)
                            {
                                epVol.SetMute(mute.Value, ref ctx);
                                curMute = mute.Value;
                            }

                            updated = new AudioEndpointSnapshot
                            {
                                id = chosenId,
                                name = chosenName,
                                volume = newVol,
                                muted = curMute,
                                isDefault = (chosenId == defaultId),
                                isTX16T = chosenName != null && chosenName.IndexOf("TX16T", StringComparison.OrdinalIgnoreCase) >= 0
                            };
                        }
                    }
                }
            }
            catch
            {
            }
            finally
            {
                SafeReleaseCom(volObj);
                if (chosen != null && !object.ReferenceEquals(chosen, defDev)) SafeReleaseCom(chosen);
                SafeReleaseCom(col);
                SafeReleaseCom(defDev);
                SafeReleaseCom(enumerator);
            }

            RefreshAudioCache();
            NotifyStateChanged();
            return updated;
        }

        public AudioEndpointSnapshot ToggleMute(string target = "active")
        {
            RefreshAudioCache();
            bool currentMute = false;
            string resolvedTarget = target;
            lock (_lock)
            {
                if (string.IsNullOrEmpty(resolvedTarget) || resolvedTarget == "active")
                {
                    resolvedTarget = ResolvePreferredAudioTargetLocked();
                }
                var ep = _cachedAudio.FirstOrDefault(a => a.id == resolvedTarget)
                         ?? _cachedAudio.FirstOrDefault(a => a.isTX16T)
                         ?? _cachedAudio.FirstOrDefault(a => a.isDefault);
                if (ep != null) currentMute = ep.muted;
            }
            return SetAudioVolume(resolvedTarget, null, !currentMute);
        }

        private static string GetAudioDeviceFriendlyName(IMMDevice dev)
        {
            IPropertyStore store = null;
            try
            {
                if (dev.OpenPropertyStore(0, out store) == 0 && store != null)
                {
                    var pk = new PROPERTYKEY
                    {
                        fmtid = new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"),
                        pid = 14
                    };
                    PROPVARIANT pv;
                    if (store.GetValue(ref pk, out pv) == 0 && pv.vt == 31 && pv.p != IntPtr.Zero)
                    {
                        return Marshal.PtrToStringUni(pv.p);
                    }
                }
            }
            catch
            {
            }
            finally
            {
                SafeReleaseCom(store);
            }
            return "Audio Output";
        }
        #endregion

        public void UpdateSettings(
            bool? autoStart,
            bool? hotkeysEnabled,
            bool? allowLan,
            bool? darkTheme = null,
            bool? windowPinned = null,
            int? idleSleepMinutes = null,
            bool? sleepOnLock = null,
            bool? idleSkipFullscreen = null)
        {
            lock (_lock)
            {
                if (autoStart.HasValue) AppConfig.SetAutoStart(autoStart.Value, _exePath);
                if (hotkeysEnabled.HasValue) _config.hotkeysEnabled = hotkeysEnabled.Value;
                if (allowLan.HasValue) _config.allowLan = allowLan.Value;
                if (darkTheme.HasValue) _config.darkTheme = darkTheme.Value;
                if (windowPinned.HasValue) _config.windowPinned = windowPinned.Value;
                if (idleSleepMinutes.HasValue)
                {
                    _config.idleSleepMinutes = Clamp(idleSleepMinutes.Value, 0, 240);
                    _lastTriggeredInputTick = 0;
                }
                if (sleepOnLock.HasValue) _config.sleepOnLock = sleepOnLock.Value;
                if (idleSkipFullscreen.HasValue) _config.idleSkipFullscreen = idleSkipFullscreen.Value;
                _config.Save();
            }
            NotifyStateChanged();
        }

        public SystemStateSnapshot GetSnapshot(bool refreshAudioIfStale = true)
        {
            if (refreshAudioIfStale && (DateTime.UtcNow - _lastAudioRefresh).TotalSeconds > 2.0)
            {
                RefreshAudioCache();
            }

            lock (_lock)
            {
                var monList = _monitors.Select(m => m.Snapshot.Clone()).ToList();
                var active = monList.FirstOrDefault(m => m.id == _activeMonitorId) ?? monList.FirstOrDefault();
                var audioList = _cachedAudio.ToList();
                var defAudio = audioList.FirstOrDefault(a => a.isDefault) ?? audioList.FirstOrDefault();
                var txAudio = audioList.FirstOrDefault(a => a.isTX16T) ?? defAudio;
                string prefAudioId = ResolvePreferredAudioTargetLocked();
                var actAudio = audioList.FirstOrDefault(a => a.id == prefAudioId) ?? txAudio ?? defAudio;

                return new SystemStateSnapshot
                {
                    monitors = monList,
                    activeMonitorId = _activeMonitorId,
                    activeMonitor = active,
                    activeAudio = actAudio,
                    tx16tAudio = txAudio,
                    defaultAudio = defAudio,
                    audioEndpoints = audioList,
                    presets = _config.presets.ToList(),
                    activePresetId = _config.activePresetId,
                    softwareDimmer = _softwareDimmer,
                    warmFilter = _warmFilter,
                    gpuColorTempK = _gpuColorTempK,
                    gpuGamma = _gpuGamma,
                    autoStart = AppConfig.IsAutoStartEnabled(),
                    hotkeysEnabled = _config.hotkeysEnabled,
                    allowLan = _config.allowLan,
                    darkTheme = _config.darkTheme,
                    windowPinned = _config.windowPinned,
                    idleSleepMinutes = _config.idleSleepMinutes,
                    sleepOnLock = _config.sleepOnLock,
                    idleSkipFullscreen = _config.idleSkipFullscreen,
                    touchSupported = _touchSupported,
                    touchEnabled = _touchEnabled,
                    touchDeviceId = _touchDeviceId,
                    touchDeviceName = _touchDeviceName,
                    webPort = _actualWebPort,
                    localWebUrl = "http://127.0.0.1:" + _actualWebPort,
                    webUrls = _webUrls.ToList(),
                    timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                };
            }
        }

        private static string ReadDeviceStringProperty(IntPtr devInfoSet, ref SP_DEVINFO_DATA devInfoData, uint property)
        {
            uint regType, requiredSize;
            byte[] buffer = new byte[1024];
            if (!SetupDiGetDeviceRegistryProperty(devInfoSet, ref devInfoData, property, out regType, buffer, (uint)buffer.Length, out requiredSize))
            {
                if (requiredSize > 0 && requiredSize <= 65536)
                {
                    buffer = new byte[requiredSize];
                    if (!SetupDiGetDeviceRegistryProperty(devInfoSet, ref devInfoData, property, out regType, buffer, (uint)buffer.Length, out requiredSize))
                    {
                        return "";
                    }
                }
                else
                {
                    return "";
                }
            }
            if (requiredSize == 0) return "";
            int len = (int)Math.Min(requiredSize, (uint)buffer.Length);
            return Encoding.Unicode.GetString(buffer, 0, len).TrimEnd('\0');
        }

        public void RefreshTouchState()
        {
            bool found = false;
            bool bestEnabled = false;
            string bestId = "";
            string bestName = "";
            int bestPriority = -1;

            Guid hidGuid = GUID_DEVCLASS_HIDCLASS;
            IntPtr devInfoSet = SetupDiGetClassDevs(ref hidGuid, null, IntPtr.Zero, DIGCF_PRESENT);
            if (devInfoSet != IntPtr.Zero && devInfoSet != new IntPtr(-1))
            {
                try
                {
                    uint index = 0;
                    var devData = new SP_DEVINFO_DATA();
                    devData.cbSize = Marshal.SizeOf(typeof(SP_DEVINFO_DATA));

                    while (SetupDiEnumDeviceInfo(devInfoSet, index++, ref devData))
                    {
                        string hwIdsRaw = ReadDeviceStringProperty(devInfoSet, ref devData, SPDRP_HARDWAREID);
                        if (string.IsNullOrEmpty(hwIdsRaw) || hwIdsRaw.IndexOf("UP:000D_U:0004", StringComparison.OrdinalIgnoreCase) < 0)
                        {
                            continue;
                        }

                        var idSb = new StringBuilder(512);
                        int reqChars;
                        if (!SetupDiGetDeviceInstanceId(devInfoSet, ref devData, idSb, idSb.Capacity, out reqChars))
                        {
                            continue;
                        }

                        string instanceId = idSb.ToString();
                        string friendly = ReadDeviceStringProperty(devInfoSet, ref devData, SPDRP_FRIENDLYNAME).Replace("\0", " ").Trim();
                        string desc = ReadDeviceStringProperty(devInfoSet, ref devData, SPDRP_DEVICEDESC).Replace("\0", " ").Trim();
                        string name = !string.IsNullOrEmpty(friendly) ? friendly : (!string.IsNullOrEmpty(desc) ? desc : "HID Touch Screen");

                        uint status, problem;
                        bool enabled = true;
                        if (CM_Get_DevNode_Status(out status, out problem, devData.DevInst, 0) == 0)
                        {
                            enabled = !((status & DN_HAS_PROBLEM) != 0 && problem == CM_PROB_DISABLED);
                        }

                        int priority = 1;
                        if (instanceId.IndexOf("VID_0457", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            priority = 3;
                        }
                        else if (instanceId.StartsWith(@"HID\VID_", StringComparison.OrdinalIgnoreCase))
                        {
                            priority = 2;
                        }

                        if (priority > bestPriority)
                        {
                            found = true;
                            bestPriority = priority;
                            bestId = instanceId;
                            bestName = name;
                            bestEnabled = enabled;
                        }
                    }
                }
                finally
                {
                    SetupDiDestroyDeviceInfoList(devInfoSet);
                }
            }

            lock (_lock)
            {
                _touchSupported = found;
                _touchEnabled = bestEnabled;
                _touchDeviceId = bestId;
                _touchDeviceName = bestName;
            }
        }

        private static bool IsRunningAsAdministrator()
        {
            try
            {
                using (var identity = WindowsIdentity.GetCurrent())
                {
                    var principal = new WindowsPrincipal(identity);
                    return principal.IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch
            {
                return false;
            }
        }

        public bool SetTouchEnabled(bool enabled, out string message)
        {
            RefreshTouchState();

            bool supported, curEnabled;
            string deviceId;
            lock (_lock)
            {
                supported = _touchSupported;
                curEnabled = _touchEnabled;
                deviceId = _touchDeviceId;
            }

            if (!supported || string.IsNullOrEmpty(deviceId))
            {
                message = "未检测到可控制的触控屏 HID 设备";
                return false;
            }

            if (curEnabled == enabled)
            {
                message = enabled ? "屏幕触控已处于开启状态" : "屏幕触控已处于关闭状态";
                return true;
            }

            bool isAdmin = IsRunningAsAdministrator();
            string args = (enabled ? "/enable-device" : "/disable-device") + " \"" + deviceId + "\"";

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "pnputil.exe",
                    Arguments = args,
                    WindowStyle = ProcessWindowStyle.Hidden
                };

                if (isAdmin)
                {
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow = true;
                }
                else
                {
                    psi.UseShellExecute = true;
                    psi.Verb = "runas";
                }

                using (var proc = Process.Start(psi))
                {
                    if (proc != null)
                    {
                        proc.WaitForExit(10000);
                    }
                }
            }
            catch (Win32Exception ex)
            {
                if (ex.NativeErrorCode == 1223)
                {
                    message = "已取消管理员授权，触控状态未变更";
                    return false;
                }
                message = "切换触控失败: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                message = "切换触控失败: " + ex.Message;
                return false;
            }

            Thread.Sleep(250);
            RefreshTouchState();
            NotifyStateChanged();

            bool finalEnabled;
            lock (_lock)
            {
                finalEnabled = _touchEnabled;
            }

            if (finalEnabled == enabled)
            {
                message = enabled ? "已开启屏幕触控" : "已关闭屏幕触控 (防误触)";
                return true;
            }

            message = "触控状态切换未生效，请确认已允许管理员权限";
            return false;
        }

        private void NotifyStateChanged()
        {
            var handler = StateChanged;
            if (handler != null)
            {
                var snap = GetSnapshot(false);
                try { handler(snap); } catch { }
            }
        }

        private static int GetCachedVcpValue(MonitorSnapshot s, byte code)
        {
            switch (code)
            {
                case VCP_BRIGHTNESS: return s.brightness;
                case VCP_CONTRAST: return s.contrast;
                case VCP_SPEAKER_VOLUME: return s.speakerVolume;
                case VCP_SHARPNESS: return s.sharpness;
                case VCP_COLOR_PRESET: return s.colorPreset;
                case VCP_RED_GAIN: return s.redGain;
                case VCP_GREEN_GAIN: return s.greenGain;
                case VCP_BLUE_GAIN: return s.blueGain;
                case VCP_RED_BLACK: return s.redBlackLevel;
                case VCP_GREEN_BLACK: return s.greenBlackLevel;
                case VCP_BLUE_BLACK: return s.blueBlackLevel;
                case VCP_INPUT_SOURCE: return s.inputSource;
                case VCP_OSD_LOCK: return s.osdLock;
                case VCP_POWER_MODE: return s.powerMode;
                default: return 0;
            }
        }

        private static int ClampVcpValue(MonitorSnapshot s, byte code, int value)
        {
            switch (code)
            {
                case VCP_BRIGHTNESS: return Clamp(value, 0, s.brightnessMax);
                case VCP_CONTRAST: return Clamp(value, 0, s.contrastMax);
                case VCP_SPEAKER_VOLUME: return Clamp(value, 0, s.speakerVolumeMax);
                case VCP_SHARPNESS: return Clamp(value, 0, s.sharpnessMax);
                case VCP_RED_GAIN:
                case VCP_GREEN_GAIN:
                case VCP_BLUE_GAIN:
                case VCP_RED_BLACK:
                case VCP_GREEN_BLACK:
                case VCP_BLUE_BLACK:
                    return Clamp(value, 0, 100);
                default:
                    return Clamp(value, 0, 255);
            }
        }

        private static void ApplyOptimisticVcpUpdate(MonitorSnapshot s, byte code, int value)
        {
            switch (code)
            {
                case VCP_BRIGHTNESS: s.brightness = value; break;
                case VCP_CONTRAST: s.contrast = value; break;
                case VCP_SPEAKER_VOLUME: s.speakerVolume = value; break;
                case VCP_SHARPNESS: s.sharpness = value; break;
                case VCP_COLOR_PRESET: s.colorPreset = value; break;
                case VCP_RED_GAIN: s.redGain = value; break;
                case VCP_GREEN_GAIN: s.greenGain = value; break;
                case VCP_BLUE_GAIN: s.blueGain = value; break;
                case VCP_RED_BLACK: s.redBlackLevel = value; break;
                case VCP_GREEN_BLACK: s.greenBlackLevel = value; break;
                case VCP_BLUE_BLACK: s.blueBlackLevel = value; break;
                case VCP_INPUT_SOURCE: s.inputSource = value; break;
                case VCP_OSD_LOCK: s.osdLock = value; break;
                case VCP_POWER_MODE: s.powerMode = value; break;
            }
        }

        private static int Clamp(int v, int min, int max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        private void ReleaseMonitorsLocked()
        {
            foreach (var m in _monitors)
            {
                if (m.PhysicalHandle != IntPtr.Zero)
                {
                    var arr = new PHYSICAL_MONITOR[]
                    {
                        new PHYSICAL_MONITOR { hPhysicalMonitor = m.PhysicalHandle, szPhysicalMonitorDescription = "" }
                    };
                    try { DestroyPhysicalMonitors(1, arr); } catch { }
                }
            }
            _monitors.Clear();
        }

        private static uint GetLastInputTick()
        {
            var lii = new LASTINPUTINFO();
            lii.cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO));
            return GetLastInputInfo(ref lii) ? lii.dwTime : 0u;
        }

        private void SendDisplayStandbyNow()
        {
            // Use standard Win32 DPMS monitor off only; avoid VCP 0xD6=4 on TX16T/RTK
            // which puts the panel into soft power-off and can ignore mouse/keyboard wake.
            _standbyInputTick = GetLastInputTick();
            _displayStandbyActive = true;
            try { PostMessage((IntPtr)0xFFFF, 0x0112, (IntPtr)0xF170, (IntPtr)2); } catch { }
        }

        private void WakeDisplayNow()
        {
            _displayStandbyActive = false;
            try { PostMessage((IntPtr)0xFFFF, 0x0112, (IntPtr)0xF170, (IntPtr)(-1)); } catch { }

            IntPtr handle = IntPtr.Zero;
            lock (_lock)
            {
                var mon = _monitors.FirstOrDefault(m => m.Snapshot.id == _activeMonitorId);
                if (mon != null) handle = mon.PhysicalHandle;
            }
            if (handle != IntPtr.Zero)
            {
                try { SetVCPFeature(handle, VCP_POWER_MODE, 1); } catch { }
            }
        }

        private void OnSessionSwitch(object sender, SessionSwitchEventArgs e)
        {
            if (e.Reason == SessionSwitchReason.SessionLock)
            {
                _isSessionLocked = true;
                bool shouldSleep;
                lock (_lock) { shouldSleep = _config.sleepOnLock; }
                if (shouldSleep)
                {
                    ThreadPool.QueueUserWorkItem(_ =>
                    {
                        Thread.Sleep(5000);
                        bool stillEnabled;
                        lock (_lock) { stillEnabled = _config.sleepOnLock; }
                        if (_isSessionLocked && stillEnabled && !_disposed)
                        {
                            SendDisplayStandbyNow();
                        }
                    });
                }
            }
            else if (e.Reason == SessionSwitchReason.SessionUnlock)
            {
                _isSessionLocked = false;
                _lastTriggeredInputTick = 0;
                if (_displayStandbyActive)
                {
                    WakeDisplayNow();
                }
            }
        }

        private static bool IsForegroundFullscreen()
        {
            try
            {
                IntPtr fg = GetForegroundWindow();
                if (fg == IntPtr.Zero) return false;

                var cls = new StringBuilder(128);
                if (GetClassName(fg, cls, cls.Capacity) > 0)
                {
                    string c = cls.ToString();
                    if (c == "Progman" || c == "WorkerW" || c == "Shell_TrayWnd" || c == "Shell_SecondaryTrayWnd")
                    {
                        return false;
                    }
                }

                RECT wr;
                if (!GetWindowRect(fg, out wr)) return false;
                IntPtr hMon = MonitorFromWindow(fg, 2);
                if (hMon == IntPtr.Zero) return false;

                var mi = new MONITORINFOEX();
                mi.cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
                if (!GetMonitorInfo(hMon, ref mi)) return false;

                int mw = mi.rcMonitor.right - mi.rcMonitor.left;
                int mh = mi.rcMonitor.bottom - mi.rcMonitor.top;
                if (mw < 640 || mh < 480) return false;

                return wr.left <= mi.rcMonitor.left + 2 &&
                       wr.top <= mi.rcMonitor.top + 2 &&
                       wr.right >= mi.rcMonitor.right - 2 &&
                       wr.bottom >= mi.rcMonitor.bottom - 2;
            }
            catch
            {
                return false;
            }
        }

        private void IdleTimerTick(object state)
        {
            if (_disposed) return;

            uint curTick = GetLastInputTick();
            if (_displayStandbyActive && curTick != 0 && curTick != _standbyInputTick)
            {
                WakeDisplayNow();
            }

            int idleMin;
            bool skipFs;
            lock (_lock)
            {
                idleMin = _config.idleSleepMinutes;
                skipFs = _config.idleSkipFullscreen;
            }
            if (idleMin <= 0 || curTick == 0) return;
            if (curTick == _lastTriggeredInputTick) return;

            uint elapsedMs = unchecked((uint)Environment.TickCount - curTick);
            if (elapsedMs >= (uint)idleMin * 60000u)
            {
                if (skipFs && !_isSessionLocked && IsForegroundFullscreen())
                {
                    return;
                }
                _lastTriggeredInputTick = curTick;
                SendDisplayStandbyNow();
            }
        }

        public void Dispose()
        {
            _disposed = true;
            try { SystemEvents.SessionSwitch -= OnSessionSwitch; } catch { }
            try { if (_idleTimer != null) _idleTimer.Dispose(); } catch { }
            _queueSignal.Set();
            lock (_lock)
            {
                ReleaseMonitorsLocked();
            }
        }
    }
}
