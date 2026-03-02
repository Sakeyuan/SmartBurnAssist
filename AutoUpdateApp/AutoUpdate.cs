using System;
using System.Configuration;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace AutoUpdateApp
{
    public class AutoUpdate
    {
        private readonly string serverHost1 = "10.1.5.28";
        private readonly string serverHost2 = "10.18.200.21";

        private SFtpHelper sftphlp;
        private AutoUpdateConfig config;

        //public string VersionFile { get; set; }
        public string AppName { get; set; }
        public string ServerHost { get; set; }
        public int ServerPort { get; set; }
        public string RemoteDic { get; set; }

        public readonly string sshUserName = "zzgy";             // 版本服务器的SSH登录用户名
        public readonly string sshPassword = "SunriDanBanNo.1";  // 版本服务器的SSH登录密码
        public string UpdateFileName { get; private set; }

        public AutoUpdate()
        {
            config = new AutoUpdateConfig();
            LoadConfig();

            if (config.ServerHost != null)
            {
                var ss = config.ServerHost.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                if (ss.Length >= 1) serverHost1 = ss[0].Trim();
                if (ss.Length >= 2) serverHost2 = ss[1].Trim();
            }

            AppName = "SmartBurnAssist";   // SmartBurnAssist
            ServerHost = serverHost1;
            ServerPort = 22;
            RemoteDic = "/home/zzgy/SmartBurnAssistUpdate";
            sftphlp = new SFtpHelper(serverHost1, ServerPort, sshUserName, sshPassword);
        }

        private void LoadConfig()
        {
            try
            {
                FileStream fs = new FileStream("config.xml", FileMode.Open);
                using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
                {
                    XmlSerializer xz = new XmlSerializer(typeof(AutoUpdateConfig));
                    var _config = xz.Deserialize(sr) as AutoUpdateConfig;
                    if (_config != null) config = _config;
                }
            }
            catch (Exception ex)
            {
                LogUtils.Error($"load xml config error. {ex.Message}", ex);
            }
        }

        public bool Connect()
        {
            int ret = sftphlp.Connect();
            if (ret != 0)
            {
                if (ret == (int)SshNetError.TIMEOUT)
                {
                   string host = serverHost1;
                    if (ServerHost == host) host = serverHost2;
                    sftphlp.Host = host;  // 更换新的 server
                    ret = sftphlp.Connect();
                    if (ret != 0)
                    {
                        LogUtils.Error($"Sftp connect server failed.");
                        return false;
                    }
                    ServerHost = host;
                }
                else
                {
                    LogUtils.Error($"Sftp connect server failed.");
                    return false;
                }
            }
            return true;
        }

        public void Close()
        {
            sftphlp.Close();
        }

        public int CheckVersion(string localVersion)
        {
            Version localVer;
            if (!Version.TryParse(localVersion, out localVer))
            {
                LogUtils.Error($"local version value:{localVersion} is invalid.");
                return -1;
            }

            if (!sftphlp.Connected) return -2;

            // 服务端版本程序名： xxx-1.0.0.zip
            var files = sftphlp.ListDirectory(RemoteDic, "file");
            bool needUpdate = false;
            Version version = localVer;
            foreach(var file in files)
            {
                if (!file.ToLower().EndsWith(".zip")) continue;
                var filename = Path.GetFileNameWithoutExtension(file);
                if (!filename.StartsWith(AppName)) continue;
                // FactoryTest-full-xxxx.zip 全量包中含有 AutoUpdate,不更新
                if (filename.StartsWith($"{AppName}-full") || filename.StartsWith($"{AppName}_full")) continue;
                var versionStr = System.Text.RegularExpressions.Regex.Replace(filename.Replace(AppName, ""), @"[_-]*[Vv]?(\d+(\.\d+){2,3})([_-]\d+)?", "$1");
                if (versionStr == "") continue;  // 不带版本号的更新包（如：FactoryTest.zip）略过
                Version remoteVersion;
                if (!Version.TryParse(versionStr, out remoteVersion))
                {
                    // 服务端版本文件名称不合法
                    LogUtils.Error($"Server version file:\"{file}\", version:{versionStr} is invalid.");
                    //return -1;
                    continue;
                }

                if (remoteVersion > version)
                {
                    // 有新版本, 直接更新到最新的版本
                    version = remoteVersion;
                    needUpdate = true;
                    UpdateFileName = Path.GetFileName(file);

                    LogUtils.Info($"find new version: {remoteVersion}");
                }
            }
            if (needUpdate) return 1;
            else return 0;
        }

        /// <summary>
        /// 下载更新包
        /// </summary>
        /// <param name="remoteFile"></param>
        /// <param name="localDir"></param>
        /// <param name="downloadCallback">Action<ulong, long>: 第一个参数表示已经下载的size，第二参数表示total size </param>
        /// <returns></returns>
        public bool DownloadUpdateFile(string remoteFile, string localDir, Action<ulong, long> downloadCallback)
        {
            long filesize = sftphlp.GetFileSize(remoteFile);
            if (filesize <= 0)
            {
                LogUtils.Error($"get remote file:\"{remoteFile}\" size error");
                return false;
            }

            sftphlp.DownloadCallback += (size) =>
            {
                if (downloadCallback != null) downloadCallback(size, filesize);
            };

            return sftphlp.DownloadFile(localDir, remoteFile);
        }


    }
}
