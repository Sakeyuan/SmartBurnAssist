using CommonLibrary;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartBurnAssist
{
    public class AppConfiguration
    {
        #region private fields
        private static readonly string DEFAULT_DOWNLOAD_PATH = "Download";
        private static readonly string[] DEFAULT_SERVER_IPS = new string[] { "10.1.5.28", "10.18.200.21" };  // 服务器IP
        private List<string> _serverIp = new List<string>();

        // ------------ 以下内容不保存文件 ------------------
        private readonly int dbPort = 3306;
        private readonly string dbName = "BurnData";
        private readonly string dbUser = "zzgy";
        private readonly string dbPwd = "SunriDanBanNo.1";
        // ------------------------------------------------
        #endregion

        #region properties
        public int DBPort => dbPort;
        public string DBName => dbName;
        public string DBUserName => dbUser;
        public string DBPassword => dbPwd;
        
        public string SelectedServerIp
        {
            get
            {
                if (ServerIp.Count == 0) return null;
                return ServerIp[0];
            }
        }

        public List<string> ServerIp => _serverIp;
        public string AnlogicCommandToolPath { get; set; }
        public string DownloadPath { get; set; }
        public string LastLoginUser { get; set; }
        public string LastLoginPassword { get; set; }
        #endregion

        private static AppConfiguration _instance = new AppConfiguration();
        public static AppConfiguration Instance => _instance;

        private AppConfiguration()
        {

        }

        public static void LoadConfig()
        {
            string ipStr = ConfigurationManager.AppSettings["ServerIP"].Trim();
            //IPAddress _tmpip;
            _instance.ServerIp.Clear();
            foreach(string item in ipStr.Split(','))
            {
                string ip = item.Trim();
                if (ip == "") continue;
                //if (!IPAddress.TryParse(ip, out _tmpip)) continue;
                _instance.ServerIp.Add(ip);
            }
            if (_instance.ServerIp.Count == 0)
            {
                _instance.ServerIp.AddRange(DEFAULT_SERVER_IPS);
            }

            _instance.AnlogicCommandToolPath = ConfigurationManager.AppSettings["AnlogicCommandToolPath"].Trim();
            _instance.DownloadPath = ConfigurationManager.AppSettings["DownloadPath"].Trim();
            if (_instance.DownloadPath == "") _instance.DownloadPath = Path.Combine(Application.StartupPath, DEFAULT_DOWNLOAD_PATH);
            _instance.LastLoginUser = ConfigurationManager.AppSettings["LastLoginUser"].Trim();
            _instance.LastLoginPassword = ConfigurationManager.AppSettings["LastLoginPassword"].Trim();
        }

        public static void SaveConfig()
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            config.AppSettings.Settings["ServerIP"].Value = String.Join(",", _instance.ServerIp);
            config.AppSettings.Settings["AnlogicCommandToolPath"].Value = _instance.AnlogicCommandToolPath;
            config.AppSettings.Settings["DownloadPath"].Value = _instance.DownloadPath;
            config.AppSettings.Settings["LastLoginUser"].Value = _instance.LastLoginUser;
            config.AppSettings.Settings["LastLoginPassword"].Value = _instance.LastLoginPassword;
            config.Save();

            ConfigurationManager.AppSettings["ServerIP"] = String.Join(",", _instance.ServerIp);
            ConfigurationManager.AppSettings["AnlogicCommandToolPath"] = _instance.AnlogicCommandToolPath;
            ConfigurationManager.AppSettings["DownloadPath"] = _instance.DownloadPath;
            ConfigurationManager.AppSettings["LastLoginUser"] = _instance.LastLoginUser;
            ConfigurationManager.AppSettings["LastLoginPassword"] = _instance.LastLoginPassword;
        }

        public static bool CheckAnlogicCommandTool(string toolPath)
        {
            //string[] tools = new string[] { "download_commands_prompt.exe", "td_commands_prompt.exe" };
            try
            {
                string cmd = toolPath;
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
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogUtils.Error($"CheckAnlogicCommandTool Error. tool:{toolPath}, error: {ex.Message}", ex);
            }

            return false;
        }
    }
}
