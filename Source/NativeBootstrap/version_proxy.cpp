// ============================================================================
//  NekoparaRu — version.dll proxy (bootstrap + перехват текста)
//  Хукает TMP_Text.set_text и UnityEngine.UI.Text.set_text, переводит строки.
//  НЕ изменяет оригинальные файлы игры.
// ============================================================================
#include <windows.h>
#include <cstdio>
#include <cstdarg>
#include <cstring>
#include <cstdlib>
#include <cstdint>

// 1 = устанавливать хуки, 0 = только дамп пролога (отладка)
#define NKR_INSTALL_HOOKS 1

// 1 = сбор непереведённых строк в NekoparaRu\Untranslated.txt (сборка ЭКСТРАКТОР),
// 0 = сбор отключён полностью (игровая сборка для игроков).
// Задаётся из build_bootstrap.bat ключом /D, здесь — значение по умолчанию.
#ifndef NKR_COLLECT_TEXT
#define NKR_COLLECT_TEXT 1
#endif

#if NKR_COLLECT_TEXT
#define NKR_EDITION "EXTRACTOR"
#else
#define NKR_EDITION "PLAYER"
#endif

// ---------- логирование ----------
static wchar_t g_logPath[MAX_PATH] = {0};
static wchar_t g_baseDir[MAX_PATH] = {0};
static CRITICAL_SECTION g_logLock;
static bool g_logInit = false;

static void logf(const char* fmt, ...)
{
    if (!g_logInit) return;
    EnterCriticalSection(&g_logLock);
    FILE* f = _wfopen(g_logPath, L"a");
    if (f)
    {
        va_list ap;
        va_start(ap, fmt);
        vfprintf(f, fmt, ap);
        va_end(ap);
        fputc('\n', f);
        fclose(f);
    }
    LeaveCriticalSection(&g_logLock);
}

// ---------- форвардинг системного version.dll ----------
static HMODULE g_realVersion = nullptr;
static void load_real_version()
{
    if (g_realVersion) return;
    wchar_t sys[MAX_PATH];
    UINT n = GetSystemDirectoryW(sys, MAX_PATH);
    if (n && n < MAX_PATH) { wcscat_s(sys, MAX_PATH, L"\\version.dll"); g_realVersion = LoadLibraryW(sys); }
}
static void* real_proc(const char* name)
{
    load_real_version();
    return g_realVersion ? (void*)GetProcAddress(g_realVersion, name) : nullptr;
}

