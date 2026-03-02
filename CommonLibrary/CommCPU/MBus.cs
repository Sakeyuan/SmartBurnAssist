using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Runtime.InteropServices;
using CommonLibrary;

namespace CommonLibrary
{
    /// <summary>
    /// MBus通信协议实现
    /// </summary>
    public class MBus : CommBase
    {
        #region 规约解析
        public const byte EN_MON_MBUS_FR_RCVS_START = 0; // 接收起动字符
        public const byte EN_MON_MBUS_FR_RCVS_LEN = 1; // 接收起动字符
        public const byte EN_MON_MBUS_FR_RCVS_DATA = 2; // 接收数据字符
        public const byte EN_MON_MBUS_FR_RCVS_OK = 3; // 接收起动字符
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mainWnd"></param>
        /// <param name="iCommType">通信方式 1,2,3 / 串口，TcpClient，TcpServer</param>
        public MBus(int iCommType)
            : base(iCommType)
        {
            
        }

        #region 数据处理重写
        /// <summary>
        /// 按照规约形式拼接报文
        /// </summary>
        public override void dataFormMsg()
        {
            byte cInput;
            UInt16 wLenMsg;
            if (wRecvRead == wRecvWrite)
            {
                if (timerBMsg.TimerBCheck())
                {
                    //过长时间没有接收到后续字节，则清除原来接收的字节
                    byMsgStatus = EN_MON_MBUS_FR_RCVS_START;
                    timerBMsg.TimerBStop();
                }

                return;
            }
            else timerBMsg.TimerBStop();

            if (EN_MON_MBUS_FR_RCVS_OK == byMsgStatus) return;

            for (int wLoop = 0; wLoop < CN_VOL_BUF_RECV; wLoop++) // 避免死循环
            {
                if (wRecvRead == wRecvWrite)
                {
                    timerBMsg.TimerBStart(1000); //  拼接报文间隔1s 后续接收1s 时间
                    return;
                }

                cInput = recvBuff[wRecvRead];
                wRecvRead++;
                if (wRecvRead >= CN_VOL_BUF_RECV) wRecvRead = 0;

                switch (byMsgStatus)
                {
                    case EN_MON_MBUS_FR_RCVS_START:    /*启动字符*/
                        if (0x68 == cInput) //PRE 启动字符
                        {
                            byMsgBuff[0] = cInput;
                            wLenCur = 1;
                            byMsgStatus = EN_MON_MBUS_FR_RCVS_LEN;
                        }
                        break;

                    case EN_MON_MBUS_FR_RCVS_LEN:   /*控制接收*/

                        byMsgBuff[wLenCur] = cInput;
                        wLenCur++;
                        if (wLenCur == 3)        // len 已接收完成
                        {
                            wLenMsg =(UInt16) (3 + byMsgBuff[1] + (byMsgBuff[2] << 8));
                            if (wLenMsg > CN_VOL_BUF_RECV / 2)		// 报文过长
                            {
                                byMsgStatus = EN_MON_MBUS_FR_RCVS_START;
                                break;
                            }
                            byMsgStatus = EN_MON_MBUS_FR_RCVS_DATA;
                        }
                        break;

                    case EN_MON_MBUS_FR_RCVS_DATA:   /*数据段接收*/

                        byMsgBuff[wLenCur] = cInput;
                        wLenCur++;
                        wLenMsg = (UInt16)(3 + byMsgBuff[1] + (byMsgBuff[2] << 8));
                        if (wLenCur == wLenMsg)  // 长度接收完成
                        {
                            //UInt16  wCrcMsg = (UInt16)(byMsgBuff[3] + (byMsgBuff[4] << 8));
                            //if (wCrcMsg != AppHelper.Fun_CrcStream8Msg(byMsgBuff,0, wLenMsg))
                            //{
                            //    byMsgStatus = EN_MON_MBUS_FR_RCVS_START;
                            //    break;
                            //}
                            byMsgStatus = EN_MON_MBUS_FR_RCVS_OK;
                            wLenAll = wLenCur;
                            //wRecvRead = wRecvWrite;   //清空剩余的字节
                            return;
                        }
                        break;

                    default:
                        byMsgStatus = EN_MON_MBUS_FR_RCVS_START;
                        break;
                }  // end switch()
            }   //end for()

            return;
        }
        /// <summary>
        /// 数据处理
        /// </summary>
        public override void dataProc()
        {
            if (EN_MON_MBUS_FR_RCVS_OK != byMsgStatus) return;
            byMsgStatus = EN_MON_MBUS_FR_RCVS_START; // 重新接收报文
            UInt16 wAckCode = (UInt16)(byMsgBuff[7] + (byMsgBuff[8] << 8));
            UInt16 wRecvCode = (UInt16)(byMsgBuff[5] + (byMsgBuff[6] << 8));

            if (wRecvCode == (msgRes.wSendCode | 0x8000)) msgRes.bSendBusy = false;  // 业务数据iResult在业务处理时判断
            else if (wRecvCode == 0x0000 && wAckCode == msgRes.wSendCode)
            {
                msgRes.iResult = 0;
                msgRes.bSendBusy = false;
            }
            else if (wRecvCode == 0x8000 && wAckCode == msgRes.wSendCode)
            {
                msgRes.iResult = -1;
                msgRes.bSendBusy = false;
            }
        }

        
        /// <summary>
        /// 主进程
        /// </summary>
        public override void mainProc()
        {
            while (Connected)
            {
                Thread.Sleep(50);
                
                dataRecv();
                dataProc();
                dataSend();
            }
        }
        /// <summary>
        /// 报文格式组帧
        /// </summary>
        /// <param name="bySendBuf"></param>
        public override void preSend(byte[] bySendBuf)
        {
            int length = bySendBuf.Length;

            bySendBuf[0] = 0x68;
            bySendBuf[1] = (byte)(length - 3);
            bySendBuf[2] = (byte)((length - 3) >> 8);      //报文长度
            //UInt16 wCrc = AppHelper.Fun_CrcStream8Msg(bySendBuf,0,length);
            //bySendBuf[3] = (byte)(wCrc & 0xff);
            //bySendBuf[4] = (byte)((wCrc >> 8) & 0xff);
        }
        #endregion

