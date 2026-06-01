using System;
using System.IO;
using System.Text;
using UnityEngine;
using BepInEx.Logging;

namespace FontChanger.Config
{
    [Serializable]
    public class FontMappingEntry
    {
        public string originalFontName = "";
        public string replacementFontPath = "";
    }

    [Serializable]
    public class FontChangerConfig
    {
        public string defaultFontPath = "fonts/DefaultFont.ttf";
        public FontMappingEntry[] fontMappings = new FontMappingEntry[0];
        public bool replaceAllFonts = true;
        public bool logFontReplacements = false;
        public int atlasResolution = 2048;
        public int fontSize = 72;
        public float sdfSpread = 8f;
        public string characterSet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyzАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя0123456789 .,!?;:'-\"()@#$%&*+/<>[]{}\\|/_";

        private static readonly string ConfigFileName = "fontconfig.json";
        private static FontChangerConfig _instance;
        private static ManualLogSource _logger;

        public static void SetLogger(ManualLogSource logger) => _logger = logger;

        public static FontChangerConfig Instance
        {
            get
            {
                if (_instance == null) _instance = Load();
                return _instance;
            }
        }

        public string GetReplacementPath(string originalFontName)
        {
            if (fontMappings != null)
            {
                for (int i = 0; i < fontMappings.Length; i++)
                {
                    if (fontMappings[i] != null &&
                        !string.IsNullOrEmpty(fontMappings[i].originalFontName) &&
                        fontMappings[i].originalFontName.Equals(originalFontName, StringComparison.OrdinalIgnoreCase))
                    {
                        return ResolveFontPath(fontMappings[i].replacementFontPath);
                    }
                }
            }
            return ResolveFontPath(defaultFontPath);
        }

        public static string ResolveFontPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (Path.IsPathRooted(path) && File.Exists(path)) return path;

            string configDir = GetConfigDirectory();
            if (!string.IsNullOrEmpty(configDir))
            {
                string combined = Path.Combine(configDir, path);
                if (File.Exists(combined)) return combined;
            }

            string pluginDir = GetPluginDirectory();
            if (!string.IsNullOrEmpty(pluginDir))
            {
                string combined = Path.Combine(pluginDir, path);
                if (File.Exists(combined)) return combined;

                string gameDir = Path.GetDirectoryName(Path.GetDirectoryName(pluginDir));
                if (gameDir != null)
                {
                    string gameCombined = Path.Combine(gameDir, path);
                    if (File.Exists(gameCombined)) return gameCombined;
                }
            }

            if (!string.IsNullOrEmpty(configDir))
                return Path.Combine(configDir, path);

            return Path.GetDirectoryName(typeof(FontChangerConfig).Assembly.Location) switch
            {
                string dir when !string.IsNullOrEmpty(dir) => Path.Combine(dir, path),
                _ => path,
            };
        }

        private static FontChangerConfig Load()
        {
            try
            {
                string configDir = GetConfigDirectory();
                string pluginDir = GetPluginDirectory();

                string configPath = configDir != null
                    ? Path.Combine(configDir, ConfigFileName)
                    : pluginDir != null
                        ? Path.Combine(pluginDir, ConfigFileName)
                        : ConfigFileName;

                if (!File.Exists(configPath) && pluginDir != null)
                {
                    string legacyConfigPath = Path.Combine(pluginDir, ConfigFileName);
                    if (File.Exists(legacyConfigPath))
                    {
                        configPath = legacyConfigPath;
                    }
                }

                if (!File.Exists(configPath))
                {
                    var cfg = CreateDefault();
                    if (configDir != null)
                    {
                        if (!Directory.Exists(configDir))
                            Directory.CreateDirectory(configDir);
                        configPath = Path.Combine(configDir, ConfigFileName);
                    }
                    Save(cfg, configPath);
                    _logger?.LogInfo($"[Config] Created default config: {configPath}");
                    return cfg;
                }

                string json = File.ReadAllText(configPath, Encoding.UTF8);
                var config = JsonUtility.FromJson<FontChangerConfig>(json);
                _logger?.LogInfo($"[Config] Loaded config: {configPath}");
                return config;
            }
            catch (Exception ex)
            {
                _logger?.LogError($"[Config] Load error: {ex}");
                return CreateDefault();
            }
        }

        private static string GetPluginDirectory()
        {
            return Path.GetDirectoryName(typeof(FontChangerConfig).Assembly.Location);
        }

        private static string GetConfigDirectory()
        {
            string pluginDir = GetPluginDirectory();
            if (string.IsNullOrEmpty(pluginDir)) return null;

            // pluginDir = BepInEx\plugins\ (DLL лежит прямо в plugins\)
            // Поднимаемся на 1 уровень: plugins\ -> BepInEx\
            string bepinexDir = Path.GetDirectoryName(pluginDir);
            if (string.IsNullOrEmpty(bepinexDir)) return null;

            return Path.Combine(bepinexDir, "config", "FontChanger");
        }

        private static FontChangerConfig CreateDefault()
        {
            var cfg = new FontChangerConfig();
            cfg.fontMappings = new FontMappingEntry[]
            {
                new FontMappingEntry { originalFontName = "ARIAL SDF", replacementFontPath = "fonts/DefaultFont.ttf" }
            };
            return cfg;
        }

        public static void Save(FontChangerConfig config, string path)
        {
            try
            {
                string dir = Path.GetDirectoryName(path);
                if (dir != null && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                File.WriteAllText(path, JsonUtility.ToJson(config, true), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                _logger?.LogError($"[Config] Save error: {ex.Message}");
            }
        }
    }
}
