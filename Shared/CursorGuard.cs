using System;
using UnityEngine;

namespace GKFR.Shared
{
    /// <summary>
    /// Makes the mouse cursor usable while a mod window is open. Shared source file: Directory.Build.targets
    /// compiles a private copy into every mod, so each mod stays a single DLL. The copies cooperate through
    /// AppDomain data, so the cursor state from before the first window is restored only after the LAST one closed.
    ///
    /// Why this is needed: the game hides and may lock the cursor (it is built for gamepads), and sets that back
    /// every frame; a window that sets Cursor.visible once is overruled. A hidden helper object therefore
    /// re-asserts "visible + unlocked" in LateUpdate (after the game's own scripts) while any window is open, and
    /// draws a software cursor with IMGUI on top of everything, which still shows under Wine / Proton / Wayland
    /// where the operating system cursor can fail to appear.
    ///
    /// Usage, once per frame from the mod: CursorGuard.Set(this, windowIsOpen);
    /// </summary>
    internal static class CursorGuard
    {
        const string CountKey = "gkfr.cursor.count";
        const string VisibleKey = "gkfr.cursor.visible";
        const string LockKey = "gkfr.cursor.lock";

        static bool holding;
        static object owner;
        static GameObject helper;

        internal static bool Holding { get { return holding; } }

        public static void Set(object who, bool open)
        {
            if (open && !holding)
            {
                holding = true;
                owner = who;
                int count = Count();
                if (count == 0)
                {
                    AppDomain.CurrentDomain.SetData(VisibleKey, Cursor.visible);
                    AppDomain.CurrentDomain.SetData(LockKey, (int)Cursor.lockState);
                }

                AppDomain.CurrentDomain.SetData(CountKey, count + 1);
                Enforce();
                EnsureHelper();
            }
            else if (!open && holding)
            {
                Release();
            }
            else if (open)
            {
                Enforce();
            }
        }

        internal static void Release()
        {
            if (!holding)
            {
                return;
            }

            holding = false;
            owner = null;
            int count = Math.Max(0, Count() - 1);
            AppDomain.CurrentDomain.SetData(CountKey, count);
            if (count == 0)
            {
                object vis = AppDomain.CurrentDomain.GetData(VisibleKey);
                object lck = AppDomain.CurrentDomain.GetData(LockKey);
                if (vis is bool)
                {
                    Cursor.visible = (bool)vis;
                }

                if (lck is int)
                {
                    Cursor.lockState = (CursorLockMode)(int)lck;
                }
            }
        }

        static int Count()
        {
            object c = AppDomain.CurrentDomain.GetData(CountKey);
            return c is int ? (int)c : 0;
        }

        static void Enforce()
        {
            if (!Cursor.visible)
            {
                Cursor.visible = true;
            }

            if (Cursor.lockState != CursorLockMode.None)
            {
                Cursor.lockState = CursorLockMode.None;
            }
        }

        static void EnsureHelper()
        {
            if (helper != null)
            {
                return;
            }

            helper = new GameObject("GKFR.CursorGuard." + Guid.NewGuid().ToString("N").Substring(0, 6));
            UnityEngine.Object.DontDestroyOnLoad(helper);
            helper.AddComponent<Helper>();
        }

        internal sealed class Helper : MonoBehaviour
        {
            Texture2D arrow;

            void LateUpdate()
            {
                if (!holding)
                {
                    return;
                }

                // the mod that opened the window was unloaded or destroyed: let go
                UnityEngine.Object o = owner as UnityEngine.Object;
                if (o != null && !o)
                {
                    Release();
                    return;
                }

                Enforce();
            }

            void OnGUI()
            {
                if (!holding || Event.current.type != EventType.Repaint)
                {
                    return;
                }

                GUI.depth = -32000;
                if (arrow == null)
                {
                    arrow = MakeArrow();
                }

                Vector2 p = Event.current.mousePosition;
                GUI.DrawTexture(new Rect(p.x, p.y, arrow.width, arrow.height), arrow);
            }

            static Texture2D MakeArrow()
            {
                // 12 x 19 arrow, '#' = white, 'o' = black outline, '.' = transparent
                string[] rows =
                {
                    "o...........",
                    "oo..........",
                    "o#o.........",
                    "o##o........",
                    "o###o.......",
                    "o####o......",
                    "o#####o.....",
                    "o######o....",
                    "o#######o...",
                    "o########o..",
                    "o#####oooooo",
                    "o##o##o.....",
                    "o#o.o##o....",
                    "oo..o##o....",
                    "o....o##o...",
                    ".....o##o...",
                    "......o##o..",
                    "......o##o..",
                    ".......oo...",
                };
                int h = rows.Length;
                var t = new Texture2D(12, h, TextureFormat.RGBA32, false);
                t.filterMode = FilterMode.Point;
                for (int y = 0; y < h; y++)
                {
                    string row = rows[y];
                    for (int x = 0; x < 12; x++)
                    {
                        char c = x < row.Length ? row[x] : '.';
                        Color col = c == '#' ? Color.white : (c == 'o' ? Color.black : new Color(0f, 0f, 0f, 0f));
                        t.SetPixel(x, h - 1 - y, col);
                    }
                }

                t.Apply();
                return t;
            }
        }
    }
}
