using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace ThinkTX16TControl
{
    public class ScenePreset
    {
        public string id { get; set; }
        public string name { get; set; }
        public string subtitle { get; set; }
        public int brightness { get; set; }
        public int contrast { get; set; }
        public int sharpness { get; set; }
        public int colorPreset { get; set; }
        public int redGain { get; set; }
        public int greenGain { get; set; }
        public int blueGain { get; set; }
        public bool builtIn { get; set; }
    }

    public class AppConfig
    {
        public int webPort { get; set; }
        public bool allowLan { get; set; }
        public bool hotkeysEnabled { get; set; }
        public bool darkTheme { get; set; }
        public bool windowPinned { get; set; }
        public int idleSleepMinutes { get; set; }
        public bool sleepOnLock { get; set; }
        public bool idleSkipFullscreen { get; set; }
        public string preferredMonitorId { get; set; }
        public string preferredAudioId { get; set; }
        public string activePresetId { get; set; }
        public List<ScenePreset> presets { get; set; }

        private static readonly string ConfigDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ThinkTX16TControl"
        );
        private static readonly string ConfigPath = Path.Combine(ConfigDir, "config.json");
        private const string RunRegistryKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AppRegistryName = "ThinkTX16TControl";

        public AppConfig()
        {
            webPort = 16160;
            allowLan = true;
            hotkeysEnabled = true;
            darkTheme = false; // Default to clean, crisp modern Studio Light theme; 1-click toggleable
            windowPinned = false;
            idleSleepMinutes = 0;
            sleepOnLock = true;
            idleSkipFullscreen = true;
            preferredMonitorId = "";
            preferredAudioId = "";
            activePresetId = "";
            presets = CreateDefaultPresets();
        }

        public static List<ScenePreset> CreateDefaultPresets()
        {
            return new List<ScenePreset>
            {
                new ScenePreset
                {
                    id = "office",
                    name = "标准办公",
                    subtitle = "6500K · 亮度 45%",
                    brightness = 45,
                    contrast = 50,
                    sharpness = 2,
                    colorPreset = 5,
                    redGain = 50,
                    greenGain = 50,
                    blueGain = 50,
                    builtIn = true
                },
                new ScenePreset
                {
                    id = "eyecare",
                    name = "夜间护眼",
                    subtitle = "5000K 暖光 · 亮度 22%",
                    brightness = 22,
                    contrast = 45,
                    sharpness = 2,
                    colorPreset = 4,
                    redGain = 50,
                    greenGain = 48,
                    blueGain = 40,
                    builtIn = true
                },
                new ScenePreset
                {
                    id = "cinema",
                    name = "影音高透",
                    subtitle = "高对比 · 亮度 75%",
                    brightness = 75,
                    contrast = 60,
                    sharpness = 3,
                    colorPreset = 5,
                    redGain = 50,
                    greenGain = 50,
                    blueGain = 50,
                    builtIn = true
                },
                new ScenePreset
                {
                    id = "present",
                    name = "sRGB 设计",
                    subtitle = "100% sRGB · 亮度 85%",
                    brightness = 85,
                    contrast = 52,
                    sharpness = 2,
                    colorPreset = 1,
                    redGain = 50,
                    greenGain = 50,
                    blueGain = 50,
                    builtIn = true
                }
            };
        }

        public static AppConfig Load()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath);
                    var serializer = new JavaScriptSerializer();
                    var cfg = serializer.Deserialize<AppConfig>(json);
                    if (cfg != null)
                    {
                        if (cfg.presets == null || cfg.presets.Count == 0)
                        {
                            cfg.presets = CreateDefaultPresets();
                        }
                        if (cfg.webPort <= 0 || cfg.webPort > 65535)
                        {
                            cfg.webPort = 16160;
                        }
                        if (cfg.idleSleepMinutes < 0 || cfg.idleSleepMinutes > 240)
                        {
                            cfg.idleSleepMinutes = 0;
                        }
                        return cfg;
                    }
                }
            }
            catch
            {
            }
            var def = new AppConfig();
            def.Save();
            return def;
        }

        public void Save()
        {
            try
            {
                if (!Directory.Exists(ConfigDir))
                {
                    Directory.CreateDirectory(ConfigDir);
                }
                var serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(this);
                File.WriteAllText(ConfigPath, json);
            }
            catch
            {
            }
        }

        public static bool IsAutoStartEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunRegistryKey, false))
                {
                    if (key == null) return false;
                    object val = key.GetValue(AppRegistryName);
                    return val != null && !string.IsNullOrWhiteSpace(val.ToString());
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool SetAutoStart(bool enabled, string exePath)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunRegistryKey, true))
                {
                    if (key == null) return false;
                    if (enabled)
                    {
                        key.SetValue(AppRegistryName, "\"" + exePath + "\" --minimized");
                    }
                    else
                    {
                        if (key.GetValue(AppRegistryName) != null)
                        {
                            key.DeleteValue(AppRegistryName, false);
                        }
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
