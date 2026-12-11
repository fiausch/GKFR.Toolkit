using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace GKFR.ModLoader
{
    /// <summary>
    /// When the game runs under Wine / Proton, the Windows file dialog and Explorer are Wine's own dated copies.
    /// This hands the job to the Linux desktop instead (kdialog / zenity for picking, xdg-open for folders) by
    /// starting a small shell script on the host with "start /unix". Everything falls back to the Windows way when that fails.
    /// </summary>
    internal static class LinuxHost
    {
        const string WorkDirWindows = "Z:\\tmp\\gkfr-modloader";
        const string WorkDirUnix = "/tmp/gkfr-modloader";

        // Tries the tool directly, then through the usual ways out of a Flatpak / Steam container.
        const string Launchers = "\"\" " +
            "\"/usr/lib/pressure-vessel/from-host/bin/steam-runtime-launch-client --alongside-steam --host --\" " +
            "\"steam-runtime-launch-client --alongside-steam --host --\" " +
            "\"flatpak-spawn --host\"";

        // Written to the log so a failure can be diagnosed: what the game's (container) side can see.
        const string DiagScript =
            "d=" + WorkDirUnix + "/diag.txt\n" +
            "{ echo \"uid: $(id -u)  container: ${PRESSURE_VESSEL_RUNTIME:-no}\"; " +
            "echo \"xdg-open: $(command -v xdg-open)  kdialog: $(command -v kdialog)  zenity: $(command -v zenity)\"; " +
            "echo \"launch-client: $(command -v steam-runtime-launch-client)\"; " +
            "ls /usr/lib/pressure-vessel/from-host/bin 2>&1 | head -5; " +
            "echo \"/run/host: $(ls /run/host 2>&1 | head -3 | tr '\\n' ' ')\"; } > \"$d\" 2>&1\n";

        static bool? isWine;

        [DllImport("ntdll.dll", EntryPoint = "wine_get_version", CallingConvention = CallingConvention.Cdecl)]
        static extern IntPtr WineGetVersion();

        [DllImport("kernel32.dll", EntryPoint = "wine_get_unix_file_name", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        static extern IntPtr WineGetUnixFileName(string dosPath);

        [DllImport("kernel32.dll", EntryPoint = "wine_get_dos_file_name", CallingConvention = CallingConvention.Cdecl)]
        static extern IntPtr WineGetDosFileName(byte[] unixPath);

        public static bool IsWine
        {
            get
            {
                if (isWine.HasValue)
                {
                    return isWine.Value;
                }

                try
                {
                    isWine = WineGetVersion() != IntPtr.Zero;
                }
                catch
                {
                    // The export can be missing in newer builds; Wine always maps the Linux root to Z:.
                    isWine = Directory.Exists("Z:\\usr") || Directory.Exists("Z:\\bin");
                }

                if (isWine.Value)
                {
                    Plugin.Log.LogInfo("Running under Wine/Proton: using the Linux desktop for file dialogs and folders.");
                }

                return isWine.Value;
            }
        }

        // ------------------------------------------------------------------ path conversion

        public static string ToUnix(string dosPath)
        {
            try
            {
                IntPtr p = WineGetUnixFileName(dosPath);
                if (p != IntPtr.Zero)
                {
                    return ReadUtf8(p);
                }
            }
            catch
            {
            }

            if (dosPath.Length > 2 && (dosPath[0] == 'Z' || dosPath[0] == 'z') && dosPath[1] == ':')
            {
                return dosPath.Substring(2).Replace('\\', '/');
            }

            return null;
        }

        public static string ToDos(string unixPath)
        {
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(unixPath + "\0");
                IntPtr p = WineGetDosFileName(bytes);
                if (p != IntPtr.Zero)
                {
                    return Marshal.PtrToStringUni(p);
                }
            }
            catch
            {
            }

            return "Z:" + unixPath.Replace('/', '\\');
        }

        static string ReadUtf8(IntPtr p)
        {
            int length = 0;
            while (Marshal.ReadByte(p, length) != 0)
            {
                length++;
            }

            var bytes = new byte[length];
            Marshal.Copy(p, bytes, 0, length);
            return Encoding.UTF8.GetString(bytes);
        }

        static string Quote(string s)
        {
            return "'" + s.Replace("'", "'\\''") + "'";
        }

        // ------------------------------------------------------------------ running scripts on the host

        static bool RunScript(string name, string body)
        {
            try
            {
                Directory.CreateDirectory(WorkDirWindows);
                File.WriteAllText(WorkDirWindows + "\\" + name, body.Replace("\r\n", "\n"), new UTF8Encoding(false));
                var info = new ProcessStartInfo("cmd.exe", "/c start /unix /bin/sh " + WorkDirUnix + "/" + name);
                info.UseShellExecute = false;
                info.CreateNoWindow = true;
                Process.Start(info);
                return true;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Could not start a host script: " + ex.Message);
                return false;
            }
        }

        static string WaitForFile(string name, int timeoutMs)
        {
            string path = WorkDirWindows + "\\" + name;
            int waited = 0;
            while (waited < timeoutMs)
            {
                if (File.Exists(path))
                {
                    try
                    {
                        return File.ReadAllText(path).Trim();
                    }
                    catch
                    {
                    }
                }

                Thread.Sleep(100);
                waited += 100;
            }

            return null;
        }

        static void Delete(string name)
        {
            try
            {
                File.Delete(WorkDirWindows + "\\" + name);
            }
            catch
            {
            }
        }

        // ------------------------------------------------------------------ folders

        /// <summary>Opens a folder in the desktop's default file manager (Dolphin, Nautilus...). False when that did not work.</summary>
        public static bool OpenFolder(string dosFolder)
        {
            string unix = ToUnix(dosFolder);
            if (unix == null)
            {
                return false;
            }

            Delete("open.txt");
            string script =
                "out=" + WorkDirUnix + "/open.txt\n" +
                "p=" + Quote(unix) + "\n" +
                "rm -f \"$out\"\n" +
                DiagScript +
                "res=fail\n" +
                "for pre in " + Launchers + "; do\n" +
                "  if $pre sh -c 'command -v xdg-open' >/dev/null 2>&1; then\n" +
                "    $pre xdg-open \"$p\" >/dev/null 2>&1 && res=ok && break\n" +
                "  fi\n" +
                "done\n" +
                "printf '%s' \"$res\" > \"$out.tmp\"; mv \"$out.tmp\" \"$out\"\n";
            if (!RunScript("open.sh", script))
            {
                return false;
            }

            string result = WaitForFile("open.txt", 4000);
            Plugin.Log.LogInfo("Open folder on the Linux desktop: " + (result ?? "no answer") + " (" + unix + ")");
            try
            {
                string diag = WorkDirWindows + "\\diag.txt";
                if (File.Exists(diag))
                {
                    Plugin.Log.LogInfo("Linux side diagnostics:\n" + File.ReadAllText(diag));
                }
            }
            catch
            {
            }

            return result == "ok";
        }

        // ------------------------------------------------------------------ file dialog

        /// <summary>
        /// Shows the desktop's own file dialog (kdialog or zenity). Returns the chosen Windows path, "" when cancelled,
        /// or null when no such dialog could be shown (the caller then uses another one).
        /// </summary>
        public static string PickDll(string dosStartFolder)
        {
            string start = string.IsNullOrEmpty(dosStartFolder) ? null : ToUnix(dosStartFolder);
            if (start == null)
            {
                start = "/";
            }

            Delete("pick.txt");
            string script =
                "out=" + WorkDirUnix + "/pick.txt\n" +
                "start=" + Quote(start) + "\n" +
                "rm -f \"$out\"\n" +
                DiagScript +
                "res=__NOTOOL__\n" +
                "for pre in " + Launchers + "; do\n" +
                "  if $pre sh -c 'command -v kdialog' >/dev/null 2>&1; then\n" +
                "    res=$($pre kdialog --getopenfilename \"$start/\" '*.dll|Mod plugins (*.dll)' --title 'Load mod' 2>/dev/null)\n" +
                "    break\n" +
                "  fi\n" +
                "  if $pre sh -c 'command -v zenity' >/dev/null 2>&1; then\n" +
                "    res=$($pre zenity --file-selection --title='Load mod' --filename=\"$start/\" --file-filter='Mod plugins | *.dll' 2>/dev/null)\n" +
                "    break\n" +
                "  fi\n" +
                "done\n" +
                "printf '%s' \"$res\" > \"$out.tmp\"; mv \"$out.tmp\" \"$out\"\n";
            if (!RunScript("pick.sh", script))
            {
                return null;
            }

            string result = WaitForFile("pick.txt", 10 * 60 * 1000);
            Plugin.Log.LogInfo("Linux file dialog answered: " + (result ?? "(no answer)"));
            if (result == null || result == "__NOTOOL__")
            {
                return null;
            }

            return result.Length == 0 ? "" : ToDos(result);
        }
    }
}
