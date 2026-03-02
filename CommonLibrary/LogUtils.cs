using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace CommonLibrary
{
    public class LogUtils
    {
        public static readonly log4net.ILog loginfo = log4net.LogManager.GetLogger("loginfo");
        public static readonly log4net.ILog logerror = log4net.LogManager.GetLogger("logerror");


        public static bool LogAllDetailInfo { get; set; }

        #region Logger API
        /// <summary>
        /// Info日志
        /// </summary>
        /// <param name="message"></param>
        /// <param name="e"></param>
        public static void Info(string message, Exception e = null)
        {
            loginfo.Info(AppendFileInfo(message), e);
        }

        /// <summary>
        /// 警告日志
        /// </summary>
        /// <param name="message"></param>
        /// <param name="e"></param>
        public static void Warn(string message, Exception e = null)
        {
            loginfo.Warn(AppendFileInfo(message), e);
        }

        /// <summary>
        /// Debug日志, release时，level value="ALL" 设置为 INFO
        /// </summary>
        /// <param name="message"></param>
        /// <param name="e"></param>
        public static void Debug(string message, Exception e = null)
        {
            loginfo.Debug(AppendFileInfo(message), e);
        }

        /// <summary>
        /// 错误日志
        /// </summary>
        /// <param name="message"></param>
        /// <param name="e"></param>
        public static void Error(string message, Exception e = null)
        {
            logerror.Error(AppendFileInfo(message), e);
        }
        #endregion

        #region
        static string AppendFileInfo(string msg)
        {
            string logStr = msg;
            try
            {
                var st = new StackTrace(true);
                var sf = st.GetFrame(2);
                var file = Path.GetFileName(sf.GetFileName());
                var line = sf.GetFileLineNumber();
                var method = sf.GetMethod();
                var clsname = method.DeclaringType.FullName;
                logStr = $"{msg} [{file}:{line}({clsname}.{method.Name})]";
            }
            catch { }

            return logStr;
        }
        #endregion

    }
}
