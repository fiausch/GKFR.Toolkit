using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GKFR.TrackLoader
{
    /// <summary>
    /// Replaces one of the game's 16 tracks with a track from an AssetBundle ("track pack").
    ///
    /// How the game loads a track (see LoadingManager): it takes the track id from the cup data (for example "E2C3")
    /// and loads four additive scenes in a fixed order: E2C3_RENDERER, E2C3_GRAPH, E2C3_LD and finally E2C3.
    /// Each one goes through LoadingManager.SafeAddSceneAsync. This mod patches that method: when the requested
    /// scene belongs to a track that has an active pack, the scene is loaded from the pack's AssetBundle instead.
    /// Everything else (physics, karts, items, laps, UI) is the game's own code running on the custom scenes.
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.trackloader";
        public const string PluginName = "Fiausch GKFR Track Loader";
        public const string PluginVersion = "2.0.0";

        internal static Plugin Instance;
        internal static BepInEx.Logging.ManualLogSource Log;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<string> folderEntry;
        ConfigEntry<string> disabledEntry;
        ConfigEntry<KeyCode> windowKey;
        Harmony harmony;

        readonly List<TrackPack> packs = new List<TrackPack>();
        readonly Dictionary<string, TrackPack> bySlot = new Dictionary<string, TrackPack>(StringComparer.OrdinalIgnoreCase);
        readonly HashSet<string> disabledPacks = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Original thumbnails, so disabling the mod puts the game's own pictures back.
        readonly Dictionary<ChampionShipData, Sprite[]> originalSprites = new Dictionary<ChampionShipData, Sprite[]>();

        Rect windowRect = new Rect(60f, 90f, 640f, 460f);
        Vector2 scroll;
        bool showWindow;
        bool cursorWasVisible;
        CursorLockMode previousLock;
        string status = "";

        public string Id => PluginGuid;
        public string DisplayName => "Track Loader";
        public string Description => "Replaces a track with a custom one from a .gktrack AssetBundle in BepInEx/CustomTracks.";

        public bool Enabled
        {
            get => enabledEntry.Value;
            set
            {
                if (enabledEntry.Value == value)
                {
                    return;
                }

                enabledEntry.Value = value;
                ApplyPatches();
            }
        }

        public string TracksFolder
        {
            get
            {
                string folder = folderEntry.Value;
                if (string.IsNullOrEmpty(folder))
                {
                    folder = "CustomTracks";
                }

                return Path.IsPathRooted(folder) ? folder : Path.Combine(Paths.BepInExRootPath, folder);
            }
        }

        void Awake()
        {
            Instance = this;
            Log = Logger;
            enabledEntry = Config.Bind("General", "Enabled", true, "Load custom tracks.");
            folderEntry = Config.Bind("General", "TracksFolder", "CustomTracks",
                "Folder with .gktrack files. A relative path is relative to the BepInEx folder.");
            disabledEntry = Config.Bind("General", "DisabledPacks", "",
                "Names of track packs switched off in the window (comma separated). Managed by the window.");
            windowKey = Config.Bind("Input", "WindowKey", KeyCode.Home, "Opens the track pack window.");

            foreach (string name in disabledEntry.Value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                disabledPacks.Add(name.Trim());
            }

            Directory.CreateDirectory(TracksFolder);
            ApplyPatches();
            Logger.LogInfo(PluginName + " " + PluginVersion + " loaded. Put .gktrack files in " + TracksFolder + ". " + windowKey.Value + " opens the pack list.");
        }

        void OnDestroy()
        {
            RestoreSprites();
            UnloadPacks();
            if (showWindow)
            {
                SetWindow(false);
            }
        }

        // ------------------------------------------------------------------ patches

        void ApplyPatches()
        {
            if (Enabled)
            {
                if (harmony == null)
                {
                    harmony = new Harmony(PluginGuid);
                    var loading = AccessTools.Method(typeof(LoadingManager), "SafeAddSceneAsync");
                    if (loading != null)
                    {
                        harmony.Patch(loading, prefix: new HarmonyMethod(typeof(TrackPatches), nameof(TrackPatches.SafeAddScenePrefix)));
                    }
                    else
                    {
                        Logger.LogError("LoadingManager.SafeAddSceneAsync was not found: custom tracks cannot be loaded (game update?).");
                    }

                    // Times set on a custom track must never reach the real online leaderboards of the original track.
                    var addScore = AccessTools.Method(typeof(GkLeaderboardManager), nameof(GkLeaderboardManager.AddScore));
                    if (addScore != null)
                    {
                        harmony.Patch(addScore, prefix: new HarmonyMethod(typeof(TrackPatches), nameof(TrackPatches.AddScorePrefix)));
                    }

                    var localize = AccessTools.Method(typeof(ChampionShipData), nameof(ChampionShipData.Localize));
                    if (localize != null)
                    {
                        harmony.Patch(localize, postfix: new HarmonyMethod(typeof(TrackPatches), nameof(TrackPatches.LocalizePostfix)));
                    }
                }

                ScanPacks();
            }
            else if (harmony != null)
            {
                harmony.UnpatchSelf();
                harmony = null;
                RestoreSprites();
                UnloadPacks();
            }
        }

        // ------------------------------------------------------------------ packs

        public void ScanPacks()
        {
            RestoreSprites();
            UnloadPacks();

            string folder = TracksFolder;
            if (!Directory.Exists(folder))
            {
                status = "Folder not found: " + folder;
                return;
            }

            string[] files = Directory.GetFiles(folder, "*.gktrack", SearchOption.AllDirectories);
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            foreach (string file in files)
            {
                var pack = new TrackPack(file);
                pack.Open(Logger);
                pack.Disabled = disabledPacks.Contains(pack.Name);
                packs.Add(pack);
            }

            RebuildSlots();
            status = packs.Count + " pack(s) found in " + folder;
            Logger.LogInfo(status);
            RefreshThumbnailsOfLoadedCups();
        }

        void RebuildSlots()
        {
            bySlot.Clear();
            foreach (TrackPack pack in packs)
            {
                pack.Overridden = false;
                if (pack.Broken != null || pack.Disabled || string.IsNullOrEmpty(pack.Slot))
                {
                    continue;
                }

                if (bySlot.ContainsKey(pack.Slot))
                {
                    pack.Overridden = true;
                    continue;
                }

                bySlot[pack.Slot] = pack;
                Logger.LogInfo("Track " + pack.Slot + " will be replaced by '" + pack.Name + "'.");
            }
        }

        void UnloadPacks()
        {
            foreach (TrackPack pack in packs)
            {
                pack.Close();
            }

            packs.Clear();
            bySlot.Clear();
        }

        /// <summary>The active pack replacing a track id such as "E1C1", or null.</summary>
        internal static TrackPack PackForSlot(string slot)
        {
            TrackPack pack;
            if (Instance == null || !Instance.Enabled || string.IsNullOrEmpty(slot))
            {
                return null;
            }

            return Instance.bySlot.TryGetValue(slot, out pack) ? pack : null;
        }

        /// <summary>
        /// Swaps the name and thumbnail of replaced tracks in a cup. Called whenever the game localizes a cup,
        /// which is what fills in the track names shown in the menus.
        /// </summary>
        internal void ApplyCup(ChampionShipData cup)
        {
            if (cup == null || cup.Tracks == null)
            {
                return;
            }

            for (int i = 0; i < cup.Tracks.Length; i++)
            {
                TrackPack pack = PackForSlot(cup.Tracks[i]);
                if (pack == null)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(pack.TrackName) && cup.TracksName != null && i < cup.TracksName.Length)
                {
                    cup.TracksName[i] = pack.TrackName;
                }

                if (pack.Thumbnail != null && cup.Sprites != null && i < cup.Sprites.Length)
                {
                    if (!originalSprites.ContainsKey(cup))
                    {
                        originalSprites[cup] = (Sprite[])cup.Sprites.Clone();
                    }

                    cup.Sprites[i] = pack.Thumbnail;
                }
            }
        }

        void RefreshThumbnailsOfLoadedCups()
        {
            try
            {
                if (PlayerGameEntities.ChampionShipDataList == null)
                {
                    return;
                }

                foreach (ChampionShipData cup in PlayerGameEntities.ChampionShipDataList)
                {
                    ApplyCup(cup);
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning("Could not refresh the cup thumbnails: " + ex.Message);
            }
        }

        void RestoreSprites()
        {
            foreach (KeyValuePair<ChampionShipData, Sprite[]> pair in originalSprites)
            {
                if (pair.Key != null && pair.Key.Sprites != null)
                {
                    Array.Copy(pair.Value, pair.Key.Sprites, Math.Min(pair.Value.Length, pair.Key.Sprites.Length));
                }
            }

            originalSprites.Clear();
        }

        // ------------------------------------------------------------------ window

        void Update()
        {
            if (Input.GetKeyDown(windowKey.Value))
            {
                SetWindow(!showWindow);
            }
        }

        void SetWindow(bool open)
        {
            if (showWindow == open)
            {
                return;
            }

            showWindow = open;
            if (open)
            {
                cursorWasVisible = Cursor.visible;
                previousLock = Cursor.lockState;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = cursorWasVisible;
                Cursor.lockState = previousLock;
            }
        }

        void OnGUI()
        {
            if (showWindow)
            {
                windowRect = GUI.Window(0x54524B4C, windowRect, DrawWindow, "Fiausch Track Loader  " + windowKey.Value + " close");
            }
        }

        void DrawWindow(int id)
        {
            bool on = GUILayout.Toggle(Enabled, "Enabled");
            if (on != Enabled)
            {
                Enabled = on;
            }

            GUILayout.Label("Folder: " + TracksFolder);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Rescan folder", GUILayout.Width(130f)))
            {
                ScanPacks();
            }

            GUILayout.Label("Changes apply the next time a track loads.");
            GUILayout.EndHorizontal();
            GUILayout.Space(4f);

            scroll = GUILayout.BeginScrollView(scroll, GUILayout.ExpandHeight(true));
            if (packs.Count == 0)
            {
                GUILayout.Label("No .gktrack files found.");
            }

            foreach (TrackPack pack in packs)
            {
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.BeginHorizontal();
                bool packOn = GUILayout.Toggle(!pack.Disabled, " " + pack.Name, GUILayout.Width(240f));
                if (packOn == pack.Disabled)
                {
                    pack.Disabled = !packOn;
                    SaveDisabled();
                    RebuildSlots();
                    RefreshThumbnailsOfLoadedCups();
                }

                GUILayout.Label(pack.Broken != null ? "BROKEN" : string.IsNullOrEmpty(pack.Slot) ? "no track slot" : "replaces " + pack.Slot + (pack.Overridden ? " (overridden)" : ""));
                GUILayout.EndHorizontal();
                if (pack.Broken != null)
                {
                    GUILayout.Label(pack.Broken);
                }
                else
                {
                    string line = pack.TrackName + (string.IsNullOrEmpty(pack.Author) ? "" : "  by " + pack.Author) + "  -  " + pack.SceneCount + " scene(s)";
                    GUILayout.Label(line);
                }

                GUILayout.EndVertical();
            }

            GUILayout.EndScrollView();
            GUILayout.Label(status);
            GUI.DragWindow(new Rect(0f, 0f, 10000f, 24f));
        }

        void SaveDisabled()
        {
            var names = new List<string>();
            foreach (TrackPack pack in packs)
            {
                if (pack.Disabled)
                {
                    names.Add(pack.Name);
                }
            }

            disabledPacks.Clear();
            foreach (string name in names)
            {
                disabledPacks.Add(name);
            }

            disabledEntry.Value = string.Join(",", names.ToArray());
        }
    }

    /// <summary>One .gktrack file: an AssetBundle with the track's scenes plus optional text / picture next to it.</summary>
    internal sealed class TrackPack
    {
        static readonly string[] Roles = { "_RENDERER", "_GRAPH", "_LD" };

        readonly string file;
        AssetBundle bundle;
        string[] scenePaths = new string[0];

        public string Name;
        public string TrackName;
        public string Author = "";
        public string Slot = "";
        public string Broken;
        public bool Disabled;
        public bool Overridden;
        public Sprite Thumbnail;

        public int SceneCount
        {
            get { return scenePaths.Length; }
        }

        public TrackPack(string file)
        {
            this.file = file;
            Name = Path.GetFileNameWithoutExtension(file);
            TrackName = Name;
        }

        public void Open(BepInEx.Logging.ManualLogSource log)
        {
            try
            {
                ReadManifest();
                bundle = AssetBundle.LoadFromFile(file);
                if (bundle == null)
                {
                    Broken = "Could not open the AssetBundle (wrong Unity version or not a bundle).";
                    return;
                }

                if (!bundle.isStreamedSceneAssetBundle)
                {
                    Broken = "This bundle contains no scenes. Build a scene bundle (see mod_description.txt).";
                    return;
                }

                scenePaths = bundle.GetAllScenePaths();
                if (string.IsNullOrEmpty(Slot))
                {
                    // No manifest: a main scene named like a game track (E1C3...) says which one it replaces.
                    foreach (string path in scenePaths)
                    {
                        string scene = Path.GetFileNameWithoutExtension(path);
                        if (RoleOf(scene) == null && IsTrackId(scene))
                        {
                            Slot = scene.ToUpperInvariant();
                            break;
                        }
                    }
                }

                if (string.IsNullOrEmpty(Slot))
                {
                    log.LogWarning("Pack '" + Name + "' does not say which track it replaces (add 'replaces = E1C1' to " + Path.ChangeExtension(file, ".txt") + ").");
                }
                else if (FindScene(null) == null)
                {
                    Broken = "No main scene found in the bundle.";
                }

                LoadThumbnail();
            }
            catch (Exception ex)
            {
                Broken = ex.Message;
                log.LogWarning("Pack '" + Name + "' failed to open: " + ex);
            }
        }

        public void Close()
        {
            try
            {
                if (bundle != null)
                {
                    bundle.Unload(false);
                }
            }
            catch
            {
            }

            bundle = null;
            if (Thumbnail != null)
            {
                UnityEngine.Object.Destroy(Thumbnail);
                Thumbnail = null;
            }
        }

        /// <summary>Which of the track's four scenes a scene name is: "_RENDERER", "_GRAPH", "_LD", or null for the main scene.</summary>
        public static string RoleOf(string sceneName)
        {
            foreach (string role in Roles)
            {
                if (sceneName.EndsWith(role, StringComparison.OrdinalIgnoreCase))
                {
                    return role;
                }
            }

            return null;
        }

        /// <summary>The scene path inside the bundle for a role (null = main scene). Null when the pack has no such scene.</summary>
        public string FindScene(string role)
        {
            string main = null;
            foreach (string path in scenePaths)
            {
                string scene = Path.GetFileNameWithoutExtension(path);
                string sceneRole = RoleOf(scene);
                if (role != null)
                {
                    if (string.Equals(sceneRole, role, StringComparison.OrdinalIgnoreCase))
                    {
                        return path;
                    }
                }
                else if (sceneRole == null)
                {
                    if (string.Equals(scene, Slot, StringComparison.OrdinalIgnoreCase))
                    {
                        return path;
                    }

                    if (main == null)
                    {
                        main = path;
                    }
                }
            }

            return role == null ? main : null;
        }

        static bool IsTrackId(string name)
        {
            foreach (string id in Enum.GetNames(typeof(TrackId)))
            {
                if (id != "NONE" && id != "COUNT" && string.Equals(id, name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        // The optional "<pack>.txt" next to the bundle: lines of "key = value" (replaces, name, author).
        void ReadManifest()
        {
            string manifest = Path.ChangeExtension(file, ".txt");
            if (!File.Exists(manifest))
            {
                return;
            }

            foreach (string raw in File.ReadAllLines(manifest, Encoding.UTF8))
            {
                string line = raw.Trim();
                int eq = line.IndexOf('=');
                if (line.Length == 0 || line[0] == '#' || eq < 1)
                {
                    continue;
                }

                string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                string value = line.Substring(eq + 1).Trim();
                if (key == "replaces" || key == "slot")
                {
                    Slot = value.ToUpperInvariant();
                }
                else if (key == "name")
                {
                    TrackName = value;
                }
                else if (key == "author")
                {
                    Author = value;
                }
            }

            if (!string.IsNullOrEmpty(Slot) && !IsTrackId(Slot))
            {
                Broken = "'" + Slot + "' is not a game track. Use E1C1 ... E4C4.";
            }
        }

        void LoadThumbnail()
        {
            string picture = Path.ChangeExtension(file, ".png");
            if (!File.Exists(picture))
            {
                return;
            }

            var texture = new Texture2D(2, 2);
            if (texture.LoadImage(File.ReadAllBytes(picture)))
            {
                Thumbnail = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            }
        }

        /// <summary>Loads one of the pack's scenes additively (the same way the game loads its own).</summary>
        public IEnumerator LoadScene(string role, bool setActive)
        {
            string path = FindScene(role);
            if (path == null)
            {
                yield break;
            }

            AsyncOperation op = SceneManager.LoadSceneAsync(path, LoadSceneMode.Additive);
            if (op == null)
            {
                yield break;
            }

            yield return op;
            if (setActive)
            {
                Scene scene = SceneManager.GetSceneByName(Path.GetFileNameWithoutExtension(path));
                if (scene.IsValid())
                {
                    SceneManager.SetActiveScene(scene);
                }
            }
        }
    }

    internal static class TrackPatches
    {
        /// <summary>
        /// LoadingManager.SafeAddSceneAsync(string sceneName, bool setActive) is an iFiauschtor: calling it only builds the
        /// coroutine. The prefix swaps that coroutine for one that loads from the pack, and skips the original.
        /// </summary>
        public static bool SafeAddScenePrefix(string sceneName, bool setActive, ref IEnumerator __result)
        {
            try
            {
                string role = TrackPack.RoleOf(sceneName);
                string slot = role == null ? sceneName : sceneName.Substring(0, sceneName.Length - role.Length);
                TrackPack pack = Plugin.PackForSlot(slot);
                if (pack == null)
                {
                    return true;
                }

                Plugin.Log.LogInfo("Loading " + sceneName + " from the pack '" + pack.Name + "'.");
                __result = pack.LoadScene(role, setActive);
                return false;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Custom track failed, using the original: " + ex.Message);
                return true;
            }
        }

        /// <summary>GkLeaderboardManager.AddScore(grandPrixId, trackId, time, code): skipped for replaced tracks.</summary>
        public static bool AddScorePrefix(int grandPrixId, int trackId)
        {
            try
            {
                var cups = PlayerGameEntities.ChampionShipDataList;
                if (cups != null && grandPrixId >= 0 && grandPrixId < cups.Count && trackId >= 0 && trackId < cups[grandPrixId].Tracks.Length)
                {
                    TrackPack pack = Plugin.PackForSlot(cups[grandPrixId].Tracks[trackId]);
                    if (pack != null)
                    {
                        Plugin.Log.LogInfo("Not uploading the time: " + cups[grandPrixId].Tracks[trackId] + " is the custom track '" + pack.Name + "'.");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Leaderboard check failed: " + ex.Message);
            }

            return true;
        }

        public static void LocalizePostfix(ChampionShipData __instance)
        {
            if (Plugin.Instance != null)
            {
                Plugin.Instance.ApplyCup(__instance);
            }
        }
    }
}
