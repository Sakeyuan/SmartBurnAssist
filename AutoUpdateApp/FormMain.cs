using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO.Compression;


namespace AutoUpdateApp
{
    public enum EN_MESSAGE_USE
    {
        //用户自定义消息
        MSG_USER1 = 0x0401,

        //测试消息
        FILE_TRANSMITTED,             // 文件传输
        FILE_DOWNLOAD_PROGRESS,       // 文件下载进度
        UPDATE_RESULT,                // 结果
        CHECK_UPDATE_RESULT           // 更新检查结果
    }

    public partial class FormMain : Form
    {
        private IntPtr mainWnd;
        AutoUpdate update;
        private string applicationDir;  // 需要更新的程序所在路径
        private System.Windows.Forms.Timer closeTimer;

        private string localVersion = "0.0.0";
        private bool closeEnable = false;  // 更新过程中不允许关闭窗口

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool PostMessage(IntPtr hWnd, int nMsg, IntPtr wParam, IntPtr lParam);
        private bool SendMessage(int nMsg, int wParam, int lParam)
        {
            return PostMessage(this.mainWnd, nMsg, (IntPtr)wParam, (IntPtr)lParam);
        }

        public FormMain(string[] args)
        {
            InitializeComponent();
            progressBar1.Value = 0;

            label1.Text = "";
            label2.Text = "正在更新...";
            label3.Text = "0%";

            if (args.Length > 0) localVersion = args[0];
            LogUtils.Info($"Update local version: {localVersion}");

            this.mainWnd = this.Handle;

            closeTimer = new System.Windows.Forms.Timer();
            closeTimer.Interval = 1000;
            closeTimer.Tick += CloseTimer_Tick;
        }

