using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace ThinkTX16TControl
{
    public static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int dwProcessId);

        private const int ATTACH_PARENT_PROCESS = -1;

        [STAThread]
        public static int Main(string[] args)
        {
            try { SetProcessDPIAware(); } catch { }

            string exePath = Assembly.GetExecutingAssembly().Location;
            var config = AppConfig.Load();

            if (args != null && args.Length > 0 && IsCliCommand(args))
            {
                try { AttachConsole(ATTACH_PARENT_PROCESS); } catch { }
                return RunCliCommand(args, config, exePath);
            }

            bool openWebOnStart = args != null && args.Any(a => string.Equals(a, "--web", StringComparison.OrdinalIgnoreCase));
            bool startMinimized = args != null && args.Any(a => string.Equals(a, "--minimized", StringComparison.OrdinalIgnoreCase));

            bool createdNew;
            using (var mutex = new Mutex(true, @"Local\ThinkTX16TControl_SingletonMutex", out createdNew))
            {
                if (!createdNew)
                {
                    // Already running in tray -> open 127.0.0.1 Web UI directly (bypasses proxies)
                    string url = "http://127.0.0.1:" + config.webPort + "/";
                    try
                    {
                        Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
                    }
                    catch
                    {
                        try { Process.Start("explorer.exe", url); } catch { }
                    }
                    return 0;
                }

                RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;

                var app = new Application
                {
                    ShutdownMode = ShutdownMode.OnExplicitShutdown
                };

                using (var controller = new HardwareController(config, exePath))
                using (var webServer = new EmbeddedWebServer(controller, config))
                {
                    webServer.Start();
                    using (var tray = new TrayAppCoordinator(controller, webServer.Port))
                    {
                        if (openWebOnStart)
                        {
                            tray.OpenWebConsole();
                        }
                        else if (!startMinimized)
                        {
                            tray.ShowInitial();
                        }

                        app.Run();
                    }
                }
            }

            return 0;
        }

        private static bool IsCliCommand(string[] args)
        {
            string first = args[0].ToLowerInvariant();
            return first == "--status" || first == "--brightness" || first == "--contrast" ||
                   first == "--hw-volume" || first == "--sys-volume" || first == "--hz" ||
                   first == "--preset" || first == "--touch" || first == "--help";
        }

        private static int RunCliCommand(string[] args, AppConfig config, string exePath)
        {
            using (var controller = new HardwareController(config, exePath))
            {
                for (int i = 0; i < args.Length; i++)
                {
                    string flag = args[i].ToLowerInvariant();
                    if (flag == "--status")
                    {
                        var snap = controller.GetSnapshot(true);
                        Console.WriteLine(new JavaScriptSerializer().Serialize(snap));
                        return 0;
                    }
                    if (flag == "--brightness" && i + 1 < args.Length)
                    {
                        int v;
                        if (int.TryParse(args[++i], out v))
                        {
                            controller.SetVcp(HardwareController.VCP_BRIGHTNESS, v);
                            Thread.Sleep(150);
                        }
                    }
                    else if (flag == "--contrast" && i + 1 < args.Length)
                    {
                        int v;
                        if (int.TryParse(args[++i], out v))
                        {
                            controller.SetVcp(HardwareController.VCP_CONTRAST, v);
                            Thread.Sleep(150);
                        }
                    }
                    else if (flag == "--hw-volume" && i + 1 < args.Length)
                    {
                        int v;
                        if (int.TryParse(args[++i], out v))
                        {
                            controller.SetVcp(HardwareController.VCP_SPEAKER_VOLUME, v);
                            Thread.Sleep(150);
                        }
                    }
                    else if (flag == "--sys-volume" && i + 1 < args.Length)
                    {
                        int v;
                        if (int.TryParse(args[++i], out v))
                        {
                            controller.SetAudioVolume("active", v, null);
                        }
                    }
                    else if (flag == "--hz" && i + 1 < args.Length)
                    {
                        int hz;
                        if (int.TryParse(args[++i], out hz))
                        {
                            string msg;
                            controller.ApplyDisplayMode(null, null, hz, null, out msg);
                        }
                    }
                    else if (flag == "--preset" && i + 1 < args.Length)
                    {
                        controller.ApplyPreset(args[++i]);
                        Thread.Sleep(300);
                    }
                    else if (flag == "--touch" && i + 1 < args.Length)
                    {
                        string val = args[++i].ToLowerInvariant();
                        string msg = null;
                        if (val == "on" || val == "enable" || val == "1" || val == "true")
                        {
                            controller.SetTouchEnabled(true, out msg);
                        }
                        else if (val == "off" || val == "disable" || val == "0" || val == "false")
                        {
                            controller.SetTouchEnabled(false, out msg);
                        }
                        else if (val == "toggle")
                        {
                            controller.SetTouchEnabled(!controller.GetSnapshot(false).touchEnabled, out msg);
                        }
                        if (!string.IsNullOrEmpty(msg))
                        {
                            Console.WriteLine(msg);
                        }
                    }
                }
            }
            return 0;
        }
    }
}