extern "C" DWORD WINAPI Proxy_GetFileVersionInfoSizeA(LPCSTR a, LPDWORD b) { typedef DWORD (WINAPI*F)(LPCSTR,LPDWORD); F f=(F)real_proc("GetFileVersionInfoSizeA"); return f?f(a,b):0; }
extern "C" BOOL  WINAPI Proxy_VerQueryValueA(LPCVOID a, LPCSTR b, LPVOID* c, PUINT d) { typedef BOOL (WINAPI*F)(LPCVOID,LPCSTR,LPVOID*,PUINT); F f=(F)real_proc("VerQueryValueA"); return f?f(a,b,c,d):0; }
extern "C" BOOL  WINAPI Proxy_GetFileVersionInfoA(LPCSTR a, DWORD b, DWORD c, LPVOID d) { typedef BOOL (WINAPI*F)(LPCSTR,DWORD,DWORD,LPVOID); F f=(F)real_proc("GetFileVersionInfoA"); return f?f(a,b,c,d):0; }
extern "C" DWORD WINAPI Proxy_GetFileVersionInfoSizeW(LPCWSTR a, LPDWORD b) { typedef DWORD (WINAPI*F)(LPCWSTR,LPDWORD); F f=(F)real_proc("GetFileVersionInfoSizeW"); return f?f(a,b):0; }
extern "C" DWORD WINAPI Proxy_GetFileVersionInfoSizeExA(DWORD a, LPCSTR b, LPDWORD c) { typedef DWORD (WINAPI*F)(DWORD,LPCSTR,LPDWORD); F f=(F)real_proc("GetFileVersionInfoSizeExA"); return f?f(a,b,c):0; }
extern "C" DWORD WINAPI Proxy_GetFileVersionInfoSizeExW(DWORD a, LPCWSTR b, LPDWORD c) { typedef DWORD (WINAPI*F)(DWORD,LPCWSTR,LPDWORD); F f=(F)real_proc("GetFileVersionInfoSizeExW"); return f?f(a,b,c):0; }
extern "C" BOOL  WINAPI Proxy_GetFileVersionInfoW(LPCWSTR a, DWORD b, DWORD c, LPVOID d) { typedef BOOL (WINAPI*F)(LPCWSTR,DWORD,DWORD,LPVOID); F f=(F)real_proc("GetFileVersionInfoW"); return f?f(a,b,c,d):0; }
extern "C" BOOL  WINAPI Proxy_GetFileVersionInfoExA(DWORD a, LPCSTR b, DWORD c, DWORD d, LPVOID e) { typedef BOOL (WINAPI*F)(DWORD,LPCSTR,DWORD,DWORD,LPVOID); F f=(F)real_proc("GetFileVersionInfoExA"); return f?f(a,b,c,d,e):0; }
extern "C" BOOL  WINAPI Proxy_GetFileVersionInfoExW(DWORD a, LPCWSTR b, DWORD c, DWORD d, LPVOID e) { typedef BOOL (WINAPI*F)(DWORD,LPCWSTR,DWORD,DWORD,LPVOID); F f=(F)real_proc("GetFileVersionInfoExW"); return f?f(a,b,c,d,e):0; }
extern "C" BOOL  WINAPI Proxy_VerQueryValueW(LPCVOID a, LPCWSTR b, LPVOID* c, PUINT d) { typedef BOOL (WINAPI*F)(LPCVOID,LPCWSTR,LPVOID*,PUINT); F f=(F)real_proc("VerQueryValueW"); return f?f(a,b,c,d):0; }
extern "C" DWORD WINAPI Proxy_VerLanguageNameA(DWORD a, LPSTR b, DWORD c) { typedef DWORD (WINAPI*F)(DWORD,LPSTR,DWORD); F f=(F)real_proc("VerLanguageNameA"); return f?f(a,b,c):0; }
extern "C" DWORD WINAPI Proxy_VerLanguageNameW(DWORD a, LPWSTR b, DWORD c) { typedef DWORD (WINAPI*F)(DWORD,LPWSTR,DWORD); F f=(F)real_proc("VerLanguageNameW"); return f?f(a,b,c):0; }
extern "C" DWORD WINAPI Proxy_VerFindFileA(DWORD a, LPCSTR b, LPCSTR c, LPCSTR d, LPSTR e, PUINT f, LPSTR g, PUINT h) { typedef DWORD (WINAPI*F)(DWORD,LPCSTR,LPCSTR,LPCSTR,LPSTR,PUINT,LPSTR,PUINT); F fn=(F)real_proc("VerFindFileA"); return fn?fn(a,b,c,d,e,f,g,h):0; }
extern "C" DWORD WINAPI Proxy_VerFindFileW(DWORD a, LPCWSTR b, LPCWSTR c, LPCWSTR d, LPWSTR e, PUINT f, LPWSTR g, PUINT h) { typedef DWORD (WINAPI*F)(DWORD,LPCWSTR,LPCWSTR,LPCWSTR,LPWSTR,PUINT,LPWSTR,PUINT); F fn=(F)real_proc("VerFindFileW"); return fn?fn(a,b,c,d,e,f,g,h):0; }
extern "C" DWORD WINAPI Proxy_VerInstallFileA(DWORD a, LPCSTR b, LPCSTR c, LPCSTR d, LPCSTR e, LPCSTR f, LPSTR g, PUINT h) { typedef DWORD (WINAPI*F)(DWORD,LPCSTR,LPCSTR,LPCSTR,LPCSTR,LPCSTR,LPSTR,PUINT); F fn=(F)real_proc("VerInstallFileA"); return fn?fn(a,b,c,d,e,f,g,h):0; }
extern "C" DWORD WINAPI Proxy_VerInstallFileW(DWORD a, LPCWSTR b, LPCWSTR c, LPCWSTR d, LPCWSTR e, LPCWSTR f, LPWSTR g, PUINT h) { typedef DWORD (WINAPI*F)(DWORD,LPCWSTR,LPCWSTR,LPCWSTR,LPCWSTR,LPCWSTR,LPWSTR,PUINT); F fn=(F)real_proc("VerInstallFileW"); return fn?fn(a,b,c,d,e,f,g,h):0; }

// ============================================================================
//  IL2CPP API
// ============================================================================
typedef struct Il2CppDomain Il2CppDomain;
typedef struct Il2CppAssembly Il2CppAssembly;
typedef struct Il2CppImage Il2CppImage;
typedef struct Il2CppClass Il2CppClass;
typedef struct MethodInfo MethodInfo;
typedef struct Il2CppString Il2CppString;
typedef struct Il2CppException Il2CppException;
typedef uint16_t Il2CppChar;

typedef Il2CppDomain*   (*t_domain_get)();
typedef void            (*t_thread_attach)(Il2CppDomain*);
typedef Il2CppAssembly**(*t_domain_get_assemblies)(Il2CppDomain*, size_t*);
typedef Il2CppImage*    (*t_assembly_get_image)(Il2CppAssembly*);
typedef const char*     (*t_image_get_name)(Il2CppImage*);
typedef Il2CppClass*    (*t_class_from_name)(Il2CppImage*, const char*, const char*);
typedef const char*     (*t_class_get_namespace)(Il2CppClass*);
typedef const char*     (*t_class_get_name)(Il2CppClass*);
typedef const MethodInfo*(*t_class_get_method_from_name)(Il2CppClass*, const char*, int);
typedef const char*     (*t_method_get_name)(const MethodInfo*);
typedef int             (*t_method_get_param_count)(const MethodInfo*);

