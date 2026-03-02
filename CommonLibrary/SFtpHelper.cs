using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Renci.SshNet;
using System.Threading;
using System.IO;

namespace CommonLibrary
{
    public class SFtpHelper
    {
        #region SSH para

        string hostIP;
        int port = 22;
        string username;
        string password;
        string password2 = "";
        bool Connected;
        SftpClient sftp;

        public delegate void FileProcHander(string file);
        public event FileProcHander FileTransmitted;

        public event Action<ulong> DownloadCallback;

        #endregion
        public SFtpHelper(string hostIP, string username, string password)
        {
            this.hostIP = hostIP;
            this.username = username;
            this.password = password;
        }

        public SFtpHelper(string hostIP, int port, string username, string password)
        {
            this.hostIP = hostIP;
            this.port = port;
            this.username = username;
            this.password = password;
        }

        public SFtpHelper(string hostIP, string username, string password, string password2)
        {
            this.hostIP = hostIP;
            this.username = username;
            this.password = password;
            this.password2 = password2;
        }

        public SFtpHelper(string hostIP, int port, string username, string password, string password2)
        {
            this.hostIP = hostIP;
            this.port = port;
            this.username = username;
            this.password = password;
            this.password2 = password2;
        }

        #region 打开关闭
        public bool Connect()
        {
            try
            {
                // Setup Credentials and Server Information
                ConnectionInfo ConnNfo = new ConnectionInfo(hostIP, port, username,
                    new AuthenticationMethod[]{

                // Pasword based Authentication
                new PasswordAuthenticationMethod(username, password),
                new PasswordAuthenticationMethod(username, password2)

                        // Key Based Authentication (using keys in OpenSSH Format)
                        //new PrivateKeyAuthenticationMethod(username,new PrivateKeyFile[]{
                        //    new PrivateKeyFile(@"..\openssh.key","passphrase")
                        //}),
                    }
                );

                sftp = new SftpClient(ConnNfo);
                sftp.ConnectionInfo.Timeout = TimeSpan.FromSeconds(2);
                sftp.Connect();

            }
            catch (Renci.SshNet.Common.SshAuthenticationException ex)
            {
                // 密码错误
                Connected = false;
                LogUtils.Error("SFTP Connect Authentication failed.");
                return false;
            }
            catch (Exception ex)
            {
                Connected = false;
                LogUtils.Error($"SFTP Connect failed. {ex.Message}");
                return false;
            }
            Connected = true;
            return true;
        }

        public void Close()
        {
            Connected = false;
            if (sftp != null)
            {
                sftp.Disconnect();
                sftp.Dispose();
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
            
            try
            {
                var files = sftp.ListDirectory(remoteDic);
                foreach (var file in files)
                {
                    if (file.Name == "." || file.Name == "..") continue;
                    if (file.IsRegularFile && type == "file")
                        list.Add(file.Name);
                    else if (file.IsDirectory && type == "dic")
                        list.Add(file.Name);
                }
            }
            catch
            {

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
            try
            {
                var attrs = sftp.GetAttributes(remoteFilePath);
                return attrs.Size;
            }
            catch
            {
                return -1;
            }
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

            try
            {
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
            }
            catch
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 下载单文件
        /// </summary>
        /// <param name="localDic">本地目录(@"D:\test")</param>
        /// <param name="remotePath">远程路径("/test/abc.txt")</param>
        /// <returns></returns>
        public bool DownloadFile(string localDic, string remotePath)
        {
            if (!Connected) return false;

            try
            {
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
            }
            catch(Exception ex)
            {
                LogUtils.Error($"SFTP Download file error: {ex.Message}");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 递归下传文件
        /// </summary>
        /// <param name="remoteDic">远程路径，/C/</param>
        /// <param name="localDic">本地路径，F:\abc </param>
        public bool DownLoadFilesByDic(string remoteDic, string localDic)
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
        /// 批量下传文件
        /// </summary>
        /// <param name="remoteDic">远程路径，/C/</param>
        /// <param name="localDic">本地路径，F:\abc </param>
        /// <returns></returns>
        public bool DownLoadAllFiles(string remoteDic, string localDic)
        {
            if (!Connected) return false;

            bool rt = true;
            try
            {
                rt = DownLoadFilesByDic(remoteDic, localDic);
            }
            catch(Exception ex)
            {
                rt = false;
            }
            
            return rt;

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

            try
            {
                sftp.DeleteFile(remotePath);
            }
            catch
            {
                return false;
            }

            return true;
        }

        #endregion
    }
}
