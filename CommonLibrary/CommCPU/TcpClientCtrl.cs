using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;


namespace CommonLibrary
{

    /// <summary>
    /// 异步TcpClient
    /// </summary>
    public class TcpClientCtrl
    {
        public event EventHandler<MessageEventArgs> OnRecvCallback;

        #region 属性
        private TcpClient client = null;
        private NetworkStream stream = null;
        private string strIp;
        private int iPort;

        private const int CN_VOL_BUF_RECV = 8192; //缓冲区大小
        private byte[] recvBuf = new byte[CN_VOL_BUF_RECV / 2];  // 异步接收数组
        private byte[] byRecvBuf = new byte[CN_VOL_BUF_RECV];
        private UInt16 wRecvRead = 0;
        private UInt16 wRecvWrite = 0;

        public bool bAlive;
        private TimerB timerBConnect;

        #endregion


        public TcpClientCtrl(string strIp, int iPort)
        {
            this.strIp = strIp;
            this.iPort = iPort;
            timerBConnect = new TimerB();
            timerBConnect.TimerBStart(10000);

        }

        #region 对外Open\Close\Read\Send
        public bool Open()
        {
            try
            {
                client = new TimeOutTcpClient().Connect(strIp, iPort, 2000);
            }
            catch
            {
                return false;
            }

            stream = client.GetStream();
            stream.ReadTimeout = 1000;
            stream.WriteTimeout = 1000;

            // 设置KeepAlive参数
            client.Client.IOControl(IOControlCode.KeepAliveValues, KeepAlive(1, 15000, 1000), null);
            //client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);

            //开始接受来自该客户端的数据  
            stream.BeginRead(recvBuf, 0, recvBuf.Length, new AsyncCallback(ReceiveCallback), null);

            bAlive = true;

            return true;
        }


        /// <summary>  
        /// 关闭一个与客户端之间的会话  
        /// </summary>  
        /// <param name="state">需要关闭的客户端会话对象</param>  
        public void Close()
        {
            try
            {
                if (client != null)
                {
                    if (client.GetStream() != null) client.GetStream().Close();
                    client.Close();
                }
                client = null;
            }
            catch
            {
                client = null;
            }
        }

        private byte[] KeepAlive(int onOff, int keepAliveTime, int keepAliveInterval)
        {
            return new byte[]
            {
    1,
    0,
    0,
    0,
    (byte)(keepAliveTime & 255),
    (byte)(keepAliveTime >> 8 & 255),
    (byte)(keepAliveTime >> 16 & 255),
    (byte)(keepAliveTime >> 24 & 255),
    (byte)(keepAliveInterval & 255),
    (byte)(keepAliveInterval >> 8 & 255),
    (byte)(keepAliveInterval >> 16 & 255),
    (byte)(keepAliveInterval >> 24 & 255)
            };
        }

        /// <summary>
        /// 重连检测
        /// </summary>
        /// <returns></returns>
        public void CheckConnect(bool immediate = false)
        {
            if (!bAlive) // 重连
            {
                if (immediate || timerBConnect.TimerBCheck())
                {
                    bool rt = Open();
                    timerBConnect.TimerBReset();
                    if (!rt) LogUtils.Error("重连失败！");
                }
            }
        }

        /// <summary>
        /// 读取接收报文
        /// </summary>
        /// <param name="buff"></param>
        /// <returns></returns>
        public int Read(byte[] buff)
        {
            CheckConnect();

            int bytes = 0;
            if (wRecvWrite >= wRecvRead) bytes = wRecvWrite - wRecvRead;
            else bytes = wRecvWrite + CN_VOL_BUF_RECV - wRecvRead;
            if (bytes > buff.Length) bytes = buff.Length; // 读取数据长度越限
            AppHelper.QueueBufRead(byRecvBuf, buff, wRecvRead, (UInt16)bytes, CN_VOL_BUF_RECV);

            wRecvRead += (UInt16)bytes;
            wRecvRead %= CN_VOL_BUF_RECV;
            return bytes;
        }



        public void Send(byte[] buff)
        {
            CheckConnect(true);

            if (stream != null)
                stream.BeginWrite(buff, 0, buff.Length, new AsyncCallback(SendCallback), client);
        }
        #endregion

        #region 异步读取发送
        private void ReceiveCallback(IAsyncResult ar)
        {
            // read
            try
            {
                // bytes read
                // NOT needed: this.callBackReceive.EndInvoke(asyncResult); -> exception
                if (stream != null)
                {
                    int bytes = stream.EndRead(ar);

                    if (bytes > 0)
                    {
                        if (OnRecvCallback != null)
                        {
                            OnRecvCallback(this, new MessageEventArgs(recvBuf, bytes));
                        }

                        if (bytes < CN_VOL_BUF_RECV)
                        {
                            AppHelper.QueueBufSave(recvBuf, byRecvBuf, wRecvWrite, (UInt16)bytes, CN_VOL_BUF_RECV);

                            wRecvWrite += (UInt16)bytes;
                            wRecvWrite %= CN_VOL_BUF_RECV;
                        }

                        stream.BeginRead(recvBuf, 0, recvBuf.Length, new AsyncCallback(ReceiveCallback), null);
                    }
                    else
                    {

                        Close();
                        bAlive = false;
                        timerBConnect.TimerBReset();

                        //Console.WriteLine("recv 0:\r\n");
                    }
                }

            }
            catch
            {
                // the connection was terminated by the server
                Close();
                bAlive = false;
                timerBConnect.TimerBReset();
                //Console.WriteLine("recv:\r\n" + exp.Message);
            }
        } // read from net


        /// <summary>  
        /// 发送数据完成处理函数  
        /// </summary>  
        /// <param name="ar">目标客户端Socket</param>  
        private void SendCallback(IAsyncResult ar)
        {
            try
            {
                if (stream != null) stream.EndWrite(ar);
            }
            catch
            {
                Close();
                bAlive = false;
                timerBConnect.TimerBReset();
                //Console.WriteLine("send:\r\n" + exp.Message);
            }
        }
        #endregion
    }


    /// <summary>
    /// 可设置连接超时的TCP客户端
    /// </summary>    
    public class TimeOutTcpClient
    {
        protected TcpClient tcpClient;
        protected string _hostname;
        protected int _port;
        protected bool connected;
        protected Exception exception;

        public TcpClient Connect(string hostname, int port, int timeout)
        {
            connected = false;
            exception = null;

            _hostname = hostname;
            _port = port;

            Thread thread = new Thread(BeginConnect) { IsBackground = true };
            thread.Start();

            // 等待如下的时间(ms)
            thread.Join(timeout);
            thread.Abort();

            if (connected == true)
            {
                return tcpClient;
            }

            if (exception != null)
            {
                throw exception;
            }
            else
            {
                throw new TimeoutException();
            }
        }

        protected void BeginConnect()
        {
            try
            {
                tcpClient = new TcpClient(_hostname, _port);
                connected = true;
            }
            catch (Exception ex)
            {
                exception = ex;
            }
        }
    }
}
