using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Renci.SshNet;
using System.Threading;
using System.IO;

namespace AutoUpdateApp
{
    public enum SshNetError
    {
        UNKNOWN = -1,
        OK = 0,
        SOCKET_ERROR,
        PROXY_ERROR,
        /// <summary>
        /// 密码错误
        /// </summary>
        AUTH_ERROR,
        /// <summary>
        /// 超时
        /// </summary>
        TIMEOUT,
        CONNECTION_ERROR,
        PERMISSION_DENIED,
        SFTP_PATH_NOT_FOUND,
    }

    class SFtpHelper
    {
        #region SSH para

        public string Host { get; set; }
        public int Port { get; set; } = 22;
        public string Username { get; set; }
        public string Password { get; set; }
        public bool Connected { get; private set; }
        SftpClient sftp;

        public delegate void FileProcHander(string file);
        public event FileProcHander FileTransmitted;

        public event Action<ulong> DownloadCallback;

        #endregion
        public SFtpHelper(string host, int port, string username, string password)
        {
            this.Host = host;
            this.Port = port;
            this.Username = username;
            this.Password = password;
            this.Connected = false;
        }

        #region 打开关闭
        public int Connect()
        {
            try
            {
                // Setup Credentials and Server Information
                ConnectionInfo ConnNfo = new ConnectionInfo(Host, Port, Username,
                    new AuthenticationMethod[] {
                // Pasword based Authentication
                new PasswordAuthenticationMethod(Username, Password),
                        // Key Based Authentication (using keys in OpenSSH Format)
                        //new PrivateKeyAuthenticationMethod(username,new PrivateKeyFile[]{
                        //    new PrivateKeyFile(@"..\openssh.key","passphrase")
                        //}),
                    }
                );

                Connected = false;
                sftp = new SftpClient(ConnNfo);
                sftp.ConnectionInfo.Timeout = TimeSpan.FromSeconds(2);
                sftp.Connect();
                Connected = true;
                return 0;
            }
            catch (System.Net.Sockets.SocketException ex)
            {
                LogUtils.Error($"SFTP Connect socket error. {ex.Message}");
                return (int)SshNetError.SOCKET_ERROR;
            }
            catch (Renci.SshNet.Common.ProxyException ex)
            {
                LogUtils.Error($"SFTP Connect proxy error. {ex.Message}");
                return (int)SshNetError.PROXY_ERROR;
            }
            catch (Renci.SshNet.Common.SshAuthenticationException ex)
            {
                // 密码错误
                LogUtils.Error($"SFTP Connect Authentication failed. {ex.Message}");
                return (int)SshNetError.AUTH_ERROR;
            }
            catch (Renci.SshNet.Common.SshOperationTimeoutException ex)
            {
                LogUtils.Error($"SFTP Connect timeout. {ex.Message}");
                return (int)SshNetError.TIMEOUT;
            }
            catch (Renci.SshNet.Common.SshConnectionException ex)
            {
                LogUtils.Error($"SFTP Connect failed. {ex.Message}");
                return (int)SshNetError.CONNECTION_ERROR;
            }
            catch (Renci.SshNet.Common.SftpPermissionDeniedException ex)
            {
                LogUtils.Error($"SFTP Connect permission denied. {ex.Message}");
                return (int)SshNetError.PERMISSION_DENIED;
            }
            catch (Exception ex)
            {
                LogUtils.Error($"SFTP Connect error. {ex.Message}");
                return (int)SshNetError.UNKNOWN;
            }
        }

        public void Close()
        {
            Connected = false;
            if (sftp != null)
            {
                sftp.Disconnect();
                sftp.Dispose();
                sftp = null;
            }
        }

        #endregion

        #region 对外操作
        /// <summary>
        /// 取得文件或目录列表
        /// </summary>
        /// <param name="remoteDic">远程目录</param>
        /// <param name="type">类型:file-文件,dic-目录</param>
        /// <returns></returns>
        public List<string> ListDirectory(string remoteDic, string type = "file")
        {
            List<string> list = new List<string>();
            type = type.ToLower();
            if (!Connected) return list;

            var files = sftp.ListDirectory(remoteDic);
            foreach (var file in files)
            {
                if (file.Name == "." || file.Name == "..") continue;
                if (file.IsRegularFile && type == "file")
                    list.Add(file.Name);
                else if (file.IsDirectory && type == "dic")
                    list.Add(file.Name);
            }

            return list;
        }

