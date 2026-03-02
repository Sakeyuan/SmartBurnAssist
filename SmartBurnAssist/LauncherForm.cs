using CommonLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartBurnAssist
{
    public partial class LauncherForm : Form
    {
        private IntPtr mainWnd;
        private string currentVersion = "";

        public int CheckVersionResult { get; private set; }

        public LauncherForm(string version)
        {
            InitializeComponent();
            this.mainWnd = this.Handle;
            this.currentVersion = version;
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case (int)EN_APP_MESSAGE.CHECK_UPDATE_VERSION_ERROR:
                    {
                        string err = Marshal.PtrToStringAnsi(m.LParam);
                        AppHelper.MsgErr(err);
                        Marshal.FreeHGlobal(m.LParam);

                        this.DialogResult = DialogResult.Abort;
                        this.Close();
                    }
                    break;
                case (int)EN_APP_MESSAGE.CHECK_UPDATE_VERSION_RESULT:
                    {
                        int result = CheckVersionResult;
                        if (result < 0) this.DialogResult = DialogResult.Abort;
                        else if (result > 0) this.DialogResult = DialogResult.Yes;
                        else this.DialogResult = DialogResult.No;
                        this.Close();
                    }
                    break;
                default:
                    base.WndProc(ref m);
                    break;
            }
        }

        private void LauncherForm_Load(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                var update = new AutoUpdateApp.AutoUpdate();
                try
                {
                    Stopwatch stopwatch = new Stopwatch();
                    stopwatch.Start();
                    if (!update.Connect())
                    {
                        SendMessage(EN_APP_MESSAGE.CHECK_UPDATE_VERSION_ERROR, -2, "连接服务器失败，无法获取版本更新信息！");
                        return;
                    }

                    CheckVersionResult = update.CheckVersion(currentVersion);
                    stopwatch.Stop();
                    if (stopwatch.Elapsed.TotalMilliseconds < 500) System.Threading.Thread.Sleep(500);
                    SendMessage(EN_APP_MESSAGE.CHECK_UPDATE_VERSION_RESULT, 0, 0);
                }
                catch (Exception ex)
                {
                    LogUtils.Error($"check update version error: {ex.Message}", ex);
                    SendMessage(EN_APP_MESSAGE.CHECK_UPDATE_VERSION_ERROR, -1, $"检查新版本失败，请联系开发人员。错误信息：{ex.Message}");
                }
                finally
                {
                    update.Close();
                }
            });
        }
        private bool SendMessage(EN_APP_MESSAGE nMsg, int wParam, int lParam)
        {
            return Win32Api.PostMessage(this.mainWnd, (int)nMsg, (IntPtr)wParam, (IntPtr)lParam);
        }

        private bool SendMessage(EN_APP_MESSAGE nMsg, int wParam, string errmsg)
        {
            return Win32Api.PostMessage(this.mainWnd, (int)nMsg, (IntPtr)wParam, Marshal.StringToHGlobalAnsi(errmsg));
        }
    }
}
