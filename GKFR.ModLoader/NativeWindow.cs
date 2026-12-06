using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace GKFR.ModLoader
{
    /// <summary>
    /// Win32 file dialog and drag-and-drop. The game is a Windows build, so this also works under Wine / Proton,
    /// where Wine provides these APIs. Every call is wrapped so a failure falls back to the in-game browser.
    /// </summary>
    internal static class NativeWindow
    {
        const int GWLP_WNDPROC = -4;
        const uint WM_DROPFILES = 0x0233;
        const int OFN_PATHMUSTEXIST = 0x00000800;
        const int OFN_FILEMUSTEXIST = 0x00001000;
        const int OFN_NOCHANGEDIR = 0x00000008;
        const int OFN_EXPLORER = 0x00080000;

        delegate IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct OPENFILENAME
        {
            public int lStructSize;
            public IntPtr hwndOwner;
            public IntPtr hInstance;
            public string lpstrFilter;
            public IntPtr lpstrCustomFilter;
            public int nMaxCustFilter;
            public int nFilterIndex;
            public IntPtr lpstrFile;
            public int nMaxFile;
            public IntPtr lpstrFileTitle;
            public int nMaxFileTitle;
            public string lpstrInitialDir;
            public string lpstrTitle;
            public int Flags;
            public ushort nFileOffset;
            public ushort nFileExtension;
            public string lpstrDefExt;
            public IntPtr lCustData;
            public IntPtr lpfnHook;
            public string lpTemplateName;
            public IntPtr pvReserved;
            public int dwReserved;
            public int FlagsEx;
        }

        [DllImport("comdlg32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetOpenFileNameW")]
        static extern bool GetOpenFileName(ref OPENFILENAME ofn);

        [DllImport("user32.dll")]
        static extern IntPtr GetActiveWindow();

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
        static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr newLong);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
        static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int newLong);

        [DllImport("user32.dll", EntryPoint = "CallWindowProcW")]
        static extern IntPtr CallWindowProc(IntPtr previous, IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("shell32.dll")]
        static extern void DragAcceptFiles(IntPtr hWnd, bool accept);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "DragQueryFileW")]
        static extern uint DragQueryFile(IntPtr hDrop, uint index, StringBuilder buffer, uint size);

        [DllImport("shell32.dll")]
        static extern void DragFinish(IntPtr hDrop);

        static WndProc hook;
        static IntPtr previousProc;
        static IntPtr windowHandle;
        static bool dropInstalled;
        static readonly List<string> dropped = new List<string>();
        static readonly object gate = new object();

        public static bool Supported
        {
            get { return Application.platform == RuntimePlatform.WindowsPlayer; }
        }

        // ------------------------------------------------------------------ file dialog

        /// <summary>Shows the system "open" dialog. Returns null when cancelled; throws when the dialog cannot be shown.</summary>
        public static string PickDll(string initialFolder)
        {
            IntPtr buffer = Marshal.AllocHGlobal(4096 * 2);
            try
            {
                Marshal.WriteInt16(buffer, 0, 0);
                var ofn = new OPENFILENAME();
                ofn.lStructSize = Marshal.SizeOf(typeof(OPENFILENAME));
                ofn.hwndOwner = GetActiveWindow();
                ofn.lpstrFilter = "BepInEx plugins (*.dll)\0*.dll\0All files (*.*)\0*.*\0\0";
                ofn.nFilterIndex = 1;
                ofn.lpstrFile = buffer;
                ofn.nMaxFile = 4096;
                ofn.lpstrInitialDir = initialFolder;
                ofn.lpstrTitle = "Choose a mod (.dll) to load";
                ofn.Flags = OFN_EXPLORER | OFN_FILEMUSTEXIST | OFN_PATHMUSTEXIST | OFN_NOCHANGEDIR;
                ofn.lpstrDefExt = "dll";

                if (!GetOpenFileName(ref ofn))
                {
                    return null;
                }

                return Marshal.PtrToStringUni(buffer);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        // ------------------------------------------------------------------ drag and drop

        public static void InstallDragDrop()
        {
            if (dropInstalled || !Supported)
            {
                return;
            }

            try
            {
                windowHandle = GetActiveWindow();
                if (windowHandle == IntPtr.Zero)
                {
                    windowHandle = Process.GetCurrentProcess().MainWindowHandle;
                }

                if (windowHandle == IntPtr.Zero)
                {
                    return;
                }

                hook = Handle;
                IntPtr procPointer = Marshal.GetFunctionPointerForDelegate(hook);
                previousProc = IntPtr.Size == 8
                    ? SetWindowLongPtr64(windowHandle, GWLP_WNDPROC, procPointer)
                    : new IntPtr(SetWindowLong32(windowHandle, GWLP_WNDPROC, procPointer.ToInt32()));
                DragAcceptFiles(windowHandle, true);
                dropInstalled = true;
                Plugin.Log.LogInfo("Drag and drop of .dll files onto the game window is enabled.");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Drag and drop is not available: " + ex.Message);
            }
        }

        static IntPtr Handle(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            if (msg == WM_DROPFILES)
            {
                try
                {
                    uint count = DragQueryFile(wParam, 0xFFFFFFFF, null, 0);
                    lock (gate)
                    {
                        for (uint i = 0; i < count; i++)
                        {
                            var sb = new StringBuilder(1024);
                            if (DragQueryFile(wParam, i, sb, (uint)sb.Capacity) > 0)
                            {
                                dropped.Add(sb.ToString());
                            }
                        }
                    }
                }
                catch
                {
                }
                finally
                {
                    DragFinish(wParam);
                }

                return IntPtr.Zero;
            }

            return CallWindowProc(previousProc, hWnd, msg, wParam, lParam);
        }

        /// <summary>Called from the main thread: returns files dropped since the last call.</summary>
        public static string[] TakeDropped()
        {
            lock (gate)
            {
                if (dropped.Count == 0)
                {
                    return null;
                }

                string[] files = dropped.ToArray();
                dropped.Clear();
                return files;
            }
        }
    }
}
