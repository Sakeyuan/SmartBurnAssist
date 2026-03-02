using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Runtime.InteropServices;
using System.IO.Ports;

namespace CommonLibrary
{

    public class MessageEventArgs : EventArgs
    {
        private readonly byte[] dataBuffer;
        private readonly int dataLength;

        public MessageEventArgs() 
        {
            this.dataBuffer = null;
            this.dataLength = 0;
        }

        public MessageEventArgs(byte[] buff, int size)
        {
            this.dataBuffer = buff;
            this.dataLength = size;
        }

        public byte[] DataBuffer
        {
            get
            {
                return dataBuffer;
            }
        }

        public int DataLength
        {
            get
            {
                return dataLength;
            }
        }
    }

    /// <summary>
    /// 报文交互结果
    /// </summary>
    public class MsgRecResult
    {
        public bool bSendBusy; //是否已发请求报文正在等待应答（下标：报文类型标识）
        public int iResult;    //应答结果（0 成功完成，>=1 正在应答，每收到一帧报文加1，<0 出错，-7 否定确认，-10 操作失败，-20 

        public byte byMsgPara1, byMsgPara2, byMsgPara3, byMsgPara4; // 报文下发过程参数
        public byte byResPara1, byResPara2, byResPara3, byResPara4; // 报文结果过程参数
        public UInt16 wSendCode;
    }

    /// <summary>
    /// 通讯基类
    /// 支持多种协议，串口、TcpClient、TcpServer、UdpClient、UdpServer
    /// 增加协议时：SetCom、Open、Close、Recv、Send接口处理实现
    /// </summary>
    public class CommBase
    {
        #region 通讯定义
        public const int CN_COM_TYPE_PORT = 1;       //串口通信方式
        public const int CN_COM_TYPE_TCP_CLIENT = 2; //Tcp Client
        public const int CN_COM_TYPE_TCP_SERVER = 3; //Tcp Server
        public const int CN_COM_TYPE_UDP_CLIENT = 4; //Udp Client
        public const int CN_COM_TYPE_UDP_SERVER = 5; //Udp Server

        public const int CN_VOL_BUF_RECV = 8192; //缓冲区大小
        public byte[] recvBuff = new byte[CN_VOL_BUF_RECV];       //数据接收缓冲区
        public UInt16 wRecvRead = 0;
        public UInt16 wRecvWrite = 0;


        public byte[] byMsgBuff = new byte[CN_VOL_BUF_RECV];       //报文接收缓冲区
        public UInt16 wLenCur, wLenAll;
        public byte byMsgStatus;
        public TimerB timerBMsg = new TimerB();   // 不完整报文接收计时

        public Queue<byte[]> sendQueue = new Queue<byte[]>();      //发送报文队列

        public bool Connected = false;                 //连接状态
        public int iCommType;                          // 通信方式

        public MsgRecResult msgRes = new MsgRecResult();

        public EventHandler<MessageEventArgs> TcpClientRecvCallback;  // TCP 客户端接收消息回调

        #endregion

        #region 串口通信方式
        private SerialPort sp;
        #endregion

        #region TcpClient方式
        private string strIP; // 主站IP
        private int Port;    // 端口号
        private TcpClientCtrl tcpClientCtrl = null;
        #endregion

        #region TcpServer方式
        private TcpServerCtrl tcpServerCtrl;
        private int iTcpPort;    // 监听端口号
        #endregion

        #region UdpClient方式
        private UdpClientCtrl udpClientCtrl;
        //private string strIPUdpClient; // 主站IP
        //private int iPortUdpClient;    // 端口号 
        #endregion

        #region UdpServer方式
        private UdpServerCtrl udpServerCtrl;
        //private int iPortUdpServer;    // 端口号 
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="iCommType">1,2,3,4,5 / 串口，TcpClient，TcpServer,UdpClient,UdpServer</param>
        public CommBase(int iCommType)
        {
            this.iCommType = iCommType;
            msgRes.bSendBusy = false;
        }

        #region 通信参数设置
        /// <summary>
        /// 串口设置
        /// </summary>
        /// <param name="portName"></param>
        /// <param name="baudRate"></param>
        /// <param name="parity"></param>
        /// <param name="dataBits"></param>
        /// <param name="stopBits"></param>
        /// <returns></returns>
        public bool SetComm(int portName, int baudRate, int parity, int dataBits, int stopBits)
        {
            if (iCommType != CN_COM_TYPE_PORT) return false;

            if (parity < 0 || parity > 4) return false;
            if (dataBits < 5 || dataBits > 8) return false;
            if (stopBits < 1 || stopBits > 3) return false;
            sp = new SerialPort();
            sp.PortName = string.Format("COM{0}", portName);
            sp.BaudRate = baudRate;

            sp.Parity = (Parity)Enum.ToObject(typeof(Parity), parity);
            sp.DataBits = dataBits;
            sp.StopBits = (StopBits)Enum.ToObject(typeof(StopBits), stopBits);
            return true;
        }
        /// <summary>
        /// TcpClient 参数设置
        /// </summary>
        /// <param name="strIP"></param>
        /// <param name="Port"></param>
        /// <returns></returns>
        public bool SetComm(string strIP, int Port)
        {
            if (iCommType != CN_COM_TYPE_TCP_CLIENT) return false;

            this.strIP = strIP;
            this.Port = Port;
            return true;
        }
        /// <summary>
        /// TcpServer 参数设置
        /// </summary>
        /// <param name="strIP"></param>
        /// <param name="Port"></param>
        /// <returns></returns>
        public bool SetComm(int iTcpPort)
        {
            if (iCommType != CN_COM_TYPE_TCP_SERVER) return false;

            this.iTcpPort = iTcpPort;
            return true;
        }

