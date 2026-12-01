using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NekoparaRu.Core.Engine
{
    /// <summary>
    /// Проверка сохранности элементов форматирования в переводе:
    /// {0}/{1}, %s/%d/%f, rich-text теги (&lt;color&gt; и т.п.), переносы строк.
    /// Не изменяет текст — только сообщает о возможных проблемах.
    /// </summary>
    public static class FormatGuard
    {
        private static readonly Regex Brace = new Regex(@"\{\d+\}", RegexOptions.Compiled);
        private static readonly Regex Pct = new Regex(@"%[-+0-9.]*[a-zA-Z%]", RegexOptions.Compiled);
        private static readonly Regex Tag = new Regex(@"</?[a-zA-Z][^>]*>", RegexOptions.Compiled);

        public static bool Validate(string original, string translation, out string warning)
        {
            warning = null;
            if (original == null || translation == null) return true;

            var problems = new List<string>();

            if (!Same(Multiset(Brace.Matches(original)), Multiset(Brace.Matches(translation))))
                problems.Add("различаются подстановки {N}");

            if (!Same(Multiset(Pct.Matches(original)), Multiset(Pct.Matches(translation))))
                problems.Add("различаются параметры %s/%d/%f");

            if (!Same(Multiset(Tag.Matches(original)), Multiset(Tag.Matches(translation))))
                problems.Add("различаются rich-text теги");

            int on = Count(original, '\n');
            int tn = Count(translation, '\n');
            if (on != tn)
                problems.Add("различается число переносов строк (" + on + " -> " + tn + ")");

            if (problems.Count > 0)
            {
                warning = string.Join("; ", problems);
                return false;
            }
            return true;
        }

        public static List<string> ExtractPlaceholders(string s)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(s)) return result;
            foreach (Match m in Brace.Matches(s)) result.Add(m.Value);
            foreach (Match m in Pct.Matches(s)) result.Add(m.Value);
            foreach (Match m in Tag.Matches(s)) result.Add(m.Value);
            int n = Count(s, '\n');
            for (int i = 0; i < n; i++) result.Add("\\n");
            return result;
        }

        private static Dictionary<string, int> Multiset(MatchCollection matches)
        {
            var d = new Dictionary<string, int>();
            foreach (Match m in matches)
            {
                string v = m.Value;
                d[v] = d.TryGetValue(v, out int c) ? c + 1 : 1;
            }
            return d;
        }

        private static bool Same(Dictionary<string, int> a, Dictionary<string, int> b)
        {
            if (a.Count != b.Count) return false;
            foreach (var kv in a)
                if (!b.TryGetValue(kv.Key, out int c) || c != kv.Value) return false;
            return true;
        }

        private static int Count(string s, char ch)
        {
            int c = 0;
            for (int i = 0; i < s.Length; i++) if (s[i] == ch) c++;
            return c;
        }
    }
}
