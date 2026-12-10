using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using HarmonyLib;
using UnityEngine;

namespace GKFR.ModLoader
{
    internal struct OpResult
    {
        public bool Ok;
        public string Message;

        public static OpResult Success(string message)
        {
            return new OpResult { Ok = true, Message = message };
        }

        public static OpResult Fail(string message)
        {
            return new OpResult { Ok = false, Message = message };
        }
    }

    /// <summary>Everything that changes plugins: enable, disable, load, unload, reload, delete.</summary>
    internal static class PluginOps
    {
        public static string DataFolder
        {
            get { return Path.Combine(Paths.BepInExRootPath, "GKFR.ModLoader"); }
        }

        public static string DumpFolder
        {
            get { return Path.Combine(DataFolder, "dumps"); }
        }

        public static string RemovedFolder
        {
            get { return Path.Combine(DataFolder, "removed"); }
        }

        // ---------------------------------------------------------------- enable / disable

        public static OpResult SetEnabled(ModEntry e, bool enable)
        {
            if (e.IsSelf)
            {
                return OpResult.Fail("The mod loader cannot disable itself.");
            }

            if (!e.IsPlugin)
            {
                return OpResult.Fail(e.DisplayName + " is a library. Plugins that need it load it automatically.");
            }

            string fileNote = "";
            if (enable)
            {
                if (e.FileDisabled && e.FileExists)
                {
                    string target = e.FilePath.Substring(0, e.FilePath.Length - ".disabled".Length);
                    if (File.Exists(target))
                    {
                        return OpResult.Fail("Cannot enable: " + Path.GetFileName(target) + " already exists.");
                    }

                    try
                    {
                        File.Move(e.FilePath, target);
                        e.FilePath = target;
                        e.FileDisabled = false;
                    }
                    catch (Exception ex)
                    {
                        return OpResult.Fail("Could not rename the file: " + ex.Message);
                    }
                }

                if (e.Loaded)
                {
                    SetRuntime(e, true);
                    return OpResult.Success(e.DisplayName + " enabled.");
                }

                OpResult load = Load(e.FilePath);
                return load.Ok ? OpResult.Success(e.DisplayName + " enabled and loaded.") : load;
            }

            if (e.Loaded)
            {
                SetRuntime(e, false);
            }

            fileNote = DisableFile(e);

            return OpResult.Success(e.DisplayName + " disabled" + fileNote + ". Its patches stay active until you UNLOAD it or restart.");
        }

        public static void SetAllEnabled(bool enable, out int changed, out int failed)
        {
            changed = 0;
            failed = 0;
            var snapshot = new List<ModEntry>(ModCatalog.All);
            for (int i = 0; i < snapshot.Count; i++)
            {
                ModEntry e = snapshot[i];
                if (e.IsSelf || !e.IsPlugin)
                {
                    continue;
                }

                bool isOn = e.State == ModState.Active;
                if (isOn == enable)
                {
                    continue;
                }

                OpResult r = SetEnabled(e, enable);
                if (r.Ok)
                {
                    changed++;
                }
                else
                {
                    failed++;
                }
            }
        }

        static void SetRuntime(ModEntry e, bool on)
        {
            IGkfrMod registered = ModCatalog.FindRegistered(e.Guid);
            if (registered != null)
            {
                registered.Enabled = on;
            }

            if (e.Info != null && e.Info.Instance != null)
            {
                e.Info.Instance.enabled = on;
            }
        }

        // ---------------------------------------------------------------- load

        /// <summary>Loads every BepInEx plugin found in a DLL into the running game.</summary>
        public static OpResult Load(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                return OpResult.Fail("File not found: " + path);
            }

            if (Chainloader.ManagerObject == null)
            {
                return OpResult.Fail("BepInEx is not ready yet.");
            }

