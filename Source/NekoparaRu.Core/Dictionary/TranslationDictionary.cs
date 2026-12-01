using System;
using System.Collections.Generic;
using NekoparaRu.Core.Json;
using NekoparaRu.Core.Model;

namespace NekoparaRu.Core.Dictionary
{
    /// <summary>
    /// Локальный словарь переводов. Поддерживает два формата JSON:
    /// 1) простой: {"translations": {"Original": "Перевод", ...}}
    /// 2) расширенный: {"entries": [{"original":..., "translation":..., "context":..., "id":...}]}
    /// Поиск: сначала по (контекст + оригинал), затем по оригиналу, затем по id.
    /// </summary>
    public class TranslationDictionary
    {
        private readonly Dictionary<string, string> _global;
        private readonly Dictionary<string, string> _contextual;
        private readonly Dictionary<string, string> _byId;
        private readonly List<TranslationEntry> _entries = new List<TranslationEntry>();

        public bool CaseSensitive { get; }

        public TranslationDictionary(bool caseSensitive = false)
        {
            CaseSensitive = caseSensitive;
            var cmp = caseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase;
            _global = new Dictionary<string, string>(cmp);
            _contextual = new Dictionary<string, string>(cmp);
            _byId = new Dictionary<string, string>(cmp);
        }

        public int EntryCount => _entries.Count;
        public IReadOnlyList<TranslationEntry> Entries => _entries;

        public void Clear()
        {
            _global.Clear();
            _contextual.Clear();
            _byId.Clear();
            _entries.Clear();
        }

        public void LoadFile(string path)
        {
            if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path)) return;
            string text = System.IO.File.ReadAllText(path, System.Text.Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(text)) return;

            object root;
            try { root = SimpleJson.Parse(text); }
            catch (Exception ex)
            {
                throw new FormatException("Не удалось разобрать словарь " + path + ": " + ex.Message, ex);
            }

            LoadRoot(root);
        }

        private void LoadRoot(object root)
        {
            // простой формат {"translations": {...}}
            var simpleMap = JsonUtil.Obj(root, "translations");
            if (simpleMap != null)
            {
                foreach (var kv in simpleMap)
                {
                    if (kv.Value is string s)
                        AddEntry(new TranslationEntry(kv.Key, s));
                }
            }

            // расширенный формат {"entries": [...]}
            var entries = JsonUtil.Arr(root, "entries");
            if (entries != null)
            {
                foreach (var item in entries)
                {
                    var obj = JsonUtil.AsObject(item);
                    if (obj == null) continue;
                    var e = TranslationEntry.FromJson(obj);
                    if (!string.IsNullOrEmpty(e.Original) || !string.IsNullOrEmpty(e.Id))
                        AddEntry(e);
                }
            }

            // голый объект {"Original": "Перевод"} (без обёртки)
            var rootObj = JsonUtil.AsObject(root);
            if (simpleMap == null && entries == null && rootObj != null)
            {
                bool looksLikeMap = true;
                foreach (var kv in rootObj)
                {
                    if (kv.Value is string s)
                        AddEntry(new TranslationEntry(kv.Key, s));
                    else if (kv.Key == "meta" || kv.Key == "translations" || kv.Key == "entries")
                        continue;
                    else
                        looksLikeMap = false;
                }
                if (looksLikeMap) return;
            }
        }

        public void AddEntry(TranslationEntry e)
        {
            if (e == null) return;
            _entries.Add(e);

            if (!string.IsNullOrEmpty(e.Id))
                _byId[e.Id] = e.Translation ?? string.Empty;

            if (!string.IsNullOrEmpty(e.Original))
            {
                string orig = e.Original;
                if (!string.IsNullOrEmpty(e.Context))
                {
                    _contextual[ContextKey(e.Context, orig)] = e.Translation ?? string.Empty;
                }
                else
                {
                    _global[orig] = e.Translation ?? string.Empty;
                }
            }
        }

        public bool TryTranslate(string original, string context, out string translation)
        {
            translation = null;
            if (string.IsNullOrEmpty(original)) return false;

            if (!string.IsNullOrEmpty(context) &&
                _contextual.TryGetValue(ContextKey(context, original), out var ctx))
            {
                if (!string.IsNullOrEmpty(ctx)) { translation = ctx; return true; }
            }

            if (_global.TryGetValue(original, out var g))
            {
                if (!string.IsNullOrEmpty(g)) { translation = g; return true; }
            }

            return false;
        }

        public bool TryTranslateById(string id, out string translation)
        {
            translation = null;
            if (string.IsNullOrEmpty(id)) return false;
            if (_byId.TryGetValue(id, out var t) && !string.IsNullOrEmpty(t))
            {
                translation = t;
                return true;
            }
            return false;
        }

        private static string ContextKey(string context, string original)
        {
            return (context ?? string.Empty) + "\u0001" + (original ?? string.Empty);
        }
    }
}
