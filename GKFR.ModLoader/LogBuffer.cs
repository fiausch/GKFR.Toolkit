using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Logging;

namespace GKFR.ModLoader
{
    internal sealed class LogLine
    {
        public LogLevel Level;
        public string Text;
    }

    /// <summary>Keeps the most recent BepInEx log lines in memory so the in-game Logs tab can show them.</summary>
    internal sealed class LogBuffer : ILogListener
    {
        public static readonly LogBuffer Instance = new LogBuffer();

        readonly List<LogLine> lines = new List<LogLine>();
        readonly object gate = new object();
        int capacity = 600;
        bool installed;

        public int Version { get; private set; }

        public static void Install(int capacity)
        {
            if (Instance.installed)
            {
                return;
            }

            Instance.capacity = Math.Max(100, capacity);
            Instance.SeedFromLogFile();
            Instance.installed = true;
            BepInEx.Logging.Logger.Listeners.Add(Instance);
        }

        public static void Uninstall()
        {
            if (Instance.installed)
            {
                BepInEx.Logging.Logger.Listeners.Remove(Instance);
                Instance.installed = false;
            }
        }

        public void LogEvent(object sender, LogEventArgs eventArgs)
        {
            string source = eventArgs.Source != null ? eventArgs.Source.SourceName : "?";
            string head = "[" + eventArgs.Level.ToString().PadRight(7) + ":" + source.PadLeft(12) + "] ";
            string body = eventArgs.Data != null ? eventArgs.Data.ToString() : "";
            string[] parts = body.Replace("\r", "").Split('\n');
            lock (gate)
            {
                for (int i = 0; i < parts.Length; i++)
                {
                    Add(eventArgs.Level, (i == 0 ? head : "    ") + parts[i]);
                }

                Version++;
            }
        }

        public void Dispose()
        {
        }

        void Add(LogLevel level, string text)
        {
            lines.Add(new LogLine { Level = level, Text = text });
            if (lines.Count > capacity)
            {
                lines.RemoveRange(0, lines.Count - capacity);
            }
        }

        public void Clear()
        {
            lock (gate)
            {
                lines.Clear();
                Version++;
            }
        }

        /// <summary>Lines at or above the given severity (Fatal=1 ... Debug=32): level 0 = everything.</summary>
        public List<LogLine> Snapshot(int minimum)
        {
            var result = new List<LogLine>();
            lock (gate)
            {
                for (int i = 0; i < lines.Count; i++)
                {
                    if (Matches(lines[i].Level, minimum))
                    {
                        result.Add(lines[i]);
                    }
                }
            }

            return result;
        }

        public static bool Matches(LogLevel level, int minimum)
        {
            switch (minimum)
            {
                case 1: return (level & (LogLevel.Fatal | LogLevel.Error | LogLevel.Warning | LogLevel.Message | LogLevel.Info)) != 0;
                case 2: return (level & (LogLevel.Fatal | LogLevel.Error | LogLevel.Warning)) != 0;
                case 3: return (level & (LogLevel.Fatal | LogLevel.Error)) != 0;
                default: return true;
            }
        }

        public string AsText(int minimum)
        {
            var sb = new StringBuilder();
            foreach (LogLine line in Snapshot(minimum))
            {
                sb.AppendLine(line.Text);
            }

            return sb.ToString();
        }

        /// <summary>Plugins that loaded before this one already logged to LogOutput.log: read its tail so the tab is not empty.</summary>
        void SeedFromLogFile()
        {
            try
            {
                string path = Path.Combine(Paths.BepInExRootPath, "LogOutput.log");
                if (!File.Exists(path))
                {
                    return;
                }

                string text;
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    long keep = 256 * 1024;
                    if (stream.Length > keep)
                    {
                        stream.Seek(-keep, SeekOrigin.End);
                    }

                    using (var reader = new StreamReader(stream))
                    {
                        text = reader.ReadToEnd();
                    }
                }

                LogLevel current = LogLevel.Info;
                foreach (string raw in text.Replace("\r", "").Split('\n'))
                {
                    if (raw.Length == 0)
                    {
                        continue;
                    }

                    if (raw[0] == '[')
                    {
                        current = ParseLevel(raw);
                    }

                    Add(current, raw);
                }

                Version++;
            }
            catch
            {
                // The log file is a convenience only.
            }
        }

        static LogLevel ParseLevel(string line)
        {
            if (line.StartsWith("[Fatal", StringComparison.Ordinal)) return LogLevel.Fatal;
            if (line.StartsWith("[Error", StringComparison.Ordinal)) return LogLevel.Error;
            if (line.StartsWith("[Warning", StringComparison.Ordinal)) return LogLevel.Warning;
            if (line.StartsWith("[Message", StringComparison.Ordinal)) return LogLevel.Message;
            if (line.StartsWith("[Debug", StringComparison.Ordinal)) return LogLevel.Debug;
            return LogLevel.Info;
        }
    }
}
