using System;
using System.IO;
using BepInEx;
using UnityEngine;

namespace GKFR.ModLoader
{
    /// <summary>
    /// The small F1 window: a plain list of mods with Enable / Disable and Unload buttons, plus loading a mod from a file.
    /// Everything else (logs, dumps, search...) lives in the MOD LOADER screen of the main menu.
    /// </summary>
    internal sealed class QuickWindow
    {
        const int WindowId = 0x474B4652;

        Rect rect = new Rect(36f, 70f, 600f, 540f);
        Vector2 scroll;
        bool open;
        bool cursorWasVisible;
        CursorLockMode previousLock;
        string loadPath = "";
        string status = "";
        bool statusIsError;

        public bool IsOpen
        {
            get { return open; }
        }

        public void Toggle()
        {
            SetOpen(!open);
        }

        void SetOpen(bool value)
        {
            if (open == value)
            {
                return;
            }

            open = value;
            if (open)
            {
                cursorWasVisible = Cursor.visible;
                previousLock = Cursor.lockState;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                ModCatalog.Refresh();
            }
            else
            {
                Cursor.visible = cursorWasVisible;
                Cursor.lockState = previousLock;
            }
        }

        public void OnGUI()
        {
            if (!open)
            {
                return;
            }

            rect = GUI.Window(WindowId, rect, Draw, "GARFIELD KART  -  MODS  (" + Settings.WindowKey.Value + " closes)");
        }

        void Draw(int id)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Refresh", GUILayout.Width(90f)))
            {
                ModCatalog.Refresh();
                Say("Rescanned the plugins folder.", false);
            }

            if (GUILayout.Button("Load mod...", GUILayout.Width(110f)))
            {
                PickAndLoad();
            }

            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Path:", GUILayout.Width(40f));
            loadPath = GUILayout.TextField(loadPath ?? "");
            if (GUILayout.Button("Load", GUILayout.Width(70f)))
            {
                LoadFromPath(loadPath.Trim().Trim('"'));
            }

            GUILayout.EndHorizontal();
            GUILayout.Space(4f);

            scroll = GUILayout.BeginScrollView(scroll, GUILayout.ExpandHeight(true));
            int shown = 0;
            for (int i = 0; i < ModCatalog.All.Count; i++)
            {
                ModEntry e = ModCatalog.All[i];
                if (!e.IsPlugin)
                {
                    continue;
                }

                shown++;
                DrawRow(e);
            }

            if (shown == 0)
            {
                GUILayout.Label("No mods found in BepInEx/plugins.");
            }

            GUILayout.EndScrollView();

            GUILayout.Space(4f);
            Color old = GUI.contentColor;
            GUI.contentColor = statusIsError ? new Color(1f, 0.45f, 0.4f) : new Color(0.6f, 0.95f, 0.5f);
            GUILayout.Label(status);
            GUI.contentColor = old;

            if (GUILayout.Button("Close"))
            {
                SetOpen(false);
            }

            GUI.DragWindow(new Rect(0f, 0f, 10000f, 24f));
        }

        void DrawRow(ModEntry e)
        {
            GUILayout.BeginHorizontal(GUI.skin.box);

            string label = e.DisplayName + (string.IsNullOrEmpty(e.Version) ? "" : "  v" + e.Version);
            if (e.IsSelf)
            {
                label += "  (this loader)";
            }

            GUILayout.Label(label, GUILayout.ExpandWidth(true));
            ModState state = e.State;
            Color old = GUI.contentColor;
            GUI.contentColor = state == ModState.Active ? new Color(0.6f, 0.95f, 0.5f)
                : state == ModState.Error ? new Color(1f, 0.45f, 0.4f)
                : new Color(1f, 0.82f, 0.28f);
            GUILayout.Label(state.ToString().ToUpperInvariant(), GUILayout.Width(90f));
            GUI.contentColor = old;

            bool canToggle = !e.IsSelf && state != ModState.Error;
            bool on = state == ModState.Active;
            GUI.enabled = canToggle;
            if (GUILayout.Button(on ? "Disable" : "Enable", GUILayout.Width(80f)))
            {
                Run(PluginOps.SetEnabled(e, !on));
            }

            GUI.enabled = !e.IsSelf && e.Loaded;
            if (GUILayout.Button("Unload", GUILayout.Width(80f)))
            {
                Run(PluginOps.Unload(e));
            }

            GUI.enabled = true;
            GUILayout.EndHorizontal();
        }

        void Run(OpResult result)
        {
            Say(result.Message, !result.Ok);
            ModCatalog.Refresh();
        }

        void Say(string message, bool error)
        {
            status = message ?? "";
            statusIsError = error;
            if (!string.IsNullOrEmpty(status))
            {
                if (error)
                {
                    Plugin.Log.LogWarning(status);
                }
                else
                {
                    Plugin.Log.LogInfo(status);
                }
            }
        }

        void PickAndLoad()
        {
            string picked = null;
            try
            {
                string start = Settings.LastFolder.Value;
                if (string.IsNullOrEmpty(start) || !Directory.Exists(start))
                {
                    start = Paths.PluginPath;
                }

                if (LinuxHost.IsWine)
                {
                    picked = LinuxHost.PickDll(start);
                }

                if (picked == null && NativeWindow.Supported)
                {
                    picked = NativeWindow.PickDll(start);
                }
            }
            catch (Exception ex)
            {
                Say("The system file dialog is not available: " + ex.Message + " Type the path instead.", true);
                return;
            }

            if (picked == null)
            {
                Say("No file dialog available here: type the path of the .dll instead.", true);
                return;
            }

            if (picked.Length == 0)
            {
                Say("No file chosen.", false);
                return;
            }

            loadPath = picked;
            LoadFromPath(picked);
        }

        void LoadFromPath(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                Say("File not found: " + path, true);
                return;
            }

            string folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(folder))
            {
                Settings.LastFolder.Value = folder;
            }

            Run(PluginOps.InstallAndLoad(path, Settings.CopyOnLoad.Value));
        }
    }
}
