using System;
using System.Text;
using System.Runtime.InteropServices;

namespace CommonLibrary
{
    /// <summary>
    /// Win32 API 声明
    /// </summary>
    public static class Win32Api
    {
        /// <summary>
        /// Win32 消息ID定义
        /// </summary>
        public static class Msg
        {
            public const int WM_CLOSE = 0x0010;  // 关闭窗口消息
            public const int WM_QUIT = 0x0012;  // 退出窗口消息循环

            public const int WM_SYSCOMMAND = 0x0112;  // 窗口系统命令消息

            public const int WM_USER = 0x0400;  // 用户消息起始ID

            // 鼠标左键按下消息
            public const int VM_NCLBUTTONDOWN = 0X00A1;

            public const int SC_MOVE = 0xF010;    // 窗口拖动
            public const int SC_RESTORE = 0xF120;  // 还原窗口系统命令参数
            public const int HTCAPTION = 0x0002;  // 窗口标题

            public const int SW_HIDE = 0x00;  // 隐藏窗口并激活另一个窗口
            public const int SW_SHOWNORMAL = 0x01;  // 如果窗口最小化、最大化或排列，系统会将其还原到其原始大小和位置。
            public const int SW_SHOWMINIMIZED = 0x02;  // 激活窗口并将其显示为最小化窗口
            public const int SW_SHOWMAXIMIZED = 0x03;  // 激活窗口并显示最大化的窗口。
            public const int SW_SHOWNOACTIVATE = 0x04; // 以最近的大小和位置显示窗口。 此值类似于 SW_SHOWNORMAL，只是窗口未激活。
            public const int SW_SHOW = 0x05;     // 激活窗口并以当前大小和位置显示窗口。
            public const int SW_RESTORE = 0x09;  // 激活并显示窗口。 如果窗口最小化、最大化或排列，系统会将其还原到其原始大小和位置。
            public const int SW_SHOWDEFAULT = 0x0A;  // 根据启动应用程序的程序传递给 CreateProcess 函数的 STARTUPINFO 结构中指定的SW_值设置显示状态。
        }

        #region Kernel32 API
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr LoadLibrary(string dllToLoad);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr hReservedNull, uint dwFlags);

        // hModule 所属目标DLL函数是ANSI编码的，此处 CharSet 设置为 CharSet.Ansi
        // 如果目标DLL函数是Unicode编码的, 则可能需要额外特别声明 CharSet 为 CharSet.Unicode
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Ansi)]
        public static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FreeLibrary(IntPtr hModule);
        #endregion kernel32 API

        #region User32 API
        /// <summary>
        /// 发送窗口消息
        /// </summary>
        /// <param name="hWnd"></param>
        /// <param name="nMsg"></param>
        /// <param name="wParam"></param>
        /// <param name="lParam"></param>
        /// <returns></returns>
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PostMessage(IntPtr hWnd, int nMsg, IntPtr wParam, IntPtr lParam);

        public static bool PostMessage(IntPtr hWnd, int nMsg, int wParam, int lParam)
        {
            return PostMessage(hWnd, nMsg, (IntPtr)wParam, (IntPtr)lParam);
        }
        public static bool PostMessage(IntPtr hWnd, int nMsg, uint wParam, uint lParam)
        {
            return PostMessage(hWnd, nMsg, (IntPtr)wParam, (IntPtr)lParam);
        }
        public static bool PostMessage(IntPtr hWnd, int nMsg, int wParam, IntPtr lParam)
        {
            return PostMessage(hWnd, nMsg, (IntPtr)wParam, lParam);
        }
        public static bool PostMessage(IntPtr hWnd, int nMsg, uint wParam, IntPtr lParam)
        {
            return PostMessage(hWnd, nMsg, (IntPtr)wParam, lParam);
        }

        /// <summary>
        /// 设置窗口显示/隐藏
        /// </summary>
        /// <param name="hWnd">窗口句柄</param>
        /// <param name="nCmdShow">显示方式: 0 隐藏；5(SW_SHOW) 显示</param>
        /// <returns></returns>
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        /// <summary>
        /// 指定窗体置前（最小化的可以重新弹起来不改变窗体状态）
        /// </summary>
        /// <param name="hWnd"></param>
        /// <param name="fAltTab"></param>
        /// <returns></returns>
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SwitchToThisWindow(IntPtr hWnd, bool fAltTab);

        /// <summary>
        /// 获取当前前台窗口的句柄。它返回当前用户正在与之交互的顶级窗口句柄
        /// </summary>
        /// <returns></returns>
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr GetForegroundWindow();

        /// <summary>
        /// 检查指定窗口是否可见
        /// </summary>
        /// <param name="hWnd"></param>
        /// <returns></returns>
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        /// <summary>
        /// 根据窗口名称查找窗口句柄
        /// </summary>
        /// <param name="lpClassName"></param>
        /// <param name="lpWindowName"></param>
        /// <returns>返回找到的第一个匹配的窗口句柄</returns>
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        /// <summary>
        /// 获取窗口标题
        /// </summary>
        /// <param name="hWnd"></param>
        /// <param name="lpString"></param>
        /// <param name="nMaxCount"></param>
        /// <returns></returns>
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        // 定义用于枚举窗口的委托
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        // 定义用于枚举窗口和获取窗口信息的外部函数
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        /// <summary>
        /// 获取与指定窗口相关的线程ID和进程ID
        /// </summary>
        /// <param name="hWnd"></param>
        /// <param name="lpdwProcessId"></param>
        /// <returns>返回与指定窗口相关的线程ID，进程ID通过 out 参数 `lpdwProcessId` 返回</returns>
        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        #endregion User32 API

        /// <summary>
        /// 获取指定进程的主窗口句柄, 如果进程有同时打开多个窗口，可通过参数`windowTitle` 过虑。
        /// 注意：如果 windowTitle = null, 则返回进程中第一个找到的 Visible 的窗口，结果可能不是你想要的
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="windowTitle"></param>
        /// <returns></returns>
        public static IntPtr GetProcessMainWindowHandle(int processId, string windowTitle)
        {
            IntPtr mainWindowHandle = IntPtr.Zero;

            EnumWindows((hWnd, lParam) =>
            {
                uint pid;
                GetWindowThreadProcessId(hWnd, out pid);
                if (pid != processId) return true;

                if (!String.IsNullOrEmpty(windowTitle))
                {
                    // 如果指定了 windowTitle, 不看是否 Visible
                    var title = new StringBuilder(256);
                    GetWindowText(hWnd, title, title.Capacity);
                    if (title.ToString() == windowTitle)
                    {
                        mainWindowHandle = hWnd;
                        return false;
                    }
                }
                else if (IsWindowVisible(hWnd))
                {
                    // 否则，返回第一个Visible窗口
                    mainWindowHandle = hWnd;
                    return false;
                }

                return true; // 继续枚举
            }, IntPtr.Zero);

            return mainWindowHandle;
        }
    }
}
