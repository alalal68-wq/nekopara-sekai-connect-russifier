using System;
using System.Collections.Generic;
using System.IO;

namespace NekoparaRu.Core.Config
{
    /// <summary>
    /// Минимальный парсер INI-файлов (секции [Name], ключи key=value, комментарии ; и #).
    /// </summary>
    public class IniFile
    {
        private readonly Dictionary<string, Dictionary<string, string>> _sections =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        public static IniFile Parse(string text)
        {
            var ini = new IniFile();
            string current = string.Empty;
            var lines = text.Replace("\r\n", "\n").Split('\n');
            foreach (var raw in lines)
            {
                string line = raw.Trim();
                if (line.Length == 0 || line[0] == ';' || line[0] == '#') continue;
                if (line[0] == '[' && line[line.Length - 1] == ']')
                {
                    current = line.Substring(1, line.Length - 2).Trim();
                    if (!ini._sections.ContainsKey(current))
                        ini._sections[current] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    continue;
                }
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string key = line.Substring(0, eq).Trim();
                string val = line.Substring(eq + 1).Trim();
                // убрать inline-комментарий после значения (пробел + ; или #)
                int sc = val.IndexOfAny(new[] { ';', '#' });
                if (sc > 0 && val[sc - 1] == ' ') val = val.Substring(0, sc).TrimEnd();
                if (!ini._sections.ContainsKey(current))
                    ini._sections[current] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                ini._sections[current][key] = val;
            }
            return ini;
        }

        public static IniFile Load(string path)
        {
            return Parse(File.ReadAllText(path, System.Text.Encoding.UTF8));
        }

        public string Get(string section, string key, string def = null)
        {
            if (_sections.TryGetValue(section, out var kv) && kv.TryGetValue(key, out var v))
                return v;
            return def;
        }

        public bool GetBool(string section, string key, bool def = false)
        {
            string v = Get(section, key);
            if (v == null) return def;
            if (bool.TryParse(v, out bool b)) return b;
            if (v == "1" || v.Equals("yes", StringComparison.OrdinalIgnoreCase)
                || v.Equals("on", StringComparison.OrdinalIgnoreCase)) return true;
            if (v == "0" || v.Equals("no", StringComparison.OrdinalIgnoreCase)
                || v.Equals("off", StringComparison.OrdinalIgnoreCase)) return false;
            return def;
        }

        public int GetInt(string section, string key, int def = 0)
        {
            string v = Get(section, key);
            if (v == null) return def;
            return int.TryParse(v, out int r) ? r : def;
        }
    }
}
