using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace NekoparaRu.Core.Json
{
    /// <summary>
    /// Минимальный парсер/сериализатор JSON без внешних зависимостей.
    /// Значения представляются как: Dictionary&lt;string,object&gt;, List&lt;object&gt;,
    /// string, double, bool или null.
    /// Поддерживает \uXXXX, экранирование, вложенные структуры.
    /// </summary>
    public static class SimpleJson
    {
        public static object Parse(string json)
        {
            if (json == null) throw new ArgumentNullException(nameof(json));
            int i = 0;
            object value = ParseValue(json, ref i);
            SkipWs(json, ref i);
            if (i < json.Length)
                throw new FormatException("JSON: лишние символы на позиции " + i);
            return value;
        }

        public static string Serialize(object value, bool indented = true)
        {
            var sb = new StringBuilder();
            WriteValue(sb, value, indented, 0);
            return sb.ToString();
        }

        // ---------- парсинг ----------
        static void SkipWs(string s, ref int i)
        {
            while (i < s.Length && (s[i] == ' ' || s[i] == '\t' || s[i] == '\n' || s[i] == '\r'))
                i++;
        }

        static object ParseValue(string s, ref int i)
        {
            SkipWs(s, ref i);
            if (i >= s.Length) throw new FormatException("JSON: неожиданный конец файла");
            char c = s[i];
            switch (c)
            {
                case '{': return ParseObject(s, ref i);
                case '[': return ParseArray(s, ref i);
                case '"': return ParseString(s, ref i);
                case 't': Expect(s, ref i, "true"); return true;
                case 'f': Expect(s, ref i, "false"); return false;
                case 'n': Expect(s, ref i, "null"); return null;
                default: return ParseNumber(s, ref i);
            }
        }

        static void Expect(string s, ref int i, string word)
        {
            if (i + word.Length > s.Length || s.Substring(i, word.Length) != word)
                throw new FormatException("JSON: ожидалось '" + word + "' на позиции " + i);
            i += word.Length;
        }

        static Dictionary<string, object> ParseObject(string s, ref int i)
        {
            var obj = new Dictionary<string, object>();
            i++; // {
            SkipWs(s, ref i);
            if (i < s.Length && s[i] == '}') { i++; return obj; }
            while (true)
            {
                SkipWs(s, ref i);
                if (i >= s.Length || s[i] != '"') throw new FormatException("JSON: ожидался ключ-строка на позиции " + i);
                string key = ParseString(s, ref i);
                SkipWs(s, ref i);
                if (i >= s.Length || s[i] != ':') throw new FormatException("JSON: ожидалось ':' на позиции " + i);
                i++;
                object val = ParseValue(s, ref i);
                obj[key] = val;
                SkipWs(s, ref i);
                if (i >= s.Length) throw new FormatException("JSON: незакрытый объект");
                if (s[i] == ',') { i++; continue; }
                if (s[i] == '}') { i++; return obj; }
                throw new FormatException("JSON: ожидалось ',' или '}' на позиции " + i);
            }
        }

        static List<object> ParseArray(string s, ref int i)
        {
            var arr = new List<object>();
            i++; // [
            SkipWs(s, ref i);
            if (i < s.Length && s[i] == ']') { i++; return arr; }
            while (true)
            {
                object val = ParseValue(s, ref i);
                arr.Add(val);
                SkipWs(s, ref i);
                if (i >= s.Length) throw new FormatException("JSON: незакрытый массив");
                if (s[i] == ',') { i++; continue; }
                if (s[i] == ']') { i++; return arr; }
                throw new FormatException("JSON: ожидалось ',' или ']' на позиции " + i);
            }
        }

        static string ParseString(string s, ref int i)
        {
            i++; // "
            var sb = new StringBuilder();
            while (i < s.Length)
            {
                char c = s[i];
                if (c == '"') { i++; return sb.ToString(); }
                if (c == '\\')
                {
                    i++;
                    if (i >= s.Length) throw new FormatException("JSON: незавершённая escape-последовательность");
                    char e = s[i];
                    switch (e)
                    {
                        case '"': sb.Append('"'); i++; break;
                        case '\\': sb.Append('\\'); i++; break;
                        case '/': sb.Append('/'); i++; break;
                        case 'b': sb.Append('\b'); i++; break;
                        case 'f': sb.Append('\f'); i++; break;
                        case 'n': sb.Append('\n'); i++; break;
                        case 'r': sb.Append('\r'); i++; break;
                        case 't': sb.Append('\t'); i++; break;
                        case 'u':
                            if (i + 4 >= s.Length) throw new FormatException("JSON: неверный \\uXXXX");
                            string hex = s.Substring(i + 1, 4);
                            sb.Append((char)int.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                            i += 5;
                            break;
                        default:
                            throw new FormatException("JSON: неизвестный escape '\\" + e + "'");
                    }
                }
                else
                {
                    sb.Append(c);
                    i++;
                }
            }
            throw new FormatException("JSON: незакрытая строка");
        }

        static object ParseNumber(string s, ref int i)
        {
            int start = i;
            while (i < s.Length && ("-+0123456789.eE".IndexOf(s[i]) >= 0)) i++;
            string num = s.Substring(start, i - start);
            if (num.Length == 0) throw new FormatException("JSON: неверное значение на позиции " + start);
            if (num.IndexOf('.') >= 0 || num.IndexOf('e') >= 0 || num.IndexOf('E') >= 0)
            {
                if (double.TryParse(num, NumberStyles.Float, CultureInfo.InvariantCulture, out double d))
                    return d;
            }
            else
            {
                if (long.TryParse(num, NumberStyles.Integer, CultureInfo.InvariantCulture, out long l))
                    return (double)l;
            }
            throw new FormatException("JSON: неверное число '" + num + "'");
        }

        // ---------- сериализация ----------
        static void WriteValue(StringBuilder sb, object value, bool indented, int depth)
        {
            if (value == null) { sb.Append("null"); return; }
            if (value is string str) { WriteString(sb, str); return; }
            if (value is bool b) { sb.Append(b ? "true" : "false"); return; }
            if (value is double d)
            {
                if (double.IsNaN(d) || double.IsInfinity(d)) sb.Append("null");
                else if (d == Math.Floor(d) && Math.Abs(d) < 1e15)
                    sb.Append(((long)d).ToString(CultureInfo.InvariantCulture));
                else sb.Append(d.ToString("R", CultureInfo.InvariantCulture));
                return;
            }
            if (value is int i32) { sb.Append(i32.ToString(CultureInfo.InvariantCulture)); return; }
            if (value is long i64) { sb.Append(i64.ToString(CultureInfo.InvariantCulture)); return; }
            if (value is Dictionary<string, object> obj) { WriteObject(sb, obj, indented, depth); return; }
            if (value is List<object> arr) { WriteArray(sb, arr, indented, depth); return; }
            if (value is System.Collections.IEnumerable ie && !(value is string))
            {
                var l = new List<object>();
                foreach (var x in ie) l.Add(x);
                WriteArray(sb, l, indented, depth);
                return;
            }
            // fallback — строковое представление
            WriteString(sb, value.ToString());
        }

        static void WriteObject(StringBuilder sb, Dictionary<string, object> obj, bool indented, int depth)
        {
            if (obj.Count == 0) { sb.Append("{}"); return; }
            sb.Append('{');
            int idx = 0;
            foreach (var kv in obj)
            {
                if (idx > 0) sb.Append(',');
                NewlineIndent(sb, indented, depth + 1);
                WriteString(sb, kv.Key);
                sb.Append(indented ? ": " : ":");
                WriteValue(sb, kv.Value, indented, depth + 1);
                idx++;
            }
            NewlineIndent(sb, indented, depth);
            sb.Append('}');
        }

        static void WriteArray(StringBuilder sb, List<object> arr, bool indented, int depth)
        {
            if (arr.Count == 0) { sb.Append("[]"); return; }
            sb.Append('[');
            for (int i = 0; i < arr.Count; i++)
            {
                if (i > 0) sb.Append(',');
                NewlineIndent(sb, indented, depth + 1);
                WriteValue(sb, arr[i], indented, depth + 1);
            }
            NewlineIndent(sb, indented, depth);
            sb.Append(']');
        }

        static void NewlineIndent(StringBuilder sb, bool indented, int depth)
        {
            if (!indented) return;
            sb.Append('\n');
            sb.Append(' ', depth * 2);
        }

        static void WriteString(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }
    }

    /// <summary>Вспомогательные методы навигации по распарсенному JSON.</summary>
    public static class JsonUtil
    {
        public static Dictionary<string, object> AsObject(object o) => o as Dictionary<string, object>;
        public static List<object> AsArray(object o) => o as List<object>;

        public static string Str(object o, string key, string def = null)
        {
            var obj = AsObject(o);
            if (obj != null && obj.TryGetValue(key, out var v) && v is string s) return s;
            return def;
        }

        public static bool Bool(object o, string key, bool def = false)
        {
            var obj = AsObject(o);
            if (obj != null && obj.TryGetValue(key, out var v) && v is bool b) return b;
            return def;
        }

        public static double Num(object o, string key, double def = 0)
        {
            var obj = AsObject(o);
            if (obj != null && obj.TryGetValue(key, out var v) && v is double d) return d;
            return def;
        }

        public static Dictionary<string, object> Obj(object o, string key)
        {
            var obj = AsObject(o);
            if (obj != null && obj.TryGetValue(key, out var v)) return AsObject(v);
            return null;
        }

        public static List<object> Arr(object o, string key)
        {
            var obj = AsObject(o);
            if (obj != null && obj.TryGetValue(key, out var v)) return AsArray(v);
            return null;
        }
    }
}