        /// <summary>
        /// 获取文件数目，支持2层级目录
        /// </summary>
        /// <param name="remoteDic"></param>
        /// <returns></returns>
        public int FileCount(string remoteDic)
        {
            List<string> files = ListDirectory(remoteDic, "file");
            List<string> dics = ListDirectory(remoteDic, "dic");
            foreach (var item in dics)
            {
                files.AddRange(ListDirectory(item, "file"));
            }

            return files.Count;
        }

        /// <summary>
        /// 获取文件大小
        /// </summary>
        /// <param name="remoteFilePath"></param>
        /// <returns></returns>
        public long GetFileSize(string remoteFilePath)
        {
            if (!Connected) return -1;
            var attrs = sftp.GetAttributes(remoteFilePath);
            return attrs.Size;
        }

        /// <summary>
        /// 上传单文件
        /// </summary>
        /// <param name="localPath">本地路径(@"D:\abc.txt")</param>
        /// <param name="remoteDic">远端目录("/test")</param>
        /// <returns></returns>
        public bool UploadFile(string localPath, string remoteDic)
        {
            if (!Connected) return false;

            //远端路径校验
            if (string.IsNullOrEmpty(remoteDic))
            {
                remoteDic = "/";
            }
            if (!remoteDic.StartsWith("/"))
            {
                remoteDic = "/" + remoteDic;
            }
            if (!remoteDic.EndsWith("/"))
            {
                remoteDic += "/";
            }

            //拼接远端路径
            remoteDic += Path.GetFileName(localPath);

            using (var uplfileStream = System.IO.File.OpenRead(localPath))
            {
                sftp.UploadFile(uplfileStream, remoteDic, true);
            }

            return true;
        }

        /// <summary>
        /// 下载单个文件
        /// </summary>
        /// <param name="localDic">本地目录(@"D:\test")</param>
        /// <param name="remotePath">远程路径("/test/abc.txt")</param>
        /// <returns></returns>
        public bool DownloadFile(string localDic, string remotePath)
        {
            if (!Connected) return false;

            //本地目录不存在，则自动创建
            if (!Directory.Exists(localDic))
            {
                Directory.CreateDirectory(localDic);
            }
            //string strDic = Path.GetDirectoryName(remotePath);
            //取下载文件的文件名
            string strFileName = Path.GetFileName(remotePath);
            //拼接本地路径
            localDic = Path.Combine(localDic, strFileName);

            if (File.Exists(localDic)) File.Delete(localDic);

            using (var stream = System.IO.File.OpenWrite(localDic))
            {
                sftp.DownloadFile(remotePath, stream, DownloadCallback);
            }

            return true;
        }

        /// <summary>
        /// 递归下载文件
        /// </summary>
        /// <param name="remoteDic">远程路径，/C/</param>
        /// <param name="localDic">本地路径，F:\abc </param>
        private bool DownLoadFilesByDic(string remoteDic, string localDic)
        {
            bool boolResult;
            sftp.ChangeDirectory(remoteDic);

            if (!Directory.Exists(localDic)) Directory.CreateDirectory(localDic);

            var files = sftp.ListDirectory(remoteDic);
            foreach (var file in files)
            {
                if (file.Name == "." || file.Name == "..") continue;
                if (file.IsRegularFile && file.OwnerCanRead)
                {
                    boolResult = DownloadFile(localDic, file.Name);
                    if (!boolResult)
                    {
                        FileTransmitted?.Invoke($"{Path.GetFileName(file.Name)} fail!");
                        return false;
                    }
                    FileTransmitted?.Invoke($"{Path.GetFileName(file.Name)} succ!");
                }
            }

            foreach (var file in files)
            {
                if (file.Name == "." || file.Name == "..") continue;
                if (file.IsDirectory && file.OwnerCanRead)
                {
                    boolResult = DownLoadFilesByDic($"{remoteDic}/{file.Name}", Path.Combine(localDic, file.Name));
                    if (!boolResult) return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 批量下载文件
        /// </summary>
        /// <param name="remoteDic">远程路径，/C/</param>
        /// <param name="localDic">本地路径，F:\abc </param>
        /// <returns></returns>
        public bool DownLoadAllFiles(string remoteDic, string localDic)
        {
            if (!Connected) return false;

            return DownLoadFilesByDic(remoteDic, localDic);
        }

        /// <summary>
        /// 删除单文件
        /// </summary>
        /// <param name="localDic">本地目录(@"D:\test")</param>
        /// <param name="remotePath">远程路径("/test/abc.txt")</param>
        /// <returns></returns>
        public bool DeleteFile(string remotePath)
        {
            if (!Connected) return false;
            sftp.DeleteFile(remotePath);
            return true;
        }

        #endregion
    }
}
