using System;
using System.Drawing;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuickVolume
{
    internal sealed class MouseWheelEventArgs : EventArgs
    {
        public MouseWheelEventArgs(int delta)
        {
            Delta = delta;
        }

        public int Delta { get; private set; }
    }

    internal sealed class GlobalMouseEventArgs : EventArgs
    {
        public GlobalMouseEventArgs(Point point)
        {
            Point = point;
        }

        public Point Point { get; private set; }
    }

    internal static class MouseWheelHook
    {
        private const int WH_MOUSE_LL = 14;
        private const int WM_MOUSEWHEEL = 0x020A;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_NCLBUTTONDOWN = 0x00A1;
        private const int WM_NCRBUTTONDOWN = 0x00A4;

        private static IntPtr _hookId = IntPtr.Zero;
        private static NativeMethods.HookProc _proc;

        public static event EventHandler<MouseWheelEventArgs> WheelScrolled;
        public static event EventHandler<GlobalMouseEventArgs> MouseButtonDown;

        public static void Start()
        {
            if (_hookId != IntPtr.Zero) return;
            _proc = HookCallback;
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                _hookId = NativeMethods.SetWindowsHookEx(WH_MOUSE_LL, _proc, NativeMethods.GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        public static void Stop()
        {
            if (_hookId == IntPtr.Zero) return;
            NativeMethods.UnhookWindowsHookEx(_hookId);
            _hookId = IntPtr.Zero;
            _proc = null;
        }

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                // An exception escaping a low-level hook skips CallNextHookEx and
                // can cause Windows to remove the hook, so never let one escape.
                try
                {
                    int msg = wParam.ToInt32();
                    NativeMethods.MSLLHOOKSTRUCT hookStruct =
                        (NativeMethods.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(NativeMethods.MSLLHOOKSTRUCT));

                    if (msg == WM_MOUSEWHEEL)
                    {
                        int delta = (short)((hookStruct.mouseData >> 16) & 0xffff);
                        EventHandler<MouseWheelEventArgs> wheel = WheelScrolled;
                        if (wheel != null) wheel(null, new MouseWheelEventArgs(delta));
                    }

                    if (msg == WM_LBUTTONDOWN || msg == WM_RBUTTONDOWN || msg == WM_MBUTTONDOWN ||
                        msg == WM_NCLBUTTONDOWN || msg == WM_NCRBUTTONDOWN)
                    {
                        EventHandler<GlobalMouseEventArgs> down = MouseButtonDown;
                        if (down != null) down(null, new GlobalMouseEventArgs(new Point(hookStruct.pt.x, hookStruct.pt.y)));
                    }
                }
                catch
                {
                    // Ignore transient hook data errors; other hooks must still run.
                }
            }
            return NativeMethods.CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        private static class NativeMethods
        {
            public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

            [StructLayout(LayoutKind.Sequential)]
            public struct POINT { public int x; public int y; }

            [StructLayout(LayoutKind.Sequential)]
            public struct MSLLHOOKSTRUCT
            {
                public POINT pt;
                public uint mouseData;
                public uint flags;
                public uint time;
                public IntPtr dwExtraInfo;
            }

            [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

            [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static extern bool UnhookWindowsHookEx(IntPtr hhk);

            [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

            [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            public static extern IntPtr GetModuleHandle(string lpModuleName);
        }
    }
}