typedef const Il2CppChar*(*t_string_chars)(Il2CppString*);
typedef int             (*t_string_length)(Il2CppString*);
typedef Il2CppString*   (*t_string_new)(const char*);
typedef Il2CppString*   (*t_string_new_utf16)(const Il2CppChar*, int32_t);
typedef void*           (*t_runtime_invoke)(const MethodInfo*, void*, void**, Il2CppException**);

static HMODULE g_gameAssembly = nullptr;
static t_string_chars p_string_chars = nullptr;
static t_string_length p_string_length = nullptr;
static t_string_new p_string_new = nullptr;
static t_string_new_utf16 p_string_new_utf16 = nullptr;

// ============================================================================
//  Словарь: встроенный fallback + загрузка из JSON-файла (Russian.json)
// ============================================================================
struct DictEntry { const char* orig; const char* trans; };
static const DictEntry g_dict[] = {
    { "OK", "\xD0\x9E\xD0\x9A" },                                       // ОК
    { "Cancel", "\xD0\x9E\xD1\x82\xD0\xBC\xD0\xB5\xD0\xBD\xD0\xB0" },   // Отмена
    { nullptr, nullptr }
};

// Динамический словарь из файла
#define MAX_DYN 4096
static char g_dynKey[MAX_DYN][1024];
static char g_dynVal[MAX_DYN][1024];
static int g_dynCount = 0;

// Разбор JSON-строки с экранированием; p указывает на открывающую '"'.
// Возвращает указатель на закрывающую '"'.
static const char* parse_json_string(const char* p, char* out, size_t cap)
{
    p++;
    size_t o = 0;
    while (*p && *p != '"' && o + 4 < cap)
    {
        if (*p == '\\' && *(p + 1))
        {
            p++;
            char e = *p;
            switch (e)
            {
                case 'n': out[o++] = '\n'; break;
                case 't': out[o++] = '\t'; break;
                case 'r': out[o++] = '\r'; break;
                case 'b': out[o++] = '\b'; break;
                case 'f': out[o++] = '\f'; break;
                case '"': out[o++] = '"'; break;
                case '\\': out[o++] = '\\'; break;
                case '/': out[o++] = '/'; break;
                case 'u':
                {
                    unsigned cp = 0;
                    bool ok = true;
                    for (int k = 1; k <= 4; k++)
                    {
                        char h = p[k];
                        cp <<= 4;
                        if (h >= '0' && h <= '9') cp |= (unsigned)(h - '0');
                        else if (h >= 'a' && h <= 'f') cp |= (unsigned)(h - 'a' + 10);
                        else if (h >= 'A' && h <= 'F') cp |= (unsigned)(h - 'A' + 10);
                        else { ok = false; break; }
                    }
                    if (ok)
                    {
                        p += 4;
                        if (cp < 0x80) out[o++] = (char)cp;
                        else if (cp < 0x800) { out[o++] = (char)(0xC0 | (cp >> 6)); out[o++] = (char)(0x80 | (cp & 0x3F)); }
                        else { out[o++] = (char)(0xE0 | (cp >> 12)); out[o++] = (char)(0x80 | ((cp >> 6) & 0x3F)); out[o++] = (char)(0x80 | (cp & 0x3F)); }
                    }
                    else out[o++] = '?';
                    break;
                }
                default: out[o++] = e; break;
            }
        }
        else
        {
            out[o++] = *p;
        }
        p++;
    }
    out[o] = 0;
    return p;
}

static void add_dict_entry(const char* key, const char* val)
{
    if (!key || !val || !*key || g_dynCount >= MAX_DYN) return;
    for (int i = 0; i < g_dynCount; i++)
        if (strcmp(g_dynKey[i], key) == 0) { strncpy_s(g_dynVal[i], sizeof(g_dynVal[i]), val, _TRUNCATE); return; }
    strncpy_s(g_dynKey[g_dynCount], sizeof(g_dynKey[g_dynCount]), key, _TRUNCATE);
    strncpy_s(g_dynVal[g_dynCount], sizeof(g_dynVal[g_dynCount]), val, _TRUNCATE);
    g_dynCount++;
}

static void load_dictionary_file(const wchar_t* path)
{
    FILE* f = _wfopen(path, L"rb");
    if (!f) { logf("dict: file not found: %ls", path); return; }
    fseek(f, 0, SEEK_END);
    long size = ftell(f);
    fseek(f, 0, SEEK_SET);
    if (size <= 0 || size > 4 * 1024 * 1024) { fclose(f); return; }
    char* buf = (char*)malloc(size + 1);
    if (!buf) { fclose(f); return; }
    fread(buf, 1, size, f);
    buf[size] = 0;
    fclose(f);

    const char* p = buf;
    while (*p)
    {
        if (*p != '"') { p++; continue; }
        char key[1024];
        const char* after_key = parse_json_string(p, key, sizeof(key));
        const char* q = after_key + 1;
        while (*q == ' ' || *q == '\t' || *q == '\r' || *q == '\n') q++;
        if (*q != ':') { p = q; continue; }
        q++;
        while (*q == ' ' || *q == '\t' || *q == '\r' || *q == '\n') q++;
        if (*q != '"') { p = q; continue; }
        char val[1024];
        const char* after_val = parse_json_string(q, val, sizeof(val));
        add_dict_entry(key, val);
        p = after_val + 1;
    }
    free(buf);
    logf("dict: loaded %d entries", g_dynCount);
}

