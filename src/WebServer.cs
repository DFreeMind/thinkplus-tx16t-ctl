using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace ThinkTX16TControl
{
    public class EmbeddedWebServer : IDisposable
    {
        private readonly HardwareController _controller;
        private readonly AppConfig _config;
        private TcpListener _listener;
        private Thread _acceptThread;
        private Timer _heartbeatTimer;
        private volatile bool _running;

        private readonly object _sseLock = new object();
        private readonly List<StreamWriter> _sseClients = new List<StreamWriter>();

        public int Port { get; private set; }
        public List<string> AccessUrls { get; private set; }

        public EmbeddedWebServer(HardwareController controller, AppConfig config)
        {
            _controller = controller;
            _config = config;
            AccessUrls = new List<string>();
            _controller.StateChanged += BroadcastStateToSse;
        }

        public void Start()
        {
            int basePort = _config.webPort > 0 ? _config.webPort : 16160;

            for (int offset = 0; offset < 16; offset++)
            {
                int candidate = basePort + offset;
                if (TryBindDualStackOrIPv4(candidate, _config.allowLan, out _listener))
                {
                    Port = candidate;
                    break;
                }
            }

            if (_listener == null)
            {
                _listener = new TcpListener(IPAddress.Loopback, 0);
                _listener.Start();
                Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
            }

            AccessUrls = DiscoverUrls(Port, _config.allowLan);
            _controller.SetWebServerInfo(Port, AccessUrls);

            _running = true;
            _acceptThread = new Thread(AcceptLoop)
            {
                IsBackground = true,
                Name = "ThinkTX16T-WebServer"
            };
            _acceptThread.Start();

            _heartbeatTimer = new Timer(_ => SendSseHeartbeat(), null, 15000, 15000);
        }

        private static bool TryBindDualStackOrIPv4(int port, bool allowLan, out TcpListener listener)
        {
            listener = null;
            // First try Dual-Mode IPv6 socket so both [::1] (localhost) and 127.0.0.1 / 0.0.0.0 work seamlessly
            if (Socket.OSSupportsIPv6)
            {
                try
                {
                    IPAddress addr = allowLan ? IPAddress.IPv6Any : IPAddress.IPv6Loopback;
                    var dual = new TcpListener(addr, port);
                    dual.Server.DualMode = allowLan; // DualMode on IPv6Any accepts both IPv4 and IPv6
                    if (!allowLan)
                    {
                        // Loopback-only: prefer DualMode on IPv6Any isn't loopback-restricted, so fall through to IPv4 if needed
                        dual = null;
                    }
                    else
                    {
                        dual.Start();
                        listener = dual;
                        return true;
                    }
                }
                catch
                {
                }
            }

            try
            {
                var v4 = new TcpListener(allowLan ? IPAddress.Any : IPAddress.Loopback, port);
                v4.Start();
                listener = v4;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static List<string> DiscoverUrls(int port, bool includeLan)
        {
            var urls = new List<string> { "http://127.0.0.1:" + port };
            if (!includeLan) return urls;

            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    string desc = (ni.Description ?? "") + " " + (ni.Name ?? "");
                    if (desc.IndexOf("Virtual", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("VMware", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("WSL", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("Tun", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        desc.IndexOf("Tap", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        continue;
                    }

                    foreach (var ua in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ua.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ua.Address))
                        {
                            string ipStr = ua.Address.ToString();
                            if (ipStr.StartsWith("169.254.") || ipStr.StartsWith("198.18.")) continue;
                            string u = "http://" + ipStr + ":" + port;
                            if (!urls.Contains(u)) urls.Add(u);
                        }
                    }
                }
            }
            catch
            {
            }
            return urls;
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                try
                {
                    TcpClient client = _listener.AcceptTcpClient();
                    ThreadPool.QueueUserWorkItem(_ => HandleClient(client));
                }
                catch
                {
                    if (!_running) break;
                }
            }
        }

        private void HandleClient(TcpClient client)
        {
            bool keepOpenForSse = false;
            try
            {
                client.NoDelay = true;
                client.ReceiveTimeout = 10000;
                client.SendTimeout = 10000;
                NetworkStream stream = client.GetStream();

                string method, rawPath;
                Dictionary<string, string> headers;
                string body;
                if (!TryReadHttpRequest(stream, out method, out rawPath, out headers, out body))
                {
                    return;
                }

                string path = rawPath;
                int qIdx = path.IndexOf('?');
                if (qIdx >= 0) path = path.Substring(0, qIdx);

                if (method == "OPTIONS" || path == "/favicon.ico")
                {
                    WriteHttpResponse(stream, 204, "No Content", "text/plain", new byte[0]);
                    return;
                }

                if (method == "GET" && (path == "/" || path == "/index.html"))
                {
                    byte[] htmlBytes = LoadWebUiBytes();
                    WriteHttpResponse(stream, 200, "OK", "text/html; charset=utf-8", htmlBytes);
                    return;
                }

                if (method == "GET" && path == "/api/events")
                {
                    keepOpenForSse = true;
                    client.SendTimeout = 0;
                    client.ReceiveTimeout = 0;
                    StartSseStream(stream);
                    return;
                }

                if (method == "GET" && path == "/api/state")
                {
                    var snap = _controller.GetSnapshot(true);
                    WriteJsonResponse(stream, 200, snap);
                    return;
                }

                if (method == "POST")
                {
                    var serializer = new JavaScriptSerializer();
                    var payload = string.IsNullOrWhiteSpace(body)
                        ? new Dictionary<string, object>()
                        : serializer.Deserialize<Dictionary<string, object>>(body);

                    if (path == "/api/vcp")
                    {
                        int code = GetInt(payload, "code", -1);
                        int val = GetInt(payload, "value", -1);
                        string monId = GetStr(payload, "monitorId");
                        if (code >= 0 && code <= 255 && val >= 0)
                        {
                            _controller.SetVcp((byte)code, val, monId);
                            WriteJsonResponse(stream, 200, new { ok = true, state = _controller.GetSnapshot(false) });
                        }
                        else
                        {
                            WriteJsonResponse(stream, 400, new { ok = false, error = "Invalid VCP parameters" });
                        }
                        return;
                    }

                    if (path == "/api/display")
                    {
                        string msg;
                        bool ok;
                        if (payload.ContainsKey("dpiScale") && payload["dpiScale"] != null)
                        {
                            int dpi = GetInt(payload, "dpiScale", 150);
                            ok = _controller.SetDpiScale(dpi, out msg);
                        }
                        else
                        {
                            int? w = payload.ContainsKey("width") && payload["width"] != null ? (int?)GetInt(payload, "width", 0) : null;
                            int? h = payload.ContainsKey("height") && payload["height"] != null ? (int?)GetInt(payload, "height", 0) : null;
                            int? hz = payload.ContainsKey("refreshRate") && payload["refreshRate"] != null ? (int?)GetInt(payload, "refreshRate", 0) : null;
                            int? orient = payload.ContainsKey("orientation") && payload["orientation"] != null ? (int?)GetInt(payload, "orientation", 0) : null;
                            ok = _controller.ApplyDisplayMode(w, h, hz, orient, out msg);
                        }
                        WriteJsonResponse(stream, 200, new { ok = ok, message = msg, state = _controller.GetSnapshot(false) });
                        return;
                    }

                    if (path == "/api/overlay")
                    {
                        int? dim = payload.ContainsKey("dimmer") && payload["dimmer"] != null ? (int?)GetInt(payload, "dimmer", 0) : null;
                        int? warm = payload.ContainsKey("warm") && payload["warm"] != null ? (int?)GetInt(payload, "warm", 0) : null;
                        _controller.SetSoftwareOverlay(dim, warm);
                        WriteJsonResponse(stream, 200, new { ok = true, state = _controller.GetSnapshot(false) });
                        return;
                    }

                    if (path == "/api/gamma")
                    {
                        bool reset = GetBool(payload, "reset", false);
                        int? k = payload.ContainsKey("colorTempK") && payload["colorTempK"] != null ? (int?)GetInt(payload, "colorTempK", 6500) : null;
                        int? g = payload.ContainsKey("gamma") && payload["gamma"] != null ? (int?)GetInt(payload, "gamma", 100) : null;
                        bool ok = _controller.SetGpuColorLut(k, g, reset);
                        WriteJsonResponse(stream, 200, new { ok = ok, state = _controller.GetSnapshot(false) });
                        return;
                    }

                    if (path == "/api/audio")
                    {
                        string selectDev = GetStr(payload, "selectDevice");
                        if (!string.IsNullOrEmpty(selectDev))
                        {
                            _controller.SelectAudioDevice(selectDev);
                        }
                        else
                        {
                            string target = GetStr(payload, "target") ?? "active";
                            int? vol = payload.ContainsKey("volume") && payload["volume"] != null ? (int?)GetInt(payload, "volume", 50) : null;
                            bool? mute = payload.ContainsKey("mute") && payload["mute"] != null ? (bool?)GetBool(payload, "mute", false) : null;
                            if (GetBool(payload, "toggleMute", false))
                            {
                                _controller.ToggleMute(target);
                            }
                            else if (vol.HasValue || mute.HasValue)
                            {
                                _controller.SetAudioVolume(target, vol, mute);
                            }
                        }
                        WriteJsonResponse(stream, 200, new { ok = true, state = _controller.GetSnapshot(false) });
                        return;
                    }

                    if (path == "/api/preset")
                    {
                        string action = GetStr(payload, "action") ?? "apply";
                        if (action == "save")
                        {
                            string name = GetStr(payload, "name");
                            string sub = GetStr(payload, "subtitle");
                            var created = _controller.SaveCurrentAsPreset(name, sub);
                            WriteJsonResponse(stream, 200, new { ok = created != null, preset = created, state = _controller.GetSnapshot(false) });
                        }
                        else if (action == "delete")
                        {
                            string id = GetStr(payload, "id");
                            bool ok = _controller.DeleteCustomPreset(id);
                            WriteJsonResponse(stream, 200, new { ok = ok, state = _controller.GetSnapshot(false) });
                        }
                        else
                        {
                            string id = GetStr(payload, "id");
                            bool ok = _controller.ApplyPreset(id);
                            WriteJsonResponse(stream, 200, new { ok = ok, state = _controller.GetSnapshot(false) });
                        }
                        return;
                    }

                    if (path == "/api/action")
                    {
                        string type = GetStr(payload, "type");
                        string value = GetStr(payload, "value");
                        if (type == "refresh")
                        {
                            _controller.RefreshAll();
                        }
                        else if (type == "select_monitor" && !string.IsNullOrEmpty(value))
                        {
                            _controller.SelectMonitor(value);
                        }
                        else
                        {
                            _controller.TriggerMonitorAction(type);
                        }
                        WriteJsonResponse(stream, 200, new { ok = true, state = _controller.GetSnapshot(false) });
                        return;
                    }

                    if (path == "/api/settings")
                    {
                        bool? autoStart = payload.ContainsKey("autoStart") ? (bool?)GetBool(payload, "autoStart", false) : null;
                        bool? hotkeys = payload.ContainsKey("hotkeysEnabled") ? (bool?)GetBool(payload, "hotkeysEnabled", true) : null;
                        bool? lan = payload.ContainsKey("allowLan") ? (bool?)GetBool(payload, "allowLan", true) : null;
                        bool? dark = payload.ContainsKey("darkTheme") ? (bool?)GetBool(payload, "darkTheme", false) : null;
                        bool? pinned = payload.ContainsKey("windowPinned") ? (bool?)GetBool(payload, "windowPinned", false) : null;
                        int? idleSleep = payload.ContainsKey("idleSleepMinutes") && payload["idleSleepMinutes"] != null ? (int?)GetInt(payload, "idleSleepMinutes", 0) : null;
                        bool? sleepLock = payload.ContainsKey("sleepOnLock") ? (bool?)GetBool(payload, "sleepOnLock", true) : null;
                        bool? skipFs = payload.ContainsKey("idleSkipFullscreen") ? (bool?)GetBool(payload, "idleSkipFullscreen", true) : null;
                        _controller.UpdateSettings(autoStart, hotkeys, lan, dark, pinned, idleSleep, sleepLock, skipFs);
                        WriteJsonResponse(stream, 200, new { ok = true, state = _controller.GetSnapshot(false) });
                        return;
                    }

                    if (path == "/api/touch")
                    {
                        bool toggle = GetBool(payload, "toggle", false);
                        bool target = toggle
                            ? !_controller.GetSnapshot(false).touchEnabled
                            : GetBool(payload, "enabled", true);
                        string msg;
                        bool ok = _controller.SetTouchEnabled(target, out msg);
                        WriteJsonResponse(stream, 200, new { ok = ok, message = msg, state = _controller.GetSnapshot(false) });
                        return;
                    }
                }

                WriteJsonResponse(stream, 404, new { ok = false, error = "Not Found" });
            }
            catch
            {
            }
            finally
            {
                if (!keepOpenForSse)
                {
                    try { client.Client.Shutdown(SocketShutdown.Send); } catch { }
                    try { client.Close(); } catch { }
                }
            }
        }

        private void StartSseStream(NetworkStream stream)
        {
            var writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
            writer.Write("HTTP/1.1 200 OK\r\n");
            writer.Write("Content-Type: text/event-stream; charset=utf-8\r\n");
            writer.Write("Cache-Control: no-cache\r\n");
            writer.Write("Connection: keep-alive\r\n");
            writer.Write("Access-Control-Allow-Origin: *\r\n\r\n");

            var serializer = new JavaScriptSerializer();
            string initJson = serializer.Serialize(_controller.GetSnapshot(false));
            writer.Write("data: " + initJson + "\n\n");
            writer.Flush();

            lock (_sseLock)
            {
                _sseClients.Add(writer);
            }
        }

        private void BroadcastStateToSse(SystemStateSnapshot snap)
        {
            string payload;
            try
            {
                payload = "data: " + new JavaScriptSerializer().Serialize(snap) + "\n\n";
            }
            catch
            {
                return;
            }
            WriteToAllSseClients(payload);
        }

        private void SendSseHeartbeat()
        {
            WriteToAllSseClients(": ping\n\n");
        }

        private void WriteToAllSseClients(string rawMessage)
        {
            lock (_sseLock)
            {
                if (_sseClients.Count == 0) return;
                for (int i = _sseClients.Count - 1; i >= 0; i--)
                {
                    try
                    {
                        _sseClients[i].Write(rawMessage);
                        _sseClients[i].Flush();
                    }
                    catch
                    {
                        try { _sseClients[i].Dispose(); } catch { }
                        _sseClients.RemoveAt(i);
                    }
                }
            }
        }

        private static bool TryReadHttpRequest(NetworkStream stream, out string method, out string path, out Dictionary<string, string> headers, out string body)
        {
            method = "";
            path = "/";
            headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            body = "";

            var headerBuf = new List<byte>(2048);
            int matched = 0;
            byte[] seq = new byte[] { 13, 10, 13, 10 };

            while (headerBuf.Count < 32768)
            {
                int b = stream.ReadByte();
                if (b < 0) return false;
                headerBuf.Add((byte)b);
                if (b == seq[matched])
                {
                    matched++;
                    if (matched == 4) break;
                }
                else
                {
                    matched = (b == seq[0]) ? 1 : 0;
                }
            }

            string headerText = Encoding.ASCII.GetString(headerBuf.ToArray());
            string[] lines = headerText.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length == 0) return false;

            string[] reqParts = lines[0].Split(' ');
            if (reqParts.Length < 2) return false;
            method = reqParts[0].ToUpperInvariant();
            path = reqParts[1];

            for (int i = 1; i < lines.Length; i++)
            {
                int colon = lines[i].IndexOf(':');
                if (colon > 0)
                {
                    string k = lines[i].Substring(0, colon).Trim();
                    string v = lines[i].Substring(colon + 1).Trim();
                    headers[k] = v;
                }
            }

            int contentLength = 0;
            if (headers.ContainsKey("Content-Length"))
            {
                int.TryParse(headers["Content-Length"], out contentLength);
            }

            if (contentLength > 0 && contentLength < 1048576)
            {
                byte[] bodyBytes = new byte[contentLength];
                int offset = 0;
                while (offset < contentLength)
                {
                    int n = stream.Read(bodyBytes, offset, contentLength - offset);
                    if (n <= 0) break;
                    offset += n;
                }
                body = Encoding.UTF8.GetString(bodyBytes, 0, offset);
            }

            return true;
        }

        private static void WriteJsonResponse(NetworkStream stream, int status, object data)
        {
            string json = new JavaScriptSerializer().Serialize(data);
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            WriteHttpResponse(stream, status, status == 200 ? "OK" : "Error", "application/json; charset=utf-8", bytes);
        }

        private static void WriteHttpResponse(NetworkStream stream, int status, string statusText, string contentType, byte[] body)
        {
            var sb = new StringBuilder();
            sb.AppendFormat("HTTP/1.1 {0} {1}\r\n", status, statusText);
            sb.AppendFormat("Content-Type: {0}\r\n", contentType);
            sb.AppendFormat("Content-Length: {0}\r\n", body.Length);
            sb.Append("Cache-Control: no-store\r\n");
            sb.Append("Access-Control-Allow-Origin: *\r\n");
            sb.Append("Access-Control-Allow-Methods: GET, POST, OPTIONS\r\n");
            sb.Append("Access-Control-Allow-Headers: Content-Type\r\n");
            sb.Append("Connection: close\r\n\r\n");

            byte[] headerBytes = Encoding.ASCII.GetBytes(sb.ToString());
            stream.Write(headerBytes, 0, headerBytes.Length);
            if (body.Length > 0)
            {
                stream.Write(body, 0, body.Length);
            }
            stream.Flush();
        }

        private static byte[] LoadWebUiBytes()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string localFile = Path.Combine(baseDir, "web", "index.html");
                if (File.Exists(localFile))
                {
                    return File.ReadAllBytes(localFile);
                }

                using (Stream res = Assembly.GetExecutingAssembly().GetManifestResourceStream("ThinkTX16T.WebUI.html"))
                {
                    if (res != null)
                    {
                        using (var ms = new MemoryStream())
                        {
                            res.CopyTo(ms);
                            return ms.ToArray();
                        }
                    }
                }
            }
            catch
            {
            }
            return Encoding.UTF8.GetBytes("<h1>ThinkTX16T Web UI Resource Missing</h1>");
        }

        private static string GetStr(Dictionary<string, object> d, string key)
        {
            if (d != null && d.ContainsKey(key) && d[key] != null) return d[key].ToString();
            return null;
        }

        private static int GetInt(Dictionary<string, object> d, string key, int fallback)
        {
            if (d != null && d.ContainsKey(key) && d[key] != null)
            {
                int v;
                if (int.TryParse(d[key].ToString(), out v)) return v;
            }
            return fallback;
        }

        private static bool GetBool(Dictionary<string, object> d, string key, bool fallback)
        {
            if (d != null && d.ContainsKey(key) && d[key] != null)
            {
                bool v;
                if (bool.TryParse(d[key].ToString(), out v)) return v;
            }
            return fallback;
        }

        public void Dispose()
        {
            _running = false;
            _controller.StateChanged -= BroadcastStateToSse;
            if (_heartbeatTimer != null)
            {
                _heartbeatTimer.Dispose();
                _heartbeatTimer = null;
            }
            if (_listener != null)
            {
                try { _listener.Stop(); } catch { }
            }
            lock (_sseLock)
            {
                foreach (var w in _sseClients)
                {
                    try { w.Dispose(); } catch { }
                }
                _sseClients.Clear();
            }
        }
    }
}
