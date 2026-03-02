using CommonLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBurnAssist
{
    public class DBConnect
    {
        private static IDbAdapter _db;

        /// <summary>
        /// 获取连接字符串
        /// </summary>
        public static string ConnectionString { get; set; }
        public static IDbAdapter Db => _db;

        public static void InitDB<T>() where T : class, IDbAdapter, new()
        {
            _db = new T();
        }

        public static string MakeConnString(string host, int port, string dbname, string username, string password)
        {
            return _db.MakeConnString(host, port, dbname, username, password);
        }

        public static string GetConnectServer()
        {
            if (String.IsNullOrEmpty(ConnectionString)) return "";
            foreach(var ss in ConnectionString.Split(';'))
            {
                var item = ss.Split('=');
                if (item.Length == 2 && item[0].Trim().ToLower() == "server")
                {
                    return item[1].Trim();
                }
            }

            return "";
        }

        /// <summary>
        /// 连接字符串
        /// </summary>
        /// <param name="host"></param>
        /// <param name="port"></param>
        /// <param name="dbname"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        public static void SetConnString(string host, int port, string dbname, string username, string password)
        {
            ConnectionString = _db.MakeConnString(host, port, dbname, username, password);
        }

        public static bool TestConnect(string connStr)
        {
            return _db.TestConnect(connStr);
        }

        public static bool TestConnect()
        {
            return _db.TestConnect(ConnectionString);
        }
    }

}