// ============================================================================
//  UTF-16 -> UTF-8
// ============================================================================
static size_t utf16_to_utf8(const Il2CppChar* in, int len, char* out, size_t out_cap)
{
    size_t o = 0;
    for (int i = 0; i < len && o + 4 < out_cap; i++)
    {
        uint32_t cp = in[i];
        if (cp >= 0xD800 && cp <= 0xDBFF && i + 1 < len)
        {
            uint32_t lo = in[i + 1];
            if (lo >= 0xDC00 && lo <= 0xDFFF)
            {
                cp = 0x10000 + ((cp - 0xD800) << 10) + (lo - 0xDC00);
                i++;
            }
        }
        if (cp < 0x80) { out[o++] = (char)cp; }
        else if (cp < 0x800) { out[o++] = (char)(0xC0 | (cp >> 6)); out[o++] = (char)(0x80 | (cp & 0x3F)); }
        else if (cp < 0x10000) { out[o++] = (char)(0xE0 | (cp >> 12)); out[o++] = (char)(0x80 | ((cp >> 6) & 0x3F)); out[o++] = (char)(0x80 | (cp & 0x3F)); }
        else { out[o++] = (char)(0xF0 | (cp >> 18)); out[o++] = (char)(0x80 | ((cp >> 12) & 0x3F)); out[o++] = (char)(0x80 | ((cp >> 6) & 0x3F)); out[o++] = (char)(0x80 | (cp & 0x3F)); }
    }
    out[o] = 0;
    return o;
}

// ============================================================================
//  Перевод строки
// ============================================================================
static const char* lookup_translation(const char* utf8)
{
    for (int i = 0; i < g_dynCount; i++)
        if (strcmp(g_dynKey[i], utf8) == 0)
            return g_dynVal[i];
    for (int i = 0; g_dict[i].orig; i++)
        if (strcmp(g_dict[i].orig, utf8) == 0)
            return g_dict[i].trans;
    return nullptr;
}

static int g_hookLogCount = 0;
static int g_interceptCount = 0;

// Фильтр отладочных строк (IngameDebugConsole и т.п.) — не игровой текст
static bool is_debug_string(const char* s)
{
    static const char* markers[] = {
        "CameraPosition:", "OrthographicSize:", "SizeRatio:", "MainClick:",
        "MainClickRemove:", "MainClickPosition:", "GetDelta:", "Input.touchCount:",
        "PrimaryClickPosition:", "ScrollAmount:", "ClickCount:", "on: (",
        "ID:", "World:", "Version:", "PlayerId:",
        nullptr
    };
    for (int i = 0; markers[i]; i++)
        if (strncmp(s, markers[i], strlen(markers[i])) == 0) return true;
    return false;
}

#if NKR_COLLECT_TEXT
// Режим извлечения: сбор непереведённых строк в память + флеш отдельным потоком
static char g_untranslated[4096][512];
static int g_untranslatedCount = 0;

static void record_untranslated(const char* utf8)
{
    EnterCriticalSection(&g_logLock);
    for (int i = 0; i < g_untranslatedCount; i++)
        if (strcmp(g_untranslated[i], utf8) == 0) { LeaveCriticalSection(&g_logLock); return; }
    if (g_untranslatedCount < 4096)
    {
        strncpy_s(g_untranslated[g_untranslatedCount], sizeof(g_untranslated[g_untranslatedCount]), utf8, _TRUNCATE);
        g_untranslatedCount++;
    }
    LeaveCriticalSection(&g_logLock);
}

static void flush_untranslated()
{
    EnterCriticalSection(&g_logLock);
    if (g_untranslatedCount == 0) { LeaveCriticalSection(&g_logLock); return; }
    wchar_t path[MAX_PATH];
    wcscpy_s(path, g_baseDir);
    wcscat_s(path, L"NekoparaRu\\Untranslated.txt");
    FILE* f = _wfopen(path, L"wb");
    if (f)
    {
        for (int i = 0; i < g_untranslatedCount; i++) { fputs(g_untranslated[i], f); fputc('\n', f); }
        fclose(f);
    }
    LeaveCriticalSection(&g_logLock);
}

static DWORD WINAPI flush_thread(LPVOID)
{
    for (;;)
    {
        Sleep(30000);
        flush_untranslated();
    }
    return 0;
}