        private void CloseTimer_Tick(object sender, EventArgs e)
        {
            closeTimer.Stop();
            Close();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            //applicationDir = Directory.GetParent(Application.StartupPath).FullName;
            applicationDir = Application.StartupPath;
            update = new AutoUpdate();
            Thread thread = new Thread(AutoUpdateProc);
            thread.Start();
        }
        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!closeEnable) e.Cancel = true;
        }

        protected override void DefWndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case (int)EN_MESSAGE_USE.FILE_TRANSMITTED:
                    string str = Marshal.PtrToStringAnsi(m.LParam);
                    label1.Text = str;
                    progressBar1.Value = (int)m.WParam;

                    break;
                case (int)EN_MESSAGE_USE.FILE_DOWNLOAD_PROGRESS:
                    int progressValue = (int)m.WParam;
                    progressBar1.Value = progressValue;
                    label3.Text = $"{progressValue}%";
                    break;

                case (int)EN_MESSAGE_USE.UPDATE_RESULT:
                    int res = (int)m.WParam;
                    if (res == 0)
                    {
                        label2.Text = "更新成功！";
                        progressBar1.Value = 100;
                        label3.Text = "100%";
                        MessageBox.Show("程序更新成功，点击“确定”重启程序。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        string app = Path.Combine(applicationDir, $"{update.AppName}.exe");
                        try
                        {
                            var proc = new System.Diagnostics.Process();
                            proc.StartInfo.FileName = app; 
                            proc.StartInfo.Arguments = "--no-check-update";
                            proc.StartInfo.UseShellExecute = false;
                            proc.Start();
                        }
                        catch (Exception ex)
                        {
                            LogUtils.Error($"Start {app} error: {ex.Message}");
                            MessageBox.Show($"程序重新启动失败！\r\n错误信息：{ex.Message}", "错误", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        }
                        finally
                        {
                            // 通过定时器让窗口x秒后关闭
                            closeTimer.Interval = 500;
                            closeTimer.Start();
                        }
                    }
                    else if (res == -2)
                    {
                        // 下载成功，解压失败
                        label2.Text = "解压失败！";
                    }
                    else
                    {
                        label2.Text = "更新失败！";
                    }

                    closeEnable = true;

                    break;

                case (int)EN_MESSAGE_USE.CHECK_UPDATE_RESULT:
                    int checkRes = (int)m.WParam;
                    if (checkRes == 0)
                    {
                        label2.Text = "已经是最新版本！";
                        label1.Text = $"版本：{localVersion}";
                        progressBar1.Visible = false;
                        label3.Text = "";
                    } 
                    else
                    {
                        label2.Text = "获取版本信息失败！";
                    }
                    break;

                default:
                    base.DefWndProc(ref m);
                    break;
            }
        }

        private void ExtractFiles(string zipPath, string extractPath)
        {
            using (ZipArchive archive = ZipFile.OpenRead(zipPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    // AutoUpdateApp 正在运行中，不需要更新，跳过
                    if (entry.Name.StartsWith("AutoUpdateApp")) continue;

                    string completeFileName = Path.GetFullPath(Path.Combine(extractPath, entry.FullName));

                    if (entry.FullName.EndsWith("/") || entry.FullName.EndsWith("\\"))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(completeFileName));
                    }
                    else
                    {
                        string loc = Path.GetDirectoryName(completeFileName);
                        if (!Directory.Exists(loc))
                        {
                            Directory.CreateDirectory(loc);
                        }

                        entry.ExtractToFile(completeFileName, true);
                    }
                }
            }
        }

        public void AutoUpdateProc()
        {
            string AppDir = applicationDir;
            string AppName = update.AppName;
            string serverIP = update.ServerHost;
            int serverPort = update.ServerPort;
            string remoteDic = update.RemoteDic;
            string user = update.sshUserName;
            string password = update.sshPassword;

            try
            {
                if (!update.Connect())
                {
                    SendMessage((int)EN_MESSAGE_USE.CHECK_UPDATE_RESULT, -1, 0);
                    closeEnable = true;
                    return;
                }

                int rt = update.CheckVersion(localVersion);
                if (rt == 0)
                {
                    // 已是最新版本，无需更新
                    SendMessage((int)EN_MESSAGE_USE.CHECK_UPDATE_RESULT, 0, 0);
                    closeEnable = true;
                    return;
                }
                else if (rt < 0)
                {
                    SendMessage((int)EN_MESSAGE_USE.CHECK_UPDATE_RESULT, -1, 0);
                    closeEnable = true;
                    return;
                }

                string updateFileName = update.UpdateFileName;
                string remoteFile = $"{remoteDic}/{updateFileName}";
                bool result = update.DownloadUpdateFile(remoteFile, AppDir, SFtpFileDownloadCallback);
                if (result)
                {
                    string fileName = Path.Combine(AppDir, updateFileName);
                    try
                    {
                        ExtractFiles(fileName, AppDir);
                        SendMessage((int)EN_MESSAGE_USE.UPDATE_RESULT, 0, 0);
                    }
                    catch (Exception ex)
                    {
                        LogUtils.Error($"解压版本更新文件失败，错误：{ex.Message}");
                        SendMessage((int)EN_MESSAGE_USE.UPDATE_RESULT, -2, 0);
                    }
                    finally
                    {
                        File.Delete(fileName);
                    }
                }
                else
                {
                    SendMessage((int)EN_MESSAGE_USE.UPDATE_RESULT, -1, 0);
                }
                closeEnable = true;
            }
            catch(Exception ex)
            {
                closeEnable = true;
                LogUtils.Error("auto update error.", ex);
                SendMessage((int)EN_MESSAGE_USE.UPDATE_RESULT, -3, 0);
            }
            finally
            {
                update.Close();
            }
        }

        private void SFtpFileDownloadCallback(ulong size, long totalSize)
        {
            int progress = (int)((long)size * 100 / totalSize);
            SendMessage((int)EN_MESSAGE_USE.FILE_DOWNLOAD_PROGRESS, progress, 0);
        }
    }
}
