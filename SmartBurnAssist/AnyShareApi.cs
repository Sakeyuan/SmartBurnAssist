using CommonLibrary;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SmartBurnAssist
{
    public class AsFileDocIdInfo
    {
        public long client_mtime { get; set; }
        public string docid { get; set; }  // 文件/目录的gns路径
        public long modified { get; set; }
        public string name { get; set; }   // 文件/目录的名称，UTF8编码
        public string rev { get; set; }    // 文件版本号或目录数据变化标识
        public int size { get; set; }      // 文件的大小，目录大小为-1
    }

    public class AsDirSizeInfo
    {
        public long dirnum { get; set; }
        public long filenum { get; set; }
        public long recyclesize { get; set; }
        public long totalsize { get; set; }
    }

    public class AsFileDownloadInfo
    {
        public string method { get; set; }
        public string url { get; set; }
        public string location { get; set; }

        public List<string> authrequest { get; set; }
        //public List<KeyValuePair<string, string>> headers { get; set; }

        public long client_mtime { get; set; }
        public string editor { get; set; }
        public long modified { get; set; }
        public string name { get; set; }
        public string rev { get; set; }
        public int size { get; set; }
    }

    public class AnyShareApi
    {
        private static readonly string API_HOST = "https://anyshare.cyg.com";
        private static string token = null;
        private static DateTime tokenExpireTime;  // token 过期时间
        private static readonly Dictionary<string, HttpRequestHeader> specialHeaders = new Dictionary<string, HttpRequestHeader>() {
            {"authorization", HttpRequestHeader.Authorization},
            {"content-type",  HttpRequestHeader.ContentType},
            {"contenttype",  HttpRequestHeader.ContentType},
            {"content_type",   HttpRequestHeader.ContentType},
            {"user-agent",  HttpRequestHeader.UserAgent},
            {"useragent",  HttpRequestHeader.UserAgent},
            {"user_agent", HttpRequestHeader.UserAgent},
            {"host", HttpRequestHeader.Host},
            {"content-length",  HttpRequestHeader.ContentLength},
            {"content_length", HttpRequestHeader.ContentLength},
            {"contentlength",  HttpRequestHeader.ContentLength},
            {"keepalive",  HttpRequestHeader.KeepAlive},
            {"connection",  HttpRequestHeader.Connection},
            {"date",      HttpRequestHeader.Date},
            {"accept", HttpRequestHeader.Accept},
            {"referer", HttpRequestHeader.Referer},
            {"expect", HttpRequestHeader.Expect},
            {"range",  HttpRequestHeader.Range},
            {"transfer-encoding",  HttpRequestHeader.TransferEncoding},
            {"transferencoding",  HttpRequestHeader.TransferEncoding},
            {"transfer_encoding",  HttpRequestHeader.TransferEncoding}
        };

        public static string LastError { get; private set; }

        public static System.Threading.CancellationToken CancellationToken { get; set; }

        private static void SetRequestHeaders(HttpWebRequest request, List<KeyValuePair<string, string>> headers)
        {
            foreach (var header in headers)
            {
                // 必须使用属性或方法修改 Host/Content-Type/User-Agent/Accept/Referer 等 headers
                // request.Headers.Set(HttpRequestHeader.ContentType, contentType);
                string key = header.Key.ToLower();
                if (!specialHeaders.ContainsKey(key))
                {
                    request.Headers.Add(header.Key, header.Value);
                    continue;
                }

                switch (specialHeaders[key])
                {
                    case HttpRequestHeader.Authorization:
                        request.Headers.Set(HttpRequestHeader.Authorization, header.Value);
                        break;
                    case HttpRequestHeader.ContentType:
                        request.ContentType = header.Value;
                        break;
                    case HttpRequestHeader.UserAgent:
                        request.UserAgent = header.Value;
                        break;
                    case HttpRequestHeader.Host:
                        request.Host = header.Value;
                        break;
                    case HttpRequestHeader.ContentLength:
                        request.ContentLength = Convert.ToInt64(header.Value);
                        break;
                    case HttpRequestHeader.KeepAlive:
                        request.KeepAlive = ((header.Value == "1") || (header.Value.ToLower() == "true"));
                        break;
                    case HttpRequestHeader.Connection:
                        request.Connection = header.Value;
                        break;
                    case HttpRequestHeader.Date:
                        request.Date = DateTime.Parse(header.Value);
                        break;
                    case HttpRequestHeader.Accept:
                        request.Accept = header.Value;
                        break;
                    case HttpRequestHeader.Referer:
                        request.Referer = header.Value;
                        break;
                    case HttpRequestHeader.Expect:
                        request.Expect = header.Value;
                        break;
                    case HttpRequestHeader.Range:
                        string rangeValue = header.Value.ToLower().Replace("bytes=", "");
                        var ranges = rangeValue.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var sep in ranges)
                        {
                            var range = sep.Split('-');
                            if (range.Length != 2) continue;
                            string from = range[0].Trim();
                            string to = range[1].Trim();
                            if (from != "" && to != "")
                            {
                                request.AddRange(Convert.ToInt64(from), Convert.ToInt64(to));
                            }
                            else if (from != "")
                            {
                                request.AddRange(Convert.ToInt64(from));
                            }
                            else if (to != "")
                            {
                                request.AddRange(0 - Convert.ToInt64(to));
                            }
                        }
                        break;
                    case HttpRequestHeader.TransferEncoding:
                        request.TransferEncoding = header.Value;
                        break;
                }
            }
        }

        public static string SendHttpPost(string url, string authorization, string body, List<KeyValuePair<string, string>> headers)
        {
            try
            {
                LastError = "";
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.Timeout = -1;
                request.ReadWriteTimeout = 600000;
                SetRequestHeaders(request, headers);
                // Authorization 单独设置
                if (authorization != null)
                {
                    request.Headers.Set(HttpRequestHeader.Authorization, authorization);
                }

                if (!String.IsNullOrEmpty(body))
                {
                    using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                    {
                        streamWriter.Write(body);
                    }
                }

                if (CancellationToken != null)
                {
                    if (CancellationToken.IsCancellationRequested) return null;
                    CancellationToken.Register(() => request.Abort());
                }

                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    using (var responseStream = new StreamReader(response.GetResponseStream()))
                    {
                        return responseStream.ReadToEnd();
                    }
                }
            }
            catch (WebException ex)
            {
                if (ex.Status == WebExceptionStatus.RequestCanceled)
                {
                    LastError = "RequestCanceled";
                    LogUtils.Error("HttpRequest canceled");
                }
                else
                {
                    LastError = ex.Message;
                    LogUtils.Error($"Send HttpRequest Post error: {ex.Message}");
                }
                return null;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                LogUtils.Error($"Send HttpRequest Post error: {ex.Message}");
                return null;
            }
        }

        public static bool HttpDownloadFile(string url, string method, string savepath, Action<long, long> DownloadProgress)
        {
            try
            {
                LastError = "";
                LogUtils.Info($"http download file. savepath:{savepath}, url:{url}");
                var httpRequest = (HttpWebRequest)HttpWebRequest.Create(url);
                httpRequest.Method = method;
                httpRequest.Timeout = -1;

                if (CancellationToken != null)
                {
                    if (CancellationToken.IsCancellationRequested) return false;
                    CancellationToken.Register(() => httpRequest.Abort());
                }

                using (WebResponse response = httpRequest.GetResponse())
                {
                    var stream = response.GetResponseStream();
                    using (var fileStream = new FileStream(savepath, FileMode.Create))
                    {
                        byte[] buffer = new byte[4096];
                        long receivedBytes = 0;
                        int bytesRead;
                        while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fileStream.Write(buffer, 0, bytesRead);
                            receivedBytes += bytesRead;
                            if (DownloadProgress != null)
                            {
                                DownloadProgress(receivedBytes, response.ContentLength);
                            }
                        }
                    }
                }

                return true;
            }
            catch (WebException ex)
            {
                if (ex.Status == WebExceptionStatus.RequestCanceled)
                {
                    LastError = "RequestCanceled";
                    LogUtils.Error("HTTP download request canceled");
                }
                else
                {
                    LastError = ex.Message;
                    LogUtils.Error($"HTTP download file error: {ex.Message}");
                }
                return false;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                LogUtils.Error($"HTTP download file error: {ex.Message}", ex);
                return false;
            }
        }

        public static string GetAuthToken()
        {
            if (token != null && tokenExpireTime > DateTime.Now) return token;

            LogUtils.Info("get auth token from server.");
            try
            {
                var url = $"{API_HOST}/oauth2/token";
                //string contentType = "application/x-www-form-urlencoded";
                string idAndPwd = "8f801f2d-0f2d-44bf-8383-5088560404ee:Cyg@2024";
                string authValue = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(idAndPwd));
                string requestBody = "grant_type=client_credentials&scope=all";
                var headers = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Content-Type", "application/x-www-form-urlencoded"),
                };

                string result = SendHttpPost(url, authValue, requestBody, headers);
                if (result == null) return null;
                JObject resp = JObject.Parse(result);
                if (resp.ContainsKey("access_token"))
                {
                    token = resp["access_token"].Value<string>();
                }
                if (resp.ContainsKey("expires_in"))
                {
                    tokenExpireTime = DateTime.Now.AddSeconds(resp["expires_in"].Value<int>());
                }
                else
                {
                    tokenExpireTime = DateTime.Now.AddSeconds(3599);
                }
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                LogUtils.Error($"get auth token error. {ex.Message}", ex);
                return null;
            }
            return token;
        }

        public static List<AsFileDocIdInfo> GetDirFiles(string dirname)
        {
            LogUtils.Info($"get dir files, path={dirname}");
            try
            {
                var docidInfo = GetDocIdInfo(dirname);
                if (docidInfo == null || docidInfo.size != -1)
                {
                    LogUtils.Error($"get dir files error, path \"{dirname}\" is not valid.");
                    return null;
                }

                string token = GetAuthToken();
                if (token == null) return null;

                var url = $"{API_HOST}/api/efast/v1/dir/list";
                //string contentType = "application/json";
                string authValue = "Bearer " + token;
                string requestBody = JsonConvert.SerializeObject(new { docid = docidInfo.docid });
                var headers = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Content-Type", "application/json"),
                };
                string result = SendHttpPost(url, authValue, requestBody, headers);
                if (result == null) return null;

                JObject resp = JObject.Parse(result);
                if (!resp.ContainsKey("files")) return null;

                List<AsFileDocIdInfo> files = new List<AsFileDocIdInfo>();
                var filesArray = resp["files"];
                foreach (var file in filesArray)
                {
                    AsFileDocIdInfo docfile = new AsFileDocIdInfo();
                    //docfile.client_mtime = file["client_mtime"].Value<long>();
                    docfile.docid = file["docid"].Value<string>();
                    docfile.modified = file["modified"].Value<long>();
                    docfile.name = file["name"].Value<string>();
                    docfile.rev = file["rev"].Value<string>();
                    docfile.size = file["size"].Value<int>();

                    files.Add(docfile);
                }

                return files;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                LogUtils.Error($"get dir files error: {ex.Message}");
                return null;
            }
        }

        public static AsFileDocIdInfo GetDocIdInfo(string path)
        {
            LogUtils.Info($"get docid, path={path}");
            try
            {
                string token = GetAuthToken();
                if (token == null) return null;

                var url = $"{API_HOST}/api/efast/v1/file/getinfobypath";
                //string contentType = "application/json";
                string authValue = "Bearer " + token;
                string requestBody = JsonConvert.SerializeObject(new { namepath = path });
                var headers = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Content-Type", "application/json"),
                };

                string result = SendHttpPost(url, authValue, requestBody, headers);
                if (result == null) return null;
                var docidInfo = JsonConvert.DeserializeObject<AsFileDocIdInfo>(result);
                return docidInfo;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                LogUtils.Error($"get docid error: {ex.Message}");
                return null;
            }
        }

        public static AsDirSizeInfo GetDirInfo(string docid)
        {
            LogUtils.Info($"get dir size info, docid={docid}");
            try
            {
                string token = GetAuthToken();
                if (token == null) return null;

                var url = $"{API_HOST}/api/efast/v1/dir/size";
                //string contentType = "application/json";
                string authValue = "Bearer " + token;
                string requestBody = JsonConvert.SerializeObject(new { docid = docid });
                var headers = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Content-Type", "application/json"),
                };

                string result = SendHttpPost(url, authValue, requestBody, headers);
                if (result == null) return null;
                var dirinfo = JsonConvert.DeserializeObject<AsDirSizeInfo>(result);
                return dirinfo;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                LogUtils.Error($"get dir size info error: {ex.Message}");
                return null;
            }
        }

        public static AsFileDownloadInfo GetDownloadInfo(AsFileDocIdInfo dociInfo)
        {
            LogUtils.Info($"get batch download info, docid={dociInfo.docid}");
            try
            {
                string token = GetAuthToken();
                if (token == null) return null;

                var url = $"{API_HOST}/api/efast/v1/file/osdownload";
                //string contentType = "application/json";
                string authValue = "Bearer " + token;
                string requestBody = JsonConvert.SerializeObject(new {
                    docid = dociInfo.docid,
                    rev = dociInfo.rev,
                    authtype = "QUERY_STRING",
                    savename = dociInfo.name
                });

                var headers = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Content-Type", "application/json"),
                };

                string result = SendHttpPost(url, authValue, requestBody, headers);
                if (result == null) return null;
                var downloadInfo = JsonConvert.DeserializeObject<AsFileDownloadInfo>(result);
                return downloadInfo;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                LogUtils.Error($"get download info error: {ex.Message}");
                return null;
            }
        }

        public static AsFileDownloadInfo GetBatchDownloadInfo(AsFileDocIdInfo dociInfo, string zipname)
        {
            LogUtils.Info($"get batch download info, zipname={zipname}, docid={dociInfo.docid}");
            try
            {
                string token = GetAuthToken();
                if (token == null) return null;

                var dicidUrl = $"{API_HOST}/api/efast/v1/file/batchdownload";
                //string contentType = "application/json";
                string authValue = "Bearer " + token;

                var files = new List<string>();
                var dirs = new List<string>();
                if (dociInfo.size == -1) dirs.Add(dociInfo.docid);
                else files.Add(dociInfo.docid);

                string requestBody = JsonConvert.SerializeObject(new
                {
                    name = zipname,
                    reqhost = "anyshare.cyg.com",
                    files = files,
                    dirs = dirs
                });
                var headers = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Content-Type", "application/json"),
                };

                string result = SendHttpPost(dicidUrl, authValue, requestBody, headers);
                if (result == null) return null;
                var downloadInfo = JsonConvert.DeserializeObject<AsFileDownloadInfo>(result);
                return downloadInfo;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                LogUtils.Error($"GetDocid Post error: {ex.Message}");
                return null;
            }
        }

    }
}