// Загрузить уже собранные непереведённые строки (чтобы не терять данные между запусками)
static void load_existing_untranslated()
{
    wchar_t path[MAX_PATH];
    wcscpy_s(path, g_baseDir);
    wcscat_s(path, L"NekoparaRu\\Untranslated.txt");
    FILE* f = _wfopen(path, L"rb");
    if (!f) return;
    char line[512];
    while (fgets(line, sizeof(line), f) && g_untranslatedCount < 4096)
    {
        char* nl = strpbrk(line, "\r\n");
        if (nl) *nl = 0;
        if (!*line) continue;
        bool dup = false;
        for (int i = 0; i < g_untranslatedCount; i++)
            if (strcmp(g_untranslated[i], line) == 0) { dup = true; break; }
        if (dup) continue;
        strncpy_s(g_untranslated[g_untranslatedCount], sizeof(g_untranslated[g_untranslatedCount]), line, _TRUNCATE);
        g_untranslatedCount++;
    }
    fclose(f);
    logf("untranslated: loaded %d existing entries", g_untranslatedCount);
}
#else
// В игровой сборке функции сбора пустые — код полностью исключается компилятором
static inline void record_untranslated(const char*) {}
static inline void load_existing_untranslated() {}
#endif

// ============================================================================
//  Динамические шаблоны: Patterns.txt (строки вида "In {0} Hours|Через {0} ч.")
// ============================================================================
#define MAX_PATTERNS 256
struct Pattern { char prefix[128]; char suffix[128]; char tprefix[128]; char tsuffix[128]; };
static Pattern g_patterns[MAX_PATTERNS];
static int g_patternCount = 0;

static void load_patterns_file(const wchar_t* path)
{
    FILE* f = _wfopen(path, L"rb");
    if (!f) { logf("patterns: file not found"); return; }
    char line[512];
    while (fgets(line, sizeof(line), f) && g_patternCount < MAX_PATTERNS)
    {
        char* nl = strpbrk(line, "\r\n");
        if (nl) *nl = 0;
        if (!*line || line[0] == '#') continue;
        char* pipe = strchr(line, '|');
        if (!pipe) continue;
        *pipe = 0;
        char* var = strstr(line, "{0}");
        if (!var) continue;
        *var = 0;
        char* osuffix = var + 3;
        char* trans = pipe + 1;
        char* tvar = strstr(trans, "{0}");
        if (!tvar) continue;
        *tvar = 0;
        char* tsuffix = tvar + 3;
        strncpy_s(g_patterns[g_patternCount].prefix, sizeof(g_patterns[g_patternCount].prefix), line, _TRUNCATE);
        strncpy_s(g_patterns[g_patternCount].suffix, sizeof(g_patterns[g_patternCount].suffix), osuffix, _TRUNCATE);
        strncpy_s(g_patterns[g_patternCount].tprefix, sizeof(g_patterns[g_patternCount].tprefix), trans, _TRUNCATE);
        strncpy_s(g_patterns[g_patternCount].tsuffix, sizeof(g_patterns[g_patternCount].tsuffix), tsuffix, _TRUNCATE);
        g_patternCount++;
    }
    fclose(f);
    logf("patterns: loaded %d", g_patternCount);
}

// Сопоставление шаблона; возвращает true и пишет перевод в out
static bool match_pattern(const char* utf8, char* out, size_t cap)
{
    for (int i = 0; i < g_patternCount; i++)
    {
        const Pattern& P = g_patterns[i];
        size_t plen = strlen(P.prefix);
        size_t slen = strlen(P.suffix);
        size_t len = strlen(utf8);
        if (len < plen + slen) continue;
        if (strncmp(utf8, P.prefix, plen) != 0) continue;
        if (strcmp(utf8 + len - slen, P.suffix) != 0) continue;
        const char* mid = utf8 + plen;
        size_t midlen = len - plen - slen;
        _snprintf_s(out, cap, _TRUNCATE, "%s%.*s%s", P.tprefix, (int)midlen, mid, P.tsuffix);
        return true;
    }
    return false;
}

// Строка содержит переводимый контент (буквы или не-ASCII)?
static bool has_translatable_content(const char* s)
{
    for (; *s; s++)
    {
        unsigned char c = (unsigned char)*s;
        if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')) return true;
        if (c >= 0x80) return true;
    }
    return false;
}

// Перевод rich-text вида <tag>текст</tag> с сохранением тегов.
// Берёт текст между первым '>' и последним '<', переводит его.
static bool translate_rich_text(const char* utf8, char* out, size_t cap)
{
    const char* open_end = strchr(utf8, '>');
    if (!open_end) return false;
    const char* close = strrchr(utf8, '<');
    if (!close || close <= open_end) return false;
    const char* inner_start = open_end + 1;
    size_t inner_len = close - inner_start;
    if (inner_len == 0 || inner_len >= 500) return false;

    char inner[512];
    memcpy(inner, inner_start, inner_len);
    inner[inner_len] = 0;

    char translated[512];
    const char* tr = lookup_translation(inner);
    if (tr)
    {
        strncpy_s(translated, sizeof(translated), tr, _TRUNCATE);
    }
    else if (g_patternCount > 0 && match_pattern(inner, translated, sizeof(translated)))
    {
        // шаблон совпал
    }
    else
    {
        return false;
    }

    size_t o = 0;
    size_t prefix_len = (size_t)(open_end - utf8) + 1; // до '>' включительно
    if (prefix_len < cap) { memcpy(out, utf8, prefix_len); o = prefix_len; }
    size_t tl = strlen(translated);
    if (o + tl < cap) { memcpy(out + o, translated, tl); o += tl; }
    if (o < cap) strncpy_s(out + o, cap - o, close, _TRUNCATE);
    return true;
}

