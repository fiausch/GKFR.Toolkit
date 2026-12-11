using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GKFR.ModLoader
{
    /// <summary>Fonts, colours and sizes shared by every widget of the screen. Fonts and button art come from the game's own main menu.</summary>
    internal sealed class UiStyle
    {
        public TMP_FontAsset Font;
        public Material FontMaterial;
        public Sprite ButtonSprite;
        public Image.Type ButtonSpriteType = Image.Type.Sliced;

        public Color Text;
        public Color TextDim;
        public Color Accent;
        public Color Gold;
        public Color Good;
        public Color Warn;
        public Color Bad;
        public Color Backdrop;
        public Color Panel;
        public Color Row;
        public Color RowHot;
        public Color Button;
        public Color ButtonHot;
        public Color ButtonOff;

        // The main menu button's own highlight behaviour, copied onto our buttons so they light up the same way.
        public bool HasSource;
        public Selectable.Transition SourceTransition;
        public ColorBlock SourceColors;
        public SpriteState SourceSprites;
        public RuntimeAnimatorController SourceController;
        public AnimationTriggers SourceTriggers;

        /// <summary>An unselected main menu button; buttons are cloned from it so its animation (which drives the gold colour) works.</summary>
        public GameObject Template;

        /// <summary>Canvas units per 1080p pixel.</summary>
        public float U = 1f;
    }

    /// <summary>A button with its background and label.</summary>
    internal sealed class Btn
    {
        public Button Button;
        public Image Bg;
        public TextMeshProUGUI Label;
        public RectTransform Rect;
        public FocusHighlight Highlight;

        public string Text
        {
            get { return Label.text; }
            set { Label.text = value; }
        }

        public bool InFiauschctable
        {
            get { return Button.inFiauschctable; }
            set
            {
                Button.inFiauschctable = value;
                Label.alpha = value ? 1f : 0.4f;
            }
        }

        public bool Visible
        {
            get { return Rect.gameObject.activeSelf; }
            set { Rect.gameObject.SetActive(value); }
        }
    }

    /// <summary>Calls back when the game's event system selects the object (controller / keyboard focus).</summary>
    internal sealed class SelectHook : MonoBehaviour, ISelectHandler
    {
        public Action Selected;

        public void OnSelect(BaseEventData eventData)
        {
            if (Selected != null)
            {
                Selected();
            }
        }
    }

    /// <summary>Shows an overlay while the button has controller / keyboard focus (the tint of the game's button art is too subtle).</summary>
    internal sealed class FocusHighlight : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        static bool logged;
        public GameObject Overlay;
        public TextMeshProUGUI Label;
        public Color Normal;
        public Color Focused;

        public void OnSelect(BaseEventData eventData)
        {
            if (Overlay != null && enabled)
            {
                Overlay.SetActive(true);
                if (Label != null)
                {
                    Label.color = Focused;
                }

                if (!logged)
                {
                    logged = true;
                    Plugin.Log.LogInfo("Focus overlay shown on '" + name + "' (active=" + Overlay.activeInHierarchy + ")");
                }
            }
        }

        public void OnDeselect(BaseEventData eventData)
        {
            Reset();
        }

        void OnDisable()
        {
            Reset();
        }

        void Reset()
        {
            if (Overlay != null)
            {
                Overlay.SetActive(false);
            }

            if (Label != null)
            {
                Label.color = Normal;
            }
        }
    }

    internal static class Ui
    {
        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        /// <summary>Places a rect using normalised anchors of its parent (x0,y0 = bottom-left, x1,y1 = top-right).</summary>
        public static void Anchor(RectTransform rt, float x0, float y0, float x1, float y1)
        {
            rt.anchorMin = new Vector2(x0, y0);
            rt.anchorMax = new Vector2(x1, y1);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        /// <summary>Places a rect horizontally in absolute units from the parent's left edge, filling its height.</summary>
        public static void Span(RectTransform rt, float x, float width, float inset)
        {
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.offsetMin = new Vector2(x, inset);
            rt.offsetMax = new Vector2(x + width, -inset);
        }

        /// <summary>Same as Span but measured from the parent's right edge.</summary>
        public static void SpanRight(RectTransform rt, float fromRight, float width, float inset)
        {
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 0.5f);
            rt.offsetMin = new Vector2(-(fromRight + width), inset);
            rt.offsetMax = new Vector2(-fromRight, -inset);
        }

        public static Image MakeImage(Transform parent, string name, Color color)
        {
            RectTransform rt = Rect(name, parent);
            Stretch(rt);
            var image = rt.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static TextMeshProUGUI MakeText(Transform parent, UiStyle style, string name, string text, float size, Color color, TextAlignmentOptions align)
        {
            RectTransform rt = Rect(name, parent);
            Stretch(rt);
            var label = rt.gameObject.AddComponent<TextMeshProUGUI>();
            if (style.Font != null)
            {
                label.font = style.Font;
            }

            if (style.FontMaterial != null)
            {
                label.fontSharedMaterial = style.FontMaterial;
            }

            label.fontSize = size;
            label.color = color;
            label.alignment = align;
            label.enableWordWrapping = false;
            label.overflowMode = TextOverflowModes.Ellipsis;
            label.richText = true;
            label.raycastTarget = false;
            label.text = text;
            return label;
        }

        static void MakeBar(RectTransform parent, string name, float ax0, float ay0, float ax1, float ay1, float ox0, float oy0, float ox1, float oy1, Color color)
        {
            RectTransform bar = Rect(name, parent);
            bar.anchorMin = new Vector2(ax0, ay0);
            bar.anchorMax = new Vector2(ax1, ay1);
            bar.offsetMin = new Vector2(ox0, oy0);
            bar.offsetMax = new Vector2(ox1, oy1);
            var image = bar.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        /// <summary>
        /// Clones the game's own menu button. The gold highlight is part of its animation (it animates child objects by path),
        /// so only a real copy of the whole object lights up exactly like the main menu.
        /// </summary>
        static Btn CloneButton(Transform parent, UiStyle style, string name, string text, float size, Action onClick)
        {
            GameObject go = UnityEngine.Object.Instantiate(style.Template, parent, false);
            go.name = name;
            go.SetActive(true);
            var rt = (RectTransform)go.transform;
            rt.localScale = Vector3.one;

            Button button = go.GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.inFiauschctable = true;
            if (onClick != null)
            {
                button.onClick.AddListener(() => onClick());
            }

            TextMeshProUGUI[] labels = go.GetComponentsInChildren<TextMeshProUGUI>(true);
            TextMeshProUGUI label = labels.Length > 0 ? labels[0] : null;
            for (int i = 1; i < labels.Length; i++)
            {
                labels[i].text = "";
            }

            if (label == null)
            {
                label = MakeText(rt, style, "Label", "", size, style.Text, TextAlignmentOptions.Center);
            }

            label.enableAutoSizing = false;
            label.fontSize = size;
            label.alignment = TextAlignmentOptions.Center;
            label.enableWordWrapping = false;
            label.overflowMode = TextOverflowModes.Ellipsis;
            label.richText = true;
            label.text = text;

            RemoveIcons(go, button, label);

            // The original label was shifted right to make room for the icon: drop any layout group and
            // stretch the label (and its containers) over the whole button so the text is centred.
            foreach (LayoutGroup group in go.GetComponentsInChildren<LayoutGroup>(true))
            {
                group.enabled = false;
            }

            Transform step = label.transform;
            while (step != null && step != go.transform)
            {
                var sr = step as RectTransform;
                if (sr != null)
                {
                    bool isLabel = step == label.transform;
                    sr.anchorMin = Vector2.zero;
                    sr.anchorMax = Vector2.one;
                    sr.pivot = new Vector2(0.5f, 0.5f);
                    sr.offsetMin = isLabel ? new Vector2(10f * style.U, 0f) : Vector2.zero;
                    sr.offsetMax = isLabel ? new Vector2(-10f * style.U, 0f) : Vector2.zero;
                }

                step = step.parent;
            }

            label.margin = new Vector4(0f, 0f, 0f, 0f);

            var highlight = go.AddComponent<FocusHighlight>();
            highlight.Overlay = null;
            highlight.Label = label;
            highlight.Normal = label.color;
            highlight.Focused = label.color;

            return new Btn { Button = button, Bg = button.targetGraphic as Image, Label = label, Rect = rt, Highlight = highlight };
        }

        static bool iconsLogged;

        /// <summary>Removes the Credits icon (small, non-stretched picture or one named like an icon) from a cloned button.</summary>
        static void RemoveIcons(GameObject go, Button button, TextMeshProUGUI label)
        {
            var doomed = new List<GameObject>();
            var log = new System.Text.StringBuilder();
            foreach (Graphic g in go.GetComponentsInChildren<Graphic>(true))
            {
                if (g == null || g.gameObject == go || g == button.targetGraphic || g == label || g is TMP_Text)
                {
                    continue;
                }

                var r = g.rectTransform;
                bool stretched = r.anchorMin.x <= 0.01f && r.anchorMin.y <= 0.01f && r.anchorMax.x >= 0.99f && r.anchorMax.y >= 0.99f;
                Vector2 size = r.rect.size;
                bool squarish = size.x > 1f && size.y > 1f && Mathf.Abs(size.x - size.y) < 0.35f * Mathf.Max(size.x, size.y);
                string n = g.name.ToLowerInvariant();
                bool named = n.Contains("icon") || n.Contains("credit") || n.Contains("pencil") || n.Contains("paper") || n.Contains("logo");
                log.Append(g.name).Append(named || (squarish && !stretched) ? "(removed) " : "(kept) ");
                if (named || (squarish && !stretched))
                {
                    doomed.Add(g.gameObject);
                }
            }

            foreach (GameObject d in doomed)
            {
                d.SetActive(false);
                UnityEngine.Object.Destroy(d);
            }

            if (!iconsLogged)
            {
                iconsLogged = true;
                Plugin.Log.LogInfo("Cloned button graphics: " + log);
            }
        }

        public static Btn MakeButton(Transform parent, UiStyle style, string name, string text, float size, Action onClick, bool flat = false)
        {
            if (!flat && style.Template != null && style.Template.GetComponent<Button>() != null)
            {
                return CloneButton(parent, style, name, text, size, onClick);
            }

            RectTransform rt = Rect(name, parent);
            var image = rt.gameObject.AddComponent<Image>();
            bool sprite = style.ButtonSprite != null && !flat;
            if (sprite)
            {
                image.sprite = style.ButtonSprite;
                image.type = style.ButtonSpriteType;
            }

            image.color = Color.white;

            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = ColorBlock.defaultColorBlock;
            colors.normalColor = style.Button;
            colors.highlightedColor = style.ButtonHot;
            colors.pressedColor = style.Gold;
            colors.disabledColor = style.ButtonOff;
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.05f;
            button.colors = colors;

            // Copy how the game's own main menu button reacts to focus (gold highlight), so ours do the same.
            bool gameHighlight = false;
            if (sprite && style.HasSource)
            {
                switch (style.SourceTransition)
                {
                    case Selectable.Transition.ColorTint:
                        button.colors = style.SourceColors;
                        gameHighlight = true;
                        break;
                    case Selectable.Transition.SpriteSwap:
                        button.transition = Selectable.Transition.SpriteSwap;
                        button.spriteState = style.SourceSprites;
                        gameHighlight = true;
                        break;
                    case Selectable.Transition.Animation:
                        if (style.SourceController != null && style.SourceTriggers != null)
                        {
                            var animator = rt.gameObject.AddComponent<Animator>();
                            animator.runtimeAnimatorController = style.SourceController;
                            button.transition = Selectable.Transition.Animation;
                            var triggers = new AnimationTriggers();
                            triggers.normalTrigger = style.SourceTriggers.normalTrigger;
                            triggers.highlightedTrigger = style.SourceTriggers.highlightedTrigger;
                            triggers.pressedTrigger = style.SourceTriggers.pressedTrigger;
                            triggers.disabledTrigger = style.SourceTriggers.disabledTrigger;
                            button.animationTriggers = triggers;
                            gameHighlight = true;
                        }

                        break;
                }
            }

            if (onClick != null)
            {
                button.onClick.AddListener(() => onClick());
            }

            // Focus frame: four solid gold bars around the button (a tint on the game's red art would never look gold).
            RectTransform frame = Rect("Focus", rt);
            Stretch(frame);
            float t = Mathf.Max(3f, 5f * style.U);
            MakeBar(frame, "Top", 0f, 1f, 1f, 1f, 0f, -t, 0f, 0f, style.Gold);
            MakeBar(frame, "Bottom", 0f, 0f, 1f, 0f, 0f, 0f, 0f, t, style.Gold);
            MakeBar(frame, "Left", 0f, 0f, 0f, 1f, 0f, 0f, t, 0f, style.Gold);
            MakeBar(frame, "Right", 1f, 0f, 1f, 1f, -t, 0f, 0f, 0f, style.Gold);
            frame.gameObject.SetActive(false);
            var highlight = rt.gameObject.AddComponent<FocusHighlight>();
            highlight.Overlay = gameHighlight ? null : frame.gameObject;
            highlight.Normal = style.Text;
            highlight.Focused = gameHighlight ? style.Text : style.Gold;

            TextMeshProUGUI label = MakeText(rt, style, "Label", text, size, style.Text, TextAlignmentOptions.Center);
            label.rectTransform.offsetMin = new Vector2(10f * style.U, 0f);
            label.rectTransform.offsetMax = new Vector2(-10f * style.U, 0f);
            highlight.Label = label;

            return new Btn { Button = button, Bg = image, Label = label, Rect = rt, Highlight = highlight };
        }

        public static void Nav(Selectable s, Selectable up, Selectable down, Selectable left, Selectable right)
        {
            var n = new Navigation();
            n.mode = Navigation.Mode.Explicit;
            n.selectOnUp = up;
            n.selectOnDown = down;
            n.selectOnLeft = left;
            n.selectOnRight = right;
            s.navigation = n;
        }

        public static void SetNav(Selectable s, Selectable up, Selectable down, Selectable left, Selectable right)
        {
            Navigation n = s.navigation;
            n.mode = Navigation.Mode.Explicit;
            if (up != null) n.selectOnUp = up;
            if (down != null) n.selectOnDown = down;
            if (left != null) n.selectOnLeft = left;
            if (right != null) n.selectOnRight = right;
            s.navigation = n;
        }

        public static string Hex(Color c)
        {
            return ColorUtility.ToHtmlStringRGB(c);
        }

        public static string Escape(string text)
        {
            if (text == null)
            {
                return "";
            }

            // TextMeshPro treats '<' as a tag opener; keep file names and log text liFiauschl.
            return "<noparse>" + text.Replace("</noparse>", "") + "</noparse>";
        }
    }

    /// <summary>One selectable row of a list.</summary>
    internal sealed class ListRow
    {
        public Btn Btn;
        public TextMeshProUGUI Right;
        public object Tag;
        public Action Submit;
        public Action Focus;
    }

    /// <summary>
    /// A vertically scrolling list of button rows. There is no mouse in the game's menus, so scrolling follows the
    /// controller / keyboard focus instead of a scroll wheel.
    /// </summary>
    internal sealed class ListView
    {
        readonly UiStyle style;
        readonly RectTransform viewport;
        readonly RectTransform content;
        readonly RectTransform bar;
        readonly float rowHeight;
        readonly float gap;
        readonly bool rightAligned;
        readonly float rightWidth;
        float offset;

        public readonly List<ListRow> Rows = new List<ListRow>();
        public RectTransform Root { get { return viewport; } }

        public ListView(UiStyle style, Transform parent, string name, float rowHeight, bool rightAligned, float rightWidthFraction)
        {
            this.style = style;
            this.rowHeight = rowHeight;
            this.rightAligned = rightAligned;
            rightWidth = rightWidthFraction;
            gap = 6f * style.U;

            viewport = Ui.Rect(name, parent);
            viewport.gameObject.AddComponent<RectMask2D>();

            content = Ui.Rect("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = new Vector2(0f, 0f);
            content.offsetMax = new Vector2(-14f * style.U, 0f);

            bar = Ui.Rect("Scrollbar", viewport);
            bar.anchorMin = new Vector2(1f, 1f);
            bar.anchorMax = new Vector2(1f, 1f);
            bar.pivot = new Vector2(1f, 1f);
            var barImage = bar.gameObject.AddComponent<Image>();
            barImage.color = style.Accent;
            barImage.raycastTarget = false;
        }

        public void Clear()
        {
            for (int i = 0; i < Rows.Count; i++)
            {
                UnityEngine.Object.Destroy(Rows[i].Btn.Rect.gameObject);
            }

            Rows.Clear();
            offset = 0f;
        }

        public ListRow Add(string left, string right, Action submit, Action focus, object tag)
        {
            int index = Rows.Count;
            Btn btn = Ui.MakeButton(content, style, "Row" + index, "", 28f * style.U, null, true);
            btn.Rect.anchorMin = new Vector2(0f, 1f);
            btn.Rect.anchorMax = new Vector2(1f, 1f);
            btn.Rect.pivot = new Vector2(0.5f, 1f);
            btn.Rect.offsetMin = new Vector2(0f, -(index * (rowHeight + gap) + rowHeight));
            btn.Rect.offsetMax = new Vector2(0f, -(index * (rowHeight + gap)));

            // Left text uses the button's own label, left-aligned. A right column takes the last part of the row.
            float split = (right != null && rightWidth > 0f) ? 1f - rightWidth : 1f;
            btn.Label.alignment = TextAlignmentOptions.Left;
            btn.Label.richText = true;
            btn.Label.rectTransform.anchorMin = new Vector2(0f, 0f);
            btn.Label.rectTransform.anchorMax = new Vector2(split, 1f);
            btn.Label.rectTransform.offsetMin = new Vector2(16f * style.U, 0f);
            btn.Label.rectTransform.offsetMax = new Vector2(-8f * style.U, 0f);
            btn.Label.text = left;

            TextMeshProUGUI rightLabel = null;
            if (right != null)
            {
                rightLabel = Ui.MakeText(btn.Rect, style, "Right", right, 24f * style.U, style.TextDim,
                    rightAligned ? TextAlignmentOptions.Right : TextAlignmentOptions.Left);
                rightLabel.rectTransform.anchorMin = new Vector2(split, 0f);
                rightLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
                rightLabel.rectTransform.offsetMin = new Vector2(8f * style.U, 0f);
                rightLabel.rectTransform.offsetMax = new Vector2(-16f * style.U, 0f);
            }

            // Rows are always flat colour (never the stretched button art) so long lists stay readable.
            btn.Bg.sprite = null;
            btn.Highlight.enabled = false;
            ColorBlock rowColors = btn.Button.colors;
            rowColors.normalColor = style.Row;
            rowColors.highlightedColor = style.RowHot;
            btn.Button.colors = rowColors;

            var row = new ListRow { Btn = btn, Right = rightLabel, Tag = tag, Submit = submit, Focus = focus };
            btn.Button.onClick.AddListener(() =>
            {
                if (row.Submit != null)
                {
                    row.Submit();
                }
            });

            var hook = btn.Rect.gameObject.AddComponent<SelectHook>();
            hook.Selected = () =>
            {
                EnsureVisible(row);
                if (row.Focus != null)
                {
                    row.Focus();
                }
            };

            Rows.Add(row);
            Resize();
            return row;
        }

        public void Resize()
        {
            float total = Rows.Count * (rowHeight + gap);
            content.sizeDelta = new Vector2(content.sizeDelta.x, total);
            ApplyOffset();
        }

        /// <summary>Links rows to each other and to the controls above / beside the list.</summary>
        public void Wire(Selectable above, Selectable toTheRight)
        {
            for (int i = 0; i < Rows.Count; i++)
            {
                Selectable up = i > 0 ? (Selectable)Rows[i - 1].Btn.Button : above;
                Selectable down = i < Rows.Count - 1 ? (Selectable)Rows[i + 1].Btn.Button : null;
                Ui.Nav(Rows[i].Btn.Button, up, down, null, toTheRight);
            }
        }

        public Selectable First
        {
            get { return Rows.Count > 0 ? Rows[0].Btn.Button : null; }
        }

        public void EnsureVisible(ListRow row)
        {
            int index = Rows.IndexOf(row);
            if (index < 0)
            {
                return;
            }

            float view = viewport.rect.height;
            float top = index * (rowHeight + gap);
            float bottom = top + rowHeight;
            if (top < offset)
            {
                offset = top;
            }
            else if (bottom > offset + view)
            {
                offset = bottom - view;
            }

            ApplyOffset();
        }

        void ApplyOffset()
        {
            float view = viewport.rect.height;
            float total = Rows.Count * (rowHeight + gap);
            float max = Mathf.Max(0f, total - view);
            offset = Mathf.Clamp(offset, 0f, max);
            content.anchoredPosition = new Vector2(0f, offset);

            bool needed = total > view + 1f && view > 0f;
            bar.gameObject.SetActive(needed);
            if (needed)
            {
                float height = Mathf.Max(30f * style.U, view * (view / total));
                float travel = view - height;
                float y = max > 0f ? -travel * (offset / max) : 0f;
                bar.sizeDelta = new Vector2(8f * style.U, height);
                bar.anchoredPosition = new Vector2(0f, y);
            }
        }
    }
}
