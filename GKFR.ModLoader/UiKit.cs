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

        public bool Interactable
        {
            get { return Button.interactable; }
            set
            {
                Button.interactable = value;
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

        public static Btn MakeButton(Transform parent, UiStyle style, string name, string text, float size, Action onClick)
        {
            RectTransform rt = Rect(name, parent);
            var image = rt.gameObject.AddComponent<Image>();
            bool sprite = style.ButtonSprite != null;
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
            highlight.Overlay = frame.gameObject;
            highlight.Normal = style.Text;
            highlight.Focused = style.Gold;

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

            // TextMeshPro treats '<' as a tag opener; keep file names and log text literal.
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
            Btn btn = Ui.MakeButton(content, style, "Row" + index, "", 28f * style.U, null);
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