static Il2CppString* translate_string(Il2CppString* value)
{
    if (!value || !p_string_chars || !p_string_length) return value;
    int len = p_string_length(value);
    if (len <= 0 || len > 512) return value;
    const Il2CppChar* chars = p_string_chars(value);
    char utf8[1024];
    utf16_to_utf8(chars, len, utf8, sizeof(utf8));

    // отладочные строки не переводим и не записываем
    if (is_debug_string(utf8)) return value;

    // строки без букв/не-ASCII (числа, символы) пропускаем
    if (!has_translatable_content(utf8)) return value;

    if (g_interceptCount < 200)
    {
        logf("INTERCEPT[%d]: \"%s\"", g_interceptCount, utf8);
        g_interceptCount++;
    }

    const char* tr = lookup_translation(utf8);
    if (tr && p_string_new)
    {
        if (g_hookLogCount < 200)
        {
            logf("TRANSLATE: \"%s\" -> \"%s\"", utf8, tr);
            g_hookLogCount++;
        }
        return p_string_new(tr);
    }

    // rich-text: <size=24>Ame</size> — переводим внутренний текст, сохраняя теги
    if (strchr(utf8, '<'))
    {
        char rt[512];
        if (translate_rich_text(utf8, rt, sizeof(rt)) && p_string_new)
        {
            logf("RICHTEXT: \"%s\" -> \"%s\"", utf8, rt);
            return p_string_new(rt);
        }
    }

    // динамический шаблон
    if (g_patternCount > 0)
    {
        char patOut[512];
        if (match_pattern(utf8, patOut, sizeof(patOut)) && p_string_new)
        {
            logf("PATTERN: \"%s\" -> \"%s\"", utf8, patOut);
            return p_string_new(patOut);
        }
    }

    record_untranslated(utf8);
    return value;
}

// ============================================================================
//  Минимальный дизассемблер длины x64 (для trampoline)
// ============================================================================
// Возвращает длину ModRM/SIB/дисплейсмент-части (p указывает на байт ModRM).
static int modrm_len(const uint8_t* p)
{
    uint8_t modrm = *p++;
    int mod = modrm >> 6;
    int rm = modrm & 7;
    int len = 1; // сам ModRM
    if (mod == 3) return len; // регистр — без SIB/дисплейсмента
    if (mod == 0 && rm == 5) return len + 4; // disp32 (RIP-relative)
    if (rm == 4) // следует SIB
    {
        uint8_t sib = *p++;
        len++;
        int base = sib & 7;
        if (mod == 0 && base == 5) return len + 4; // SIB + disp32
    }
    if (mod == 1) return len + 1; // disp8
    if (mod == 2) return len + 4; // disp32
    return len;
}

static int lde_len(const uint8_t* p)
{
    const uint8_t* s = p;
    uint8_t rex = 0;
    if (*p >= 0x40 && *p <= 0x4F) { rex = *p++; }
    uint8_t op = *p++;

    // 2-байтовая карта 0F
    if (op == 0x0F)
    {
        uint8_t op2 = *p++;
        if (op2 >= 0x80 && op2 <= 0x8F) return (int)(p - s) + 4; // jcc rel32
        return (int)(p - s) + modrm_len(p); // прочие 0F xx с ModRM (0F 1F nop и т.п.)
    }

    switch (op)
    {
        case 0x50: case 0x51: case 0x52: case 0x53: case 0x54: case 0x55: case 0x56: case 0x57:
        case 0x58: case 0x59: case 0x5A: case 0x5B: case 0x5C: case 0x5D: case 0x5E: case 0x5F:
        case 0x90: case 0xC3: case 0xCC: case 0xF8: case 0xF9: case 0xFC: case 0x9C: case 0x9D:
            return (int)(p - s); // без операндов

        case 0xB8: case 0xB9: case 0xBA: case 0xBB: case 0xBC: case 0xBD: case 0x9E: case 0x9F:
            // 0x9E/0x9F сахраются в pushf/pop; чтобы не путать, оставим 4/8 по REX
        case 0xBE: case 0xBF:
            return (int)(p - s) + ((rex & 8) ? 8 : 4); // mov r, imm

        case 0x68: return (int)(p - s) + 4; // push imm32
        case 0x6A: return (int)(p - s) + 1; // push imm8
        case 0xE9: case 0xE8: return (int)(p - s) + 4; // jmp/call rel32
        case 0xEB: return (int)(p - s) + 1; // jmp rel8
        case 0x70: case 0x71: case 0x72: case 0x73: case 0x74: case 0x75: case 0x76: case 0x77:
        case 0x78: case 0x79: case 0x7A: case 0x7B: case 0x7C: case 0x7D: case 0x7E: case 0x7F:
            return (int)(p - s) + 1; // jcc rel8

        // group1 (add/or/adc/sbb/and/sub/xor/cmp): r/m + imm
        case 0x81: return (int)(p - s) + modrm_len(p) + 4; // imm32
        case 0x83: return (int)(p - s) + modrm_len(p) + 1; // imm8 (r/m64/32)
        case 0x80: return (int)(p - s) + modrm_len(p) + 1; // imm8 (r/m8)

        // mov r/m, imm
        case 0xC7: return (int)(p - s) + modrm_len(p) + 4; // imm32
        case 0xC6: return (int)(p - s) + modrm_len(p) + 1; // imm8

        // чистый ModRM (mov/lea/xor/test/...)
        case 0x89: case 0x8B: case 0x8D: case 0x33: case 0x3B: case 0x2B: case 0x03:
        case 0x85: case 0x84: case 0x63: case 0x01: case 0x29: case 0x21: case 0x39:
        case 0x8A: case 0x88: case 0x23: case 0x24: case 0x28: case 0x87: case 0x86:
        case 0xFF:
            return (int)(p - s) + modrm_len(p);

        default:
            return 14; // fallback
    }
}

