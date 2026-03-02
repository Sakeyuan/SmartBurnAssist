using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace CommonLibrary
{
    /// <summary>
    /// 数据传递类
    /// </summary>
    public class DataMessage
    {
        public int iVal1;
        public int iVal2;
        public int iVal3;
        public int iVal4;

        ///   <summary>
        ///  传递的字符串
        ///   </summary>
        public string strMessage;

        ///   <summary>
        ///  传递的其他任意类型的数据
        ///   </summary>
        public object objMessage;

        public DataMessage()
        {
            iVal1 = 0;
            iVal2 = 0;
            iVal3 = 0;
            iVal4 = 0;
        }
    }



    public class MessageSender
    {

        #region 数据传递刷新
        private readonly IntPtr mainWnd;
        [DllImport("User32.dll", EntryPoint = "PostMessage")]
        public static extern void PostMessage(IntPtr hWnd, int msg, int wParam, IntPtr lParam);
        [DllImport("User32.dll", EntryPoint = "PostMessage")]
        public static extern void PostMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        ///   <summary>
        ///  数据键,用于标记数据
        ///   </summary>
        static int dataKey = 0;

        ///   <summary>
        ///  数据集合
        ///   </summary>
        static Dictionary<int, DataMessage> dataMessage;

        ///   <summary>
        ///  线程同步对象
        ///   </summary>
        static readonly object objLock = new object();

        #endregion


        public MessageSender(IntPtr mainWnd)
        {
            this.mainWnd = mainWnd;
            dataMessage = new Dictionary<int, DataMessage>();
        }

        #region 消息传递封装
        /// <summary>
        /// Post
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="wParam"></param>
        /// <param name="lParam"></param>
        public void Post(int msg, int wParam, IntPtr lParam)
        {
            if (mainWnd != IntPtr.Zero) PostMessage(mainWnd, msg, wParam, lParam);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="wParam"></param>
        /// <param name="lParam"></param>
        public void Post(int msg, int wParam, int lParam)
        {
            if (mainWnd != IntPtr.Zero) PostMessage(mainWnd, msg, wParam, lParam);
        }

        #endregion

        #region 任意消息数据传递

        ///   <summary>
        ///  传递数据,注意value值obj对象消息处理前不可更改，新建对象或变化间隔长
        ///  PostData时，必须有对应处理，否则dataMessage会超限，占用内存空间
        ///   </summary>
        ///   <param name="value"></param>
        ///   <param name="formHandle"></param>
        public void PostData(int msg, DataMessage value)
        {
            lock (objLock)
            {
                dataKey++;
                dataMessage.Add(dataKey, value);
                Post(msg, dataKey, 0);
            }
        }
        ///   <summary>
        ///   提取数据
        ///   </summary>
        ///   <param name="pickDataKey"></param>
        ///   <returns></returns>
        public static DataMessage GetData(int pickDataKey)
        {
            lock (objLock)
            {
                if (dataMessage.ContainsKey(pickDataKey))
                {
                    DataMessage value = dataMessage[pickDataKey];
                    dataMessage.Remove(pickDataKey);
                    return value;
                }
                return new DataMessage();
            }
        }

        #endregion

    }
}
