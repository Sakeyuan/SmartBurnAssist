using CommonLibrary;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartBurnAssist
{
    public partial class MainForm : Form
    {
        private IntPtr mainWnd;
        private string cachePath;
        private AsFileDocIdInfo currentVersionSpecFile = null;
        private DataTable dtVersionInfo = null;
        //private DataTable dtVerInfoFixed = null;
        private Dictionary<string, AsFileDocIdInfo> docidInfoCaches = new Dictionary<string, AsFileDocIdInfo>();
        private AsFileDocIdInfo currentCPLDDocidInfo = null;
        private AsFileDocIdInfo currentFPGADocidInfo = null;
        private AsFileDocIdInfo previousCPLDDocidInfo = null;
        private AsFileDocIdInfo previousFPGADocidInfo = null;

        private int mode = 0;            // 0:烧录模式 1:验证模式
        private int flashSize = 128;     // flash验证的默认大小128
        private string inputCode;
        private string barSerial;
        private string barQcCode;
        private string barCode;
        private string barVersion;
        private string barDate;
        private string downloadPath;
        private bool downloading = false;
        private bool isLocalFileMode = false;       // 是否是本地文件烧录模式
        private bool isFirstSelectSerial = true;    // 是否是第一次选择型号（重启软件重置）
        private bool isFirstSelectVersion = true;    // 是否是第一次选择版本（重启软件重置）
        private int selectedIndex = -1;             // 选择匹配的型号的索引
        private string selectedModel;               // 选择匹配的型号
        private string selectedCPLDPath;            // 选择的CPLD路径
        private string selectedFPGAPath;            // 选择的FPGA路径
        private string currentSelectLocalPath;           // 当前选择的本地文件路径 
        private string writeProgramType = "";
        
        private string lastError = "";

        private bool testFlag = false;              // 开发测试标识

        private DateTime inputCodeTime = DateTime.Now;
        private int quicklyInputCount = 0;  // 扫码枪扫码快速输入次数记录

        private CancellationTokenSource inputCodeCancellationTokenSource;

        private CancellationTokenSource cancellationTokenSource = null;
        //private TaskCompletionSource<bool> taskCompletionSource;
        //private ManualResetEvent mre = new ManualResetEvent(false);

        private readonly string[] programType = new string[] { "CPLD", "FPGA" };

        private string commandTool = null;

        private WriteLogViewForm viewForm = null;

        private List<string> currentWriteLog = new List<string>();

        private System.Windows.Forms.Timer userActiveTimer;

        public MainForm()
        {
            this.mainWnd = this.Handle;
            InitializeComponent();
            textBoxInputCode.Text = "";
            progressBar.Value = 0;
            progressLabel.Text = "";
            downloadInfoLabel.Text = "";
            comboBoxWriteType.DropDownStyle = ComboBoxStyle.DropDownList;  // 禁止编辑
            comboBoxWriteType.Items.Clear();
            comboBoxWriteType.Items.AddRange(programType);
            comboBoxWriteType.SelectedIndex = 0;

            menuItemLogin.Visible = true;
            menuItemLogout.Visible = false;
            menuItemChangePwd.Visible = false;
            userLoginLabel.Text = "用户未登录";
            statusConnServerLabel.Text = "";

            textBoxInputCode.Enabled = false;
            buttonDownload.Enabled = false;
            buttonDel.Enabled = false;
            isFirstSelectSerial = true;
            isFirstSelectVersion = true;

            menuItemUserManager.Visible = false;

            SubscribeToActiveEvents(this);
            /*
            userActiveTimer = new System.Windows.Forms.Timer();
            userActiveTimer.Interval = 1000;
            userActiveTimer.Tick += (s, e) => 
            {
                if (LoginUser.IsLogin && !downloading && LoginUser.LastActiveTime.AddMinutes(30) < DateTime.Now)
                {
                    UserLogOut();
                    AppHelper.MsgOK("长时间无操作，请重新登录...");
                    UserLogin();
                }
            };
            userActiveTimer.Start();
            */
        }

        private void SubscribeToActiveEvents(Control control)
        {
            control.MouseMove += MainForm_MouseMove;
            control.KeyPress += MainForm_KeyPress;

            // 递归为所有子控件订阅事件
            foreach (Control childControl in control.Controls)
            {
                SubscribeToActiveEvents(childControl);
            }
        }

        private void SendMessage(int nMsg, int wParam, int lParam)
        {
            Win32Api.PostMessage(this.mainWnd, nMsg, (IntPtr)wParam, (IntPtr)lParam);
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case (int)EN_APP_MESSAGE.DOWNLOAD_PROGRESS:
                    {
                        int step = (int)m.WParam;
                        int progress = (int)m.LParam;
                        bool progressWait = progress < 0;
                        if (progress < 0) progress = 0;
                        string stepDesc = "";
                        switch (step)
                        {
                            case 0:  // 获取条码信息
                                progress = (int)(progress * 0.1);
                                stepDesc = "获取条码信息";
                                break;
                            case 1:  // 获取底层软件使用版本说明文件
                                progress = (int)(progress * 0.05) + 10;
                                stepDesc = "获取底层软件使用版本说明";
                                break;
                            case 2:  // 读取底层软件使用版本说明
                                progress = (int)(progress * 0.05) + 15;
                                stepDesc = "读取底层软件使用版本说明";
                                break;

                            case 3:  // 获取CPLD路径文件夹信息 及 文件夹大小信息
                                progress = (int)(progress * 0.05) + 20;
                                stepDesc = "获取CPLD程序文件信息";
                                break;
                            case 4:  // 获取CPLD程序下载信息
                                progress = (int)(progress * 0.1) + 25;
                                stepDesc = "获取CPLD程序下载信息";
                                break;
                            case 5:  // 下载CPLD程序
                                progress = (int)(progress * 0.20) + 35;
                                stepDesc = "下载CPLD程序";
                                break;
                            case 6:  // 解压CPLD程序
                                progress = (int)(progress * 0.05) + 55;
                                stepDesc = "解压CPLD程序";
                                break;

                            case 7:  // 获取FPGA路径文件夹信息 及 文件夹大小信息
                                progress = (int)(progress * 0.05) + 60;
                                stepDesc = "获取FPGA程序文件信息";
                                break;
                            case 8:  // 下载FPGA程序
                                progress = (int)(progress * 0.1) + 65;
                                stepDesc = "获取FPGA程序下载信息";
                                break;
                            case 9:  // 下载FPGA程序
                                progress = (int)(progress * 0.20) + 75;
                                stepDesc = "下载FPGA程序";
                                break;
                            case 10:  // 解压FPGA程序
                                progress = (int)(progress * 0.05) + 95;
                                stepDesc = "解压FPGA程序";
                                break;
                            case 11:
                                progress = 100;
                                stepDesc = "下载完成";
                                break;
                            case 12:
                                progress = 100;
                                progressWait = true;
                                stepDesc = "写入程序...";
                                break;
                            default:
                                break;
                        }
                        progressBar.EnableWaitForStyle = progressWait;
                        progressBar.Value = progress;
                        downloadInfoLabel.Text = stepDesc;
                        //progressLabel.Text = $"{progress}%";
                    }
                    break;
                case (int)EN_APP_MESSAGE.DOWNLOAD_FINISHED:
                    {
                        int ret = (int)m.WParam;
                        progressBar.EnableWaitForStyle = false;
                        if (ret == 0)
                        {
                            progressBar.Value = 100;
                            //progressLabel.Text = "100%";
                            downloadInfoLabel.Text = "烧录完成";
                            statusLabel1.Text = "烧录完成";
                            ShowSucess("====== 结束！======\r\n");
                        }
                        else if (ret == -9)
                        {
                            statusLabel1.Text = "操作取消";
                            ShowWarning("----- 操作取消！-----\r\n");
                        }
                        else
                        {
                            statusLabel1.Text = "运行失败";
                            ShowError("----- 操作失败！-----\r\n");
                        }
                        //downloading = false;
                        //textBoxBarCode.Enabled = true;
                        textBoxInputCode.ReadOnly = false;
                        buttonDownload.Enabled = true;
                        buttonCancel.Enabled = true;
                        buttonDel.Enabled = true;
                        textBoxInputCode.Focus();
                    }
                    break;
                case (int)EN_APP_MESSAGE.LOCAL_PROGRAM_FINISHED:
                    {
                        int ret = (int)m.WParam;
                        progressBar.EnableWaitForStyle = false;
                        if (ret == 0)
                        {
                            progressBar.Value = 100;
                            downloadInfoLabel.Text = "烧录完成";
                            statusLabel1.Text = "烧录完成";
                            ShowSucess("====== 本地文件烧录完成！======\r\n");
                        }
                        else if (ret == -9)
                        {
                            statusLabel1.Text = "操作取消";
                            ShowWarning("----- 操作取消！-----\r\n");
                        }
                        else
                        {
                            statusLabel1.Text = "运行失败";
                            ShowError("----- 操作失败！-----\r\n");
                        }
                        textBoxInputCode.ReadOnly = false;
                        buttonDownload.Enabled = true;
                        buttonCancel.Enabled = true;
                        buttonDel.Enabled = true;
                        textBoxInputCode.Focus();
                    }
                    break;
                case (int)EN_APP_MESSAGE.TEST_PROGRESS:
                    {
                        int progress = (int)m.WParam;
                        progressBar.EnableWaitForStyle = false;
                        progressBar.Value = progress;
                        downloadInfoLabel.Text = "测试...";
                    }
                    break;
                case (int)EN_APP_MESSAGE.TEST_FINISHED:
                    break;
                default:
                    base.WndProc(ref m);
                    break;
            }
        }

        #region Form events
        private void MainForm_Load(object sender, EventArgs e)
        {
            AppConfiguration.LoadConfig();
            var config = AppConfiguration.Instance;
            downloadPath = config.DownloadPath;
            cachePath = Path.Combine(Directory.GetDirectoryRoot(Application.StartupPath), "SmartBurnAssistCache");
            if (!EnsureDirectoryExists())
            {
                Close();
            }
            CheckDownloadTool();

            DBConnect.InitDB<DBMySQL>();
            if (config.SelectedServerIp != null) 
            {
                statusConnServerLabel.Text = config.SelectedServerIp;
                DBConnect.SetConnString(config.SelectedServerIp, config.DBPort, config.DBName, config.DBUserName, config.DBPassword);
            }

            #region 界面数据处理
            this.comboBoxMode.SelectedIndex = 0;
            var enumValues = Enum.GetValues(typeof(FlashSize));
            var displayValues = new List<string>();

            foreach(FlashSize size in enumValues)
            {
                displayValues.Add(EnumHelper.GetEnumDescription(size));
            }
            comboBoxFlashSize.DataSource = displayValues;
            comboBoxFlashSize.SelectedIndex = comboBoxFlashSize.Items.Count - 1;

            #endregion
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            UserLogin();

            textBoxInputCode.Focus();
            if (commandTool == null || commandTool == "")
            {
                AppHelper.MsgWarn("无法定位烧录命令行工具，请设置烧录工具安装目录！");
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //mre.Set();
            if (cancellationTokenSource != null)
            {
                cancellationTokenSource.Cancel();
            }
            if (inputCodeCancellationTokenSource != null)
            {
                inputCodeCancellationTokenSource.Cancel();
            }

            if (viewForm != null)
            {
                viewForm.Close();
                viewForm = null;
            }
            //userActiveTimer.Stop();
            AppConfiguration.SaveConfig();
        }
        #endregion

        private bool CheckDownloadTool()
        {
            string[] tools = new string[] { "download_commands_prompt.exe", "td_commands_prompt.exe" };
            string commandToolPath = AppConfiguration.Instance.AnlogicCommandToolPath;
            if (commandToolPath == "")
            {
                // 安装路径未设置，通过 where 命令查找
                foreach (string name in tools)
                {
                    try
                    {
                        ProcessStartInfo startInfo = new ProcessStartInfo("where.exe", name)
                        {
                            RedirectStandardInput = true,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        };

                        // 启动进程
                        using (Process process = Process.Start(startInfo))
                        {
                            //process.WaitForExit(2000);
                            string output = process.StandardOutput.ReadToEnd();
                            var lines = output.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                            int ret = process.ExitCode;
                            if (ret == 0 && lines.Length > 0)
                            {
                                string path = lines[0].Trim();  // 取第一个
                                AppConfiguration.Instance.AnlogicCommandToolPath = path;
                                commandTool = path;
                                return true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //LogUtils.Debug($"CheckDownloadTool Error. name: {name}, error: {ex.Message}", ex);
                    }
                }
            }
            else
            {
                try
                {
                    string cmd = commandToolPath;
                    string arguments = "-version";
                    ProcessStartInfo startInfo = new ProcessStartInfo(cmd, arguments)
                    {
                        RedirectStandardInput = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    // 启动进程
                    using (Process process = Process.Start(startInfo))
                    {
                        process.WaitForExit(2000);
                        int ret = 0;
                        if (!process.HasExited)
                        {
                            process.Kill();
                            ret = -1;
                        }
                        else
                        {
                            ret = process.ExitCode;
                        }
                        string output = process.StandardOutput.ReadToEnd();
                        if (ret == 0 && (output.Contains("Release") || output.Contains("release")))
                        {
                            commandTool = cmd;
                            return true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogUtils.Error($"check download command tool error. tool: {commandToolPath}, error: {ex.Message}", ex);
                }
            }

            return false;
        }

        private bool EnsureDirectoryExists()
        {
            try
            {
                string path = AppConfiguration.Instance.DownloadPath;
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                // 烧录程序路径中不能有中文，这里创建一个临时目录存放烧录和验证文件
                if (!Directory.Exists(cachePath))
                {
                    Directory.CreateDirectory(cachePath);
                }
            }
            catch (Exception ex)
            {
                AppHelper.MsgErr($"创建目录时出错: {ex.Message}");
                return false;
            }
            return true;
        }

        private void RunLocal()
        {
            if (cancellationTokenSource == null)
            {
                cancellationTokenSource = new CancellationTokenSource();
            }
            lastError = "";
            ShowInfo("================开始================");
            Task<int> task = Task.Run<int>(() =>
            {
                try
                {
                    if (!ParseCodeInfo())
                    {
                        return cancellationTokenSource.Token.IsCancellationRequested ? -9 : -1;
                    }

                    if (mode == 0)
                    {
                        return WriteProgramLocal();
                    }
                    else if(mode == 1)
                    {
                        return VerifyProgramLocal();
                    }
                    else
                    {
                        ShowError("请选择操作的模式。");
                        return 0;
                    }
                }
                catch (Exception ex)
                {
                    ShowError($"错误：{ex.Message}");
                    LogUtils.Error("运行错误。", ex);
                    return -1;
                }
            }, cancellationTokenSource.Token);

            task.ContinueWith((t) =>
            {
                SendMessage((int)EN_APP_MESSAGE.LOCAL_PROGRAM_FINISHED, t.Result, 0);
            });
        }

        private void RunOnline()
        {
            downloading = true;
            if (cancellationTokenSource == null)
            {
                cancellationTokenSource = new CancellationTokenSource();
            }

            if (dtVersionInfo != null)
            {
                dtVersionInfo.Clear();
            }
            lastError = "";

            ShowInfo("================开始================");
            Task<int> task = Task.Run<int>(() =>
            {
                try
                {
                    MESApi.CancellationToken = cancellationTokenSource.Token;
                    AnyShareApi.CancellationToken = cancellationTokenSource.Token;
                    selectedIndex = -1;
                    currentCPLDDocidInfo = null;
                    currentFPGADocidInfo = null;

                    if (!ParseCodeInfo())
                    {
                        return cancellationTokenSource.Token.IsCancellationRequested ? -9 : -1;
                    }

                    // 读取最新的Excel
                    DataTable dt = GetVersionInfoTable();
                    if (dt == null)
                    {
                        return -1;
                    }

                    int ret = SelectSerial(dt);
                    if (ret != 0)
                    {
                        if (ret == -3 || cancellationTokenSource.Token.IsCancellationRequested) return -9;
                        else return -1;
                    }
                    
                    ret = Download();
                    
                    if(mode == 0)  // 烧录模式
                    {
                        // 只是下载
                        if (!ImmediateCheckBox.Checked)
                        {
                            if (ret == (int)DownloadResult.CPLDEmpty_FPGAFULL)
                            {
                                ShowWarning("CPLD路径为空，FPGA下载成功。");
                            }
                            else if (ret == (int)DownloadResult.CPLDFULL_FPGAEmpty)
                            {
                                ShowWarning("CPLD下载成功，FPGA路径为空。");
                            }
                            else if (ret == (int)DownloadResult.CPLDFailed_FPGASuccess)
                            {
                                ShowWarning("CPLD下载失败，FPGA下载成功。");
                            }
                            else if (ret == (int)DownloadResult.CPLDSuccess_FPGAFailed)
                            {
                                ShowWarning("CPLD下载成功，FPGA下载失败。");
                            }
                            return 0;
                        }
                        else // 下载后立刻烧录
                        {
                            int userChoice = ret;

                            if (ret == (int)DownloadResult.CPLDEmpty_FPGAFULL)
                            {
                                if (writeProgramType == "FPGA")
                                {
                                    userChoice = 0;
                                }
                                else
                                {
                                    userChoice = -1;
                                    ShowError("烧录失败，CPLD路径为空，找不到CPLD烧录程序BIT文件。");
                                }
                            }
                            else if (ret == (int)DownloadResult.CPLDFULL_FPGAEmpty)
                            {
                                if (writeProgramType == "CPLD")
                                {
                                    userChoice = 0;
                                }
                                else
                                {
                                    userChoice = -1;
                                    ShowError("烧录失败，FPGA路径为空,找不到FPGA烧录程序BIT文件。");
                                }
                            }
                            else if (ret == (int)DownloadResult.CPLDFailed_FPGASuccess)
                            {
                                // CPLD 下载失败 , FPGA 下载成功，但是选择CPLD烧录
                                if (writeProgramType == "CPLD")
                                {
                                    userChoice = -1;
                                    ShowError("烧录失败，找不到CPLD烧录程序BIT文件。");
                                }
                                else
                                {
                                    // CPLD 下载失败 , FPGA 下载成功，选择FPGA烧录
                                    var resultObj = this.Invoke(new Func<object>(() => AppHelper.MsgAskWarn("CPLD 下载失败 , FPGA 下载成功, 是否继续烧录FPGA？")));
                                    DialogResult result = (DialogResult)resultObj;
                                    userChoice = (result == DialogResult.Yes) ? 0 : -1;

                                    if (userChoice == -1)
                                    {
                                        ShowError("操作已取消，无法继续烧录CPLD。");
                                    }
                                }
                            }
                            else if (ret == (int)DownloadResult.CPLDSuccess_FPGAFailed)
                            {
                                // CPLD 下载成功 , FPGA 下载失败，但是选择FPGA烧录
                                if (writeProgramType == "FPGA")
                                {
                                    userChoice = -1;
                                    ShowError("烧录失败，找不到FPGA烧录程序BIT文件。");
                                }
                                else
                                {
                                    // CPLD 下载成功 , FPGA 下载失败，但是选择CPLD烧录
                                    var resultObj = this.Invoke(new Func<object>(() => AppHelper.MsgAskWarn("CPLD 下载成功 , FPGA 下载失败, 是否继续烧录FPGA？")));
                                    DialogResult result = (DialogResult)resultObj;
                                    userChoice = (result == DialogResult.Yes) ? 0 : -1;

                                    if (userChoice == -1)
                                    {
                                        ShowError("操作已取消，无法继续烧录CPLD。");
                                    }
                                }
                            }

                            if (userChoice == -1) return -1;

                            // 继续执行写入程序
                            return WriteProgramOnline();
                        }
                    }
                    else if(mode == 1)  // 验证模式
                    {
                        if(writeProgramType == "CPLD")
                        {
                            if (ret == (int)DownloadResult.CPLDFailed_FPGASuccess ||
                                ret == (int)DownloadResult.CPLDEmpty_FPGAFULL)
                            {
                                ShowError("验证失败，找不到CPLD程序文件。");
                                return 0;
                            }
                        }
                        else if(writeProgramType == "FPGA")
                        {
                            if (ret == (int)DownloadResult.CPLDFULL_FPGAEmpty || 
                                ret == (int)DownloadResult.CPLDSuccess_FPGAFailed)
                            {
                                ShowError("验证失败，找不到FPGA程序文件。");
                                return 0;
                            }
                        }
                        return VerifyProgramOnline();
                    }
                    else
                    {
                        ShowError("请选择操作的模式。");
                        return 0;
                    }
                }
                catch (Exception ex)
                {
                    ShowError($"错误：{ex.Message}");
                    LogUtils.Error("运行错误。", ex);
                    return -1;
                }
            }, cancellationTokenSource.Token);

            task.ContinueWith((t) =>
            {
                SendMessage((int)EN_APP_MESSAGE.DOWNLOAD_FINISHED, t.Result, 0);
                downloading = false;
            });
        }

        private int Download()
        {
            ShowInfo("------------开始下载------------");
            DownloadLog downloadLog = new DownloadLog
            {
                BarCode = inputCode,
                ModelName = barSerial,
                QcCode = barQcCode,
                Code = barCode,
                ChipVersion = barVersion,
                VersionSpecFile = currentVersionSpecFile.name,
                //SelectedModel = modelName,
                CPLDPath = "",
                FPGAPath = "",

                Result = false,
                CPLDResult = 0,
                FPGAResult = 0,
                Error = "",
                OpUser = LoginUser.User.Name,
                StartTime = DateTime.Now
            };

            try
            {
                int ret1 = 0;
                int ret2 = 0;

                var dr = dtVersionInfo.Rows[selectedIndex];
                string modelName = dr["型号"].ToString();
                string cpldPath = dr["CPLD路径"].ToString();
                string fpgaPath = dr["FPGA路径"].ToString();
                if (cpldPath == "" && fpgaPath == "")
                {
                    ShowError($"错误：型号“{modelName}”的CPLD路径和FPGA路径都为空！");
                    return -1;
                }
                selectedModel = modelName;
                downloadLog.SelectedModel = selectedModel;
                downloadLog.CPLDPath = cpldPath;
                downloadLog.FPGAPath = fpgaPath;

                var cplds = cpldPath.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                var fpgas = fpgaPath.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                if (cplds.Length > 1 || fpgas.Length > 1)
                {
                    ShowWarning("CPLD路径或FPGA路径不唯一！");
                    int cpldIndex = -1;
                    int fpgaIndex = -1;
                    bool canceled = false;
                    this.Invoke(new Action(() =>
                    {
                        string tips = "CPLD路径或FPGA路径不唯一，请确认！";
                        using (var dlg = new SelectPathForm(new List<string>(cplds), new List<string>(fpgas), tips))
                        {
                            if (dlg.ShowDialog(this) != DialogResult.OK)
                            {
                                canceled = true;
                                return;
                            }
                            cpldIndex = dlg.SelectedCPLDIndex;
                            fpgaIndex = dlg.SelectedFPGAIndex;
                        }
                    }));

                    if (canceled)
                    {
                        ShowWarning("取消下载");
                        downloadLog.Error = "取消下载";
                        downloadLog.FinishTime = DateTime.Now;
                        Data.AddDownloadLog(downloadLog);
                        return -9;
                    }
                    if (cpldIndex >= 0 && cpldIndex < cplds.Length) dr["CPLDPath"] = cplds[cpldIndex];
                    if (fpgaIndex >= 0 && fpgaIndex < fpgas.Length) dr["FPGAPath"] = fpgas[fpgaIndex];
                }

                // 通知主线程更新UI
                this.BeginInvoke(new Action(() =>
                {
                    AppHelper.SetBind(dtVersionInfo, panel4);
                    var cm = (CurrencyManager)this.BindingContext[dtVersionInfo];
                    cm.Position = selectedIndex;
                }));

                cpldPath = dr["CPLDPath"].ToString().Replace('\\', '/');
                fpgaPath = dr["FPGAPath"].ToString().Replace('\\', '/');
                selectedCPLDPath = cpldPath;
                selectedFPGAPath = fpgaPath;
                // 有多个路径的情况，这里重新赋值一下
                downloadLog.CPLDPath = selectedCPLDPath;
                downloadLog.FPGAPath = selectedFPGAPath;

                // 下载CPLD程序
                if (cpldPath != "")
                {
                    if (!cpldPath.StartsWith("AnyShare://档案中心"))
                    {
                        string[] paths = new string[] { "AnyShare:/", "档案中心", "gc", "底层软件", "CPLD程序" };
                        string prefix = null;
                        for (int i = 1; i <= 4; i++)
                        {
                            if (cpldPath.StartsWith(paths[i]))
                            {
                                prefix = String.Join("/", paths, 0, i);
                                break;
                            }
                        }
                        if (prefix == null)
                        {
                            ShowError($"错误：CPLD程序路径不合规。CPLD路径：{cpldPath}");

                            downloadLog.Error = "CPLD程序路径不合规";
                            downloadLog.FinishTime = DateTime.Now;
                            Data.AddDownloadLog(downloadLog);

                            return -5;
                        }
                        cpldPath = prefix + "/" + cpldPath;
                    }
                    lastError = "";
                    ret1 = DownloadProgramFile(1, cpldPath);
                    if(ret1 != 0)
                    {
                        ShowError("错误：CPLD下载失败");
                    }
                }
                else
                {
                    ShowWarning("警告：CPLD程序路径为空");
                    string delPath = Path.Combine(downloadPath, "CPLD");
                    if (Directory.Exists(delPath)) Directory.Delete(delPath, true);
                    previousCPLDDocidInfo = null;
                }

                if (cancellationTokenSource.Token.IsCancellationRequested)
                {
                    downloadLog.Error = "取消下载";
                    downloadLog.FinishTime = DateTime.Now;
                    Data.AddDownloadLog(downloadLog);
                    return -9;
                }
                
                if (fpgaPath != "")
                {
                    if (!fpgaPath.StartsWith("AnyShare://档案中心"))
                    {
                        string[] paths = new string[] { "AnyShare:/", "档案中心", "gc", "底层软件", "FPGA程序" };
                        string prefix = null;
                        for (int i = 1; i <= 4; i++)
                        {
                            if (fpgaPath.StartsWith(paths[i]))
                            {
                                prefix = String.Join("/", paths, 0, i);
                                break;
                            }
                        }
                        if (prefix == null)
                        {
                            ShowError($"FPGA程序路径不合规。FPGA路径：{fpgaPath}");

                            downloadLog.Error = "FPGA程序路径不合规";
                            downloadLog.FinishTime = DateTime.Now;
                            Data.AddDownloadLog(downloadLog);

                            return -6;
                        }
                        fpgaPath = prefix + "/" + fpgaPath;
                    }

                    lastError = "";
                    ret2 = DownloadProgramFile(2, fpgaPath);
                    if (ret2 != 0)
                    {
                        ShowError("错误：FPGA下载失败");
                    }
                }
                else
                {
                    ShowWarning("警告：FPGA程序路径为空");
                    string delPath = Path.Combine(downloadPath, "FPGA");
                    if (Directory.Exists(delPath)) Directory.Delete(delPath, true);
                    previousFPGADocidInfo = null;
                }

                if (cancellationTokenSource.Token.IsCancellationRequested)
                {
                    downloadLog.Error = "取消下载";
                    downloadLog.FinishTime = DateTime.Now;
                    Data.AddDownloadLog(downloadLog);
                    return -9;
                }

                int resultCode = HandleDownload(cpldPath, fpgaPath, ret1, ret2, downloadLog);
                if (resultCode == 0 || resultCode == (int)DownloadResult.CPLDEmpty_FPGAFULL || resultCode == (int)DownloadResult.CPLDFULL_FPGAEmpty)
                {
                    ShowSucess("----- 下载完成！-----");
                    SendDownloadProgress(11, 100);
                }
                else
                {
                    ShowError("----- 下载错误！-----");
                }
                return resultCode;
            }
            catch (Exception ex)
            {
                ShowError($"错误：{ex.Message}");
                ShowError("----- 下载错误！-----");
                LogUtils.Error("下载失败", ex);
                downloadLog.Error = $"系统错误:{ex.Message}";
                downloadLog.FinishTime = DateTime.Now;
                Data.AddDownloadLog(downloadLog);
                return -1;
            }
        }

        public int HandleDownload(string cpldPath, string fpgaPath, int ret1, int ret2, DownloadLog downloadLog)
        {
            string lastError = string.Empty;
            int resultCode = 0;

            if (cpldPath == "" && fpgaPath != "")
            {
                resultCode = HandleCPLDEmpty_FPGA(ret2, ref lastError, downloadLog);
            }
            else if (cpldPath != "" && fpgaPath == "")
            {
                resultCode = HandleCPLDFull_FPGAEmpty(ret1, ref lastError, downloadLog);
            }
            else if (ret1 != 0 && ret2 == 0)
            {
                lastError = "CPLD 下载失败, FPGA 下载成功";
                resultCode = (int)DownloadResult.CPLDFailed_FPGASuccess;
                SetDownloadLog(false, 0, 1, downloadLog);
            }
            else if (ret1 == 0 && ret2 != 0)
            {
                lastError = "CPLD 下载成功, FPGA 下载失败";
                resultCode = (int)DownloadResult.CPLDSuccess_FPGAFailed;
                SetDownloadLog(false, 1, 0, downloadLog);
            }
            else if (ret1 != 0 && ret2 != 0)
            {
                lastError = "CPLD 和 FPGA 下载都失败";
                resultCode = (int)DownloadResult.ALLDownloadFailed;
                SetDownloadLog(false, 0, 0, downloadLog);
            }
            else if (ret1 == 0 && ret2 == 0)
            {
                lastError = "";
                resultCode = 0;
                SetDownloadLog(true, 1, 1, downloadLog);
            }

            downloadLog.Error = lastError;
            downloadLog.FinishTime = DateTime.Now;

            Data.AddDownloadLog(downloadLog);

            return resultCode;
        }

        private int HandleCPLDEmpty_FPGA(int ret2, ref string lastError, DownloadLog downloadLog)
        {
            int resultCode;
            if (ret2 != 0)
            {
                lastError = "CPLD 路径为空, FPGA 下载失败";
                resultCode = (int)DownloadResult.ALLDownloadFailed;
                SetDownloadLog(false, 0, 0, downloadLog);
            }
            else
            {
                lastError = "CPLD 路径为空, FPGA 下载成功";
                resultCode = (int)DownloadResult.CPLDEmpty_FPGAFULL;
                SetDownloadLog(true, 0, 1, downloadLog);
            }
            return resultCode;
        }

        private int HandleCPLDFull_FPGAEmpty(int ret1, ref string lastError, DownloadLog downloadLog)
        {
            int resultCode;
            if (ret1 != 0)
            {
                lastError = "CPLD 下载失败, FPGA 路径为空";
                resultCode = (int)DownloadResult.ALLDownloadFailed;
                SetDownloadLog(false, 0, 0, downloadLog);
            }
            else
            {
                lastError = "CPLD 下载成功, FPGA 路径为空";
                resultCode = (int)DownloadResult.CPLDFULL_FPGAEmpty;
                SetDownloadLog(true, 1, 0, downloadLog);
            }
            return resultCode;
        }

        private void SetDownloadLog(bool result, int cpldResult, int fpgaResult, DownloadLog downloadLog)
        {
            downloadLog.Result = result;
            downloadLog.CPLDResult = cpldResult;
            downloadLog.FPGAResult = fpgaResult;
        }

        private int WriteProgramLocal()
        {
            ShowInfo("------------开始烧录------------");
            ProgramFlashLog flashLog = new ProgramFlashLog
            {
                BarCode = inputCode,
                ModelName = barSerial,
                QcCode = barQcCode,
                Code = barCode,
                ChipVersion = barVersion,
                SelectedModel = barVersion,
                ArcType = writeProgramType,
                SelectedPath = currentSelectLocalPath,
                FileName = "",
                FileStoragePath = currentSelectLocalPath,
                Result = false,
                Error = "",
                OpUser = LoginUser.User.Name,
                StartTime = DateTime.Now
            };

            try
            {
                if (!EnsureDirectoryExists())
                {
                    LogUtils.Error("文件夹创建失败");
                }

                string writeFilePath = currentSelectLocalPath;
                flashLog.FileName = Path.GetFileName(writeFilePath);

                string cacheFile = Path.Combine(cachePath, Path.GetFileName(writeFilePath));
                ShowInfo($"开始烧录本地文件：{cacheFile}");

                // 在UI线程中禁用取消按钮
                this.BeginInvoke((MethodInvoker)delegate {
                    buttonCancel.Enabled = false;
                });

                // 移除缓存文件只读属性（如果存在）
                RemoveReadOnlyAttribute(cacheFile);
                File.Copy(writeFilePath, cacheFile, true);

                int ret = WriteFlash(cacheFile);
                
                RemoveReadOnlyAttribute(cacheFile);
                File.Delete(cacheFile);
                    
                if (ret == 0)
                {
                    flashLog.Result = true;
                    flashLog.FinishTime = DateTime.Now;
                    Data.AddProgramFlashLog(flashLog);
                    ShowSucess("----- 烧录成功！-----");
                }
                else
                {
                    flashLog.Error = "执行烧录命令失败";
                    flashLog.FinishTime = DateTime.Now;
                    Data.AddProgramFlashLog(flashLog);
                    ShowError("----- 烧录失败！-----");
                }
                return ret;
            }
            catch (Exception ex)
            {
                ShowError($"错误：{ex.Message}");
                ShowError("------------烧录失败！------------");
                LogUtils.Error("烧录失败", ex);

                flashLog.Error = $"系统错误:{ex.Message}";
                flashLog.FinishTime = DateTime.Now;
                Data.AddProgramFlashLog(flashLog);

                return -1;
            }
            finally
            {
                ResetData();
            }
        }

        /// <summary>
        /// 移除文件的只读属性（如果存在）
        /// </summary>
        /// <param name="filePath">文件路径</param>
        private void RemoveReadOnlyAttribute(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    FileInfo fi = new FileInfo(filePath);
                    if ((fi.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                    {
                        LogUtils.Info($"移除只读属性: {filePath}");
                        fi.Attributes &= ~FileAttributes.ReadOnly;
                    }
                }
            }
            catch (Exception ex)
            {
                LogUtils.Error($"移除只读属性失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 烧录程序
        /// </summary>
        /// <returns></returns>
        private int WriteProgramOnline()
        {
            ShowInfo("------------开始烧录------------");
            ProgramFlashLog flashLog = new ProgramFlashLog
            {
                BarCode = inputCode,
                ModelName = barSerial,
                QcCode = barQcCode,
                Code = barCode,
                ChipVersion = barVersion,
                SelectedModel = selectedModel,
                ArcType = writeProgramType,
                SelectedPath = "",
                FileName = "",
                FileStoragePath = "",

                Result = false,
                Error = "",
                OpUser = LoginUser.User.Name,
                StartTime = DateTime.Now
            };

            try
            {
                string programPathPrefix = downloadPath;
                if (writeProgramType == "CPLD")
                {
                    flashLog.SelectedPath = selectedCPLDPath;
                    if (selectedCPLDPath == "" || currentCPLDDocidInfo == null)
                    {
                        ShowError("CPLD路径不存在！");

                        flashLog.Error = "CPLD路径不存在";
                        flashLog.FinishTime = DateTime.Now;
                        Data.AddProgramFlashLog(flashLog);

                        return -1;
                    }
                    programPathPrefix = Path.Combine(downloadPath, "CPLD", currentCPLDDocidInfo.name);
                }
                else  // FPGA
                {
                    flashLog.SelectedPath = selectedFPGAPath;
                    if (selectedFPGAPath == "" || currentFPGADocidInfo == null)
                    {
                        ShowError("FPGA路径不存在！");
                        flashLog.Error = "FPGA路径不存在";
                        flashLog.FinishTime = DateTime.Now;
                        Data.AddProgramFlashLog(flashLog);
                        return -1;
                    }
                    programPathPrefix = Path.Combine(downloadPath, "FPGA", currentFPGADocidInfo.name);
                }

                // var files = Directory.GetFiles(programPathPrefix, "*.bit", SearchOption.AllDirectories);
                var files = Directory.GetFiles(programPathPrefix, "*.bit", SearchOption.AllDirectories)
                    .Where(file => !file.Contains("历史") &&
                                   !file.Split(Path.DirectorySeparatorChar).Any(part => part.Equals("code", StringComparison.OrdinalIgnoreCase)))
                    .ToArray();


                if (files.Length == 0)
                {
                    ShowError("烧录失败，找不到烧录程序BIT文件。");
                    flashLog.Error = "找不到烧录程序BIT文件";
                    flashLog.FinishTime = DateTime.Now;
                    Data.AddProgramFlashLog(flashLog);
                    return -1;
                }

                string writeFilePath = files[0];
                // “历史文件”
                bool needConfirm = false;
                string tips = "烧录程序BIT文件不唯一，请选择！";

                /*
                if (files.Length == 1 && files[0].Contains("历史文件"))
                {
                    tips = "烧录程序BIT文件是“历史文件”，请确认！";
                    needConfirm = true;
                }
                */
                if (files.Length > 1)
                {
                    needConfirm = true;
                    int index = -1;
                    if (needConfirm && isFirstSelectVersion)
                    {
                        // 弹窗需要确认
                        bool canceled = false;
                        this.Invoke(new Action(() =>
                        {
                            using (var dlg = new SelectWriteFileForm(files, tips, true))
                            {
                                if (dlg.ShowDialog(this) != DialogResult.OK)
                                {
                                    canceled = true;
                                    return;
                                }
                                index = dlg.SelectedIndex;
                            }
                        }));

                        if (canceled)
                        {
                            ShowWarning("取消操作");

                            flashLog.Error = "取消操作";
                            flashLog.FinishTime = DateTime.Now;
                            Data.AddProgramFlashLog(flashLog);
                            return -9;
                        }
                        isFirstSelectVersion = false;
                    }
                    else
                    {
                        using (var dlg = new SelectWriteFileForm(files, tips, false))
                        {
                            index = dlg.SelectedIndex;
                        }
                    }

                    if (index < 0 || index >= files.Length)
                    {
                        flashLog.FinishTime = DateTime.Now;
                        Data.AddProgramFlashLog(flashLog);
                        return -1;
                    }
                    writeFilePath = files[index];
                }
                else
                {
                    writeFilePath = files[0];
                }
                
                flashLog.FileName = Path.GetFileName(writeFilePath);
                string fileStoragePath = writeFilePath.Remove(0, programPathPrefix.Length + 1).Replace('\\', '/');
                flashLog.FileStoragePath = $"{flashLog.SelectedPath}/{fileStoragePath}";

                // 确保路径存在
                if (!EnsureDirectoryExists())
                {
                    LogUtils.Error("文件夹创建失败");
                }

                string cacheFile = Path.Combine(cachePath, Path.GetFileName(writeFilePath));
                ShowInfo($"开始烧录文件：{cacheFile}");

                this.BeginInvoke((MethodInvoker)delegate
                {
                    // 开始烧录后，禁止取消
                    buttonCancel.Enabled = false;
                });

                File.Copy(writeFilePath, cacheFile, true);
                int ret = WriteFlash(cacheFile);
                File.Delete(cacheFile);

                if (ret == 0)
                {
                    flashLog.Result = true;
                    flashLog.FinishTime = DateTime.Now;
                    Data.AddProgramFlashLog(flashLog);
                    ShowSucess("----- 烧录成功！-----");
                }
                else
                {
                    flashLog.Error = "执行烧录命令失败";
                    flashLog.FinishTime = DateTime.Now;
                    Data.AddProgramFlashLog(flashLog);
                    ShowError("----- 烧录失败！-----");
                }
                return ret;
                
            }
            catch (Exception ex)
            {
                ShowError($"错误：{ex.Message}");
                ShowError("------------烧录失败！------------");
                LogUtils.Error("烧录失败", ex);

                flashLog.Error = $"系统错误:{ex.Message}";
                flashLog.FinishTime = DateTime.Now;
                Data.AddProgramFlashLog(flashLog);

                return -1;
            }
            finally
            {
                ResetData();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filename">程序文件路径，不能有中文</param>
        /// <returns></returns>
        private int WriteFlash(string filename)
        {
            int result = 0;
            string tempFilePath = Path.GetTempFileName();
            try
            {
                string cmd = $@"download -bit ""{filename.Replace('\\', '/')}"" -mode program_spi -v -spd 6 -sec 64 -cable 0";
                File.WriteAllText(tempFilePath, cmd);

                ProcessStartInfo processStartInfo = new ProcessStartInfo
                {
                    FileName = commandTool,
                    Arguments = tempFilePath,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                // 启动进程
                using (Process process = new Process { StartInfo = processStartInfo })
                {
                    currentWriteLog.Clear();
                    process.OutputDataReceived += (sender, e) =>
                    {
                        if (e.Data != null)
                        {
                            currentWriteLog.Add(e.Data);
                        }
                    };

                    process.Start();
                    process.BeginOutputReadLine();  
                    SendDownloadProgress(12, -1);
                    process.WaitForExit();
                    //process.Kill();
                    result = process.ExitCode;
                    if (result != 0)
                    {
                        currentWriteLog.Add(process.StandardError.ReadToEnd()); 
                    }

                    if (viewForm != null)
                    {
                        viewForm.SetContent(currentWriteLog);
                    }

                    process.Close();
                }
            }
            catch (Exception ex)
            {
                result = -1;
                ShowError($"烧录错误：{ex.Message}");
            }
            finally
            {
                File.Delete(tempFilePath);
            }

            return result;
        }
        
        private int VerifyProgramLocal()
        {

            ShowInfo("------------开始验证------------");
            ProgramVerifyLog verifyLog = new ProgramVerifyLog
            {
                BarCode = barCode,
                ModelName = barSerial,
                QcCode = barQcCode,
                Code = barCode,
                ChipVersion = barVersion,
                SelectedModel = barSerial,
                ArcType = writeProgramType,
                SelectedPath = currentSelectLocalPath,
                FileName = "",
                FileStoragePath = currentSelectLocalPath,

                Result = false,
                Error = "",
                OpUser = LoginUser.User.Name,
                StartTime = DateTime.Now
            };
            try
            {
                string writeFilePath = currentSelectLocalPath;
                verifyLog.FileName = Path.GetFileName(writeFilePath);
                
                // 确保路径存在
                if (!EnsureDirectoryExists())
                {
                    LogUtils.Error("文件夹创建失败");
                }

                string cacheFile = Path.Combine(cachePath, Path.GetFileName(writeFilePath));
                ShowInfo($"开始验证文件：{cacheFile}");

                this.BeginInvoke((MethodInvoker)delegate {
                    // 开始后，禁止取消
                    buttonCancel.Enabled = false;
                });

                File.Copy(writeFilePath, cacheFile, true);
                int ret = Verify(cacheFile);
                File.Delete(cacheFile);

                if (ret == 0)
                {
                    verifyLog.Result = true;
                    verifyLog.FinishTime = DateTime.Now;
                    Data.AddProgramVerifyLog(verifyLog);
                    ShowSucess("----- 验证成功，程序一致！-----");
                }
                else
                {
                    verifyLog.Error = "验证失败！";
                    verifyLog.FinishTime = DateTime.Now;
                    Data.AddProgramVerifyLog(verifyLog);
                    ShowError("----- 验证失败！-----");
                }

                return ret;
            }
            catch (Exception ex)
            {
                ShowError($"错误：{ex.Message}");
                ShowError("----- 验证失败！-----");
                LogUtils.Error("验证失败", ex);

                verifyLog.Error = $"系统错误:{ex.Message}";
                verifyLog.FinishTime = DateTime.Now;
                Data.AddProgramVerifyLog(verifyLog);

                return -1;
            }
            finally
            {
                ResetData();
            }
        }
        
        /// <summary>
        /// 验证程序
        /// </summary>
        /// <returns></returns>
        private int VerifyProgramOnline()
        {
            ShowInfo("------------开始验证------------");
            ProgramVerifyLog verifyLog = new ProgramVerifyLog
            {
                BarCode = inputCode,
                ModelName = barSerial,
                QcCode = barQcCode,
                Code = barCode,
                ChipVersion = barVersion,
                SelectedModel = selectedModel,
                ArcType = writeProgramType,
                SelectedPath = "",
                FileName = "",
                FileStoragePath = "",

                Result = false,
                Error = "",
                OpUser = LoginUser.User.Name,
                StartTime = DateTime.Now
            };

            try
            {
                string programPathPrefix = downloadPath;
                if (writeProgramType == "CPLD")
                {
                    verifyLog.SelectedPath = selectedCPLDPath;
                    if (selectedCPLDPath == "" || currentCPLDDocidInfo == null)
                    {
                        ShowError("CPLD路径不存在！");

                        verifyLog.Error = "CPLD路径不存在";
                        verifyLog.FinishTime = DateTime.Now;
                        Data.AddProgramVerifyLog(verifyLog);

                    return -1;
                }
                programPathPrefix = Path.Combine(downloadPath, "CPLD", currentCPLDDocidInfo.name);
                }
                else  // FPGA
                {
                    verifyLog.SelectedPath = selectedFPGAPath;
                    if (selectedFPGAPath == "" || currentFPGADocidInfo == null)
                    {
                        ShowError("FPGA路径不存在！");
                        verifyLog.Error = "FPGA路径不存在";
                        verifyLog.FinishTime = DateTime.Now;
                        Data.AddProgramVerifyLog(verifyLog);
                        return -1;
                    }
                    programPathPrefix = Path.Combine(downloadPath, "FPGA", currentFPGADocidInfo.name);
                }

                var files = Directory.GetFiles(programPathPrefix, "*.bit", SearchOption.AllDirectories);
                if (files.Length == 0)
                {
                    ShowError("验证失败，找不到指定的验证程序文件。");
                    verifyLog.Error = "找不到验证程序文件";
                    verifyLog.FinishTime = DateTime.Now;
                    Data.AddProgramVerifyLog(verifyLog);
                    return -1;
                }

                string writeFilePath = files[0];
                // “历史文件”
                bool needConfirm = false;
                string tips = "验证程序文件不唯一，请选择！";
                if (files.Length == 1 && files[0].Contains("历史文件"))
                {
                    tips = "验证程序文件是“历史文件”，请确认！";
                    needConfirm = true;
                }
                else if (files.Length > 1)
                {
                    needConfirm = true;
                    int index = -1;
                    if (needConfirm && isFirstSelectVersion)
                    {
                        // 弹窗需要确认
                        bool canceled = false;
                        this.Invoke(new Action(() =>
                        {
                            using (var dlg = new SelectWriteFileForm(files, tips, true))
                            {
                                if (dlg.ShowDialog(this) != DialogResult.OK)
                                {
                                    canceled = true;
                                    return;
                                }
                                index = dlg.SelectedIndex;
                            }
                        }));

                        if (canceled)
                        {
                            ShowWarning("取消操作");

                            verifyLog.Error = "取消操作";
                            verifyLog.FinishTime = DateTime.Now;
                            Data.AddProgramVerifyLog(verifyLog);
                            return -9;
                        }
                        isFirstSelectVersion = false;
                    }
                    else
                    {
                        using (var dlg = new SelectWriteFileForm(files, tips, false))
                        {
                            index = dlg.SelectedIndex;
                        }
                    }

                    if (index < 0 || index >= files.Length)
                    {
                        verifyLog.FinishTime = DateTime.Now;
                        Data.AddProgramVerifyLog(verifyLog);
                        return -1;
                    }
                    writeFilePath = files[index];
                }
                else
                {
                    writeFilePath = files[0];
                }

                verifyLog.FileName = Path.GetFileName(writeFilePath);
                string fileStoragePath = writeFilePath.Remove(0, programPathPrefix.Length + 1).Replace('\\', '/');
                verifyLog.FileStoragePath = $"{verifyLog.SelectedPath}/{fileStoragePath}";

                // 确保路径存在
                if (!EnsureDirectoryExists())
                {
                    LogUtils.Error("文件夹创建失败");
                }

                string cacheFile = Path.Combine(cachePath, Path.GetFileName(writeFilePath));
                ShowInfo($"开始验证文件：{cacheFile}");

                this.BeginInvoke((MethodInvoker)delegate {
                    // 开始后，禁止取消
                    buttonCancel.Enabled = false;
                });

                File.Copy(writeFilePath, cacheFile, true);
                int ret = Verify(cacheFile);
                File.Delete(cacheFile);

                if (ret == 0)
                {
                    verifyLog.Result = true;
                    verifyLog.FinishTime = DateTime.Now;
                    Data.AddProgramVerifyLog(verifyLog);
                    ShowSucess("----- 验证成功，程序一致！-----");
                }
                else
                {
                    verifyLog.Error = "验证失败！";
                    verifyLog.FinishTime = DateTime.Now;
                    Data.AddProgramVerifyLog(verifyLog);
                    ShowError("----- 验证失败！-----");
                }

                return ret;
            }
            catch (Exception ex)
            {
                ShowError($"错误：{ex.Message}");
                ShowError("----- 验证失败！-----");
                LogUtils.Error("验证失败", ex);

                verifyLog.Error = $"系统错误:{ex.Message}";
                verifyLog.FinishTime = DateTime.Now;
                Data.AddProgramVerifyLog(verifyLog);

                return -1;
            }
        }

        /// <summary>
        /// 验证
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        private int Verify(string filename)
        {
            int result = 0;
            string tempFilePath = Path.GetTempFileName();
            try
            {
                string cmd = "";
                if (writeProgramType == "CPLD")
                {
                    cmd = $@"download -bit ""{filename.Replace('\\', '/')}"" -mode verify_spi -spd 7 -cable 0 -flashsize {flashSize}";
                }
                else                {
                    cmd = $@"download -bit ""{filename.Replace('\\', '/')}"" -mode x_rdbk -spd 4 -sec 64 -cable 0";
                }
                File.WriteAllText(tempFilePath, cmd);

                ProcessStartInfo processStartInfo = new ProcessStartInfo
                {
                    FileName = commandTool,
                    Arguments = tempFilePath,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                // 启动进程
                using (Process process = new Process { StartInfo = processStartInfo })
                {
                    currentWriteLog.Clear();
                    process.OutputDataReceived += (sender, e) =>
                    {
                        if (e.Data != null)
                        {
                            currentWriteLog.Add(e.Data);
                        }
                    };

                    process.Start();
                    process.BeginOutputReadLine();  // 开始异步读取输出
                    SendDownloadProgress(12, -1);
                    process.WaitForExit();
                    //process.Kill();
                    result = process.ExitCode;
                    if (result != 0)
                    {
                        currentWriteLog.Add(process.StandardError.ReadToEnd());
                    }

                    if (viewForm != null)
                    {
                        viewForm.SetContent(currentWriteLog);
                    }

                    process.Close();
                }
            }
            catch (Exception ex)
            {
                result = -1;
                ShowError($"验证失败，程序错误：{ex.Message}");
            }
            finally
            {
                File.Delete(tempFilePath);
            }   

            return result;
        }

        /// <summary>
        /// 选择型号
        /// </summary>
        /// <returns></returns>
        private int SelectSerial(DataTable dt)
        {
            string inputSerial = "";
            foreach (DataRow dr in dt.Rows)
            {
                dr["Flag"] = 0;
                string serial = dr["Serial"].ToString();
                string version = dr["Version"].ToString();
                int versionFlag = AppHelper.ToInt32(dr["VersionFlag"]);

                inputSerial = barSerial;
                if (barQcCode != "") inputSerial = $"{barSerial}{barQcCode}";
                if (inputSerial == serial)
                {
                    if (version == "")
                    {
                        dr["Flag"] = 1;
                    }
                    else
                    {
                        var v1 = new Version(version);
                        var v2 = new Version(barVersion);
                        switch(versionFlag)
                        {
                            case 0:
                                if (v1 == v2) dr["Flag"] = 2;
                                else dr["Flag"] = 3;
                                break;
                            case -2:  // 之前版本
                                if (v1 > v2) dr["Flag"] = 2;
                                else dr["Flag"] = 3;
                                break;
                            case -1:  // 及之前版本
                                if (v1 >= v2) dr["Flag"] = 2;
                                else dr["Flag"] = 3;
                                break;
                            case 1:  // 及之后版本
                                if (v1 <= v2) dr["Flag"] = 2;
                                else dr["Flag"] = 3;
                                break;
                            case 2:  // 之后版本
                                if (v1 < v2) dr["Flag"] = 2;
                                else dr["Flag"] = 3;
                                break;
                            default:
                                if (v1 == v2) dr["Flag"] = 2;
                                else dr["Flag"] = 3;
                                break;
                        }
                    }
                }
            }

            var dv0 = new DataView(dt, "Flag > 0", "Index", DataViewRowState.CurrentRows);
            var dv1 = new DataView(dt, "Flag = 1", "Index", DataViewRowState.CurrentRows);
            var dv2 = new DataView(dt, "Flag = 2", "Index", DataViewRowState.CurrentRows);
            var dv3 = new DataView(dt, "Flag = 3", "Index", DataViewRowState.CurrentRows);
            var dvc = new DataView(dt, $"Serial LIKE '{barSerial}%'", "Index", DataViewRowState.CurrentRows);

            HashSet<int> indexs = new HashSet<int>();
            string tips = "";
            if (dv2.Count == 1)  // 优先判断 型号+版本匹配成功
            {
                selectedIndex = AppHelper.ToInt32(dv2[0]["Index"]);
                return 0;
            }
            else if (dv1.Count == 1 && dv2.Count == 0 && dv3.Count == 0)
            {
                selectedIndex = AppHelper.ToInt32(dv1[0]["Index"]);
                return 0;
            }

            if (dv1.Count == 0 && dv2.Count == 0 && dv3.Count == 1)
            {
                indexs.Add(AppHelper.ToInt32(dv3[0]["Index"]));
                tips = "型号匹配成功，但版本号不一致，请确认！";
                ShowWarning("型号匹配，版本号不一致！");
            }
            else if (dv0.Count == 0)
            {
                if (barQcCode != "" && dvc.Count > 0)
                {
                    // 匹配型号，但质控码不匹配
                    foreach (DataRowView drv in dvc)
                    {
                        indexs.Add(AppHelper.ToInt32(drv["Index"]));
                    }
                    tips = "匹配型号，但无质控码，请确认！";
                    ShowWarning($"匹配无质控码的型号: {barSerial}！");
                }
                else
                {
                    ShowError("找不到匹配的型号");
                    return -2;
                }
            }
            else // dv0.Count > 1
            {
                foreach (DataRowView drv in dv0)
                {
                    indexs.Add(AppHelper.ToInt32(drv["Index"]));
                }
                tips = "匹配的型号不唯一，请确认！";
                ShowWarning("匹配的型号不唯一！");
            }

            int ret = 0;

            // 匹配型号不唯一，如果是同型号的，选择一次
            // Invoke 阻塞当前线程，在UI线程拉起选择界面
            if (isFirstSelectSerial)
            {
                this.Invoke(new Action(() =>
                {
                    var dv = new DataView(dtVersionInfo, $"Index IN ({String.Join(",", indexs)})", "Index", DataViewRowState.CurrentRows);
                    int index = SelectManually(dv, tips, false);
                    if (index >= 0) {
                        selectedIndex = index;
                        isFirstSelectSerial = false;
                    } 
                    else
                    {
                        ret = -3;
                        isFirstSelectSerial = true;
                        ShowWarning("取消操作");
                    }
                })); 
            }
            else
            {
                var dv = new DataView(dtVersionInfo, $"Index IN ({String.Join(",", indexs)})", "Index", DataViewRowState.CurrentRows);
                int index = SelectManually(dv, tips, true);
                if (index >= 0) selectedIndex = index;
            }
            return ret;
        }

        private int SelectManually(DataView dv, string tips,bool isFirstSelect)
        {
            using (var dlg = new SelectForm(dv, tips, isFirstSelect))
            {
                if (!isFirstSelect && dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return -2;
                }
                return dlg.SelectIndex;
            }
        }

        private bool GetCodeInfoFromMes(string _code,ref string result)
        {
            ShowInfo($"从MES获取条码信息，code:{_code}");
            MESResponse res = MESApi.GetBJXHInfoByBC(_code);
            if (res.Result != 0)
            {
                LogUtils.Error(res.Message);
                ShowError($"获取条码信息失败，code:{_code}");
                return false;
            }

            // 返回结果 res.Text 可能是一个 json: {"result": "0", "info": "条码格式有误,请检查条码", "token":null}
            //   或： {"result": "0", "info": "未查询到相关信息", "token":null}
            result = res.Text.Trim(' ', '\r', '\n', '\"');  // 删除开头和结尾的\"
            if (result.StartsWith("{\"result\""))
            {
                ShowError($"获取条码信息失败。{result}");
                return false;
            }
            ShowInfo($"获取条码信息成功。返回结果: {result}");
            if (result == "" || result == "FFFFFFFF")
            {
                ShowError("条码格式有误。");
                return false;
            }

            barCode = _code;
            string[] ss = result.Split(new char[] { ' ' }, 3, StringSplitOptions.RemoveEmptyEntries);
            barSerial = ss[0];
            barVersion = String.Empty;
            barQcCode = String.Empty;
            if (ss.Length == 3)
            {
                // FFFFFFFF 不算质控码
                if (ss[1] != "FFFFFFFF") barQcCode = AppHelper.AddBrackets(ss[1]);
                var match = Regex.Match(ss[2], @"^V?(\d+\.\d+\.\d+)", RegexOptions.IgnoreCase);
                if (match.Success) 
                    barVersion = match.Groups[1].Value;
            }
            else if (ss.Length == 2)
            {
                var match = Regex.Match(ss[2], @"^V?(\d+\.\d+\.\d+)", RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    barVersion = match.Groups[1].Value;
                }
                else if (ss[1] != "FFFFFFFF")
                {
                    barQcCode = ss[1];
                }
            }

            // barQcCode = AppHelper.RemoveBrackets(barQcCode);
            return true;
        }

        private bool ParseCodeInfo()
        {
            // BP633 2C24100529700552 V1.1.0 2024-10-28
            try
            {
                SendDownloadProgress(0, -1);
                string code = inputCode.ToUpper();
                var match = Regex.Match(code, @"^([A-Z0-9]{16})$");  // 16位条码
                if (match.Success)
                {
                    string _code = match.Groups[1].Value;
                    
                    string result = string.Empty;
                    if (!isLocalFileMode && !GetCodeInfoFromMes(_code, ref result))
                    {
                        return false;
                    }

                    if (isLocalFileMode)
                    {
                        barCode = _code;
                    }

                    this.BeginInvoke(new Action(()=> {
                        //textBoxBarCode.Text = fullCode;
                        textBoxBarCode.Text = $"{code} -> {result}";
                    }));
                }
                else
                {
                    // WB7262-A0{102CN} 2C24040121001742 V1.0.2 2024-04-02
                    // SR6294-A3-G{03} 2C23110018200082 1.0.2 2023-10-25
                    // 日期可能没有
                    // SR6263-41-G{HK}{101S2} 2D25020600500492 V1.0.1 2025-02-22  （多个自控码）

                    //  string pattern = @"^(?<serial>[A-Z][A-Z0-9-]+)\s*(\{(?<qc>[A-Z0-9]+)\}){0,2}\s+(?<code>[A-Z0-9]{4}\d{12})\s+(V?(?<ver>\d+\.\d+\.\d+))(\s+(?<date>20\d{2}[/-]\d{1,2}[/-]\d{1,2}))?$";
                    string pattern = @"^(?<serial>[A-Z][A-Z0-9-]+)\s*(?<qc>((\{[A-Z0-9]+\})|(\([A-Z0-9]+\)))*?)\s+(?<code>[A-Z0-9]{4}\d{12})\s+(V?(?<ver>\d+\.\d+\.\d+))(\s+(?<date>20\d{2}[/-]\d{1,2}[/-]\d{1,2}))?$";

                    match = Regex.Match(code, pattern, RegexOptions.IgnoreCase);
                    if (!match.Success)
                    {
                        ShowError("条码格式错误。");
                        return false;
                    }
                    else
                    {
                        barSerial = match.Groups["serial"].Value;
                        barQcCode = match.Groups["qc"].Value;
                        barCode = match.Groups["code"].Value;
                        barVersion = match.Groups["ver"].Value;
                        barDate = match.Groups["date"].Value;

                        if (barQcCode == ""){
                            string result = string.Empty;
                            if (!isLocalFileMode && !GetCodeInfoFromMes(barCode, ref result))
                            {
                                return false;
                            }
                            this.BeginInvoke(new Action(() => {
                                textBoxBarCode.Text = $"{barSerial} {barQcCode} {barCode} {barVersion} {barDate}";
                            }));
                        }
                    }
                }
                SendDownloadProgress(0, 100);
                return true;
            }
            catch (Exception ex)
            {
                ShowError("条码格式错误。");
                LogUtils.Error(ex.Message, ex);
                return false;
            }
        }

        private DataTable GetVersionInfoTable()
        {
            // "档案中心/gc/底层软件/底层软件使用版本说明2024.12.24.xls" 文件名会变
            SendDownloadProgress(1, 0);
            ShowInfo("获取底层软件使用版本说明文件docid");
            var files = AnyShareApi.GetDirFiles("档案中心/gc/底层软件");
            if (files == null)
            {
                ShowError("获取底层软件使用版本说明文件docid失败。");
                return null;
            }
            SendDownloadProgress(1, 20);
            //ShowInfo("获取底层软件使用版本说明文件docid成功。");

            AsFileDocIdInfo excelDocinfo = null;
            foreach (var file in files)
            {
                if (Regex.IsMatch(file.name, @"底层软件使用版本说明.+\.(xls|xlsx)"))
                {
                    excelDocinfo = file;
                    break;
                }
            }

            if (excelDocinfo == null)
            {
                ShowError("找不到“底层软件使用版本说明.xls”文件。");
                return null;
            }

            string excelFileName = excelDocinfo.name;
            string excelFileFullPath = Path.Combine(downloadPath, excelFileName);
            // 防止本地修改了Excel文件，总是下载最新的
            //if (alwaysDownload || currentVersionSpecFile == null || !IsSameDocid(currentVersionSpecFile, excelDocinfo))
            {
                ShowInfo("获取底层软件使用版本说明文件下载信息");
                var downloadInfo = AnyShareApi.GetDownloadInfo(excelDocinfo);
                if (downloadInfo == null || downloadInfo.authrequest == null || downloadInfo.authrequest.Count < 2)
                {
                    ShowError("获取底层软件使用版本说明文件下载信息失败。");
                    return null;
                }
                SendDownloadProgress(1, 40);
                //ShowInfo("获取底层软件使用版本说明文件下载信息成功。");

                // 下载新的文件
                ShowInfo("下载底层软件使用版本说明文件...");
                string method = downloadInfo.authrequest[0];
                string url = downloadInfo.authrequest[1];
                bool ret = AnyShareApi.HttpDownloadFile(url, method, excelFileFullPath, (receivedBytes, totalBytes) => {
                    if (totalBytes == 0) return;
                    //int progress = (int)(receivedBytes * 1.0 / totalBytes * 100);
                    int progress = (int)(receivedBytes * 1.0 / totalBytes * 60) + 40;
                    SendDownloadProgress(1, progress);
                });
                if (!ret)
                {
                    ShowError($"下载底层软件使用版本说明文件失败。{AnyShareApi.LastError}");
                    return null;
                }
                ShowInfo("下载底层软件使用版本说明文件成功。");
                currentVersionSpecFile = excelDocinfo;
            }
            //else
            //{
            //    ShowInfo("底层软件使用版本说明已经是最新版本。");
            //}
            SendDownloadProgress(1, 100);

            // 读取版本说明文件
            try
            {
                //string excelFileFullPath = Path.Combine(downloadPath, "底层软件使用版本说明2025.1.15.xls");
                SendDownloadProgress(2, 0);
                ShowInfo("读取底层软件使用版本说明...");
                var dt = NPOIExcel.ReadExcel(excelFileFullPath, "烧录版本");
                if (dt == null || dt.Rows.Count == 0)
                {
                    ShowError("读取底层软件使用版本说明失败。");
                    return null;
                }
                dtVersionInfo = dt;
                // 规范化表格
                dt = FixedVersionInfoTable(ref dtVersionInfo);
                SendDownloadProgress(2, 100);
                ShowInfo("读取底层软件使用版本说明完成。");
                return dt;
            }
            catch (Exception ex)
            {
                LogUtils.Error($"read excel file:{excelFileFullPath} error.", ex);
                ShowError($"读取底层软件使用版本说明失败。{ex.Message}");
                return null;
            }
        }

        private DataTable FixedVersionInfoTable(ref DataTable dt)
        {
            dt.Columns.Add("Index", typeof(int));
            dt.Columns.Add("Serial", typeof(string));
            dt.Columns.Add("Version", typeof(string));
            dt.Columns.Add("VersionFlag", typeof(int));  // 之前版本、之后版本等
            dt.Columns.Add("Flag", typeof(int));
            dt.Columns.Add("CPLDPath", typeof(string));
            dt.Columns.Add("FPGAPath", typeof(string));

            //dt.Columns["CPLD路径"].ColumnName = "CPLDPath";
            //dt.Columns["FPGA路径"].ColumnName = "FPGAPath";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var dr = dt.Rows[i];

                dr["Index"] = i;
                var serial = dr["型号"].ToString();
                serial = serial.Replace("（", "(").Replace("）", ")");
                dr["型号"] = serial.Replace("\n", " ");

                serial = serial.Replace("\n", " \n");
                dr["Serial"] = serial;

                dr["CPLDPath"] = dr["CPLD路径"];
                dr["FPGAPath"] = dr["FPGA路径"];
            }

            var dtClone = dt.Clone();

            int n = dt.Rows.Count;
            for (int i = 0; i < n; i++)
            {
                var dr = dt.Rows[i];
                string originnal_serial = dr["Serial"].ToString();
                if (originnal_serial == "") continue;

                // 先把多行变为1行
                var lines = originnal_serial.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < lines.Length; j++)
                {
                    var line = lines[j];
                    if (line.StartsWith("(") && line.EndsWith(")"))
                    {
                        lines[j] = line.Substring(1, line.Length - 2);
                    }
                }

                string serial = String.Join("/", lines).ToUpper();
                serial = serial.Replace("和", "/").Replace("或", "/");
                serial = Regex.Replace(serial, @"-{2,}", "").Replace("真彩", "").Replace("伪彩", "");

                dr["VersionFlag"] = 0;
                // 以前版本|之前版本|及以前版本|之后版本|及之后版本|以后版本|以上|以下|及以上|及以下 
                if (serial.Contains("之前") || serial.Contains("以前") || serial.Contains("下"))
                {
                    if (serial.Contains("及"))
                    {
                        dr["VersionFlag"] = -1;
                    }
                    else
                    {
                        dr["VersionFlag"] = -2;
                    }
                }
                else if (serial.Contains("之后") || serial.Contains("以后") || serial.Contains("上"))
                {
                    if (serial.Contains("及"))
                    {
                        dr["VersionFlag"] = 1;
                    } 
                    else
                    {
                        dr["VersionFlag"] = 2;
                    }
                }
                serial = serial.Replace("除", "!");
                //serial = Regex.Replace(serial, @"及?(之前|之后|以前|以后|以上|以下)(版本)?", "");
                serial = Regex.Replace(serial, @"[\u4e00-\u9fa5]+", "");  // 删除中文
                // 统一版本号格式
                serial = Regex.Replace(serial, @"\(?V?(\d\.\d{1,2}(\.\d)?)\)?", "($1)", RegexOptions.IgnoreCase);
                // 末尾为 / 接版本号的，把最后的 / 去掉
                serial = Regex.Replace(serial, @"\s*/\s*(\(\d\.\d{1,2}(\.\d)?\))$", "$1");
                // 质控码 圆括号替换为花括号
                serial = Regex.Replace(serial, @"\(([A-Z0-9]+)\)", "{$1}");
                // H/L 结构：xxx-AH/L xxx-AH/AL-G 
                serial = Regex.Replace(serial, @"(?<cc>[A-Z])H/\k<cc>?L(?<tail>([^A-Z0-9]|$))", @"${cc}H{${cc}L}${tail}", RegexOptions.IgnoreCase);

                string version = "";  // 末尾是否有版本号
                var m = Regex.Match(serial, @"\((?<version>\d\.\d{1,2}(\.\d)?)\)$");
                if (m.Success)
                {
                    version = m.Groups["version"].Value;
                    serial = serial.Remove(m.Index, m.Length).Trim();
                }
                dr["Version"] = version;

                SplitSerial(dtClone, dr, serial, version);
            }

            return dtClone;
        }

        private void SplitSerial(DataTable dt, DataRow drSource, string serial, string version)
        {
            var ss = serial.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            string prev = "";
            for (int k = 0; k < ss.Length; k++)
            {
                string ver = version;
                string s0 = ss[k].Trim();
                // 看 s0 是否有版本号
                var m0 = Regex.Match(s0, @"\((?<version>\d\.\d{1,2}(\.\d)?)\)$");
                if (m0.Success)
                {
                    ver = m0.Groups["version"].Value;
                    s0 = s0.Remove(m0.Index, m0.Length).Trim();
                }

                s0 = s0.Replace(" ", "");
                if (prev != "")
                {
                    string prefix = GetCommonPrefix(prev, s0);
                    if (prefix.Length < 4 && prev.Contains("-"))
                    {
                        var sp = prev.Split('-');
                        sp[sp.Length - 1] = s0;
                        s0 = String.Join("-", sp);
                    }
                }
                prev = s0;

                // WB8621-EH/L-G/K{102CN}
                // WB8601EH{L} WB8601-FH{FL}-G WB8601-FH{FL}-G{102CN} 这种格式
                var m1 = Regex.Match(s0, @"^(?<prefix>[A-Z0-9-]+(?<cc>[A-Z]))H\{\k<cc>?L\}(?<tail>(\-[A-Z0-9][A-Z0-9-]*)?(\{[A-Z0-9]+\})?)$");
                if (m1.Success)
                {
                    string prefix = m1.Groups["prefix"].Value;
                    //string cc = m1.Groups["cc"].Value;
                    string tail = m1.Groups["tail"].Value;

                    // tail 有可能是 -GX 这样的结尾 ?
                    if (tail != "" && Regex.IsMatch(tail, @"^(?<pp>[A-Z0-9-]+)X(?<qc>\{[A-Z0-9]+\})?$"))
                    {
                        var m2 = Regex.Match(tail, @"^(?<pp>[A-Z0-9-]+)X(?<qc>\{[A-Z0-9]+\})?$");
                        string pp = m2.Groups["pp"].Value;
                        string qc = m2.Groups["qc"].Value;
                        // H
                        for (int t = 0; t <= 9; t++)
                        {
                            var dr1 = dt.NewRow();
                            dr1.ItemArray = drSource.ItemArray;
                            dr1["Serial"] = $"{prefix}H{pp}{t}{qc}";
                            dr1["Version"] = ver;
                            dt.Rows.Add(dr1);
                        }
                        // L
                        for (int t = 0; t <= 9; t++)
                        {
                            var dr1 = dt.NewRow();
                            dr1.ItemArray = drSource.ItemArray;
                            dr1["Serial"] = $"{prefix}L{pp}{t}{qc}";
                            dr1["Version"] = ver;
                            dt.Rows.Add(dr1);
                        }
                    }
                    else
                    {
                        var dr1 = dt.NewRow();
                        dr1.ItemArray = drSource.ItemArray;
                        dr1["Serial"] = $"{prefix}H{tail}";
                        dr1["Version"] = ver;
                        dt.Rows.Add(dr1);

                        var dr2 = dt.NewRow();
                        dr2.ItemArray = drSource.ItemArray;
                        dr2["Serial"] = $"{prefix}L{tail}";
                        dr2["Version"] = ver;
                        dt.Rows.Add(dr2);
                    }
                }
                // xxx-AX(除xxx-A1)
                //else if (Regex.IsMatch(serial, @"^(?<prefix>[A-Z][A-Z0-9-]+\-[A-Z0-9]+)X(?<tail>\{[A-Z0-9]+\})?\(\!\k<prefix>(?<num>[0-9])\k<tail>?\)$"))  // 匹配 X(除...)
                else if (Regex.IsMatch(serial, @"^(?<prefix>[A-Z][A-Z0-9-]+\-[A-Z0-9]+)X\(\!\k<prefix>(?<num>[0-9])\)$"))  // 匹配 X(除...)
                {
                    var match = Regex.Match(serial, @"^(?<prefix>[A-Z0-9-]+\-[A-Z0-9]+)X\(\!\k<prefix>(?<num>[0-9])\)$");
                    string prefix = match.Groups["prefix"].Value;
                    string except = match.Groups["num"].Value;
                    for (int t = 0; t <= 9; t++)
                    {
                        if (except == t.ToString()) continue;

                        var dr1 = dt.NewRow();
                        dr1.ItemArray = drSource.ItemArray;
                        dr1["Serial"] = $"{prefix}{t}";
                        dr1["Version"] = version;
                        dt.Rows.Add(dr1);
                    }
                }
                // xxx-AX  xxx-AX{102CN}
                else if (Regex.IsMatch(s0, @"^(?<prefix>[A-Z][A-Z0-9-]+[^-]\-[A-Z0-9]+)X(?<tail>\{[A-Z0-9]+\})?$"))
                {
                    var match = Regex.Match(serial, @"^(?<prefix>[A-Z0-9-]+[^-]\-[A-Z0-9]+)X(?<tail>\{[A-Z0-9]+\})?$");
                    string prefix = match.Groups["prefix"].Value;
                    string tail = match.Groups["tail"].Value;
                    for (int t = 0; t <= 9; t++)
                    {
                        var dr1 = dt.NewRow();
                        dr1.ItemArray = drSource.ItemArray;
                        dr1["Serial"] = $"{prefix}{t}{tail}";
                        dr1["Version"] = ver;
                        dt.Rows.Add(dr1);
                    }
                }
                // 格式 SR6251-A0(B0)
                else if (Regex.IsMatch(s0, @"^(?<prefix>[A-Z][A-Z0-9-]+[^-]\-)(?<c1>[A-Z][0-9])\{(?<c2>[A-Z][0-9])\}$"))
                {
                    var match = Regex.Match(s0, @"^(?<prefix>[A-Z][A-Z0-9-]+[^-]\-)(?<c1>[A-Z][0-9])\{(?<c2>[A-Z][0-9])\}$");
                    string prefix = match.Groups["prefix"].Value;
                    string c1 = match.Groups["c1"].Value;
                    string c2 = match.Groups["c2"].Value;

                    var dr1 = dt.NewRow();
                    dr1.ItemArray = drSource.ItemArray;
                    dr1["Serial"] = $"{prefix}{c1}";
                    dr1["Version"] = version;
                    dt.Rows.Add(dr1);

                    var dr2 = dt.NewRow();
                    dr2.ItemArray = drSource.ItemArray;
                    dr2["Serial"] = $"{prefix}{c2}";
                    dr2["Version"] = version;
                    dt.Rows.Add(dr2);
                }
                else
                {
                    var dr1 = dt.NewRow();
                    dr1.ItemArray = drSource.ItemArray;
                    dr1["Serial"] = s0;
                    dr1["Version"] = ver;
                    dt.Rows.Add(dr1);
                }
            }
        }
        
        private string GetCommonPrefix(string str1, string str2)
        {
            int minLength = Math.Min(str1.Length, str2.Length);
            int n = 0;
            for (int i = 0; i < minLength; i++)
            {
                if (str1[i] != str2[i])
                {
                    break;
                }
                n++;
            }

            return str1.Substring(0, n);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="kind">1 CPLD; 2 FPGA</param>
        /// <param name="path"></param>
        /// <returns></returns>
        private int DownloadProgramFile(int kind, string path)
        {
            ShowInfo($"下载文件：{path}...");
            ShowInfo("获取文件docid信息");
            path = Regex.Replace(path, @"AnyShare://", "", RegexOptions.IgnoreCase);
            int step = kind == 1 ? 3 : 7;
            SendDownloadProgress(step, 0);
            var docidInfo = AnyShareApi.GetDocIdInfo(path);
            if (docidInfo == null)
            {
                lastError = "获取文件docid信息失败";
                ShowError(lastError);
                return -1;
            }
            if (kind == 1) currentCPLDDocidInfo = docidInfo;
            else currentFPGADocidInfo = docidInfo;
            //ShowInfo("获取文件docid信息成功");
            SendDownloadProgress(step, 50);
            if (docidInfo.size != -1)
            {
                lastError = $"下载错误：路径“{path}”不是一个目录";
                ShowError(lastError);
                return -2;
            }

            AsFileDocIdInfo docidCache = null;
            //if (docidInfoCaches.ContainsKey(docidInfo.docid)) docidCache = docidInfoCaches[docidInfo.docid];

            if (kind == 1) docidCache = previousCPLDDocidInfo;
            else docidCache = previousFPGADocidInfo;

            // 判断是否需要下载新的
            //if (!alwaysDownload && docidCache != null && IsSameDocid(docidCache, docidInfo))
            if (docidCache != null && IsSameDocid(docidCache, docidInfo))
            {
                ShowInfo("当前文件已是最新版本。");
                step = kind == 1 ? 6 : 10;
                SendDownloadProgress(step, 100);
                return 0;
            }

            // 先删除目录
            string extractPath = "";
            if (kind == 1) extractPath = Path.Combine(downloadPath, "CPLD");
            else extractPath = Path.Combine(downloadPath, "FPGA");
            if (Directory.Exists(extractPath)) Directory.Delete(extractPath, true);

            ShowInfo("获取文件夹信息");
            //SendDownloadProgress(step, 50);
            AsDirSizeInfo dirInfo = AnyShareApi.GetDirInfo(docidInfo.docid);
            if (dirInfo == null)
            {
                lastError = "下载失败：获取文件夹信息失败。";
                ShowError(lastError);
                return -3;
            }
            SendDownloadProgress(step, 100);
            //ShowInfo("获取文件夹信息成功");
            if (dirInfo.filenum >= 1000)
            {
                lastError = "下载失败：文件夹内所有文件数量超过1000个文件，无法下载。";
                ShowError(lastError);
                return -4;
            }
            if (dirInfo.totalsize / (1024 * 1024 * 1024) >= 50)
            {
                lastError = "下载失败：文件夹内所有文件总大小超过50G，无法下载。";
                ShowError(lastError);
                return -5;
            }

            // 确保路径存在
            if (!EnsureDirectoryExists())
            {
                LogUtils.Error("文件夹创建失败");
            }

            string downloadFile = $"{docidInfo.name}.zip";
            bool ret = DownloadDirectory(kind, docidInfo, downloadFile);
            if (!ret)
            {
                return -6;
            }
            ShowInfo($"下载文件“{path}”成功！");



            // 解压
            string zipFilePath = Path.Combine(downloadPath, downloadFile);
            ShowInfo($"解压文件：{zipFilePath}");
            step = kind == 1 ? 6 : 10;
            SendDownloadProgress(step, 0);
            ret = ExtractZipFile(zipFilePath, extractPath, (extractNum, totalNum) => {
                int progress = (int)(extractNum * 100.0 / totalNum);
                SendDownloadProgress(step, progress);
            });
            if (!ret)
            {
                lastError = "解压失败！";
                ShowError(lastError);
                return -7;
            }
            File.Delete(zipFilePath);
            string downloadFilePath = Path.Combine(extractPath, docidInfo.name);
            ShowInfo($"解压成功。解压路径：{downloadFilePath}");
            SendDownloadProgress(step, 100);

            if (kind == 1) previousCPLDDocidInfo = docidInfo;
            else previousFPGADocidInfo = docidInfo;

            if (docidInfoCaches.ContainsKey(docidInfo.docid))
            {
                docidInfoCaches[docidInfo.docid] = docidInfo;
            }
            else
            {
                docidInfoCaches.Add(docidInfo.docid, docidInfo);
            }

            return 0;
        }

        private bool IsSameDocid(AsFileDocIdInfo docid1, AsFileDocIdInfo docid2)
        {
            if (docid1 == null || docid2 == null) return false;
            return docid1.name == docid2.name && docid1.docid == docid2.docid && docid1.modified == docid2.modified && docid1.rev == docid2.rev;
        }

        private bool DownloadDirectory(int kind, AsFileDocIdInfo docidInfo, string savename)
        {
            ShowInfo("获取文件下载信息");
            int step = kind == 1 ? 4 : 8;
            SendDownloadProgress(step, -1);
            AsFileDownloadInfo downloadInfo = AnyShareApi.GetBatchDownloadInfo(docidInfo, savename);
            if (downloadInfo == null || downloadInfo.url == null)
            {
                lastError = "获取文件下载信息失败。";
                ShowError(lastError);
                return false;
            }
            //ShowInfo("获取文件下载信息成功");
            SendDownloadProgress(step, 100);

            string method = downloadInfo.method;
            string url = downloadInfo.url;
            string savepath = Path.Combine(downloadPath, savename);

            ShowInfo("开始下载");
            step = kind == 1 ? 5 : 9;
            SendDownloadProgress(step, -1);
            bool ret = AnyShareApi.HttpDownloadFile(url, method, savepath, (receivedBytes, totalBytes) => {
                if (totalBytes == 0) return;
                int progress = (int)(receivedBytes * 100.0 / totalBytes);
                SendDownloadProgress(step, progress);
            });
            if (!ret)
            {
                lastError = $"下载失败：{AnyShareApi.LastError}";
                ShowError(lastError);
            }
            return ret;
        }

        private void SendDownloadProgress(int step, int progress)
        {
            if (testFlag) return;
            SendMessage((int)EN_APP_MESSAGE.DOWNLOAD_PROGRESS, step, progress);
        }

        #region 解压
        private bool ExtractZipFile(string zipFile, string outDir, Action<int, int> progressCallback)
        {
            try
            {
                using (ZipArchive archive = ZipFile.OpenRead(zipFile))
                {
                    int totalNum = archive.Entries.Count;
                    int num = 0;
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string extractPath = Path.GetFullPath(Path.Combine(outDir, entry.FullName));

                        if (entry.FullName.EndsWith("/") || entry.FullName.EndsWith("\\"))
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(extractPath));
                        }
                        else
                        {
                            string loc = Path.GetDirectoryName(extractPath);
                            if (!Directory.Exists(loc))
                            {
                                Directory.CreateDirectory(loc);
                            }
                            entry.ExtractToFile(extractPath, true);
                        }
                        ++num;
                        if (progressCallback != null)
                        {
                            progressCallback(num, totalNum);
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogUtils.Error($"解压失败. {ex.Message}", ex);
                return false;
            }
        }
        #endregion

        #region show text
        private void ShowInfo(string text)
        {
            ShowText(EN_SHOWTEXT_TYPE.INFO, text);
        }

        private void ShowError(string text)
        {
            ShowText(EN_SHOWTEXT_TYPE.ERROR, text);
        }

        private void ShowWarning(string text)
        {
            ShowText(EN_SHOWTEXT_TYPE.WARN, text);
        }

        private void ShowSucess(string text)
        {
            ShowText(EN_SHOWTEXT_TYPE.SUCCESS, text);
        }

        private void ShowText(EN_SHOWTEXT_TYPE type, string text)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => { ShowText(type, text); }));
            }
            else
            {
                Color color = textBoxInfo.ForeColor;
                Color backColor = textBoxInfo.BackColor;
                Font font = textBoxInfo.Font;  

                switch (type)
                {
                    case EN_SHOWTEXT_TYPE.INFO:
                        color = Color.Black;
                        font = new Font(font.FontFamily, 15);  
                        break;
                    case EN_SHOWTEXT_TYPE.WARN:
                        color = Color.FromArgb(255, 178, 0);
                        font = new Font(font.FontFamily, 17);  
                        break;
                    case EN_SHOWTEXT_TYPE.ERROR:
                        color = Color.Red;
                        font = new Font(font.FontFamily, 20, FontStyle.Bold); 
                        break;
                    case EN_SHOWTEXT_TYPE.SUCCESS:
                        color = Color.Green;
                        font = new Font(font.FontFamily, 20);  
                        break;
                }

                textBoxInfo.SuspendLayout();

                textBoxInfo.SelectionStart = textBoxInfo.TextLength;
                textBoxInfo.SelectionLength = 0;
                textBoxInfo.SelectionColor = color;
                textBoxInfo.SelectionFont = font;  // 设置字体
                textBoxInfo.AppendText($"[{DateTime.Now.ToString("G")}] [{type}] {text}{Environment.NewLine}");
                textBoxInfo.SelectionColor = textBoxInfo.ForeColor;
                textBoxInfo.SelectionFont = textBoxInfo.Font;  // 恢复默认字体
                textBoxInfo.ScrollToCaret();
                textBoxInfo.ResumeLayout();
            }
        }
        #endregion

        #region menu controls
        private void menuItemLogin_Click(object sender, EventArgs e)
        {
            UserLogin();
        }

        private void menuItemLogout_Click(object sender, EventArgs e)
        {
            if (!LoginUser.IsLogin) return;
            UserLogOut();
            // 退出后再次弹出登录框
            UserLogin();
        }

        private void menuItemUserManager_Click(object sender, EventArgs e)
        {
            if (!LoginUser.IsLogin) return;
            if (!LoginUser.HasAdminRole()) return;

            using (var dlg = new UserManagerForm())
            {
                dlg.ShowDialog();
            }
        }

        private void menuItemChangePwd_Click(object sender, EventArgs e)
        {
            if (!LoginUser.IsLogin) return;

            using (var dlg = new ChangePasswordForm())
            {
                dlg.ShowDialog();
            }
        }

        private void menuItemQuit_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void menuConfiguration_Click(object sender, EventArgs e)
        {
            using (var dlg = new ConfigurationForm())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    statusConnServerLabel.Text = AppConfiguration.Instance.SelectedServerIp ?? "";
                    CheckDownloadTool();
                }
            }
        }
        private void menuAbout_Click(object sender, EventArgs e)
        {
            using (var dlg = new AboutForm())
            {
                dlg.ShowDialog();
            }
        }
        #endregion

        private void UserLogin()
        {
            using (var dlg = new LoginForm())
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;

                menuItemLogin.Visible = false;
                menuItemLogout.Visible = true;
                menuItemChangePwd.Visible = true;
                //menuItemLogout.Enabled = true;
                //menuItemChangePwd.Enabled = true;

                textBoxInputCode.Enabled = true;
                buttonDownload.Enabled = true;
                buttonDel.Enabled = true;

                if (LoginUser.HasAdminRole())
                {
                    menuItemUserManager.Visible = true;
                }

                userLoginLabel.Text = $"当前用户：{LoginUser.User.Name}";
                userLoginLabel.Image = Properties.Resources.user2_x16;

                // AppHelper.MsgOK("登录成功。");

                // 新用户首次登录，强制要求修改密码
                //if (LoginUser.User.NewFlag)
                //{
                //    menuItemChangePwd_Click(null, null);
                //}
            }
        }

        private void UserLogOut()
        {
            LoginUser.Logout();
            menuItemLogin.Visible = true;
            menuItemLogout.Visible = false;
            menuItemChangePwd.Visible = false;
            //menuItemLogout.Enabled = false;
            //menuItemChangePwd.Enabled = false;

            textBoxInputCode.Enabled = false;
            buttonDownload.Enabled = false;
            buttonDel.Enabled = false;

            menuItemUserManager.Visible = false;

            userLoginLabel.Text = "用户未登录";
            userLoginLabel.Image = Properties.Resources.user_gray2_x16;
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            textBoxInputCode.Clear();
            textBoxInputCode.Focus();
        }

        private void textBoxBarCode_KeyDown(object sender, KeyEventArgs e)
        {
            //LogUtils.Debug($"====KeyDown: {e.KeyCode}, Value:{e.KeyValue}");
            if (inputCodeCancellationTokenSource != null)
            {
                inputCodeCancellationTokenSource.Cancel();
                inputCodeCancellationTokenSource = null;
            }

            // 记录一下输入频率，以此判断是否为扫码枪扫码
            var span = DateTime.Now - inputCodeTime;
            // 扫码枪连续输入频率在10ms以下；人工输入通常大于这个值
            if (span.TotalMilliseconds < 10) quicklyInputCount++;
            else quicklyInputCount = 1;
            inputCodeTime = DateTime.Now;

            // 条码的长度最少为16
            if (quicklyInputCount >= 16 && e.KeyCode != Keys.Enter)
            {
                // 有些扫码枪不会自动输入Enter结束，这里用任务延迟方式自动输入Enter
                // 后续如果有新的输入则通过 CancellationToken 取消
                inputCodeCancellationTokenSource = new CancellationTokenSource();
                _ = SendEnterAfterDelayAsync(inputCodeCancellationTokenSource.Token);
            }

            if (e.KeyCode != Keys.Enter) return;
            quicklyInputCount = 0;
            e.Handled = true;
            //if (textBoxBarCode.Text == string.Empty) return;
            buttonStart_Click(null, null);
        }

        private async Task SendEnterAfterDelayAsync(CancellationToken token)
        {
            try
            {
                await Task.Delay(100, token);
                SendKeys.Send("{Enter}");  // 发送Enter按键
            }
            catch(TaskCanceledException)
            {
                // 取消发送任务，忽略
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBoxInfo.Clear();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            
            if (!DBConnect.TestConnect())
            {
                AppHelper.MsgErr("无法连接数据库！");
                return;
            }

            if (commandTool == null || commandTool == "")
            {
                AppHelper.MsgWarn("请先设置烧录工具安装路径。");
                return;
            }

            writeProgramType = programType[comboBoxWriteType.SelectedIndex];
            
            // 本地模式
            if (isLocalFileMode)
            {
                string code = textBoxInputCode.Text.Trim();
                if (code == String.Empty)
                {
                    AppHelper.MsgWarn("请输入条码。");
                    return;
                }
                inputCode = code;
                textBoxInputCode.Clear();
                textBoxBarCode.Text = code;
                buttonDownload.Enabled = false;
                textBoxInputCode.ReadOnly = true;
                buttonDel.Enabled = false;

                RunLocal();
            }
            // 在线模式
            else
            {
                string code = textBoxInputCode.Text.Trim();
                if (code == String.Empty) return;

                if (downloading) return;

                textBoxInputCode.Clear();
                textBoxBarCode.Text = code;

                buttonDownload.Enabled = false;
                textBoxInputCode.ReadOnly = true;
                buttonDel.Enabled = false;
                statusLabel1.Text = "下载中";
                progressBar.Reset();
                if (viewForm != null) viewForm.Clear();
                downloadPath = AppConfiguration.Instance.DownloadPath;
                inputCode = code;
                RunOnline();
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            if (!downloading) return;

            if (cancellationTokenSource != null)
            {
                bool canceled = cancellationTokenSource.IsCancellationRequested;
                cancellationTokenSource.Cancel();
                if (!canceled)
                {
                    ShowWarning("取消操作。");
                }
            }
        }

        private void textBoxBarCode_TextChanged(object sender, EventArgs e)
        {
            //LogUtils.Debug($"====TextChanged. Text:{textBoxBarCode.Text}");
        }

        private void buttonOpenPath_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            string path = "";
            AsFileDocIdInfo docidInfo = null;
            if (button.Tag.ToString() == "CPLD")
            {
                docidInfo = currentCPLDDocidInfo;
                path = textBoxCPLDPath.Text;
            }
            else
            {
                docidInfo = currentFPGADocidInfo;
                path = textBoxFPGAPath.Text;
            }
            if (path == "")
            {
                AppHelper.MsgErr("路径为空，无法打开!");
                return;
            }
            if (docidInfo == null)
            {
                AppHelper.MsgErr("获取文档docid失败，无法打开路径！");
                return;
            }
            string docid = docidInfo.docid.Replace("gns://", "");
            string url = $"https://anyshare.cyg.com/anyshare/zh-cn/dir/{docid}";
            try
            {
                // 使用默认浏览器打开URL
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                AppHelper.MsgErr($"无法打开浏览器: {ex.Message}");
            }
        }

        private void btnViewWriteLog_Click(object sender, EventArgs e)
        {
            if (viewForm == null)
            {
                viewForm = new WriteLogViewForm(currentWriteLog);
            }
            if (!viewForm.Visible) viewForm.Show(this);  // 已经 Show 的不能再 Show
            if (viewForm.WindowState == FormWindowState.Minimized) viewForm.WindowState = FormWindowState.Normal;
            viewForm.Activate();
        }

        private void MainForm_Move(object sender, EventArgs e)
        {
            LoginUser.Activate();
        }
        private void MainForm_Resize(object sender, EventArgs e)
        {
            LoginUser.Activate();
        }
        private void MainForm_Activated(object sender, EventArgs e)
        {
            LoginUser.Activate();
        }

        private void MainForm_MouseMove(object sender, MouseEventArgs e)
        {
            LoginUser.Activate();
        }

        private void MainForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            LoginUser.Activate();
        }

        private void ImmediateCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (!ImmediateCheckBox.Checked) {
                comboBoxWriteType.Enabled = false;
            }
            else
            {
                comboBoxWriteType.Enabled = true;
            }
        }

        private void ComboBoxFlashSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboBoxFlashSize.SelectedIndex;

            if (index >= 0)
            {
                flashSize = (int)Enum.GetValues(typeof(FlashSize)).GetValue(index);
            }
        }

        private void comboBoxMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectMode = comboBoxMode.SelectedItem.ToString();
            if (selectMode == "烧录")
            {
                comboBoxWriteType.Enabled = true;
                ImmediateCheckBox.Enabled = true;
                comboBoxFlashSize.Visible = false;
                ImmediateCheckBox.Visible = true;
            }
            else if (selectMode == "验证")
            {
                ImmediateCheckBox.Enabled = false;
                ImmediateCheckBox.Visible = false;
                if(comboBoxWriteType.SelectedItem.ToString() == "CPLD")
                {
                    comboBoxFlashSize.Visible = true;
                }
                else
                {
                    comboBoxFlashSize.Visible = false;
                }
            }
            mode = comboBoxMode.SelectedIndex;
        }

        private void comboBoxWriteType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectType = comboBoxWriteType.SelectedItem.ToString();
            if(mode == 1)
            {
                if (selectType == "FPGA")
                {
                    comboBoxFlashSize.Visible = false;
                }
                else if (selectType == "CPLD")
                {
                    comboBoxFlashSize.Visible = true;
                }
                else
                {
                    comboBoxFlashSize.Visible = false;
                }
            }
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!LoginUser.IsLogin)
            {
                AppHelper.MsgWarn("请先登录");
                return;
            }

            using (ReportForm reportForm = new ReportForm())
            {
                reportForm.ShowDialog();
            }
        }

        private void selectButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "所有文件|*.*",
                Title = "选择烧录文件",
                Multiselect = false
            };
            
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!string.IsNullOrEmpty(openFileDialog.FileName))
                {
                    string filePath = openFileDialog.FileName;
                    currentSelectLocalPath = filePath;
                    ShowInfo("选择文件: " + filePath);
                }   
            }
        }

        private void localFileCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            // textBoxInputCode.Enabled = !localFileCheckBox.Checked;
            selectButton.Visible = localFileCheckBox.Checked;
            isLocalFileMode = localFileCheckBox.Checked;
        }
    
        private void ResetData()
        {
            this.inputCode = "";
            this.barSerial = "";
            this.barQcCode = "";
            this.barCode = "";
            this.barVersion = "";
            this.barDate = "";
        }

        private void menuItemRestart_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}