            string key = ModCatalog.Key(path);
            Assembly assembly;
            try
            {
                assembly = Assembly.Load(File.ReadAllBytes(path));
            }
            catch (Exception ex)
            {
                string error = "Not a loadable .NET assembly: " + ex.Message;
                ModCatalog.LoadErrors[key] = error;
                return OpResult.Fail(error);
            }

            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t != null).ToArray();
                foreach (Exception inner in ex.LoaderExceptions)
                {
                    Plugin.Log.LogWarning("Type load problem in " + Path.GetFileName(path) + ": " + inner.Message);
                }
            }

            int loaded = 0;
            int found = 0;
            var problems = new List<string>();
            for (int i = 0; i < types.Length; i++)
            {
                Type type = types[i];
                if (type.IsAbstract || !typeof(BaseUnityPlugin).IsAssignableFrom(type))
                {
                    continue;
                }

                var meta = (BepInPlugin)Attribute.GetCustomAttribute(type, typeof(BepInPlugin), false);
                if (meta == null)
                {
                    continue;
                }

                found++;
                if (Chainloader.PluginInfos.ContainsKey(meta.GUID))
                {
                    problems.Add(meta.Name + " is already loaded.");
                    continue;
                }

                string missing = null;
                foreach (object attr in type.GetCustomAttributes(typeof(BepInDependency), true))
                {
                    var dep = (BepInDependency)attr;
                    bool hard = (dep.Flags & BepInDependency.DependencyFlags.HardDependency) != 0;
                    if (hard && !Chainloader.PluginInfos.ContainsKey(dep.DependencyGUID))
                    {
                        missing = dep.DependencyGUID;
                        break;
                    }
                }

                if (missing != null)
                {
                    string error = meta.Name + " needs the plugin '" + missing + "', which is not loaded.";
                    problems.Add(error);
                    ModCatalog.LoadErrors[meta.GUID] = error;
                    continue;
                }

                Component component = null;
                try
                {
                    component = Chainloader.ManagerObject.AddComponent(type);
                    var plugin = (BaseUnityPlugin)component;
                    PluginInfo info = plugin.Info;
                    SetInternal(info, "Location", path);
                    Chainloader.PluginInfos[meta.GUID] = info;
                    ModCatalog.LoadErrors.Remove(meta.GUID);
                    ModCatalog.LoadErrors.Remove(key);
                    loaded++;
                    Plugin.Log.LogInfo("Loaded " + meta.Name + " " + meta.Version + " from " + Path.GetFileName(path));
                }
                catch (Exception ex)
                {
                    if (component != null)
                    {
                        UnityEngine.Object.Destroy(component);
                    }

                    string error = meta.Name + " failed to start: " + (ex.InnerException ?? ex).Message;
                    problems.Add(error);
                    ModCatalog.LoadErrors[meta.GUID] = error;
                    Plugin.Log.LogError(error);
                }
            }

            if (found == 0)
            {
                string error = Path.GetFileName(path) + " contains no BepInEx plugin (it is probably a library).";
                ModCatalog.LoadErrors[key] = error;
                return OpResult.Fail(error);
            }

            if (loaded == 0)
            {
                return OpResult.Fail(string.Join(" ", problems.ToArray()));
            }

            string message = "Loaded " + loaded + " plugin" + (loaded == 1 ? "" : "s") + " from " + Path.GetFileName(path) + ".";
            if (problems.Count > 0)
            {
                message += " " + string.Join(" ", problems.ToArray());
            }

            return OpResult.Success(message);
        }

        /// <summary>Copies (optionally) a DLL into the plugins folder and loads it.</summary>
        public static OpResult InstallAndLoad(string source, bool copyToPlugins)
        {
            if (!File.Exists(source))
            {
                return OpResult.Fail("File not found: " + source);
            }

            string path = source;
            if (copyToPlugins && !IsInside(source, Paths.PluginPath))
            {
                string destination = Path.Combine(Paths.PluginPath, Path.GetFileName(source));
                if (File.Exists(destination) || File.Exists(destination + ".disabled"))
                {
                    return OpResult.Fail(Path.GetFileName(source) + " is already in the plugins folder. Select it in the list and use RELOAD instead.");
                }

                try
                {
                    File.Copy(source, destination, false);
                    path = destination;
                }
                catch (Exception ex)
                {
                    return OpResult.Fail("Could not copy into the plugins folder: " + ex.Message);
                }
            }

            return Load(path);
        }

        // ---------------------------------------------------------------- unload / reload / delete

        /// <summary>
        /// Stops a plugin: removes its Harmony patches and destroys its component. Mono cannot free the
        /// assembly itself, so the code stays in memory until the game restarts.
        /// </summary>
        /// <summary>Renames X.dll to X.dll.disabled so it is skipped on the next launch. Returns a note when that failed.</summary>
        static string DisableFile(ModEntry e)
        {
            if (!e.FileExists || e.FileDisabled)
            {
                return "";
            }

            try
            {
                string target = e.FilePath + ".disabled";
                if (File.Exists(target))
                {
                    File.Delete(target);
                }

                File.Move(e.FilePath, target);
                e.FilePath = target;
                e.FileDisabled = true;
                return "";
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Could not rename " + e.FileName + ": " + ex.Message);
                return " (the file is locked and could not be renamed, so it will load again next launch)";
            }
        }

        public static OpResult Unload(ModEntry e)
        {
            return Unload(e, true);
        }

        /// <summary>Stops the mod now. With keepOff (the default) it also stays off next launch; Reload passes false.</summary>
        public static OpResult Unload(ModEntry e, bool keepOff)
        {
            if (e.IsSelf)
            {
                return OpResult.Fail("The mod loader cannot unload itself.");
            }

            if (!e.Loaded)
            {
                return OpResult.Fail(e.DisplayName + " is not loaded.");
            }

            BaseUnityPlugin plugin = e.Info.Instance;
            Assembly assembly = plugin.GetType().Assembly;
            string guid = e.Guid;
            string name = e.DisplayName;

            int removed = 0;
            try
            {
                removed = Unpatch(assembly, guid);
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Unpatch failed for " + name + ": " + ex.Message);
            }

            try
            {
                plugin.enabled = false;
                UnityEngine.Object.Destroy(plugin);
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Destroying " + name + " failed: " + ex.Message);
            }

            Chainloader.PluginInfos.Remove(guid);
            Plugin.Log.LogInfo("Unloaded " + name + " (" + removed + " Harmony patches removed)");
            string note = keepOff ? DisableFile(e) : "";
            return OpResult.Success("Unloaded " + name + " (" + removed + " patches removed)" + (keepOff ? ", and it stays off next launch" : "") + note + ". ENABLE brings it back.");
        }

        public static OpResult Reload(ModEntry e)
        {
            if (e.IsSelf)
            {
                return OpResult.Fail("The mod loader cannot reload itself.");
            }

            if (!e.FileExists || e.FileDisabled)
            {
                return OpResult.Fail("Reload needs the plugin's .dll file to be enabled.");
            }

            string path = e.FilePath;
            string name = e.DisplayName;
            if (e.Loaded)
            {
                OpResult unloaded = Unload(e, false);
                if (!unloaded.Ok)
                {
                    return unloaded;
                }
            }

            OpResult result = Load(path);
            return result.Ok ? OpResult.Success("Reloaded " + name + " from disk.") : result;
        }

        /// <summary>Moves the file into BepInEx/GKFR.ModLoader/removed so it can be restored by hand.</summary>
        public static OpResult Delete(ModEntry e)
        {
            if (e.IsSelf)
            {
                return OpResult.Fail("The mod loader cannot remove itself.");
            }

            if (!e.FileExists)
            {
                return OpResult.Fail("There is no file on disk to remove.");
            }

            string name = e.DisplayName;
            string path = e.FilePath;
            if (e.Loaded)
            {
                Unload(e, false);
            }

            try
            {
                Directory.CreateDirectory(RemovedFolder);
                string target = Path.Combine(RemovedFolder, DateTime.Now.ToString("yyyyMMdd-HHmmss") + "_" + Path.GetFileName(path));
                File.Move(path, target);
                return OpResult.Success("Moved " + name + " to " + target);
            }
            catch (Exception ex)
            {
                return OpResult.Fail("Could not move the file: " + ex.Message);
            }
        }

        static int Unpatch(Assembly assembly, string guid)
        {
            int count = 0;
            var harmony = new Harmony("gkfr.modloader.unpatcher");
            var methods = new List<MethodBase>(Harmony.GetAllPatchedMethods());
            for (int i = 0; i < methods.Count; i++)
            {
                Patches patches = Harmony.GetPatchInfo(methods[i]);
                if (patches == null)
                {
                    continue;
                }

                var all = new List<Patch>();
                all.AddRange(patches.Prefixes);
                all.AddRange(patches.Postfixes);
                all.AddRange(patches.Transpilers);
                all.AddRange(patches.Finalizers);
                for (int j = 0; j < all.Count; j++)
                {
                    Patch patch = all[j];
                    MethodInfo method = patch.PatchMethod;
                    bool ours = patch.owner == guid ||
                                (method != null && method.DeclaringType != null && method.DeclaringType.Assembly == assembly);
                    if (!ours || method == null)
                    {
                        continue;
                    }

                    harmony.Unpatch(methods[i], method);
                    count++;
                }
            }

            return count;
        }

        // ---------------------------------------------------------------- helpers

        static void SetInternal(object target, string property, object value)
        {
            PropertyInfo prop = target.GetType().GetProperty(property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            MethodInfo setter = prop != null ? prop.GetSetMethod(true) : null;
            if (setter != null)
            {
                setter.Invoke(target, new[] { value });
            }
        }

        public static bool IsInside(string path, string folder)
        {
            if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(folder))
            {
                return false;
            }

            string full = ModCatalog.Key(path);
            string root = ModCatalog.Key(folder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return full.StartsWith(root, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Opens a folder (or the folder holding a file) in the system file manager and copies the path to the clipboard.</summary>
        public static OpResult Reveal(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return OpResult.Fail("Nothing to open.");
            }

            string folder = Directory.Exists(path) ? path : Path.GetDirectoryName(path);
            try
            {
                GUIUtility.systemCopyBuffer = path;
            }
            catch
            {
            }

            try
            {
                if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder))
                {
                    if (!(LinuxHost.IsWine && LinuxHost.OpenFolder(folder)))
                    {
                        Process.Start(folder);
                        if (LinuxHost.IsWine)
                        {
                            return OpResult.Success("Opened Wine's file window: your desktop's file manager is not reachable from the game (see the log).");
                        }
                    }
                }

                return OpResult.Success("Opened " + folder + " (path copied to the clipboard).");
            }
            catch (Exception ex)
            {
                return OpResult.Fail("Could not open a file manager here. Path copied to the clipboard: " + path + " (" + ex.Message + ")");
            }
        }
    }
}
