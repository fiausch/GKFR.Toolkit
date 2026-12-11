using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Logging;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GKFR.ModLoader
{
    /// <summary>
    /// The in-game mod loader. It lives inside the main menu's own canvas, is opened by a button cloned from the
    /// menu's Credits button and is driven by the game's own controller / keyboard navigation.
    /// </summary>
    internal sealed class ModLoaderScreen : MonoBehaviour
    {
        enum Mode { Mods, Logs, Tools, Browser }

        enum Filter { All, Active, Disabled, Problems }

        const int LogPageSize = 20;
        static readonly string[] LogLevelNames = { "ALL", "INFO+", "WARN+", "ERRORS" };

        public static ModLoaderScreen Instance { get; private set; }

        public static bool IsOpen
        {
            get { return Instance != null && Instance.isOpen; }
        }

        MenuHDMain menu;
        Button menuButton;
        bool built;
        bool isOpen;
        UiStyle style;
        RectTransform root;
        RectTransform panel;
        Mode mode = Mode.Mods;

        // header / footer
        TextMeshProUGUI subtitle;
        TextMeshProUGUI statusText;
        readonly Btn[] tabs = new Btn[3];
        Btn backBtn;

        // pages
        GameObject modsPage, logsPage, toolsPage, browserPage;
        GameObject modsBar, logsBar, browserBar;

        // mods page
        Btn searchBtn, filterBtn, refreshBtn, loadBtn, browseBtn;
        ListView modList;
        TextMeshProUGUI detailText;
        readonly Btn[] detailBtns = new Btn[5];
        readonly List<ModEntry> visible = new List<ModEntry>();
        ModEntry focused;
        ListRow focusedRow;
        string query = "";
        Filter filter = Filter.All;

        // logs page
        Btn levelBtn, olderBtn, newerBtn, clearBtn, copyBtn, saveBtn;
        TextMeshProUGUI logText, logInfo;
        int logLevel, logPage, lastLogVersion;
        float nextLogRefresh;

        // tools page
        ListView toolList;

        // browser page
        ListView browseList;
        Btn upBtn, drivesBtn, cancelBtn;
        TextMeshProUGUI pathText;
        string browseDir;

        // keyboard search
        bool typing;
        int typingStartFrame;
        int unlockFrame = -1;
        bool inputLocked;

        // ------------------------------------------------------------------ attach to the main menu

        public static void Attach(MenuHDMain menu)
        {
            if (Instance != null && Instance.menu == menu)
            {
                return;
            }

            var go = new GameObject("GKFR_ModLoaderScreen", typeof(RectTransform));
            go.layer = menu.gameObject.layer;
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(menu.transform, false);
            Ui.Stretch(rt);
            go.SetActive(false);

            var screen = go.AddComponent<ModLoaderScreen>();
            screen.menu = menu;
            Instance = screen;
            screen.CreateMenuButton();
            if (Settings.AllowDragDrop.Value)
            {
                NativeWindow.InstallDragDrop();
            }
        }

        public static void OnMainMenuEnter(MenuHDMain main)
        {
            if (Instance != null && Instance.menu == main)
            {
                Instance.CloseSilently();
            }
        }

        public static void OnMainMenuExit(MenuHDMain main)
        {
            if (Instance != null && Instance.menu == main)
            {
                Instance.CloseSilently();
            }
        }

        void CreateMenuButton()
        {
            Button[] buttons = MainMenuAccess.Buttons(menu);
            if (buttons == null || buttons.Length < 2)
            {
                Plugin.Log.LogWarning("Main menu has no buttons to clone: the MOD LOADER button was not added.");
                return;
            }

            // Clone the Credits button (the one before Quit) so the new entry has exactly the same look and animation.
            Button quit = buttons[buttons.Length - 1];
            Button anchor = buttons.Length > 6 ? buttons[6] : buttons[buttons.Length - 2];
            if (anchor == null || quit == null)
            {
                return;
            }

            Transform parent = anchor.transform.parent;
            GameObject copy = Instantiate(anchor.gameObject, parent);
            copy.name = "GKFR_ModLoaderButton";
            copy.transform.SetSiblingIndex(anchor.transform.GetSiblingIndex() + 1);
            menuButton = copy.GetComponent<Button>();
            menuButton.onClick.RemoveAllListeners();
            menuButton.onClick.AddListener(Open);

            foreach (TextMeshProUGUI label in copy.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                label.text = "MOD LOADER";
            }

            // When the menu positions buttons by hand (no layout group), continue the spacing and push Quit down.
            if (parent.GetComponent<LayoutGroup>() == null)
            {
                var anchorRect = (RectTransform)anchor.transform;
                var quitRect = (RectTransform)quit.transform;
                var copyRect = (RectTransform)copy.transform;
                Vector2 step = quitRect.anchoredPosition - anchorRect.anchoredPosition;
                copyRect.anchoredPosition = quitRect.anchoredPosition;
                quitRect.anchoredPosition = quitRect.anchoredPosition + step;
            }

            Ui.SetNav(anchor, null, menuButton, null, null);
            Ui.SetNav(menuButton, anchor, quit, null, null);
            Ui.SetNav(quit, menuButton, null, null, null);
            Plugin.Log.LogInfo("Added the MOD LOADER button to the main menu.");
        }

        // ------------------------------------------------------------------ open / close

        void Open()
        {
            gameObject.SetActive(true);
            if (!built)
            {
                try
                {
                    Build();
                }
                catch (Exception ex)
                {
                    Plugin.Log.LogError("Could not build the mod loader screen: " + ex);
                    gameObject.SetActive(false);
                    return;
                }
            }

            isOpen = true;
            filter = Filter.All;
            query = "";
            SetStatus("", false);
            SetMode(Mode.Mods, true);
        }

        public void HandleCancel()
        {
            if (typing)
            {
                StopTyping();
                return;
            }

            if (mode == Mode.Browser)
            {
                SetMode(Mode.Mods, true);
                return;
            }

            Close();
        }

        void Close()
        {
            CloseSilently();
            if (menuButton != null)
            {
                Select(menuButton);
            }
        }

        void CloseSilently()
        {
            ReleaseInput();
            typing = false;
            isOpen = false;
            gameObject.SetActive(false);
        }

        static void Select(Selectable target)
        {
            try
            {
                if (target != null && GkEventSystem.Current != null)
                {
                    GkEventSystem.Current.SelectButton(target, 0);
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Could not move focus: " + ex.Message);
            }
        }

        // ------------------------------------------------------------------ building the UI

        static Color Parse(string html, Color fallback)
        {
            Color color;
            return ColorUtility.TryParseHtmlString(html, out color) ? color : fallback;
        }

        UiStyle MakeStyle(float unit)
        {
            var s = new UiStyle { U = unit };
            s.Text = Parse(Settings.TextColor.Value, new Color(1f, 0.96f, 0.82f));
            s.Accent = Parse(Settings.AccentColor.Value, new Color(1f, 0.55f, 0.12f));
            s.Gold = Parse(Settings.GoldColor.Value, new Color(1f, 0.82f, 0.28f));
            Color panelColor = Parse(Settings.PanelColor.Value, new Color(0.16f, 0.08f, 0.04f));
            s.TextDim = new Color(s.Text.r, s.Text.g, s.Text.b, 0.65f);
            s.Good = new Color(0.55f, 0.9f, 0.4f);
            s.Warn = new Color(1f, 0.82f, 0.28f);
            s.Bad = new Color(1f, 0.38f, 0.32f);
            s.Backdrop = new Color(0f, 0f, 0f, 0.8f);
            s.Panel = new Color(panelColor.r, panelColor.g, panelColor.b, 0.97f);
            s.Row = new Color(panelColor.r * 1.6f, panelColor.g * 1.6f, panelColor.b * 1.6f, 1f);
            s.RowHot = s.Accent;

            Button[] buttons = MainMenuAccess.Buttons(menu);
            TextMeshProUGUI label = null;
            Image art = null;
            if (buttons != null && buttons.Length > 0 && buttons[0] != null)
            {
                label = buttons[0].GetComponentInChildren<TextMeshProUGUI>(true);
                art = buttons[0].targetGraphic as Image;
            }

            if (label == null)
            {
                label = menu.GetComponentInChildren<TextMeshProUGUI>(true);
            }

            if (label != null)
            {
                s.Font = label.font;
                s.FontMaterial = label.fontSharedMaterial;
            }

            if (Settings.UseGameButtonSprite.Value && art != null && art.sprite != null && art.type == Image.Type.Sliced)
            {
                s.ButtonSprite = art.sprite;
                s.ButtonSpriteType = Image.Type.Sliced;
                s.Button = Color.white;
                s.ButtonHot = new Color(1f, 0.9f, 0.5f, 1f);
                s.ButtonOff = new Color(0.5f, 0.5f, 0.5f, 0.6f);

                Button source = buttons[0];
                Button template = buttons.Length > 6 ? buttons[6] : buttons[buttons.Length - 2];
                s.Template = template != null ? template.gameObject : null;
                s.HasSource = true;
                s.SourceTransition = source.transition;
                s.SourceColors = source.colors;
                s.SourceSprites = source.spriteState;
                s.SourceTriggers = source.animationTriggers;
                Animator animator = source.GetComponent<Animator>();
                s.SourceController = animator != null ? animator.runtimeAnimatorController : null;
                Plugin.Log.LogInfo("Main menu button highlight: transition=" + source.transition +
                                   ", animator=" + (animator != null) + ", highlightedSprite=" +
                                   (source.spriteState.highlightedSprite != null ? source.spriteState.highlightedSprite.name : "none"));
            }
            else
            {
                s.Button = new Color(s.Accent.r * 0.6f, s.Accent.g * 0.6f, s.Accent.b * 0.6f, 1f);
                s.ButtonHot = s.Accent;
                s.ButtonOff = new Color(0.25f, 0.15f, 0.1f, 0.8f);
            }

            return s;
        }

        void Build()
        {
            root = (RectTransform)transform;
            float height = root.rect.height;
            if (height < 100f)
            {
                height = Screen.height;
            }

            style = MakeStyle(height / 1080f);
            float u = style.U;

            Ui.MakeImage(root, "Backdrop", style.Backdrop);
            panel = Ui.Rect("Panel", root);
            Ui.Anchor(panel, 0.05f, 0.05f, 0.95f, 0.95f);
            var panelImage = panel.gameObject.AddComponent<Image>();
            panelImage.color = style.Panel;
            panelImage.raycastTarget = false;

            // title
            TextMeshProUGUI title = Ui.MakeText(panel, style, "Title", "MOD LOADER", 56f * u, style.Gold, TextAlignmentOptions.Left);
            Ui.Anchor(title.rectTransform, 0.03f, 0.915f, 0.5f, 0.985f);
            subtitle = Ui.MakeText(panel, style, "Subtitle", "", 26f * u, style.TextDim, TextAlignmentOptions.Right);
            Ui.Anchor(subtitle.rectTransform, 0.45f, 0.915f, 0.97f, 0.985f);

            // tabs
            RectTransform tabRow = Ui.Rect("Tabs", panel);
            Ui.Anchor(tabRow, 0.03f, 0.835f, 0.97f, 0.905f);
            string[] tabNames = { "MODS", "LOGS", "TOOLS" };
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                tabs[i] = Ui.MakeButton(tabRow, style, "Tab" + tabNames[i], tabNames[i], 34f * u, () => OnTabSubmit(index));
                Ui.Span(tabs[i].Rect, i * (230f * u + 64f * u), 230f * u, 2f * u);
                var hook = tabs[i].Rect.gameObject.AddComponent<SelectHook>();
                hook.Selected = () => OnTabFocus(index);
            }

            backBtn = Ui.MakeButton(tabRow, style, "Back", "BACK", 34f * u, Close);
            Ui.SpanRight(backBtn.Rect, 0f, 230f * u, 2f * u);

            BuildModsPage(u);
            BuildLogsPage(u);
            BuildToolsPage(u);
            BuildBrowserPage(u);

            // footer
            statusText = Ui.MakeText(panel, style, "Status", "", 26f * u, style.Text, TextAlignmentOptions.Left);
            Ui.Anchor(statusText.rectTransform, 0.03f, 0.015f, 0.47f, 0.075f);
            TextMeshProUGUI hint = Ui.MakeText(panel, style, "Hint", "MOVE: arrows / D-pad     SELECT: Enter / A     BACK: Esc / B", 22f * u, style.TextDim, TextAlignmentOptions.Right);
            Ui.Anchor(hint.rectTransform, 0.5f, 0.015f, 0.97f, 0.075f);

            built = true;
        }

        RectTransform NewBar(string name)
        {
            RectTransform bar = Ui.Rect(name, panel);
            Ui.Anchor(bar, 0.03f, 0.755f, 0.97f, 0.825f);
            return bar;
        }

        RectTransform NewBody(string name)
        {
            RectTransform body = Ui.Rect(name, panel);
            Ui.Anchor(body, 0.03f, 0.085f, 0.97f, 0.745f);
            return body;
        }

        Btn BarButton(RectTransform bar, string name, string text, float x, float width, Action action)
        {
            float u = style.U;
            Btn b = Ui.MakeButton(bar, style, name, text, 28f * u, action);
            Ui.Span(b.Rect, x * u, width * u, 2f * u);
            return b;
        }

        void BuildModsPage(float u)
        {
            RectTransform bar = NewBar("ModsBar");
            modsBar = bar.gameObject;
            searchBtn = BarButton(bar, "Search", "SEARCH", 0f, 400f, ToggleTyping);
            filterBtn = BarButton(bar, "Filter", "FILTER: ALL", 464f, 240f, CycleFilter);
            refreshBtn = BarButton(bar, "Refresh", "REFRESH", 768f, 190f, () => { RefreshMods(); SetStatus("Rescanned the plugins folder.", false); });
            loadBtn = BarButton(bar, "Load", "LOAD MOD...", 1022f, 270f, OnLoadMod);
            browseBtn = BarButton(bar, "Browse", "BROWSE", 1356f, 200f, () => SetMode(Mode.Browser, true));

            RectTransform body = NewBody("ModsPage");
            modsPage = body.gameObject;

            modList = new ListView(style, body, "List", 56f * u, true, 0.24f);
            Ui.Anchor(modList.Root, 0f, 0f, 0.58f, 1f);

            RectTransform detail = Ui.Rect("Detail", body);
            Ui.Anchor(detail, 0.6f, 0f, 1f, 1f);
            Image detailBg = detail.gameObject.AddComponent<Image>();
            detailBg.color = style.Row;
            detailBg.raycastTarget = false;

            float buttonHeight = 52f * u;
            float gap = 8f * u;
            float pad = 12f * u;
            string[] names = { "DISABLE", "RELOAD", "UNLOAD", "REMOVE", "OPEN FOLDER" };
            Action[] actions = { OnToggle, OnReload, OnUnload, OnRemove, OnOpenFolder };
            for (int i = 0; i < detailBtns.Length; i++)
            {
                Btn b = Ui.MakeButton(detail, style, "Action" + i, names[i], 28f * u, actions[i]);
                int slot = detailBtns.Length - 1 - i; // first button on top
                b.Rect.anchorMin = new Vector2(0f, 0f);
                b.Rect.anchorMax = new Vector2(1f, 0f);
                float y = pad + slot * (buttonHeight + gap);
                b.Rect.offsetMin = new Vector2(pad, y);
                b.Rect.offsetMax = new Vector2(-pad, y + buttonHeight);
                detailBtns[i] = b;
            }

            detailText = Ui.MakeText(detail, style, "Info", "", 25f * u, style.Text, TextAlignmentOptions.TopLeft);
            detailText.enableWordWrapping = true;
            detailText.overflowMode = TextOverflowModes.Truncate;
            detailText.rectTransform.offsetMin = new Vector2(pad, pad * 2f + detailBtns.Length * (buttonHeight + gap));
            detailText.rectTransform.offsetMax = new Vector2(-pad, -pad);
        }

        void BuildLogsPage(float u)
        {
            RectTransform bar = NewBar("LogsBar");
            logsBar = bar.gameObject;
            levelBtn = BarButton(bar, "Level", "LEVEL: ALL", 0f, 270f, CycleLogLevel);
            olderBtn = BarButton(bar, "Older", "OLDER", 334f, 180f, () => { logPage++; BuildLogs(); });
            newerBtn = BarButton(bar, "Newer", "NEWER", 578f, 180f, () => { logPage--; BuildLogs(); });
            clearBtn = BarButton(bar, "Clear", "CLEAR", 822f, 180f, () => { LogBuffer.Instance.Clear(); logPage = 0; BuildLogs(); SetStatus("Log view cleared (the log file is untouched).", false); });
            copyBtn = BarButton(bar, "Copy", "COPY", 1066f, 180f, CopyLogs);
            saveBtn = BarButton(bar, "Save", "SAVE", 1310f, 180f, () => RunSave("log", Dumper.SaveLogs));

            RectTransform body = NewBody("LogsPage");
            logsPage = body.gameObject;
            Image bg = Ui.MakeImage(body, "Bg", style.Row);
            bg.raycastTarget = false;
            logText = Ui.MakeText(body, style, "Text", "", 22f * u, style.Text, TextAlignmentOptions.TopLeft);
            Ui.Anchor(logText.rectTransform, 0.01f, 0.08f, 0.99f, 0.99f);
            logText.overflowMode = TextOverflowModes.Truncate;
            logInfo = Ui.MakeText(body, style, "Info", "", 22f * u, style.TextDim, TextAlignmentOptions.Left);
            Ui.Anchor(logInfo.rectTransform, 0.01f, 0f, 0.99f, 0.08f);
        }

        void BuildToolsPage(float u)
        {
            RectTransform body = NewBody("ToolsPage");
            toolsPage = body.gameObject;
            toolList = new ListView(style, body, "List", 56f * u, false, 0.62f);
            Ui.Anchor(toolList.Root, 0f, 0f, 1f, 1f);
        }

        void BuildBrowserPage(float u)
        {
            RectTransform bar = NewBar("BrowserBar");
            browserBar = bar.gameObject;
            upBtn = BarButton(bar, "Up", "UP", 0f, 150f, BrowseUp);
            drivesBtn = BarButton(bar, "Drives", "DRIVES", 214f, 200f, () => { browseDir = null; BuildBrowser(); });
            cancelBtn = BarButton(bar, "Cancel", "CANCEL", 478f, 200f, () => SetMode(Mode.Mods, true));
            pathText = Ui.MakeText(bar, style, "Path", "", 24f * u, style.TextDim, TextAlignmentOptions.Left);
            pathText.rectTransform.anchorMin = new Vector2(0f, 0f);
            pathText.rectTransform.anchorMax = new Vector2(1f, 1f);
            pathText.rectTransform.offsetMin = new Vector2(740f * u, 0f);
            pathText.rectTransform.offsetMax = new Vector2(0f, 0f);

            RectTransform body = NewBody("BrowserPage");
            browserPage = body.gameObject;
            browseList = new ListView(style, body, "List", 52f * u, true, 0.2f);
            Ui.Anchor(browseList.Root, 0f, 0f, 1f, 1f);
        }

        // ------------------------------------------------------------------ modes and navigation

        void OnTabFocus(int index)
        {
            // Moving focus across the tabs previews them; the focus itself stays on the tab.
            Mode wanted = index == 0 ? Mode.Mods : index == 1 ? Mode.Logs : Mode.Tools;
            bool sameGroup = (wanted == Mode.Mods && mode == Mode.Browser);
            if (wanted != mode && !sameGroup && isOpen)
            {
                SetMode(wanted, false);
            }
        }

        void OnTabSubmit(int index)
        {
            Select(EntryPoint());
        }

        Selectable EntryPoint()
        {
            switch (mode)
            {
                case Mode.Mods: return modList.First != null ? modList.First : searchBtn.Button;
                case Mode.Logs: return levelBtn.Button;
                case Mode.Tools: return toolList.First;
                default: return browseList.First != null ? browseList.First : upBtn.Button;
            }
        }

        Selectable ToolbarFirst()
        {
            switch (mode)
            {
                case Mode.Mods: return searchBtn.Button;
                case Mode.Logs: return levelBtn.Button;
                case Mode.Tools: return toolList.First;
                default: return upBtn.Button;
            }
        }

        void SetMode(Mode next, bool moveFocus)
        {
            StopTyping();
            mode = next;
            modsPage.SetActive(next == Mode.Mods);
            modsBar.SetActive(next == Mode.Mods);
            logsPage.SetActive(next == Mode.Logs);
            logsBar.SetActive(next == Mode.Logs);
            toolsPage.SetActive(next == Mode.Tools);
            browserPage.SetActive(next == Mode.Browser);
            browserBar.SetActive(next == Mode.Browser);

            int active = next == Mode.Logs ? 1 : next == Mode.Tools ? 2 : 0;
            for (int i = 0; i < tabs.Length; i++)
            {
                tabs[i].Highlight.Normal = i == active ? style.Gold : style.Text;
                tabs[i].Label.color = tabs[i].Highlight.Normal;
            }

            switch (next)
            {
                case Mode.Mods: RefreshMods(); break;
                case Mode.Logs: logPage = 0; BuildLogs(); break;
                case Mode.Tools: BuildTools(); break;
                case Mode.Browser: OpenBrowser(); break;
            }

            Rewire();
            if (moveFocus)
            {
                Select(EntryPoint());
            }
        }

        void Rewire()
        {
            Selectable t0 = tabs[0].Button, t1 = tabs[1].Button, t2 = tabs[2].Button, back = backBtn.Button;
            Selectable down = ToolbarFirst();
            Ui.Nav(t0, null, down, null, t1);
            Ui.Nav(t1, null, down, t0, t2);
            Ui.Nav(t2, null, down, t1, back);
            Ui.Nav(back, null, down, t2, null);
            Selectable tabAbove = mode == Mode.Logs ? t1 : mode == Mode.Tools ? t2 : t0;

            switch (mode)
            {
                case Mode.Mods:
                {
                    Selectable first = modList.First;
                    Selectable[] bar = { searchBtn.Button, filterBtn.Button, refreshBtn.Button, loadBtn.Button, browseBtn.Button };
                    for (int i = 0; i < bar.Length; i++)
                    {
                        Ui.Nav(bar[i], tabAbove, first, i > 0 ? bar[i - 1] : null, i < bar.Length - 1 ? bar[i + 1] : null);
                    }

                    modList.Wire(searchBtn.Button, detailBtns[0].Button);
                    RewireDetail();
                    break;
                }
                case Mode.Logs:
                {
                    Selectable[] bar = { levelBtn.Button, olderBtn.Button, newerBtn.Button, clearBtn.Button, copyBtn.Button, saveBtn.Button };
                    for (int i = 0; i < bar.Length; i++)
                    {
                        Ui.Nav(bar[i], tabAbove, null, i > 0 ? bar[i - 1] : null, i < bar.Length - 1 ? bar[i + 1] : null);
                    }

                    break;
                }
                case Mode.Tools:
                    toolList.Wire(t2, null);
                    break;
                case Mode.Browser:
                {
                    Selectable first = browseList.First;
                    Selectable[] bar = { upBtn.Button, drivesBtn.Button, cancelBtn.Button };
                    for (int i = 0; i < bar.Length; i++)
                    {
                        Ui.Nav(bar[i], tabAbove, first, i > 0 ? bar[i - 1] : null, i < bar.Length - 1 ? bar[i + 1] : null);
                    }

                    browseList.Wire(upBtn.Button, null);
                    break;
                }
            }
        }

        void RewireDetail()
        {
            Selectable left = focusedRow != null && focusedRow.Btn != null ? (Selectable)focusedRow.Btn.Button : modList.First;
            for (int i = 0; i < detailBtns.Length; i++)
            {
                Ui.Nav(detailBtns[i].Button,
                    i > 0 ? detailBtns[i - 1].Button : loadBtn.Button,
                    i < detailBtns.Length - 1 ? detailBtns[i + 1].Button : null,
                    left, null);
            }
        }

        // ------------------------------------------------------------------ status line

        void SetStatus(string message, bool error)
        {
            if (statusText == null)
            {
                return;
            }

            statusText.color = error ? style.Bad : style.Good;
            // Long messages (paths) would run into the key hints; the full text goes to the log.
            string shown = message ?? "";
            if (shown.Length > 52)
            {
                shown = shown.Substring(0, 49) + "...";
            }

            statusText.text = Ui.Escape(shown);
            if (!string.IsNullOrEmpty(message))
            {
                if (error)
                {
                    Plugin.Log.LogWarning(message);
                }
                else
                {
                    Plugin.Log.LogInfo(message);
                }
            }
        }

        void Report(OpResult result)
        {
            SetStatus(result.Message, !result.Ok);
        }

        // ------------------------------------------------------------------ popups (the game's own)

        void Confirm(string message, Action onYes)
        {
            try
            {
                PopupManager.OpenPopup(message, PopupHD.POPUP_TYPE.YES_NO_QUESTION, PopupHD.POPUP_PRIORITY.NORMAL, null,
                    reason =>
                    {
                        if (reason == PopupHD.CLOSE_REASON.VALIDATE)
                        {
                            onYes();
                        }
                    }, 0f, null);
            }
            catch (Exception ex)
            {
                SetStatus("Could not open the confirmation popup: " + ex.Message, true);
            }
        }

        // ------------------------------------------------------------------ MODS tab

        string KeyOf(ModEntry e)
        {
            return e.Guid.Length > 0 ? e.Guid : e.FilePath;
        }

        bool Matches(ModEntry e)
        {
            switch (filter)
            {
                case Filter.Active:
                    if (e.State != ModState.Active) return false;
                    break;
                case Filter.Disabled:
                    if (e.State != ModState.Disabled && e.State != ModState.NotLoaded) return false;
                    break;
                case Filter.Problems:
                    if (e.State != ModState.Error) return false;
                    break;
            }

            if (query.Length == 0)
            {
                return true;
            }

            return e.DisplayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   e.Guid.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   e.FileName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        void RefreshMods()
        {
            ModCatalog.Refresh();
            BuildModList();
            UpdateSubtitle();
        }

        void UpdateSubtitle()
        {
            int active = 0, off = 0, errors = 0, libraries = 0, plugins = 0;
            foreach (ModEntry e in ModCatalog.All)
            {
                switch (e.State)
                {
                    case ModState.Active: active++; plugins++; break;
                    case ModState.Disabled:
                    case ModState.NotLoaded: off++; plugins++; break;
                    case ModState.Error: errors++; plugins++; break;
                    default: libraries++; break;
                }
            }

            subtitle.text = plugins + " mods  -  " + active + " active  -  " + off + " off  -  " + errors + " errors  -  " + libraries + " libraries";
        }

        string StateLabel(ModEntry e)
        {
            switch (e.State)
            {
                case ModState.Active: return "<color=#" + Ui.Hex(style.Good) + ">ACTIVE</color>";
                case ModState.Disabled: return "<color=#" + Ui.Hex(style.Warn) + ">DISABLED</color>";
                case ModState.NotLoaded: return "<color=#" + Ui.Hex(style.Gold) + ">NOT LOADED</color>";
                case ModState.Error: return "<color=#" + Ui.Hex(style.Bad) + ">ERROR</color>";
                default: return "LIBRARY";
            }
        }

        void BuildModList()
        {
            string keep = focused != null ? KeyOf(focused) : null;
            modList.Clear();
            visible.Clear();
            focused = null;
            focusedRow = null;

            ListRow keepRow = null;
            foreach (ModEntry entry in ModCatalog.All)
            {
                if (!Matches(entry))
                {
                    continue;
                }

                ModEntry e = entry;
                visible.Add(e);
                string left = Ui.Escape(e.DisplayName);
                if (e.Version.Length > 0)
                {
                    left += " <size=75%><color=#" + Ui.Hex(style.TextDim) + ">v" + Ui.Escape(e.Version) + "</color></size>";
                }

                if (e.IsSelf)
                {
                    left += " <size=75%><color=#" + Ui.Hex(style.TextDim) + ">(this loader)</color></size>";
                }

                ListRow row = null;
                row = modList.Add(left, StateLabel(e), () => { focused = e; OnToggle(); }, () => OnRowFocus(e, row), e);
                if (keep != null && KeyOf(e) == keep)
                {
                    keepRow = row;
                }
            }

            ShowDetail(null);
            if (visible.Count == 0)
            {
                detailText.text = "<color=#" + Ui.Hex(style.TextDim) + ">No mods match.\nCheck the filter and search, or use LOAD MOD... to add one.</color>";
            }

            Rewire();
            if (keepRow != null && isOpen && mode == Mode.Mods)
            {
                Select(keepRow.Btn.Button);
            }
        }

        void OnRowFocus(ModEntry e, ListRow row)
        {
            focused = e;
            focusedRow = row;
            ShowDetail(e);
            RewireDetail();
        }

        void ShowDetail(ModEntry e)
        {
            bool plugin = e != null && e.IsPlugin && !e.IsSelf;
            bool active = e != null && e.State == ModState.Active;
            detailBtns[0].Text = active ? "DISABLE" : "ENABLE";
            detailBtns[0].InFiauschctable = plugin;
            detailBtns[1].InFiauschctable = plugin && e.FileExists && !e.FileDisabled;
            detailBtns[2].InFiauschctable = plugin && e.Loaded;
            detailBtns[3].InFiauschctable = e != null && !e.IsSelf && e.FileExists;
            detailBtns[4].InFiauschctable = e != null && e.FilePath.Length > 0;

            if (e == null)
            {
                detailText.text = "";
                return;
            }

            string dim = Ui.Hex(style.TextDim);
            var sb = new StringBuilder();
            sb.Append("<size=130%><color=#").Append(Ui.Hex(style.Gold)).Append('>').Append(Ui.Escape(e.DisplayName)).Append("</color></size>\n");
            sb.Append("<color=#").Append(dim).Append('>').Append(e.IsPlugin ? "Plugin" : "Library").Append(e.Version.Length > 0 ? "  v" + e.Version : "").Append("</color>\n");
            sb.Append("Status: ").Append(StateLabel(e)).Append('\n');
            if (e.Guid.Length > 0)
            {
                sb.Append("<color=#").Append(dim).Append(">ID  </color>").Append(Ui.Escape(e.Guid)).Append('\n');
            }

            sb.Append("<color=#").Append(dim).Append(">File  </color>").Append(Ui.Escape(e.FileName.Length > 0 ? e.FileName : "(loaded from memory)")).Append('\n');
            if (e.FileExists)
            {
                sb.Append("<color=#").Append(dim).Append(">Size  </color>").Append((e.Size / 1024).ToString("N0")).Append(" KB   ")
                  .Append(e.Modified.ToString("yyyy-MM-dd HH:mm")).Append('\n');
            }

            if (e.Dependencies.Count > 0)
            {
                sb.Append("<color=#").Append(dim).Append(">Needs  </color>").Append(Ui.Escape(string.Join(", ", e.Dependencies.ToArray()))).Append('\n');
            }

            sb.Append('\n').Append("<size=85%><color=#").Append(dim).Append('>');
            switch (e.State)
            {
                case ModState.Active:
                    sb.Append("DISABLE pauses it and stops it loading next launch. UNLOAD stops it right now (removes its patches) and keeps it off next launch.");
                    break;
                case ModState.Disabled:
                    sb.Append("ENABLE brings it back immediately (loading it if it was off at startup).");
                    break;
                case ModState.NotLoaded:
                    sb.Append("On disk but not running this session. ENABLE or RELOAD loads it now.");
                    break;
                case ModState.Error:
                    sb.Append(Ui.Escape(e.Error));
                    break;
                default:
                    sb.Append("Support library, loaded by the plugins that need it.");
                    break;
            }

            sb.Append("</color></size>");
            detailText.text = sb.ToString();
        }

        void AfterAction(OpResult result)
        {
            Report(result);
            RefreshMods();
        }

        void OnToggle()
        {
            if (focused == null)
            {
                return;
            }

            if (focused.IsSelf || !focused.IsPlugin)
            {
                Report(PluginOps.SetEnabled(focused, true));
                return;
            }

            AfterAction(PluginOps.SetEnabled(focused, focused.State != ModState.Active));
        }

        void OnReload()
        {
            if (focused != null)
            {
                AfterAction(PluginOps.Reload(focused));
            }
        }

        void OnUnload()
        {
            ModEntry e = focused;
            if (e == null)
            {
                return;
            }

            Confirm("Unload " + e.DisplayName + "?\n\nIts patches are removed and it stops running. The file stays, so it loads again next launch.",
                () => AfterAction(PluginOps.Unload(e)));
        }

        void OnRemove()
        {
            ModEntry e = focused;
            if (e == null)
            {
                return;
            }

            Confirm("Remove " + e.DisplayName + "?\n\nThe file is moved to BepInEx/GKFR.ModLoader/removed so you can restore it.",
                () => AfterAction(PluginOps.Delete(e)));
        }

        void OnOpenFolder()
        {
            if (focused != null)
            {
                Report(PluginOps.Reveal(focused.FilePath));
            }
        }

        void CycleFilter()
        {
            filter = (Filter)(((int)filter + 1) % 4);
            filterBtn.Text = "FILTER: " + filter.ToString().ToUpperInvariant();
            focused = null;
            BuildModList();
        }

        // ------------------------------------------------------------------ keyboard search

        void ToggleTyping()
        {
            if (typing)
            {
                StopTyping();
            }
            else
            {
                StartTyping();
            }
        }

        void StartTyping()
        {
            typing = true;
            typingStartFrame = Time.frameCount;
            unlockFrame = -1;
            if (!inputLocked && GkEventSystem.Current != null)
            {
                GkEventSystem.Current.LockAllButtonInputs(true);
                GkEventSystem.Current.LockAllMoveInputs(true);
                inputLocked = true;
            }

            UpdateSearchLabel();
        }

        void StopTyping()
        {
            if (!typing)
            {
                return;
            }

            typing = false;
            // Unlock one frame later so the Enter key that ends typing cannot also press the focused button.
            unlockFrame = Time.frameCount + 1;
            UpdateSearchLabel();
        }

        void ReleaseInput()
        {
            if (inputLocked && GkEventSystem.Current != null)
            {
                GkEventSystem.Current.LockAllButtonInputs(false);
                GkEventSystem.Current.LockAllMoveInputs(false);
            }

            inputLocked = false;
            unlockFrame = -1;
        }

        void UpdateSearchLabel()
        {
            if (searchBtn == null)
            {
                return;
            }

            string caret = typing && ((int)(Time.unscaledTime * 2f) % 2 == 0) ? "|" : (typing ? " " : "");
            if (query.Length == 0 && !typing)
            {
                searchBtn.Text = "SEARCH (press to type)";
            }
            else
            {
                searchBtn.Text = "SEARCH: " + Ui.Escape(query) + caret;
            }
        }

        void Update()
        {
            if (!isOpen)
            {
                return;
            }

            if (unlockFrame >= 0 && Time.frameCount >= unlockFrame && !typing)
            {
                ReleaseInput();
            }

            if (typing)
            {
                UpdateSearchLabel();
                if (Time.frameCount > typingStartFrame)
                {
                    string input = Input.inputString;
                    bool changed = false;
                    for (int i = 0; i < input.Length; i++)
                    {
                        char c = input[i];
                        if (c == '\b')
                        {
                            if (query.Length > 0)
                            {
                                query = query.Substring(0, query.Length - 1);
                                changed = true;
                            }
                        }
                        else if (c == '\n' || c == '\r')
                        {
                            StopTyping();
                            break;
                        }
                        else if (!char.IsControl(c) && query.Length < 40)
                        {
                            query += c;
                            changed = true;
                        }
                    }

                    if (changed)
                    {
                        UpdateSearchLabel();
                        BuildModList();
                    }
                }
            }

            if (mode == Mode.Logs && logPage == 0 && Time.unscaledTime >= nextLogRefresh)
            {
                nextLogRefresh = Time.unscaledTime + 0.5f;
                if (LogBuffer.Instance.Version != lastLogVersion)
                {
                    BuildLogs();
                }
            }
        }

        // ------------------------------------------------------------------ LOGS tab

        void CycleLogLevel()
        {
            logLevel = (logLevel + 1) % LogLevelNames.Length;
            logPage = 0;
            BuildLogs();
        }

        string LogColor(LogLevel level)
        {
            if ((level & (LogLevel.Fatal | LogLevel.Error)) != 0) return Ui.Hex(style.Bad);
            if ((level & LogLevel.Warning) != 0) return Ui.Hex(style.Warn);
            if ((level & LogLevel.Message) != 0) return Ui.Hex(style.Good);
            if ((level & LogLevel.Debug) != 0) return Ui.Hex(style.TextDim);
            return Ui.Hex(style.Text);
        }

        void BuildLogs()
        {
            List<LogLine> lines = LogBuffer.Instance.Snapshot(logLevel);
            lastLogVersion = LogBuffer.Instance.Version;
            int pages = Mathf.Max(1, (lines.Count + LogPageSize - 1) / LogPageSize);
            logPage = Mathf.Clamp(logPage, 0, pages - 1);
            int end = lines.Count - logPage * LogPageSize;
            int start = Mathf.Max(0, end - LogPageSize);

            int maxChars = Mathf.Max(40, (int)(logText.rectTransform.rect.width / (logText.fontSize * 0.5f)));
            var sb = new StringBuilder();
            for (int i = start; i < end; i++)
            {
                string text = lines[i].Text;
                if (text.Length > maxChars)
                {
                    text = text.Substring(0, maxChars - 3) + "...";
                }

                sb.Append("<color=#").Append(LogColor(lines[i].Level)).Append('>').Append(Ui.Escape(text)).Append("</color>\n");
            }

            logText.text = sb.ToString();
            logInfo.text = (lines.Count == 0 ? "No log lines." : "Lines " + (start + 1) + "-" + end + " of " + lines.Count) +
                           "     Page " + (logPage + 1) + "/" + pages + (logPage == 0 ? "     (live)" : "");
            levelBtn.Text = "LEVEL: " + LogLevelNames[logLevel];
            olderBtn.InFiauschctable = logPage < pages - 1;
            newerBtn.InFiauschctable = logPage > 0;
        }

        void CopyLogs()
        {
            try
            {
                GUIUtility.systemCopyBuffer = LogBuffer.Instance.AsText(logLevel);
                SetStatus("Copied the log (" + LogLevelNames[logLevel] + ") to the clipboard.", false);
            }
            catch (Exception ex)
            {
                SetStatus("Could not copy: " + ex.Message, true);
            }
        }

        // ------------------------------------------------------------------ TOOLS tab

        void AddTool(string title, string description, Action action)
        {
            toolList.Add(title, "<color=#" + Ui.Hex(style.TextDim) + ">" + description + "</color>", action, null, null);
        }

        void BuildTools()
        {
            toolList.Clear();
            AddTool("Enable all mods", "Turns on every plugin (except this loader)", () => Confirm("Enable all mods?", () => BulkEnable(true)));
            AddTool("Disable all mods", "Turns off every plugin (except this loader)", () => Confirm("Disable all mods?\n\nThey are paused now and skipped on the next launch.", () => BulkEnable(false)));
            AddTool("Save mod list", "Names, versions, IDs and SHA-256 of every mod", () => RunSave("mod list", Dumper.SaveMods));
            AddTool("Copy mod list to clipboard", "Paste it into a bug report", CopyModList);
            AddTool("Save logs", "The captured BepInEx log as a text file", () => RunSave("log", Dumper.SaveLogs));
            AddTool("Save Harmony patch list", "Every patched method and who patched it", () => RunSave("patch list", Dumper.SavePatches));
            AddTool("Save menu UI dump", "The live UI hierarchy: anchors, sizes, fonts, sprites", () => RunSave("menu dump", Dumper.SaveMenu));
            AddTool("Save full report", "Mod list, patches, logs and UI in one file", () => RunSave("full report", Dumper.SaveAll));
            AddTool("Open plugins folder", "BepInEx/plugins", () => Report(PluginOps.Reveal(Paths.PluginPath)));
            AddTool("Open dumps folder", "Where the saved reports go", () => { Directory.CreateDirectory(PluginOps.DumpFolder); Report(PluginOps.Reveal(PluginOps.DumpFolder)); });
            AddTool("Open BepInEx folder", "Contains LogOutput.log and the config folder", () => Report(PluginOps.Reveal(Paths.BepInExRootPath)));
        }

        void BulkEnable(bool enable)
        {
            int changed, failed;
            PluginOps.SetAllEnabled(enable, out changed, out failed);
            ModCatalog.Refresh();
            UpdateSubtitle();
            SetStatus((enable ? "Enabled " : "Disabled ") + changed + " mods" + (failed > 0 ? ", " + failed + " failed." : "."), failed > 0);
        }

        void RunSave(string what, Func<string> save)
        {
            try
            {
                ModCatalog.Refresh();
                string path = save();
                try
                {
                    GUIUtility.systemCopyBuffer = path;
                }
                catch
                {
                }

                SetStatus("Saved " + what + ": " + Path.GetFileName(path) + " (full path copied to the clipboard)", false);
            }
            catch (Exception ex)
            {
                SetStatus("Could not save the " + what + ": " + ex.Message, true);
            }
        }

        void CopyModList()
        {
            try
            {
                ModCatalog.Refresh();
                GUIUtility.systemCopyBuffer = Dumper.ModListText();
                SetStatus("Copied the mod list to the clipboard.", false);
            }
            catch (Exception ex)
            {
                SetStatus("Could not copy: " + ex.Message, true);
            }
        }

        // ------------------------------------------------------------------ LOAD MOD dialog (file browser)

        void OnLoadMod()
        {
            if (!Settings.UseNativeDialog.Value || !NativeWindow.Supported)
            {
                SetMode(Mode.Browser, true);
                return;
            }

            string picked;
            try
            {
                SetStatus("File dialog open. If you cannot see it, check behind the game window.", false);
                picked = LinuxHost.IsWine ? LinuxHost.PickDll(StartFolder()) : null;
                if (picked == null)
                {
                    picked = NativeWindow.PickDll(StartFolder());
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("System file dialog failed, using the in-game browser: " + ex.Message);
                SetMode(Mode.Browser, true);
                SetStatus("The system file dialog is not available here, so this is the in-game browser.", true);
                return;
            }

            if (string.IsNullOrEmpty(picked))
            {
                SetStatus("No file chosen.", false);
                return;
            }

            ConfirmLoad(picked);
        }

        public static void OnFilesDropped(string[] files)
        {
            if (Instance == null || Instance.menu == null || !Instance.menu.isActiveAndEnabled)
            {
                return;
            }

            Instance.HandleDrop(files);
        }

        void HandleDrop(string[] files)
        {
            var dlls = new List<string>();
            foreach (string file in files)
            {
                if (file.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                {
                    dlls.Add(file);
                }
            }

            if (!isOpen)
            {
                Open();
            }

            if (dlls.Count == 0)
            {
                SetStatus("Only .dll files can be loaded as mods.", true);
                return;
            }

            var names = new StringBuilder();
            foreach (string dll in dlls)
            {
                names.Append(Path.GetFileName(dll)).Append('\n');
            }

            Confirm("Load " + dlls.Count + " dropped mod" + (dlls.Count == 1 ? "" : "s") + "?\n\n" + names + "\nMods are code. Only load files you trust.",
                () =>
                {
                    var results = new List<string>();
                    bool anyFailed = false;
                    foreach (string dll in dlls)
                    {
                        OpResult r = PluginOps.InstallAndLoad(dll, Settings.CopyOnLoad.Value);
                        anyFailed |= !r.Ok;
                        results.Add(r.Message);
                    }

                    SetMode(Mode.Mods, true);
                    SetStatus(string.Join(" ", results.ToArray()), anyFailed);
                });
        }

        string StartFolder()
        {
            string start = Settings.LastFolder.Value;
            if (string.IsNullOrEmpty(start) || !Directory.Exists(start))
            {
                start = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                string downloads = string.IsNullOrEmpty(start) ? "" : Path.Combine(start, "Downloads");
                if (Directory.Exists(downloads))
                {
                    start = downloads;
                }
            }

            if (string.IsNullOrEmpty(start) || !Directory.Exists(start))
            {
                start = Paths.GameRootPath;
            }

            return start;
        }

        void OpenBrowser()
        {
            browseDir = StartFolder();
            BuildBrowser();
        }

        void BrowseUp()
        {
            if (browseDir == null)
            {
                return;
            }

            string parent = null;
            try
            {
                DirectoryInfo info = Directory.GetParent(browseDir);
                parent = info != null ? info.FullName : null;
            }
            catch
            {
            }

            browseDir = parent;
            BuildBrowser();
        }

        void Navigate(string folder)
        {
            browseDir = folder;
            BuildBrowser();
        }

        void BuildBrowser()
        {
            browseList.Clear();
            pathText.text = browseDir == null ? "Drives" : Ui.Escape(browseDir);

            try
            {
                if (browseDir == null)
                {
                    foreach (string drive in Environment.GetLogicalDrives())
                    {
                        string d = drive;
                        browseList.Add("[DRIVE]  " + Ui.Escape(d), null, () => Navigate(d), null, null);
                    }
                }
                else
                {
                    browseList.Add("[ .. ]  Up one level", null, BrowseUp, null, null);

                    var dirs = new List<string>(Directory.GetDirectories(browseDir));
                    var files = new List<string>(Directory.GetFiles(browseDir, "*.dll"));
                    dirs.Sort(StringComparer.OrdinalIgnoreCase);
                    files.Sort(StringComparer.OrdinalIgnoreCase);

                    int shown = 0;
                    foreach (string dir in dirs)
                    {
                        if (shown++ >= 300)
                        {
                            break;
                        }

                        string d = dir;
                        browseList.Add("[DIR]  " + Ui.Escape(Path.GetFileName(d)), null, () => Navigate(d), null, null);
                    }

                    foreach (string file in files)
                    {
                        if (shown++ >= 400)
                        {
                            break;
                        }

                        string f = file;
                        string size = "";
                        try
                        {
                            size = (new FileInfo(f).Length / 1024).ToString("N0") + " KB";
                        }
                        catch
                        {
                        }

                        browseList.Add(Ui.Escape(Path.GetFileName(f)), size, () => ConfirmLoad(f), null, null);
                    }

                    if (files.Count == 0)
                    {
                        SetStatus("No .dll files in this folder. Open a folder to look inside.", false);
                    }
                }
            }
            catch (Exception ex)
            {
                SetStatus("Cannot read this folder: " + ex.Message, true);
            }

            Rewire();
            if (isOpen && mode == Mode.Browser)
            {
                Select(browseList.First != null ? browseList.First : upBtn.Button);
            }
        }

        void ConfirmLoad(string file)
        {
            bool copy = Settings.CopyOnLoad.Value && !PluginOps.IsInside(file, Paths.PluginPath);
            Confirm("Load " + Path.GetFileName(file) + " now?\n\n" +
                    (copy ? "It is copied into BepInEx/plugins and started right away." : "It is started right away.") +
                    "\n\nMods are code. Only load files you trust.",
                () =>
                {
                    string folder = Path.GetDirectoryName(file);
                    if (!string.IsNullOrEmpty(folder))
                    {
                        Settings.LastFolder.Value = folder;
                    }

                    OpResult result = PluginOps.InstallAndLoad(file, Settings.CopyOnLoad.Value);
                    SetMode(Mode.Mods, true);
                    Report(result);
                });
        }

        void OnDestroy()
        {
            ReleaseInput();
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