        #region MBus协议操作
        /// <summary>
        /// 发送回执（bf：true ACK，false NACK）
        /// </summary>
        /// <param name="bf"></param>
        /// <returns></returns>
        public void SendAck(bool bf, UInt16 wSendCode)
        {
            byte[] bySendBuf = new byte[11];
            ushort fc;
            if (bf)
                fc = 0;             //ACK
            else
                fc = 0x8000;        //NACK

            bySendBuf[5] = (byte)fc;
            bySendBuf[6] = (byte)(fc >> 8);
            bySendBuf[7] = (byte)wSendCode;
            bySendBuf[8] = (byte)(wSendCode >> 8);
            if (wSendCode == 0x8007)
            {
                bySendBuf[9] = 1;             //参数个数：1
                bySendBuf[10] = 3;            //事件类型：SOE
            }
            else
            {
                bySendBuf[9] = 0;             //参数个数：0
            }
            

            sendQueue.Enqueue(bySendBuf);
        }

        /// <summary>
        /// 链路复位
        /// </summary>
        public int Reset()
        {
            byte[] bySendBuf = new byte[7];
            if (msgRes.bSendBusy) return -90; // 指令未完成
            msgRes.bSendBusy = true;
            msgRes.wSendCode = 0x01;
            bySendBuf[5] = (byte)msgRes.wSendCode;
            bySendBuf[6] = (byte)(msgRes.wSendCode >> 8);

            sendQueue.Enqueue(bySendBuf);
            int rt = WaitForRecv();
            return rt;
        }

        /// <summary>
        /// 光电B码校时设置
        /// </summary>
        public int SetTmrSet(byte byTmrSet)
        {
            byte[] bySendBuf = new byte[8];
            UInt16 wSendCode = 0x0092;

            bySendBuf[5] = (byte)wSendCode;
            bySendBuf[6] = (byte)(wSendCode >> 8);
            bySendBuf[7] = byTmrSet;

            sendQueue.Enqueue(bySendBuf);
            int rt = WaitForRecv();
            return rt;
        }

        /// <summary>
        /// 心跳响应
        /// </summary>
        public void SendHeart()
        {
            byte[] bySendBuf = new byte[7];
            UInt16 wSendCode = 0x0068;

            bySendBuf[5] = (byte)wSendCode;
            bySendBuf[6] = (byte)(wSendCode >> 8);

            sendQueue.Enqueue(bySendBuf);
        }

        /// <summary>
        /// 透传
        /// </summary>
        /// <returns></returns>
        public void Trans(byte[] bySendBuf)
        {
            sendQueue.Enqueue(bySendBuf);
        }
        #endregion

        #region 字符数组处理
        // 将指定类型的数据转换至字节数组中的指定位置（value为原始数据，ba为目标字节数组，start为起始位置，len为字节个数）
        public void UInt16ToBytes(UInt16 value, byte[] ba, int start)
        {
            ba[start] = (byte)value;
            ba[start + 1] = (byte)(value >> 8);
        }
        public void UInt32ToBytes(UInt32 value, byte[] ba, int start)
        {
            ba[start] = (byte)value;
            ba[start + 1] = (byte)(value >> 8);
            ba[start + 2] = (byte)(value >> 16);
            ba[start + 3] = (byte)(value >> 24);
        }
        #endregion

    }
}
