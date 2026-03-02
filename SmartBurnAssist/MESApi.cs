using System;
using System.Text;
using System.Net;
using System.IO;

namespace SmartBurnAssist
{
    /// <summary>
    /// 返回结果
    /// </summary>
    public class MESResponse
    {
        /// <summary>
        /// 返回结果代码: 0 成功，非0 错误
        /// </summary>
        public int Result { get; set; }

        public string Text { get; set; }

        public string Message { get; set; }
    }

    public class MESQueryBJInfoRes
    {
        public string result { get; set; }
        public string info { get; set; }
        public string token { get; set; }
    }

    public class MESApi
    {
        public static System.Threading.CancellationToken CancellationToken { get; set; }
        /// <summary>
        /// 获取板件型号信息
        /// </summary>
        /// <param name="bjsn">板件编号</param>
        /// <returns></returns>
        public static MESResponse GetBJXHInfoByBC(string bjsn)
        {
            MESResponse response = new MESResponse() { Result = 0 };
            try
            {
                // 正式地址
                string url = $"https://esb.cyg.com:50000/sr_ipaas/Barcode/QueryBJInfoByBC/1.0.0?str_BJSN={bjsn}";

                var httpRequest = (HttpWebRequest)WebRequest.Create(url);
                httpRequest.Method = "GET";
                httpRequest.Timeout = -1;
                //httpRequest.ReadWriteTimeout = 30000;

                if (CancellationToken != null)
                {
                    if (CancellationToken.IsCancellationRequested)
                    {
                        response.Result = -2;
                        return response;
                    }
                    CancellationToken.Register(() => httpRequest.Abort());
                }

                using (var httpResponse = (HttpWebResponse)httpRequest.GetResponse())
                {
                    if (httpResponse.StatusCode != HttpStatusCode.OK)
                    {
                        response.Result = 10000 + (int)httpResponse.StatusCode;
                        response.Message = $"HTTP response error. code={(int)httpResponse.StatusCode}, reason={httpResponse.StatusDescription}";
                        return response;
                    }

                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream(), Encoding.UTF8))
                    {
                        response.Text = streamReader.ReadToEnd();
                    }
                }
            }
            catch (WebException ex)
            {
                if (ex.Status == WebExceptionStatus.RequestCanceled)
                {
                    //requestCanceled
                    response.Result = -2;
                }
                else
                {
                    response.Result = -1;
                    response.Message = ex.Message;
                }
                return response;
            }
            catch (Exception ex)
            {
                response.Result = -1;
                response.Message = ex.Message;
            }
            return response;
        }
    }
}
