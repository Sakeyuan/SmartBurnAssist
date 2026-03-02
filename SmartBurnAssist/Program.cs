using CommonLibrary;
using System;
using System.IO;
using System.Windows.Forms;

namespace SmartBurnAssist
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            var hWnd = Win32Api.FindWindow(null, "板件烧录助手");
            if (hWnd != IntPtr.Zero)
            {
                MessageBox.Show("应用程序已运行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                Win32Api.SwitchToThisWindow(hWnd, true);
                return;
            }

            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string localVersion = "1.6.9";  // 版本号此处写死了，防止更新过程中解压失败。
            LogUtils.Info($"===== Start Application, Version: {localVersion}");

            if (args.Length > 0 && args[0] == "--no-check-update")
            {
                // AutoUpdateApp 更新完成后重新拉起时不再检查版本
                Application.Run(new MainForm());
            }
            else
            {
                int checkResult = 0;
                using (var lanuch = new LauncherForm(localVersion))
                {
                    var result = lanuch.ShowDialog();
                    if (result == DialogResult.Abort) return;
                    checkResult = lanuch.CheckVersionResult;
                }

                if (checkResult == 0)
                {
                    // 无新版本,启动主程序
                    Application.Run(new MainForm());
                }
                else if (checkResult < 0)
                {
                    AppHelper.MsgErr("获取版本更新信息失败！");
                }
                else if (checkResult > 0)
                {
                    // 有新版本
                    try
                    {
                        var proc = new System.Diagnostics.Process();
                        proc.StartInfo.FileName = Path.Combine(Application.StartupPath, "AutoUpdateApp.exe");
                        proc.StartInfo.Arguments = localVersion;
                        proc.StartInfo.UseShellExecute = false;
                        proc.Start();
                    }
                    catch (Exception ex)
                    {
                        LogUtils.Error($"Start AutoUpdateApp Error: {ex.Message}");
                        AppHelper.MsgErr($"启动更新程序失败，请联系开发人员。\r\n错误：{ex.Message}");
                    }
                }
            }
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            string msg = $"UnhandledException: {ex.GetType()} : {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            if (ex.InnerException != null)
            {
                var iex = ex.InnerException;
                msg += $"\n InnerException: {iex.GetType()} : {iex.Message}\nStackTrace:\n{iex.StackTrace}";
            }
            LogUtils.Error(msg);
            AppHelper.MsgErr($"系统错误：{ex.GetType()}：{ex.Message}");
            Environment.Exit(1);
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            var ex = e.Exception;
            string msg = $"ThreadException: {ex.GetType()} : {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            if (ex.InnerException != null)
            {
                var iex = ex.InnerException;
                msg += $"\n InnerException: {iex.GetType()} : {iex.Message}\nStackTrace:\n{iex.StackTrace}";
            }
            LogUtils.Error(msg);
            AppHelper.MsgErr($"系统错误：{ex.GetType()}：{ex.Message}");
            Environment.Exit(1);
        }
    }
}
