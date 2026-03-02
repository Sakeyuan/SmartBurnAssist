using System;
using System.Configuration;
using System.Runtime.InteropServices;

namespace CommonLibrary
{
    public enum EN_DB_KIND
    {
        EN_DB_SQL,
        EN_DB_MYSQL,
        EN_DB_SQLLITE,
    }

    public class DBConnect
    {

        /// <summary>
        /// 获取连接字符串
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                return ConnString[dbs];
            }
        }

        /// <summary>
        /// 当前数据库（0 服务器上数据库，1 本机数据库）
        /// </summary>
        public static int dbs = 0;

        /// <summary>
        /// 连接字符串
        /// </summary>
        public static string[] ConnString = new string[2];

        /// <summary>
        /// 连接字符串
        /// </summary>
        /// <param name="kind">数据库类型</param>
        /// <param name="Serve"></param>
        /// <param name="Database"></param>
        /// <param name="UserId"></param>
        /// <param name="Password"></param>
        public static void SetConnString(EN_DB_KIND kind, string Serve, string Database, string UserId, string Password)
        {
            //string connEncrypt = ConfigurationManager.AppSettings["ConnEncrypt"];

            //for (int i = 0; i < 2; i++)
            //{
            //    string connName;
            //    if (i == 0)
            //        connName = "ConnString";
            //    else
            //        connName = "ConnStringC";

            //    Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            //    if (connEncrypt == "true")
            //        config.AppSettings.Settings[connName].Value = Security.Encrypt(ConnString[i]);
            //    else
            //        config.AppSettings.Settings[connName].Value = ConnString[i];

            //    config.Save();
            //}
            Data.InitDBHelper(kind);
            ConnString[0] = Data.MakeConnString(Serve, Database, UserId, Password);
        }

        public static string MakeConnString(string Serve, string Database, string UserId, string Password)
        {
            return Data.MakeConnString(Serve, Database, UserId, Password);
        }

        /// <summary>
        /// 测试连接
        /// </summary>
        /// <param name="connStr"></param>
        /// <returns></returns>
        public static bool Test(string connStr)
        {
            return Data.TestConnect(connStr);
        }
    }
}
