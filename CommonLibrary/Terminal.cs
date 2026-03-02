using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;

using System.Text.RegularExpressions;
using System.Threading;
using System.Runtime.InteropServices;
using System.Data;

namespace CommonLibrary
{
    /// <summary>
    /// Supports telnet connectivity.
    /// <p>
    /// Version 0.70	1st running version<br/>
    /// Version 0.71	Telnet class renamed to Terminal and close method improved<br/>
    /// Version 0.72	Added custom exceptions which may be used externally
    ///					Feedback of Mark H. considered, Wait() method added and WaitForChangedScreen() fixed<br/>
    ///	Version 0.73	Offset problem in Virtual Screen fixed due to mail of Steve, thanks!<br/>
    ///	Version 0.74	SendResponseFunctionKey(int) and fixed WaitFor[XYZ]-methods to better reflect
    ///	                the timeout. Thanks Judah!<br/>
    /// </p>
    /// <list type="number">
    ///		<listheader>
    ///			<term>Features</term>
    ///			<description>Telnet functionality implemented</description>
    ///		</listheader>
    ///		<item>
    ///			<term>LOGOUT</term>
    ///			<description>Logout functionaliy implemented</description>
    ///		</item>
    ///		<item>
    ///			<term>NAWS</term>
    ///			<description>Sends a window size</description>
    ///		</item>
    ///		<item>
    ///			<term>TERMTYPE</term>
    ///			<description>Sends an "ANSI"-terminal type</description>
    ///		</item>
    ///		<item>
    ///			<term>Other telnet commands</term>
    ///			<description>Will be answered correctly with WILL / WONT</description>
    ///		</item>
    ///		<item>
    ///			<term>ESC-Sequences</term>
    ///			<description>Method dealing with ESC-sequences</description>
    ///		</item>
    ///	</list>
    /// </summary>
    /// <remarks>
    /// The class is NOT thread safe for several connections,
    /// so each connection should have its own instance.
    ///	<p>
    /// Credits for source code / technical information helping me:<br/>
    /// Tyler Kline		"clsScriptingTelnet"	<a href="http://www.c-sharpcorner.com/Code/2003/Jan/TelnetScripting.asp">Internet page</a> <br/>
    /// Igor Moochnick	"RemoteConsoleSolution"	<a href="http:http://www.gotdotnet.com/community/usersamples/Default.aspx?query=telnet">Internet page</a> <br/>
    /// </p>
    /// <p>
    /// <a href="http://www.networksorcery.com/enp/protocol/Terminal.htm">http://www.networksorcery.com/enp/protocol/Terminal.htm</a><br/>
    /// <a href="http://members.tripod.com/~ilkerf/cdoc/vt100ref.html">http://members.tripod.com/~ilkerf/cdoc/vt100ref.html</a><br/>
    /// <a href="http://www.klausbasan.de/misc/telnet/index.html">http://www.klausbasan.de/misc/telnet/index.html</a><br/>
    /// </p>
    /// </remarks>
    public class Terminal : IDisposable
    {
        #region Attributes and properties
        /// <summary>The version</summary>
        public const String VERSION = "0.74"; // const = static

        // client connection 
        private TcpClient tcpClient = null;
        // host name
        private string hostName = null;
        // port
        private int port = 0;
        // timeout [s] for TCP client
        private int timeoutReceive = 0; // timeout in seconds
        // timeout [s] for TCP client
        private int timeoutSend = 0; // timeout in seconds
        // buffer
        private byte[] buffer = null;

        // buffer

        private string strRead;

        private TimerB timerRecvIdle; // 接收空闲

        // callback method
        private AsyncCallback callBackReceive = null;
        // callback method
        private AsyncCallback callBackSend = null;
        // Force logout request from server
        private bool forceLogout = false;
        // Does server echo?
        private bool serverEcho = false;
        // the virtual screen

        /// <summary>
        /// Server echo on?
        /// </summary>
        public bool EchoOn
        {
            get
            {
                return this.serverEcho;
            }
        }

        public int indexStart;

        //// width of vs
        //private int vsWidth = 0;
        //// height of vs
        //private int vsHeight = 0;

