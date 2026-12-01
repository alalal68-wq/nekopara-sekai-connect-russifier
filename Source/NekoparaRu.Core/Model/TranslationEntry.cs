using System.Collections.Generic;
using NekoparaRu.Core.Json;

namespace NekoparaRu.Core.Model
{
    /// <summary>
    /// Одна словарная запись: оригинал → перевод, с необязательными id и контекстом.
    /// </summary>
    public class TranslationEntry
    {
        public string Id;
        public string Original;
        public string Translation;
        public string Context;
        public string Status;
        public int Count;

        public TranslationEntry() { }

        public TranslationEntry(string original, string translation, string context = null, string id = null)
        {
            Original = original;
            Translation = translation ?? string.Empty;
            Context = context;
            Id = id;
            Status = string.IsNullOrEmpty(translation) ? "untranslated" : "translated";
        }

        public bool IsTranslated => !string.IsNullOrEmpty(Translation);

        public static TranslationEntry FromJson(Dictionary<string, object> obj)
        {
            var e = new TranslationEntry();
            if (obj == null) return e;
            e.Id = JsonUtil.Str(obj, "id");
            e.Original = JsonUtil.Str(obj, "original");
            e.Translation = JsonUtil.Str(obj, "translation");
            e.Context = JsonUtil.Str(obj, "context");
            e.Status = JsonUtil.Str(obj, "status");
            e.Count = (int)JsonUtil.Num(obj, "count");
            // поддержка ключа "value" как синонима translation
            if (e.Translation == null && obj.ContainsKey("value"))
                e.Translation = JsonUtil.Str(obj, "value");
            return e;
        }

        public Dictionary<string, object> ToJson()
        {
            var obj = new Dictionary<string, object>();
            if (!string.IsNullOrEmpty(Id)) obj["id"] = Id;
            if (Original != null) obj["original"] = Original;
            if (Translation != null) obj["translation"] = Translation;
            if (!string.IsNullOrEmpty(Context)) obj["context"] = Context;
            if (!string.IsNullOrEmpty(Status)) obj["status"] = Status;
            if (Count > 0) obj["count"] = (double)Count;
            return obj;
        }
    }
}
