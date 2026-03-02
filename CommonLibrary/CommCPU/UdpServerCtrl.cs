using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;

namespace CommonLibrary
{
    /// <summary>
    /// UdpServer,异步
    /// </summary>
    public class UdpServerCtrl
    {
        #region Fileds
        //The collection of all clients logged into the room (an array of type ClientInfo)
        //List<EndPoint> clientList;

        //The main socket on which the server listens to the clients
        Socket serverSocket;
        private int iPort;

        EndPoint epSender;

        //byte[] byteData = new byte[1024];

        private const int CN_VOL_BUF_RECV = 8192; //缓冲区大小
        private byte[] recvBuf = new byte[CN_VOL_BUF_RECV / 2];  // 异步接收数组
        private byte[] byRecvBuf = new byte[CN_VOL_BUF_RECV];
        private UInt16 wRecvRead = 0;
        private UInt16 wRecvWrite = 0;
        #endregion

        public UdpServerCtrl(int iPort)
        {
            this.iPort = iPort;
        }

        #region 对外Open\Close\Read\Send
        public bool Open()
        {
            try
            {
                //We are using UDP sockets
                serverSocket = new Socket(AddressFamily.InterNetwork,
                    SocketType.Dgram, ProtocolType.Udp);

                //Assign the any IP of the machine and listen on port number 1000
                IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Any, iPort);

                //Bind this address to the server
                serverSocket.Bind(ipEndPoint);

                IPEndPoint ipeSender = new IPEndPoint(IPAddress.Any, 0);
                //The epSender identifies the incoming clients
                epSender = (EndPoint)ipeSender;

                //Start receiving data
                serverSocket.BeginReceiveFrom(recvBuf, 0, recvBuf.Length,
                    SocketFlags.None, ref epSender, new AsyncCallback(OnReceive), epSender);
            }
            catch
            {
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
                if (serverSocket != null) serverSocket.Close();
                serverSocket = null;
            }
            catch
            {
                serverSocket = null;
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
                //Send the name of the users in the chat room
                serverSocket.BeginSendTo(buff, 0, buff.Length, SocketFlags.None, epSender,
                        new AsyncCallback(OnSend), epSender);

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
                serverSocket.EndSend(ar);
            }
            catch
            {

            }
        }

        private void OnReceive(IAsyncResult ar)
        {
            try
            {
                //IPEndPoint ipeSender = new IPEndPoint(IPAddress.Any, 0);
                //epSender = (EndPoint)ipeSender;

                int bytes = serverSocket.EndReceiveFrom(ar, ref epSender);

                if (bytes > 0)
                {
                    if (bytes < CN_VOL_BUF_RECV)
                    {
                        AppHelper.QueueBufSave(recvBuf, byRecvBuf, wRecvWrite, (UInt16)bytes, CN_VOL_BUF_RECV);

                        wRecvWrite += (UInt16)bytes;
                        wRecvWrite %= CN_VOL_BUF_RECV;
                    }

                    //Start receiving data
                    serverSocket.BeginReceiveFrom(recvBuf, 0, recvBuf.Length,
                        SocketFlags.None, ref epSender, new AsyncCallback(OnReceive), epSender);
                }
            }
            catch
            {

            }
        }
        #endregion
    }
}
