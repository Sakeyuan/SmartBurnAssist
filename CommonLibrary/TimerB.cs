using System;
using System.Collections.Generic;

namespace CommonLibrary
{
    /// <summary>
    /// TimerB定时器
    /// </summary>
    public class TimerB
    {
        private bool bEnabled;  // 是否启动
        private int iTimeLimit; // 定时时间 ms
        private DateTime dtDeadLine; // 
        public bool Enabled
        {
            get
            {
                return bEnabled;
            }
        }

        public TimerB()
        {
            bEnabled = false;
            dtDeadLine = DateTime.Now;
        }
        public TimerB(int timeLimit)
        {
            bEnabled = false;
            dtDeadLine = DateTime.Now;
            iTimeLimit = timeLimit;
        }

        public void TimerBStart(int timeLimit)
        {
            bEnabled = true;
            iTimeLimit = timeLimit;
            dtDeadLine = DateTime.Now.AddMilliseconds(timeLimit);
        }
        public void TimerBReset()
        {
            bEnabled = true;
            dtDeadLine = DateTime.Now.AddMilliseconds(iTimeLimit);
        }
        public void TimerBStop()
        {
            bEnabled = false;
        }
        public bool TimerBCheck()
        {
            if (!bEnabled) return false; // 未启动
            if (DateTime.Now > dtDeadLine) return true;
            else return false;
        }
        public void TimerBSetExpired()
        {
            dtDeadLine = DateTime.Now.AddMilliseconds(-1000);
        }
    }
}