// ============================================================================
//  Детур
// ============================================================================
static void* install_detour(void* target, void* hook)
{
    // 1. Вычислить длину целых инструкций (>= 14)
    uint8_t* t = (uint8_t*)target;
    int n = 0;
    while (n < 14) n += lde_len(t + n);
    // 2. Выделить trampoline
    void* tramp = VirtualAlloc(nullptr, 64, MEM_COMMIT | MEM_RESERVE, PAGE_EXECUTE_READWRITE);
    if (!tramp) return nullptr;
    memcpy(tramp, t, n);
    // jump back: FF 25 00 00 00 00 + addr(target+n)
    uint8_t* tp = (uint8_t*)tramp + n;
    *tp++ = 0xFF; *tp++ = 0x25; *tp++ = 0x00; *tp++ = 0x00; *tp++ = 0x00; *tp++ = 0x00;
    *(uint64_t*)tp = (uint64_t)(t + n);

    // 3. Патч target: FF 25 00 00 00 00 + addr(hook)
    DWORD oldProtect;
    VirtualProtect(t, n, PAGE_EXECUTE_READWRITE, &oldProtect);
    t[0] = 0xFF; t[1] = 0x25; t[2] = 0x00; t[3] = 0x00; t[4] = 0x00; t[5] = 0x00;
    *(uint64_t*)(t + 6) = (uint64_t)hook;
    VirtualProtect(t, n, oldProtect, &oldProtect);
    FlushInstructionCache(GetCurrentProcess(), t, n);
    FlushInstructionCache(GetCurrentProcess(), tramp, 64);
    return tramp;
}

// ============================================================================
//  Хуки set_text
// ============================================================================
typedef void (*set_text_fn)(void* self, Il2CppString* value);

static set_text_fn g_orig_tmp_set_text = nullptr;
static set_text_fn g_orig_ugui_set_text = nullptr;

static void tmp_set_text_hook(void* self, Il2CppString* value)
{
    Il2CppString* v = translate_string(value);
    g_orig_tmp_set_text(self, v);
}

static void ugui_set_text_hook(void* self, Il2CppString* value)
{
    Il2CppString* v = translate_string(value);
    g_orig_ugui_set_text(self, v);
}

static void dump_hex(const char* label, void* addr, int len)
{
    uint8_t* p = (uint8_t*)addr;
    char line[512];
    int off = 0;
    for (int i = 0; i < len; i += 16)
    {
        off = 0;
        off += sprintf_s(line + off, sizeof(line) - off, "  %s+%02X: ", label, i);
        for (int j = 0; j < 16 && i + j < len; j++)
            off += sprintf_s(line + off, sizeof(line) - off, "%02X ", p[i + j]);
        logf("%s", line);
    }
}

