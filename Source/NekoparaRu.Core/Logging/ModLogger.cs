using System;

namespace NekoparaRu.Core.Logging
{
    /// <summary>
    /// Простой логгер в файл (UTF-8) с уровнями. Безопасен в многопоточном окружении,
    /// не бросает исключений при ошибках записи.
    /// </summary>
    public class ModLogger
    {
        public enum Level { Debug = 0, Info = 1, Warn = 2, Error = 3 }

        private readonly string _path;
        private readonly object _lock = new object();

        public bool Enabled { get; set; } = true;
        public Level MinLevel { get; set; } = Level.Info;

        public ModLogger(string path)
        {
            _path = path;
        }

        public void Debug(string msg) => Write(Level.Debug, msg);
        public void Info(string msg) => Write(Level.Info, msg);
        public void Warn(string msg) => Write(Level.Warn, msg);
        public void Error(string msg) => Write(Level.Error, msg);
        public void Error(string msg, Exception ex) => Write(Level.Error, msg + " | " + ex);

        private void Write(Level lvl, string msg)
        {
            if (!Enabled || lvl < MinLevel || string.IsNullOrEmpty(_path)) return;
            lock (_lock)
            {
                try
                {
                    var dir = System.IO.Path.GetDirectoryName(_path);
                    if (!string.IsNullOrEmpty(dir)) System.IO.Directory.CreateDirectory(dir);
                    string line = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] [" + lvl + "] " + msg + Environment.NewLine;
                    System.IO.File.AppendAllText(_path, line, System.Text.Encoding.UTF8);
                }
                catch
                {
                    // логирование не должно ломать игру
                }
            }
        }
    }
}
