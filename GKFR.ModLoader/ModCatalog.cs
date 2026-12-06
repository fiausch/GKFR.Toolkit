using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using BepInEx.Bootstrap;
using Mono.Cecil;

namespace GKFR.ModLoader
{
    internal enum ModState
    {
        Active,
        Disabled,
        NotLoaded,
        Error,
        Library
    }

    /// <summary>One row of the mod list: a plugin (or library) DLL on disk and/or a plugin loaded this session.</summary>
    internal sealed class ModEntry
    {
        public string Guid = "";
        public string Name = "";
        public string Version = "";
        public string FilePath = "";
        public bool IsPlugin;
        public bool IsSelf;
        public bool FileDisabled;
        public PluginInfo Info;
        public string Error = "";
        public long Size;
        public DateTime Modified;
        public readonly List<string> Dependencies = new List<string>();

        public string FileName
        {
            get { return string.IsNullOrEmpty(FilePath) ? "" : Path.GetFileName(FilePath); }
        }

        public bool FileExists
        {
            get { return !string.IsNullOrEmpty(FilePath) && File.Exists(FilePath); }
        }

        public bool Loaded
        {
            get { return Info != null && Info.Instance != null; }
        }

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrEmpty(Name))
                {
                    return Name;
                }

                string file = FileName;
                if (file.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase))
                {
                    file = file.Substring(0, file.Length - ".disabled".Length);
                }

                return string.IsNullOrEmpty(file) ? Guid : file;
            }
        }

        public ModState State
        {
            get
            {
                if (!IsPlugin)
                {
                    return ModState.Library;
                }

                if (!string.IsNullOrEmpty(Error))
                {
                    return ModState.Error;
                }

                if (Loaded)
                {
                    return ModCatalog.IsRuntimeEnabled(this) ? ModState.Active : ModState.Disabled;
                }

                return FileDisabled ? ModState.Disabled : ModState.NotLoaded;
            }
        }
    }

    internal static class ModCatalog
    {
        sealed class FileMeta
        {
            public long Stamp;
            public bool IsPlugin;
            public string Guid = "";
            public string Name = "";
            public string Version = "";
            public readonly List<string> Dependencies = new List<string>();
        }

        public static readonly List<ModEntry> All = new List<ModEntry>();

        /// <summary>Errors from loading attempts, keyed by plugin GUID or file path.</summary>
        public static readonly Dictionary<string, string> LoadErrors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        static readonly Dictionary<string, FileMeta> metaCache = new Dictionary<string, FileMeta>(StringComparer.OrdinalIgnoreCase);

        public static bool IsRuntimeEnabled(ModEntry e)
        {
            IGkfrMod registered = FindRegistered(e.Guid);
            if (registered != null)
            {
                return registered.Enabled;
            }

            return e.Info != null && e.Info.Instance != null && e.Info.Instance.enabled;
        }

        public static IGkfrMod FindRegistered(string guid)
        {
            if (string.IsNullOrEmpty(guid))
            {
                return null;
            }

            var mods = GkfrModRegistry.Mods;
            for (int i = 0; i < mods.Count; i++)
            {
                if (mods[i].Id == guid)
                {
                    return mods[i];
                }
            }

            return null;
        }

        public static string Key(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return "";
            }

            try
            {
                return Path.GetFullPath(path);
            }
            catch
            {
                return path;
            }
        }

        public static void Refresh()
        {
            var list = new List<ModEntry>();
            var byPath = new Dictionary<string, ModEntry>(StringComparer.OrdinalIgnoreCase);

            string root = Paths.PluginPath;
            if (!string.IsNullOrEmpty(root) && Directory.Exists(root))
            {
                string[] files;
                try
                {
                    files = Directory.GetFiles(root, "*", SearchOption.AllDirectories);
                }
                catch
                {
                    files = new string[0];
                }

                Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < files.Length; i++)
                {
                    string file = files[i];
                    bool disabled = file.EndsWith(".dll.disabled", StringComparison.OrdinalIgnoreCase);
                    if (!disabled && !file.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var entry = new ModEntry { FilePath = file, FileDisabled = disabled };
                    FillFromFile(entry);
                    list.Add(entry);
                    byPath[Key(file)] = entry;
                }
            }

            var loaded = new List<PluginInfo>(Chainloader.PluginInfos.Values);
            for (int i = 0; i < loaded.Count; i++)
            {
                PluginInfo info = loaded[i];
                if (info == null || info.Metadata == null)
                {
                    continue;
                }

                string guid = info.Metadata.GUID;
                ModEntry entry = null;

                // Prefer the GUID: a loaded plugin whose file was renamed to .disabled still matches.
                for (int j = 0; j < list.Count; j++)
                {
                    if (list[j].IsPlugin && list[j].Info == null && string.Equals(list[j].Guid, guid, StringComparison.OrdinalIgnoreCase))
                    {
                        entry = list[j];
                        break;
                    }
                }

                if (entry == null)
                {
                    string location = Key(info.Location);
                    if (location.Length > 0)
                    {
                        byPath.TryGetValue(location, out entry);
                    }
                }

                if (entry == null)
                {
                    entry = new ModEntry { FilePath = info.Location ?? "" };
                    list.Add(entry);
                }

                entry.Info = info;
                entry.IsPlugin = true;
                entry.Guid = guid;
                entry.Name = info.Metadata.Name;
                entry.Version = info.Metadata.Version != null ? info.Metadata.Version.ToString() : "";
                entry.Dependencies.Clear();
                if (info.Dependencies != null)
                {
                    foreach (BepInDependency dep in info.Dependencies)
                    {
                        bool soft = (dep.Flags & BepInDependency.DependencyFlags.SoftDependency) != 0;
                        entry.Dependencies.Add(dep.DependencyGUID + (soft ? " (optional)" : " (required)"));
                    }
                }
            }

            for (int i = 0; i < list.Count; i++)
            {
                ModEntry entry = list[i];
                entry.IsSelf = string.Equals(entry.Guid, Plugin.PluginGuid, StringComparison.OrdinalIgnoreCase);
                string error;
                if (entry.IsPlugin && !entry.Loaded &&
                    (LoadErrors.TryGetValue(entry.Guid, out error) || LoadErrors.TryGetValue(Key(entry.FilePath), out error)))
                {
                    entry.Error = error;
                }
                else
                {
                    entry.Error = "";
                }
            }

            list.Sort(Compare);
            All.Clear();
            All.AddRange(list);
        }

        static int Compare(ModEntry a, ModEntry b)
        {
            int byState = Rank(a).CompareTo(Rank(b));
            if (byState != 0)
            {
                return byState;
            }

            return string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase);
        }

        static int Rank(ModEntry e)
        {
            switch (e.State)
            {
                case ModState.Error: return 0;
                case ModState.Active: return 1;
                case ModState.NotLoaded: return 2;
                case ModState.Disabled: return 3;
                default: return 4;
            }
        }

        static void FillFromFile(ModEntry entry)
        {
            try
            {
                var info = new FileInfo(entry.FilePath);
                entry.Size = info.Length;
                entry.Modified = info.LastWriteTime;
            }
            catch
            {
            }

            FileMeta meta = ReadMeta(entry.FilePath);
            entry.IsPlugin = meta.IsPlugin;
            entry.Guid = meta.Guid;
            entry.Name = meta.Name;
            entry.Version = meta.Version;
            entry.Dependencies.AddRange(meta.Dependencies);
        }

        /// <summary>Reads the BepInPlugin metadata straight from the DLL (without loading it) so disabled mods still get a name.</summary>
        static FileMeta ReadMeta(string path)
        {
            long stamp = 0;
            try
            {
                stamp = new FileInfo(path).LastWriteTimeUtc.Ticks;
            }
            catch
            {
            }

            FileMeta cached;
            if (metaCache.TryGetValue(path, out cached) && cached.Stamp == stamp)
            {
                return cached;
            }

            var meta = new FileMeta { Stamp = stamp };
            try
            {
                using (AssemblyDefinition asm = AssemblyDefinition.ReadAssembly(path))
                {
                    foreach (TypeDefinition type in asm.MainModule.GetTypes())
                    {
                        if (!type.HasCustomAttributes)
                        {
                            continue;
                        }

                        bool hasPlugin = false;
                        var typeDeps = new List<string>();
                        foreach (CustomAttribute attr in type.CustomAttributes)
                        {
                            string attrName = attr.AttributeType.FullName;
                            if (attrName == "BepInEx.BepInPlugin" && attr.ConstructorArguments.Count >= 3 && !hasPlugin)
                            {
                                hasPlugin = true;
                                meta.Guid = Convert.ToString(attr.ConstructorArguments[0].Value);
                                meta.Name = Convert.ToString(attr.ConstructorArguments[1].Value);
                                meta.Version = Convert.ToString(attr.ConstructorArguments[2].Value);
                            }
                            else if (attrName == "BepInEx.BepInDependency" && attr.ConstructorArguments.Count >= 1)
                            {
                                bool soft = false;
                                if (attr.ConstructorArguments.Count >= 2 && attr.ConstructorArguments[1].Value is int)
                                {
                                    soft = ((int)attr.ConstructorArguments[1].Value & (int)BepInDependency.DependencyFlags.SoftDependency) != 0;
                                }

                                typeDeps.Add(Convert.ToString(attr.ConstructorArguments[0].Value) + (soft ? " (optional)" : " (required)"));
                            }
                        }

                        if (hasPlugin)
                        {
                            meta.IsPlugin = true;
                            meta.Dependencies.AddRange(typeDeps);
                            break;
                        }
                    }
                }
            }
            catch
            {
                // Not a managed assembly (native library) or unreadable: treat as a plain library.
            }

            metaCache[path] = meta;
            return meta;
        }
    }
}
