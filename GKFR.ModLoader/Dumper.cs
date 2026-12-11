using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using BepInEx;
using BepInEx.Bootstrap;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GKFR.ModLoader
{
    /// <summary>Text reports: installed mods, patched methods, logs and the live menu hierarchy.</summary>
    internal static class Dumper
    {
        static string Stamp()
        {
            return DateTime.Now.ToString("yyyyMMdd-HHmmss");
        }

        static string Save(string kind, string text)
        {
            Directory.CreateDirectory(PluginOps.DumpFolder);
            string path = Path.Combine(PluginOps.DumpFolder, kind + "-" + Stamp() + ".txt");
            File.WriteAllText(path, text, new UTF8Encoding(false));
            Plugin.Log.LogInfo("Saved " + kind + " dump: " + path);
            return path;
        }

        public static string SaveMods()
        {
            return Save("modlist", ModListText());
        }

        public static string SavePatches()
        {
            return Save("patches", PatchesText());
        }

        public static string SaveLogs()
        {
            return Save("log", LogBuffer.Instance.AsText(0));
        }

        public static string SaveMenu()
        {
            return Save("menu-ui", MenuText());
        }

        public static string SaveAll()
        {
            var sb = new StringBuilder();
            sb.AppendLine(ModListText());
            sb.AppendLine();
            sb.AppendLine(PatchesText());
            sb.AppendLine();
            sb.AppendLine("==== BepInEx log ====");
            sb.AppendLine(LogBuffer.Instance.AsText(0));
            sb.AppendLine();
            sb.AppendLine(MenuText());
            return Save("full-report", sb.ToString());
        }

        public static string Header()
        {
            var sb = new StringBuilder();
            sb.AppendLine("GKFR Mod Loader report - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("Mod loader  : " + Plugin.PluginVersion);
            sb.AppendLine("Game        : " + Application.productName + " " + Application.version);
            sb.AppendLine("Unity       : " + Application.unityVersion + " (" + Application.platform + ")");
            sb.AppendLine("BepInEx     : " + typeof(Chainloader).Assembly.GetName().Version);
            sb.AppendLine("System      : " + SystemInfo.operatingSystem);
            sb.AppendLine("Plugins     : " + Paths.PluginPath);
            return sb.ToString();
        }

        public static string ModListText()
        {
            var sb = new StringBuilder();
            sb.Append(Header());
            sb.AppendLine();
            sb.AppendLine("==== Mods ====");
            int libraries = 0;
            foreach (ModEntry e in ModCatalog.All)
            {
                if (!e.IsPlugin)
                {
                    libraries++;
                    continue;
                }

                sb.AppendLine("[" + e.State.ToString().ToUpperInvariant() + "] " + e.DisplayName + " " + e.Version);
                sb.AppendLine("    guid    : " + e.Guid);
                sb.AppendLine("    file    : " + (e.FileName.Length > 0 ? e.FileName : "(loaded from memory)"));
                if (e.FileExists)
                {
                    sb.AppendLine("    size    : " + e.Size + " bytes, modified " + e.Modified.ToString("yyyy-MM-dd HH:mm"));
                    sb.AppendLine("    sha256  : " + Sha256(e.FilePath));
                }

                if (e.Dependencies.Count > 0)
                {
                    sb.AppendLine("    depends : " + string.Join(", ", e.Dependencies.ToArray()));
                }

                if (!string.IsNullOrEmpty(e.Error))
                {
                    sb.AppendLine("    error   : " + e.Error);
                }
            }

            if (libraries > 0)
            {
                sb.AppendLine();
                sb.AppendLine("==== Libraries (DLLs without a plugin) ====");
                foreach (ModEntry e in ModCatalog.All)
                {
                    if (!e.IsPlugin)
                    {
                        sb.AppendLine(e.FileName + "  (" + e.Size + " bytes)");
                    }
                }
            }

            List<string> dependencyErrors = Chainloader.DependencyErrors;
            if (dependencyErrors != null && dependencyErrors.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("==== BepInEx dependency errors ====");
                foreach (string error in dependencyErrors)
                {
                    sb.AppendLine(error);
                }
            }

            return sb.ToString();
        }

        public static string PatchesText()
        {
            var sb = new StringBuilder();
            sb.Append(Header());
            sb.AppendLine();
            sb.AppendLine("==== Harmony patched methods ====");
            int methods = 0;
            try
            {
                var all = new List<MethodBase>(Harmony.GetAllPatchedMethods());
                all.Sort((a, b) => string.Compare(Describe(a), Describe(b), StringComparison.Ordinal));
                foreach (MethodBase method in all)
                {
                    Patches patches = Harmony.GetPatchInfo(method);
                    if (patches == null)
                    {
                        continue;
                    }

                    methods++;
                    sb.AppendLine(Describe(method));
                    AppendPatches(sb, "prefix    ", patches.Prefixes);
                    AppendPatches(sb, "postfix   ", patches.Postfixes);
                    AppendPatches(sb, "transpiler", patches.Transpilers);
                    AppendPatches(sb, "finalizer ", patches.Finalizers);
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("Could not read Harmony patch info: " + ex.Message);
            }

            sb.AppendLine();
            sb.AppendLine(methods + " patched methods.");
            return sb.ToString();
        }

        static void AppendPatches(StringBuilder sb, string kind, IEnumerable<Patch> patches)
        {
            foreach (Patch patch in patches)
            {
                string method = patch.PatchMethod != null
                    ? (patch.PatchMethod.DeclaringType != null ? patch.PatchMethod.DeclaringType.FullName + "." : "") + patch.PatchMethod.Name
                    : "?";
                sb.AppendLine("    " + kind + "  " + patch.owner + "  ->  " + method);
            }
        }

        static string Describe(MethodBase method)
        {
            return (method.DeclaringType != null ? method.DeclaringType.FullName : "?") + "::" + method.Name;
        }

        static string Sha256(string path)
        {
            try
            {
                using (SHA256 sha = SHA256.Create())
                using (FileStream stream = File.OpenRead(path))
                {
                    byte[] hash = sha.ComputeHash(stream);
                    var sb = new StringBuilder();
                    for (int i = 0; i < hash.Length; i++)
                    {
                        sb.Append(hash[i].ToString("x2"));
                    }

                    return sb.ToString();
                }
            }
            catch
            {
                return "(unreadable)";
            }
        }

        // ---------------------------------------------------------------- menu hierarchy

        /// <summary>Dumps every root canvas with anchors, sizes, text, sprites and navigation: useful for building more UI.</summary>
        public static string MenuText()
        {
            var sb = new StringBuilder();
            sb.AppendLine("==== UI hierarchy ====");
            try
            {
                Canvas[] canvases = UnityEngine.Object.FindObjectsOfType<Canvas>();
                Array.Sort(canvases, (a, b) => string.Compare(a.name, b.name, StringComparison.Ordinal));
                foreach (Canvas canvas in canvases)
                {
                    if (!canvas.isRootCanvas)
                    {
                        continue;
                    }

                    CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
                    sb.AppendLine();
                    sb.AppendLine("# Canvas '" + canvas.name + "' mode=" + canvas.renderMode + " sorting=" + canvas.sortingOrder +
                                  " scale=" + canvas.scaleFactor.ToString("0.###") +
                                  (scaler != null ? " reference=" + scaler.referenceResolution + " match=" + scaler.screenMatchMode : "") +
                                  " layer=" + canvas.gameObject.layer);
                    DumpTransform(sb, canvas.transform, 0);
                }

                sb.AppendLine();
                sb.AppendLine("Screen: " + Screen.width + "x" + Screen.height);
            }
            catch (Exception ex)
            {
                sb.AppendLine("Dump failed: " + ex);
            }

            return sb.ToString();
        }

        static void DumpTransform(StringBuilder sb, Transform t, int depth)
        {
            if (depth > 40)
            {
                return;
            }

            GameObject go = t.gameObject;
            sb.Append(' ', depth * 2).Append(go.name);
            if (!go.activeSelf)
            {
                sb.Append(" [inactive]");
            }

            var names = new List<string>();
            foreach (Component c in go.GetComponents<Component>())
            {
                if (c == null || c is Transform || c is CanvasRenderer)
                {
                    continue;
                }

                names.Add(c.GetType().Name);
            }

            if (names.Count > 0)
            {
                sb.Append("  {").Append(string.Join(", ", names.ToArray())).Append('}');
            }

            var rect = t as RectTransform;
            if (rect != null)
            {
                sb.Append("  rect[a=").Append(Fmt(rect.anchorMin)).Append('-').Append(Fmt(rect.anchorMax))
                  .Append(" pos=").Append(Fmt(rect.anchoredPosition)).Append(" size=").Append(Fmt(rect.rect.size)).Append(']');
            }

            var text = go.GetComponent<TMP_Text>();
            if (text != null)
            {
                string content = text.text ?? "";
                if (content.Length > 60)
                {
                    content = content.Substring(0, 60) + "...";
                }

                sb.Append("  text='").Append(content.Replace("\n", "\\n")).Append("' size=").Append(text.fontSize.ToString("0.#"))
                  .Append(" color=").Append(ColorUtility.ToHtmlStringRGBA(text.color))
                  .Append(" font=").Append(text.font != null ? text.font.name : "-");
            }

            var image = go.GetComponent<Image>();
            if (image != null)
            {
                sb.Append("  image[sprite=").Append(image.sprite != null ? image.sprite.name : "-").Append(" type=").Append(image.type)
                  .Append(" color=").Append(ColorUtility.ToHtmlStringRGBA(image.color)).Append(']');
            }

            var selectable = go.GetComponent<Selectable>();
            if (selectable != null)
            {
                Navigation nav = selectable.navigation;
                sb.Append("  selectable[inFiauschctable=").Append(selectable.inFiauschctable).Append(" nav=").Append(nav.mode);
                if (nav.mode == Navigation.Mode.Explicit)
                {
                    sb.Append(" up=").Append(Target(nav.selectOnUp)).Append(" down=").Append(Target(nav.selectOnDown))
                      .Append(" left=").Append(Target(nav.selectOnLeft)).Append(" right=").Append(Target(nav.selectOnRight));
                }

                sb.Append(" transition=").Append(selectable.transition).Append(']');
            }

            sb.AppendLine();
            for (int i = 0; i < t.childCount; i++)
            {
                DumpTransform(sb, t.GetChild(i), depth + 1);
            }
        }

        static string Target(Selectable s)
        {
            return s != null ? s.name : "-";
        }

        static string Fmt(Vector2 v)
        {
            return "(" + v.x.ToString("0.##") + "," + v.y.ToString("0.##") + ")";
        }
    }
}