        /// <summary>
        /// UdpClient参数设置
        /// </summary>
        /// <param name="strIP"></param>
        /// <param name="Port"></param>
        /// <returns></returns>
        public bool SetCommUdpClient(string strIP, int Port)
        {
            if (iCommType != CN_COM_TYPE_UDP_CLIENT) return false;

            this.strIP = strIP;
            this.Port = Port;
            return true;
        }

        /// <summary>
        /// UdpServer设置
        /// </summary>
        /// <param name="iPort"></param>
        /// <returns></returns>
        public bool SetCommUdpServer(int iPort)
        {
            if (iCommType != CN_COM_TYPE_UDP_SERVER) return false;

            this.Port = iPort;
            return true;
        }
        #endregion

        #region 通信连接
        /// <summary>
        /// 启动连接，连接前先调用SetComm，设置通信参数
        /// </summary>
        /// <param name="address"></param>
        /// <param name="port"></param>
        /// <returns></returns>
        public int Open()
        {
            bool ret;
            Connected = false;
            switch (iCommType)
            {
                case CN_COM_TYPE_PORT:
                    sp.ReadTimeout = 3000;
                    sp.WriteTimeout = 3000;

                    try
                    {
                        sp.Open();
                    }
                    catch
                    {
                        return -1;
                    }
                    break;

                case CN_COM_TYPE_TCP_CLIENT:
                    tcpClientCtrl = new TcpClientCtrl(strIP, Port);
                    if (TcpClientRecvCallback != null) tcpClientCtrl.OnRecvCallback += TcpClientRecvCallback;
                    ret = tcpClientCtrl.Open();
                    if (!ret) return -1;
                    break;

                case CN_COM_TYPE_TCP_SERVER:
                    tcpServerCtrl = new TcpServerCtrl(iTcpPort);
                    ret = tcpServerCtrl.Open();
                    if (!ret) return -1;
                    break;

                case CN_COM_TYPE_UDP_CLIENT:
                    udpClientCtrl = new UdpClientCtrl(strIP, Port);
                    ret = udpClientCtrl.Open();
                    if (!ret) return -1;
                    break;

                case CN_COM_TYPE_UDP_SERVER:
                    udpServerCtrl = new UdpServerCtrl(Port);
                    ret = udpServerCtrl.Open();
                    if (!ret) return -1;
                    break;

                default:
                    return -1;
                    //break;
            }
            Connected = true;
            msgRes.bSendBusy = false;

            Thread thread = new Thread(new ThreadStart(mainProc));
            thread.Start();

            return 0;
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public void Close()
        {
            Connected = false;
            Thread.Sleep(300);

            switch (iCommType)
            {
                case CN_COM_TYPE_PORT:
                    if (sp != null) sp.Close();
                    break;

                case CN_COM_TYPE_TCP_CLIENT:
                    if (tcpClientCtrl != null) tcpClientCtrl.Close();
                    break;

                case CN_COM_TYPE_TCP_SERVER:
                    if (tcpServerCtrl != null) tcpServerCtrl.Close();
                    break;

                case CN_COM_TYPE_UDP_CLIENT:
                    if (udpClientCtrl != null) udpClientCtrl.Close();
                    break;

                case CN_COM_TYPE_UDP_SERVER:
                    if (udpServerCtrl != null) udpServerCtrl.Close();
                    break;

                default:
                    break;
            }
        }

        #endregion

        #region 数据处理
        /// <summary>
        /// 数据接收
        /// </summary>
        public void dataRecv()
        {
            int bytes = 0;
            byte[] buf = new byte[CN_VOL_BUF_RECV];

            switch (iCommType)
            {
                case CN_COM_TYPE_PORT:       // 串口
                    try
                    {
                        bytes = sp.BytesToRead;

                        if (bytes > 0)
                        {
                            sp.Read(buf, 0, bytes);
                        }
                    }
                    catch
                    {
                    }

                    break;

                case CN_COM_TYPE_TCP_CLIENT: // TcpClient

                    bytes = tcpClientCtrl.Read(buf);

                    break;

                case CN_COM_TYPE_TCP_SERVER: // TcpServer

                    bytes = tcpServerCtrl.Read(buf);
                    break;

                case CN_COM_TYPE_UDP_CLIENT: // TcpClient

                    bytes = udpClientCtrl.Read(buf);

                    break;

                case CN_COM_TYPE_UDP_SERVER: // TcpServer

                    bytes = udpServerCtrl.Read(buf);
                    break;

                default:
                    break;
            }

            if (bytes > 0)
            {
                AppHelper.QueueBufSave(buf, recvBuff, wRecvWrite, (UInt16)bytes, CN_VOL_BUF_RECV);
                wRecvWrite += (UInt16)bytes;
                wRecvWrite %= CN_VOL_BUF_RECV;
            }
            dataFormMsg();
        }

        /// <summary>
        /// 报文拼接
        /// </summary>
        public virtual void dataFormMsg()
        {
        }
        /// <summary>
        /// 数据处理
        /// </summary>
        public virtual void dataProc()
        {
        }

        /// <summary>
        /// 数据发送
        /// </summary>
        public void dataSend()
        {
            if (sendQueue.Count > 0)
            {
                Send(sendQueue.Dequeue());
            }
        }

        /// <summary>
        /// 主进程
        /// </summary>
        public virtual void mainProc()
        {
        }

        /// <summary>
        /// 接收响应判断，bSendBusy接收状态
        /// </summary>
        /// <returns></returns>
        public int WaitForRecv(int timeout = 5000)
        {
            double ms = 0.0;
            DateTime dt0 = DateTime.Now;
            int rt = -20; // 超时
            while (ms < timeout)  //12000 -> 60000
            {
                if (!msgRes.bSendBusy) return msgRes.iResult;

                Thread.Sleep(50);
                TimeSpan ts = DateTime.Now - dt0;
                ms = ts.TotalMilliseconds;
            }

            msgRes.bSendBusy = false;
            return rt;
        }

        /// <summary>
        /// 接收判断，
        /// wRecvCode = ack 或 （ wRecvCode = 8000 | wSendCode 且 wAckCode = wSendCode）, 接收成功
        /// wRecvCode = nak 或 （ wRecvCode = 8000 | wSendCode 且 wAckCode = 8000 | wSendCode）, 接收失败
        /// 其他情况下 接收超时
        /// </summary>
        /// <param name="wSendCode"></param>
        /// <returns></returns>
        //public int WaitForRecv(UInt16 wSendCode)
        //{
        //    double ms = 0.0;
        //    DateTime dt0 = DateTime.Now;
        //    int rt = -20;
        //    while (ms < 3000)  //12000 -> 60000
        //    {
        //        if ((wRecvCode == (wSendCode | 0x8000)) && wSendCode == wAckCode) rt = 0;  // 业务数据正常
        //        else if ((wRecvCode == (wSendCode | 0x8000)) && ((wSendCode | 0x8000) == wAckCode)) rt = -1; // 业务数据异常
        //        else if (wRecvCode == 0x0000 && wSendCode == wAckCode) rt = 0;
        //        else if (wRecvCode == 0x8000 && wSendCode == wAckCode) rt = -1;

        //        if (rt != -20) break;
        //        Thread.Sleep(50);
        //        TimeSpan ts = DateTime.Now - dt0;
        //        ms = ts.TotalMilliseconds;
        //    }

        //    wRecvCode = 0xffff; // 清除接收标志
        //    wAckCode = 0xffff;
        //    return rt;
        //}
        #endregion

        #region 底层相关
        /// <summary>
        /// 报文格式组帧
        /// </summary>
        /// <param name="bySendBuf"></param>
        public virtual void preSend(byte[] bySendBuf)
        {
        }
        /// <summary>
        /// 发送报文
        /// </summary>
        /// <returns></returns>
        private int Send(byte[] bySendBuf)
        {
            preSend(bySendBuf);
            switch (iCommType)
            {
                case CN_COM_TYPE_PORT:       // 串口
                    try
                    {
                        sp.DiscardInBuffer();
                        sp.Write(bySendBuf, 0, bySendBuf.Length);
                    }
                    catch
                    {
                        return -2;
                    }
                    break;

                case CN_COM_TYPE_TCP_CLIENT: // TcpClient
                    try
                    {
                        tcpClientCtrl.Send(bySendBuf);
                    }
                    catch
                    {
                        return -6;
                    }
                    break;

                case CN_COM_TYPE_TCP_SERVER: // TcpServer
                    try
                    {
                        tcpServerCtrl.Send(bySendBuf);
                    }
                    catch
                    {
                        return -6;
                    }

                    break;

                case CN_COM_TYPE_UDP_CLIENT: // TcpClient
                    try
                    {
                        udpClientCtrl.Send(bySendBuf);
                    }
                    catch
                    {
                        return -6;
                    }
                    break;

                case CN_COM_TYPE_UDP_SERVER: // TcpServer
                    try
                    {
                        udpServerCtrl.Send(bySendBuf);
                    }
                    catch
                    {
                        return -6;
                    }

                    break;

                default:
                    break;
            }
            return 0;
        }

        #endregion
    }
}