// ============================================================================
//  Boot
// ============================================================================
static DWORD WINAPI boot_thread(LPVOID)
{
    Sleep(15000);
    logf("=== NekoparaRu bootstrap [" NKR_EDITION "] ===");
    logf("build: text collection %s", NKR_COLLECT_TEXT ? "ON (NekoparaRu\\Untranslated.txt)" : "OFF");

    // Загрузка словаря из NekoparaRu\Russian.json
    wchar_t dictPath[MAX_PATH];
    wcscpy_s(dictPath, g_baseDir);
    wcscat_s(dictPath, L"NekoparaRu\\Russian.json");
    load_dictionary_file(dictPath);

    // Загрузка динамических шаблонов из NekoparaRu\Patterns.txt
    wchar_t patPath[MAX_PATH];
    wcscpy_s(patPath, g_baseDir);
    wcscat_s(patPath, L"NekoparaRu\\Patterns.txt");
    load_patterns_file(patPath);

    // Загрузка уже собранных непереведённых строк (не теряем данные)
    load_existing_untranslated();

    g_gameAssembly = GetModuleHandleA("GameAssembly.dll");
    if (!g_gameAssembly) { logf("GameAssembly not loaded"); return 0; }

    __try
    {
        t_domain_get pdg = (t_domain_get)GetProcAddress(g_gameAssembly, "il2cpp_domain_get");
        t_thread_attach pta = (t_thread_attach)GetProcAddress(g_gameAssembly, "il2cpp_thread_attach");
        t_domain_get_assemblies pga = (t_domain_get_assemblies)GetProcAddress(g_gameAssembly, "il2cpp_domain_get_assemblies");
        t_assembly_get_image pgi = (t_assembly_get_image)GetProcAddress(g_gameAssembly, "il2cpp_assembly_get_image");
        t_image_get_name pgn = (t_image_get_name)GetProcAddress(g_gameAssembly, "il2cpp_image_get_name");
        t_class_from_name pcn = (t_class_from_name)GetProcAddress(g_gameAssembly, "il2cpp_class_from_name");
        t_class_get_method_from_name pgm = (t_class_get_method_from_name)GetProcAddress(g_gameAssembly, "il2cpp_class_get_method_from_name");
        t_method_get_name pmn = (t_method_get_name)GetProcAddress(g_gameAssembly, "il2cpp_method_get_name");
        p_string_chars = (t_string_chars)GetProcAddress(g_gameAssembly, "il2cpp_string_chars");
        p_string_length = (t_string_length)GetProcAddress(g_gameAssembly, "il2cpp_string_length");
        p_string_new = (t_string_new)GetProcAddress(g_gameAssembly, "il2cpp_string_new");
        p_string_new_utf16 = (t_string_new_utf16)GetProcAddress(g_gameAssembly, "il2cpp_string_new_utf16");

        logf("string API: chars=%p length=%p new=%p", (void*)p_string_chars, (void*)p_string_length, (void*)p_string_new);

        Il2CppDomain* dom = pdg ? pdg() : nullptr;
        if (!dom) { logf("domain null"); return 0; }
        if (pta) pta(dom);

        // Найти образы
        auto find_image = [&](const char* name) -> Il2CppImage* {
            if (!pga || !pgi || !pgn) return nullptr;
            size_t count = 0;
            Il2CppAssembly** asms = pga(dom, &count);
            for (size_t i = 0; i < count; i++) {
                const char* nm = pgn(pgi(asms[i]));
                if (nm && strcmp(nm, name) == 0) return pgi(asms[i]);
            }
            return nullptr;
        };

        // TMP_Text.set_text
        Il2CppImage* tmpImg = find_image("Unity.TextMeshPro.dll");
        if (tmpImg && pcn && pgm)
        {
            Il2CppClass* k = pcn(tmpImg, "TMPro", "TMP_Text");
            if (k)
            {
                const MethodInfo* m = pgm(k, "set_text", -1);
                if (m)
                {
                    void* mp = *(void**)m;
                    logf("hooking TMP_Text.set_text methodPointer=%p", mp);
                    dump_hex("tmp_set_text", mp, 32);
#if NKR_INSTALL_HOOKS
                    g_orig_tmp_set_text = (set_text_fn)install_detour(mp, (void*)tmp_set_text_hook);
                    logf("TMP_Text.set_text trampoline=%p", (void*)g_orig_tmp_set_text);
#endif
                }
            }
        }

        // UnityEngine.UI.Text.set_text
        Il2CppImage* uiImg = find_image("UnityEngine.UI.dll");
        if (uiImg && pcn && pgm)
        {
            Il2CppClass* k = pcn(uiImg, "UnityEngine.UI", "Text");
            if (k)
            {
                const MethodInfo* m = pgm(k, "set_text", -1);
                if (m)
                {
                    void* mp = *(void**)m;
                    logf("hooking Text.set_text methodPointer=%p", mp);
                    dump_hex("ugui_set_text", mp, 32);
#if NKR_INSTALL_HOOKS
                    g_orig_ugui_set_text = (set_text_fn)install_detour(mp, (void*)ugui_set_text_hook);
                    logf("Text.set_text trampoline=%p", (void*)g_orig_ugui_set_text);
#endif
                }
            }
        }
        logf("hooks installed: tmp=%p ugui=%p", (void*)g_orig_tmp_set_text, (void*)g_orig_ugui_set_text);
    }
    __except (EXCEPTION_EXECUTE_HANDLER)
    {
        logf("boot SEH exception code=0x%X", GetExceptionCode());
    }
    logf("=== bootstrap done ===");
    return 0;
}

// ============================================================================
//  DllMain
// ============================================================================
BOOL APIENTRY DllMain(HMODULE hModule, DWORD reason, LPVOID)
{
    if (reason == DLL_PROCESS_ATTACH)
    {
        DisableThreadLibraryCalls(hModule);
        InitializeCriticalSection(&g_logLock);
        wchar_t self[MAX_PATH];
        GetModuleFileNameW(hModule, self, MAX_PATH);
        wchar_t* slash = wcsrchr(self, L'\\');
        if (slash) { *(slash + 1) = L'\0'; }
        wcscpy_s(g_baseDir, self);
        wcscpy_s(g_logPath, self);
        wcscat_s(g_logPath, L"nkr_boot.log");
        g_logInit = true;
        load_real_version();
        CreateThread(nullptr, 0, boot_thread, nullptr, 0, nullptr);
#if NKR_COLLECT_TEXT
        CreateThread(nullptr, 0, flush_thread, nullptr, 0, nullptr);
#endif
    }
    return TRUE;
}
