using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;

namespace CommonLibrary
{
    /// <summary>
    /// UdpClient，异步
    /// </summary>
    public class UdpClientCtrl
    {
        #region Fileds
        private Socket clientSocket;
        private EndPoint epServer;
        private string strIp;
        private int iPort;

        //byte[] byteData = new byte[1024];

        private const int CN_VOL_BUF_RECV = 8192; //缓冲区大小
        private byte[] recvBuf = new byte[CN_VOL_BUF_RECV / 2];  // 异步接收数组
        private byte[] byRecvBuf = new byte[CN_VOL_BUF_RECV];
        private UInt16 wRecvRead = 0;
        private UInt16 wRecvWrite = 0;
        #endregion

        public UdpClientCtrl(string strIp, int iPort)
        {
            this.strIp = strIp;
            this.iPort = iPort;
        }

        #region 对外Open\Close\Read\Send
        public bool Open()
        {
            try
            {
                //Using UDP sockets
                clientSocket = new Socket(AddressFamily.InterNetwork,
                    SocketType.Dgram, ProtocolType.Udp);

                //Assign the any IP of the machine and listen on port number 1000
                IPEndPoint ipLocPoint = new IPEndPoint(IPAddress.Any, 2420);

                //Bind this address to the server
                clientSocket.Bind(ipLocPoint);

                //IP address of the server machine
                IPAddress ipAddress = IPAddress.Parse(strIp);
                //Server is listening on port
                IPEndPoint ipEndPoint = new IPEndPoint(ipAddress, iPort);

                epServer = (EndPoint)ipEndPoint;

                //byte[] buff = new byte[] { 0, 1, 2 };
                ////Send it to the server
                //clientSocket.BeginSendTo(buff, 0, buff.Length, SocketFlags.None, epServer, new AsyncCallback(OnSend), null);

                //Start listening to the data asynchronously
                clientSocket.BeginReceiveFrom(recvBuf,
                                           0, recvBuf.Length,
                                           SocketFlags.None,
                                           ref epServer,
                                           new AsyncCallback(OnReceive),
                                           null);
            }
            catch
            {
                clientSocket.Close();
                return false;
            }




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
                if (clientSocket != null) clientSocket.Close();
                clientSocket = null;
            }
            catch
            {
                clientSocket = null;
            }
        }


        /// <summary>
        /// 读取接收报文
        /// </summary>
        /// <param name="buff"></param>
        /// <returns></returns>
        public int Read(byte[] buff)
        {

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
            try
            {

                //Send it to the server
                clientSocket.BeginSendTo(buff, 0, buff.Length, SocketFlags.None, epServer, new AsyncCallback(OnSend), null);

            }
            catch
            {
                //MessageBox.Show("Unable to send message to the server.", "SGSclientUDP: " + strName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region 异步读取发送
        private void OnSend(IAsyncResult ar)
        {
            try
            {
                clientSocket.EndSend(ar);
            }
            catch
            {

            }
        }

        private void OnReceive(IAsyncResult ar)
        {
            try
            {
                int bytes = clientSocket.EndReceive(ar);

                if (bytes > 0)
                {
                    if (bytes < CN_VOL_BUF_RECV)
                    {
                        AppHelper.QueueBufSave(recvBuf, byRecvBuf, wRecvWrite, (UInt16)bytes, CN_VOL_BUF_RECV);

                        wRecvWrite += (UInt16)bytes;
                        wRecvWrite %= CN_VOL_BUF_RECV;
                    }
                    //Start listening to receive more data from the user
                    clientSocket.BeginReceiveFrom(recvBuf, 0, recvBuf.Length, SocketFlags.None, ref epServer,
                                               new AsyncCallback(OnReceive), null);
                }
            }
            catch
            {

            }
        }
        #endregion
    }
}