        //// client initiated NAWS
        //private bool clientInitNaws = false;
        //// NAVS negotiated 
        //private bool nawsNegotiated = false;
        //// 1st response -> send my own WILLs not requested as DOs before
        //private bool firstResponse = true;

        // some constants
        const int RECEIVEBUFFERSIZE = 10 * 1024; // read a lot
        const int SENDBUFFERSIZE = 25; // only small reponses -> only for DOs, WILLs, not for user's responses
        const byte ESC = 27;
        const byte CR = 13;
        const byte LF = 10;
        const String F1 = "\033OP"; // function key
        const String F2 = "\033OQ";
        const String F3 = "\033OR";
        const String F4 = "\033OS";
        const String F5 = "\033[15~";
        const String F6 = "\033[17~";
        const String F7 = "\033[18~";
        const String F8 = "\033[19~";
        const String F9 = "\033[20~";
        const String F10 = "\033[21~";
        const String F11 = "\033[23~";
        const String F12 = "\033[24~";

        const string ENDOFLINE = "\r\n"; // CR LF
        const int SCREENXNULLCOORDINATE = 0;
        const int SCREENYNULLCOORDINATE = 0;
        const int TRAILS = 25; // trails until timeout in "wait"-methods

        // Regular expressions for ESC sequences
        private static Regex REGEXPCURSORRIGHT = new Regex("\\[\\d*C", RegexOptions.Compiled);
        private static Regex REGEXPCURSORLEFT = new Regex("\\[\\d*D", RegexOptions.Compiled);
        private static Regex REGEXPCURSORPOSITION = new Regex("\\[\\d*;\\d*[Hf]", RegexOptions.Compiled);
        private static Regex REGEXPCURSORYPOSITION = new Regex("\\[\\d+;", RegexOptions.Compiled); // line
        private static Regex REGEXPCURSORXPOSITION = new Regex(";\\d+[Hf]", RegexOptions.Compiled); // column
        private static Regex REGEXPSCROLLINGREGION = new Regex("\\[\\d*;\\d*r", RegexOptions.Compiled);
        private static Regex REGEXPNUMBER = new Regex("\\d+", RegexOptions.Compiled);
        private static Regex REGEXPIP = new Regex(@"\d?\d?\d\.\d?\d?\d\.\d?\d?\d\.\d?\d?\d", RegexOptions.Compiled);

        // Telnet commands
        const byte TNC_SE = 240; // End of subnegotiation parameters
        const byte TNC_NOP = 241; // No operation
        const byte TNC_DATAMARK = 242; // F2 The data stream portion of a Synch. This should always be accompanied by a TCP Urgent notification. 
        const byte TNC_BRK = 243; // F3 Break NVT character BRK.
        const byte TNC_IP = 244; // F4 Interrupt Process The function IP. 
        const byte TNC_AO = 245; // F5 The function AO. Abort output
        const byte TNC_AYT = 246; // F6 Are You There The function AYT. 
        const byte TNC_EC = 247; // F7 Erase character. The function EC. 
        const byte TNC_EL = 248; // F8 Erase line. The function EL.
        const byte TNC_GA = 249; // F9 Go ahead The GA signal. 
        const byte TNC_SB = 250; // FA Option code: Indicates that what follows is subnegotiation of the indicated option.
        const byte TNC_WILL = 251; // FB Option code: Indicates the desire to begin performing, or confirmation that you are now performing, the indicated option.
        const byte TNC_WONT = 252; // FC Option code: Indicates the refusal to perform, or continue performing, the indicated option.
        const byte TNC_DO = 253; // FD Option code: Indicates the request that the other party perform, or confirmation that you are expecting the other party to perform, the indicated option.
        const byte TNC_DONT = 254; // FE Option code: Indicates the demand that the other party stop performing, or confirmation that you are no longer expecting the other party to perform, the indicated option.
        const byte TNC_IAC = 255; // FF Data Byte 255
        // Telnet options
        const byte TNO_TRANSBIN = 0;  // 00 transmit binary
        const byte TNO_ECHO = 1;  // 00 echo
        const byte TNO_LOGOUT = 18; // 12 Logout
        const byte TNO_TERMTYPE = 24; // 18 Terminal size
        const byte TNO_NAWS = 31; // 1F Window size
        const byte TNO_TERMSPEED = 32; // 20 Terminal speed
        const byte TNO_REMOTEFLOW = 33; // 21 Remote flow control
        const byte TNO_XDISPLAY = 35; // 23 X-Display location
        const byte TNO_NEWENV = 39; // 27 New environment option
        // TELNET others
        const byte TNX_SEND = 1;  // 01 send, e.g. used with SB terminal type
        const byte TNX_IS = 0;  // 00 is, e.g. used with SB terminal type
        #endregion

