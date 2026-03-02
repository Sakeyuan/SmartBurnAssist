using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CommonLibrary
{
    /// <summary>
    /// Sync SSHClient、SFTP，ASync recv error
    /// </summary>
    public class SSHClient
    {
        #region SSH para

        string hostIP;
        string username;
        string password;
        string password2 = "";
        bool Connected;
        SshClient sshClient;
        ShellStream shellStreamSSH;
        string strRead = "";

        #endregion
        public SSHClient(string hostIP, string username, string password)
        {
            this.hostIP = hostIP;
            this.username = username;
            this.password = password;
        }

        public SSHClient(string hostIP, string username, string password, string password2)
        {
            this.hostIP = hostIP;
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
                ConnectionInfo ConnNfo = new ConnectionInfo(hostIP, 22, username,
                    new AuthenticationMethod[]{

                // Pasword based Authentication
                new PasswordAuthenticationMethod(username,password),
                new PasswordAuthenticationMethod(username,password2)

                        // Key Based Authentication (using keys in OpenSSH Format)
                        //new PrivateKeyAuthenticationMethod(username,new PrivateKeyFile[]{
                        //    new PrivateKeyFile(@"..\openssh.key","passphrase")
                        //}),
                    }
                );

                sshClient = new SshClient(ConnNfo);
                sshClient.ConnectionInfo.Timeout = TimeSpan.FromSeconds(2);
                sshClient.Connect();

                shellStreamSSH = sshClient.CreateShellStream(string.Empty, 80, 60, 800, 600, 65536);
                Thread thread = new Thread(() => recvSSHData(shellStreamSSH));
                thread.Start();
            }
            catch (Renci.SshNet.Common.SshAuthenticationException ex)
            {
                // 密码错误
                Connected = false;
                LogUtils.Error("SSH Connect Authentication failed.");
                return false;
            }
            catch (Exception ex)
            {
                Connected = false;
                LogUtils.Error($"SSH Connect failed. {ex.Message}");
                return false;
            }

            Connected = true;
            return true;
        }

        public void Close()
        {
            Connected = false;
            if (shellStreamSSH != null) shellStreamSSH.Close();
            if (sshClient != null)
            {
                sshClient.Disconnect();
                sshClient.Dispose();
            }
        }

        public void Send(string buf)
        {
            strRead = "";
            if (shellStreamSSH != null)
            {
                shellStreamSSH.Write(buf + "\n");
                shellStreamSSH.Flush();
            }
        }

        public int WaitForString(string searchFor, int timeoutSeconds = 30)
        {
            if (searchFor == null || searchFor.Length < 1)
                return -1;
            int index = -1;
            // use the appropriate timeout setting, which is the smaller number
            //            int sleepTimeMs = this.GetWaitSleepTimeMs(timeoutSeconds);
            int sleepTimeMs = 500;
            //DateTime endTime = this.TimeoutAbsoluteTime(timeoutSeconds);
            DateTime endTime = DateTime.Now.AddSeconds(timeoutSeconds);
            // string found = null;
            do
            {
                //if (timerRecvIdle.TimerBCheck())
                {
                    index = strRead.ToLower().IndexOf(searchFor.ToLower());
                    if (index >= 0)
                    {
                        //ShowText(string.Format("wait:{0}\r\n" ,strRead),0);
                        return index;
                    }
                }

                Thread.Sleep(sleepTimeMs);
            } while (DateTime.Now <= endTime);
            return -1;
        }

        #endregion
        public void recvSSHData(ShellStream shellStreamSSH)
        {
            while (Connected)
            {
                try
                {
                    if (shellStreamSSH != null && shellStreamSSH.DataAvailable)
                    {
                        string strData = shellStreamSSH.Read();
                        strRead += strData;

                        //Console.WriteLine(strData);
                    }
                }
                catch
                {

                }

                System.Threading.Thread.Sleep(200);
            }
        }
    }
}
