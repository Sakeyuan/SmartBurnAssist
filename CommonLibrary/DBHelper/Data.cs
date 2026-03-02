using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
namespace CommonLibrary
{
    /// <summary>
    /// 数据操作类
    /// </summary>
    public class Data
    {
        //public static DBHelperSQL dbHelper = new DBHelperSQL();
        //public static DBHelperMySQL dbHelper = new DBHelperMySQL();
        public static EN_DB_KIND en_DB_KIND;
        public static Object dbHelper;

        #region 数据引擎选择
        public static void InitDBHelper(EN_DB_KIND en_DB_KINDx)
        {
            en_DB_KIND = en_DB_KINDx;

            if (en_DB_KIND == EN_DB_KIND.EN_DB_SQL) dbHelper = new DBHelperSQL();
            else if (en_DB_KIND == EN_DB_KIND.EN_DB_MYSQL) dbHelper = new DBHelperMySQL();
            else dbHelper = new DBHelperSqlLite();

        }

        public static string MakeConnString(string Serve, string Database, string UserId, string Password)
        {
            if (en_DB_KIND == EN_DB_KIND.EN_DB_SQL) return ((DBHelperSQL)dbHelper).MakeConnString(Serve, Database, UserId, Password);
            else if (en_DB_KIND == EN_DB_KIND.EN_DB_MYSQL) return ((DBHelperMySQL)dbHelper).MakeConnString(Serve, Database, UserId, Password);
            else return ((DBHelperSqlLite)dbHelper).MakeConnString(Serve, Database, UserId, Password);
        }

        public static bool TestConnect(string connStr)
        {
            if (en_DB_KIND == EN_DB_KIND.EN_DB_SQL) return ((DBHelperSQL)dbHelper).TestConnect(connStr);
            else if (en_DB_KIND == EN_DB_KIND.EN_DB_MYSQL) return ((DBHelperMySQL)dbHelper).TestConnect(connStr);
            else return ((DBHelperSqlLite)dbHelper).TestConnect(connStr);
        }
        #endregion

        #region 载入数据接口函数
        public static DataTable LoadData(string sql)
        {
            if (en_DB_KIND == EN_DB_KIND.EN_DB_SQL) return ((DBHelperSQL)dbHelper).Query(sql);
            else if (en_DB_KIND == EN_DB_KIND.EN_DB_MYSQL) return ((DBHelperMySQL)dbHelper).Query(sql);
            else return ((DBHelperSqlLite)dbHelper).Query(sql);
        }
        public static DataTable LoadData(string sql, string[] strPara, object[] iVal)
        {
            if (strPara == null || iVal == null) return null;
            if (strPara.Length != iVal.Length) return null;

            if (en_DB_KIND == EN_DB_KIND.EN_DB_SQL) return ((DBHelperSQL)dbHelper).Query(sql, ((DBHelperSQL)dbHelper).GetParameter(strPara, iVal));
            else if (en_DB_KIND == EN_DB_KIND.EN_DB_MYSQL) return ((DBHelperMySQL)dbHelper).Query(sql, ((DBHelperMySQL)dbHelper).GetParameter(strPara, iVal));
            else return ((DBHelperSqlLite)dbHelper).Query(sql, ((DBHelperSqlLite)dbHelper).GetParameter(strPara, iVal));
        }
     
        #endregion

        #region 保存数据

        public static int SaveData(string sql)
        {

            if (en_DB_KIND == EN_DB_KIND.EN_DB_SQL) return ((DBHelperSQL)dbHelper).ExecuteSql(sql);
            else if (en_DB_KIND == EN_DB_KIND.EN_DB_MYSQL) return ((DBHelperMySQL)dbHelper).ExecuteSql(sql);
            else return ((DBHelperSqlLite)dbHelper).ExecuteSql(sql);
        }
        public static int SaveData(string sql, DataTable dt)
        {
            DataTable dt1 = dt.GetChanges();
            if (dt1 == null || dt1.Rows.Count < 1) return 0;


            if (en_DB_KIND == EN_DB_KIND.EN_DB_SQL) return ((DBHelperSQL)dbHelper).UpdateTable(sql, dt1);
            else if (en_DB_KIND == EN_DB_KIND.EN_DB_MYSQL) return ((DBHelperMySQL)dbHelper).UpdateTable(sql, dt1);
            else return ((DBHelperSqlLite)dbHelper).UpdateTable(sql, dt1);
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="sql">sql语句</param>
        /// <param name="strPara">sql参数</param>
        /// <param name="iVal">参数信息</param>
        /// <returns></returns>
        public static int SaveData(string sql, string[] strPara, object[] iVal)
        {
            if (strPara == null || iVal == null) return -1;
            if (strPara.Length != iVal.Length) return -2;

            if (en_DB_KIND == EN_DB_KIND.EN_DB_SQL) return ((DBHelperSQL)dbHelper).ExecuteSql(sql, ((DBHelperSQL)dbHelper).GetParameter(strPara, iVal));
            else if (en_DB_KIND == EN_DB_KIND.EN_DB_MYSQL) return ((DBHelperMySQL)dbHelper).ExecuteSql(sql, ((DBHelperMySQL)dbHelper).GetParameter(strPara, iVal));
            else return ((DBHelperSqlLite)dbHelper).ExecuteSql(sql, ((DBHelperSqlLite)dbHelper).GetParameter(strPara, iVal));
        }
        #endregion

    }
}