        #region Constructors and destructors
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="hostName">IP address, e.g. 192.168.0.20</param>
        public Terminal(string hostName)
            : this(hostName, 23, 10)
        {
            // nothing further
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="hostName">IP address, e.g. 192.168.0.20</param>
        /// <param name="port">Port, usually 23 for telnet</param>
        /// <param name="timeoutSeconds">Timeout for connections [s], both read and write</param>
        /// <param name="virtualScreenWidth">Screen width for the virtual screen</param>
        /// <param name="virtualScreenHeight">Screen height for the virtual screen</param>
        public Terminal(string hostName, int port, int timeoutSeconds)
        {
            this.hostName = hostName;
            this.port = port;
            this.timeoutReceive = timeoutSeconds;
            this.timeoutSend = timeoutSeconds;
            this.serverEcho = false;
            //this.clientInitNaws = false;
            //this.firstResponse = true;
            //this.nawsNegotiated = false;
            this.forceLogout = false;

            timerRecvIdle = new TimerB();  // 接收空闲计时
            timerRecvIdle.TimerBStart(2000);  // 2S内无接收数据
        }

        /// <summary>
        /// Destructor, calls Close()
        /// </summary>
        ~Terminal()
        {
            this.Close();
        }

        /// <summary>
        /// Dispose part, calls Close()
        /// </summary>
        public void Dispose()
        {
            this.Close();
        }
        #endregion

        #region Connect / Close
        /// <summary>
        /// Connect to the telnet server
        /// </summary>
        /// <returns>true if connection was successful</returns>
        public bool Connect()
        {
            // check for buffer
            if (this.buffer == null)
                this.buffer = new byte[RECEIVEBUFFERSIZE];

            strRead = "";
            indexStart = 0;

            // set the callbacks
            if (this.callBackReceive == null)
                this.callBackReceive = new AsyncCallback(ReadFromStream);
            if (this.callBackSend == null)
                this.callBackSend = new AsyncCallback(WriteToStream);

            // flags
            this.serverEcho = false;
            //this.clientInitNaws = false;
            //this.firstResponse = true;
            //this.nawsNegotiated = false;
            this.forceLogout = false;

            // return physical connection
            if (this.tcpClient != null)
                return true; // we still have a connection -> ?? better reconnect ??
            else
            {
                try
                {
                    // TODO: Improve performance ...?
                    // This is not working:	IPAddress ipAddress = IPAddress.Parse(this.hostName);
                    //						IPEndPoint ipEndPoint = new IPEndPoint(ipAddress, this.port);
                    // because it addresses local endpoints
                    //this.tcpClient = new TcpClient(this.hostName, this.port);
                    this.tcpClient = new TimeOutTcpClient().Connect(this.hostName, this.port, 2000);
                    this.tcpClient.ReceiveTimeout = this.timeoutReceive;
                    this.tcpClient.SendTimeout = this.timeoutSend;
                    this.tcpClient.NoDelay = true;
                    this.tcpClient.GetStream().BeginRead(this.buffer, 0, this.buffer.Length, this.callBackReceive, null);
                    return true;
                }
                catch
                {
                    this.tcpClient = null;
                    return false;
                }
            }
        } // Connect()

        /// <summary>
        /// Closes external resources.
        /// Safe, can be called multiple times
        /// </summary>
        public void Close()
        {
            // physical connection
            if (this.tcpClient != null)
            {
                try
                {
                    if (this.tcpClient.GetStream() != null)
                    {
                        // it is important to close the stream
                        // because somehow tcpClient does not physically breaks down
                        // the connection - on "one connection" telnet server the 
                        // server remains blocked if not doing it!
                        try
                        {
                            this.tcpClient.GetStream().Close();
                        }
                        catch
                        {
                            // further handling would go here
                        }
                    }
                    this.tcpClient.Close();
                    this.tcpClient = null;
                }
                catch
                {
                    this.tcpClient = null;
                }
            }

            // clean up
            // fast, "can be done several" times

            this.buffer = null;
            this.callBackReceive = null;
            this.callBackSend = null;
            this.forceLogout = false;

        } // Close()

        /// <summary>
        /// Is connection still open?
        /// </summary>
        /// <returns>true if connection is open</returns>
        public bool IsOpenConnection()
        {
            return (this.tcpClient != null);
        }
        #endregion

        #region Send response to Telnet server
        /// <summary>
        /// 发送，默认Timinal自动加endline
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public bool SendResponse(string response)
        {
            return SendResponse(response, true);
        }
        /// <summary>
        /// Send a response to the server
        /// </summary>
        /// <param name="response">response String</param>
        /// <param name="endLine">terminate with appropriate end-of-line chars</param>
        /// <returns>true if sending was OK</returns>
        public bool SendResponse(string response, bool endLine)
        {
            try
            {
                strRead = "";
                timerRecvIdle.TimerBReset();

                if (!this.IsOpenConnection() || this.tcpClient == null)
                    return false;
                if (response == null || response.Length < 1)
                    return true; // nothing to do
                byte[] sendBuffer = (endLine) ? System.Text.Encoding.ASCII.GetBytes(response + ENDOFLINE) : System.Text.Encoding.ASCII.GetBytes(response);
                if (sendBuffer == null || sendBuffer.Length < 1)
                    return false;
                this.tcpClient.GetStream().BeginWrite(sendBuffer, 0, sendBuffer.Length, this.callBackSend, null);
                return true;
            }
            catch
            {
                return false;
            }
        } // SendResponse
        #endregion

        #region Send function key response to Telnet server
        /// <summary>
        /// Send a Funktion Key response to the server
        /// </summary>
        /// <param name="key">Key number 1-12</param>
        /// <returns>true if sending was OK</returns>
        public bool SendResponseFunctionKey(int key)
        {
            if (key < 1 || key > 12)
                return false;
            switch (key)
            {
                case 1:
                    return this.SendResponse(F1, false);
                case 2:
                    return this.SendResponse(F2, false);
                case 3:
                    return this.SendResponse(F3, false);
                case 4:
                    return this.SendResponse(F4, false);
                case 5:
                    return this.SendResponse(F5, false);
                case 6:
                    return this.SendResponse(F6, false);
                case 7:
                    return this.SendResponse(F7, false);
                case 8:
                    return this.SendResponse(F8, false);
                case 9:
                    return this.SendResponse(F9, false);
                case 10:
                    return this.SendResponse(F10, false);
                case 11:
                    return this.SendResponse(F11, false);
                case 12:
                    return this.SendResponse(F12, false);
                default:
                    // this should never be reached
                    return false;
            }
        }
        #endregion

        #region Send Telnet logout sequence
        /// <summary>
        /// Send a synchronously telnet logout-response
        /// </summary>
        /// <returns></returns>
        public bool SendLogout()
        {
            return this.SendLogout(true);
        }

        /// <summary>
        /// Send a telnet logout-response
        /// </summary>
        /// <param name="synchronous">Send synchronously (true) or asynchronously (false)</param>
        /// <returns></returns>
        public bool SendLogout(bool synchronous)
        {
            byte[] lo = { TNC_IAC, TNC_DO, TNO_LOGOUT };
            try
            {
                if (synchronous)
                {
                    this.tcpClient.GetStream().Write(lo, 0, lo.Length);
                }
                else
                {
                    this.tcpClient.GetStream().BeginWrite(lo, 0, lo.Length, this.callBackSend, null);
                }
                return true;
            }
            catch
            {
                return false;
            }
        } // sendLogout
        #endregion

        #region WaitFor-methods
        /// <summary>
        /// Wait for a particular string
        /// </summary>
        /// <param name="searchFor">string to be found</param>
        /// <returns>string found or null if not found</returns>
        public int WaitForString(string searchFor)
        {
            return this.WaitForString(searchFor, this.timeoutReceive);
        }

        /// <summary>
        /// 查找包含字串数组，包含任意一个成功返回，字串数组下标
        /// </summary>
        /// <param name="searchForTab"></param>
        /// <param name="caseSensitive"></param>
        /// <param name="timeoutSeconds"></param>
        /// <returns></returns>
        public int WaitForString(string[] searchForTab, int timeoutSeconds)
        {
            int sleepTimeMs = 500;
            //DateTime endTime = this.TimeoutAbsoluteTime(timeoutSeconds);
            DateTime endTime = DateTime.Now.AddSeconds(timeoutSeconds);
            // string found = null;
            int index = -1;
            do
            {
                if (timerRecvIdle.TimerBCheck())
                {
                    for (int i = 0; i < searchForTab.Length; i++)
                    {
                        index = strRead.ToLower().IndexOf(searchForTab[i].ToLower());
                        if (index >= 0)
                        {
                            return i;
                        }
                    }
                }

                Thread.Sleep(sleepTimeMs);
            } while (DateTime.Now <= endTime);
            return -1;
        }

        ///// <summary>
        ///// 空闲时查找
        ///// </summary>
        ///// <param name="searchForTab"></param>
        ///// <param name="caseSensitive"></param>
        ///// <param name="timeoutSeconds"></param>
        ///// <returns></returns>
        //public int WaitForStringIdle(string[] searchForTab, int timeoutSeconds)
        //{
        //    int sleepTimeMs = 500;
        //    //DateTime endTime = this.TimeoutAbsoluteTime(timeoutSeconds);
        //    DateTime endTime = DateTime.Now.AddSeconds(timeoutSeconds);
        //    // string found = null;
        //    int index = -1;
        //    do
        //    {
        //        if (timerRecvIdle.TimerBCheck())
        //        {
        //            for (int i = 0; i < searchForTab.Length; i++)
        //            {
        //                index = strRead.ToLower().IndexOf(searchForTab[i].ToLower());
        //                if (index >= 0)
        //                {
        //                    return i;
        //                }
        //            }
        //        }

        //        Thread.Sleep(sleepTimeMs);
        //    } while (DateTime.Now <= endTime);
        //    return -1;
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchForTabSucc"></param>
        /// <param name="searchForTabFail"></param>
        /// <param name="timeoutSeconds"></param>
        /// <returns></returns>
        public int WaitForStringIdle(string[] searchForTabSucc, string[] searchForTabFail, int timeoutSeconds)
        {
            int sleepTimeMs = 500;
            //DateTime endTime = this.TimeoutAbsoluteTime(timeoutSeconds);
            DateTime endTime = DateTime.Now.AddSeconds(timeoutSeconds);
            // string found = null;
            //int index = -1;
            do
            {
                if (timerRecvIdle.TimerBCheck())
                {
                    for (int i = 0; i < searchForTabFail.Length; i++)
                    {
                        if (Regex.IsMatch(strRead.ToLower().Replace(".cfg read error", ""), searchForTabFail[i]))
                        {
                            return -1;
                        }
                    }

                    for (int i = 0; i < searchForTabSucc.Length; i++)
                    {
                        //index = strRead.ToLower().IndexOf(searchForTabSucc[i].ToLower());

                        if (Regex.IsMatch(strRead.ToLower(), searchForTabSucc[i]))
                        {
                            return i;
                        }
                    }

                    if (strRead.Trim().EndsWith("->")) return 0;

                }

                Thread.Sleep(sleepTimeMs);
            } while (DateTime.Now <= endTime);
            return -1;
        }
        /// <summary>
        /// Wait for a particular string
        /// </summary>
        /// <param name="searchFor">string to be found</param>
        /// <param name="caseSensitive">case sensitive search</param>
        /// <param name="timeoutSeconds">timeout [s]</param>
        /// <returns>string found or null if not found</returns>
        public int WaitForString(string searchFor, int timeoutSeconds)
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
                if (timerRecvIdle.TimerBCheck())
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
        /// <summary>
        /// Wait (=Sleep) for n seconds
        /// </summary>
        /// <param name="seconds">seconds to sleep</param>
        public void Wait(int seconds)
        {
            if (seconds > 0)
                Thread.Sleep(seconds * 1000);
        } // Wait

        /// <summary>
        /// Helper method: 
        /// Get the appropriate timeout, which is the bigger number of
        /// timeoutSeconds and this.timeoutReceive (TCP client timeout)
        /// </summary>
        /// <param name="timeoutSeconds">timeout in seconds</param>
        private int GetWaitTimeout(int timeoutSeconds)
        {
            if (timeoutSeconds < 0 && this.timeoutReceive < 0)
                return 0;
            else if (timeoutSeconds < 0)
                return this.timeoutReceive; // no valid timeout, return other one
            else
                return (timeoutSeconds >= this.timeoutReceive) ? timeoutSeconds : this.timeoutReceive;
        }

        /// <summary>
        /// Helper method: 
        /// Get the appropriate sleep time based on timeout and TRIAL
        /// </summary>
        /// <param name="timeoutSeconds">timeout ins seconds</param>
        private int GetWaitSleepTimeMs(int timeoutSeconds)
        {
            return (this.GetWaitTimeout(timeoutSeconds) * 1000) / TRAILS;
        }

        /// <summary>
        /// Helper method: 
        /// Get the end time, which is "NOW" + timeout
        /// </summary>
        /// <param name="timeoutSeconds">timeout int seconds</param>
        private DateTime TimeoutAbsoluteTime(int timeoutSeconds)
        {
            return DateTime.Now.AddSeconds(this.GetWaitTimeout(timeoutSeconds));
        }
        #endregion

        #region Callback function ReadFromStream
        /// <summary>
        /// Callback function to read from the network stream
        /// </summary>
        /// <param name="asyncResult">Callback result</param>
        private void ReadFromStream(IAsyncResult asyncResult)
        {
            if (asyncResult == null || this.tcpClient == null)
                this.Close();

            // read
            try
            {
                // bytes read
                // NOT needed: this.callBackReceive.EndInvoke(asyncResult); -> exception
                int bytesRead = this.tcpClient.GetStream().EndRead(asyncResult);

                if (bytesRead > 0)
                {
                    // Translate the data and write output to Virtual Screen
                    // DO this thread save to make sure we do not "READ" from screen meanwhile

                    string strRecv = Encoding.Default.GetString(buffer, 0, bytesRead);
                    strRead += strRecv;

                    timerRecvIdle.TimerBReset();

                    // Reinitialize callback
                    //this.CleanBuffer(bytesRead);
                    if (this.forceLogout)
                        this.Close();
                    else
                        this.tcpClient.GetStream().BeginRead(this.buffer, 0, this.buffer.Length, this.callBackReceive, null);
                }
                else
                    // the connection was terminated by the server
                    this.Close();
            }
            catch
            {
                // the connection was terminated by the server
                //strRead += e.ToString();
                this.Close();
            }
        } // read from network stream
        #endregion

        #region Callback function: Write to stream
        /// <summary>
        /// Callback function to write to the network stream
        /// </summary>
        /// <param name="asyncResult">Callback result</param>
        private void WriteToStream(IAsyncResult asyncResult)
        {
            if (asyncResult == null || this.tcpClient == null)
                this.Close();

            // write 
            try
            {
                this.tcpClient.GetStream().EndWrite(asyncResult);
            }
            catch
            {
                // the connection was terminated by the server
                this.Close();
            } // catch
        } // write network stream
        #endregion


        /// <summary>
        /// Cleans the buffer - not necessary since the values
        /// would just be overwritten - but useful for debugging!
        /// </summary>
        /// <param name="bytesRead">Bytes read and need cleaning</param>
        private void CleanBuffer(int bytesRead)
        {
            if (this.buffer == null)
                return;
            for (int i = 0; i < bytesRead && i < this.buffer.Length; i++)
            {
                this.buffer[i] = 0;
            }
        } // method

    } // class

    #region Custom exceptions
    /// <summary>
    /// Exception dealing with connectivity
    /// </summary>
    public class TelnetException : ApplicationException
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="message">Exception's message</param>
        public TelnetException(string message)
            : base(message)
        {
            // further code
        }
    } // Exception class

    /// <summary>
    /// Exception dealing with parsing ...
    /// </summary>
    public class TerminalException : ApplicationException
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="message">Exception's message</param>
        public TerminalException(string message)
            : base(message)
        {
            // further code
        }
    } // Exception class
    #endregion

}