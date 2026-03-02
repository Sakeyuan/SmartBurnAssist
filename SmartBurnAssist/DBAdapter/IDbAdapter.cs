using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBurnAssist
{
    public interface IDbAdapter
    {
        string MakeConnString(string host, int port, string dbname, string dbuser, string password);
        bool TestConnect(string connString);

        /// <summary>
        /// 获取生成雪花ID的数据库服务器时间戳信息
        /// </summary>
        /// <returns>
        /// 返回的 DataTable columns 有 CurrentTime, LastTime
        /// </returns>
        DataTable GetSnowFlakeIdTime();
        int ExecuteSql(string sql);
        int ExecuteSql(string sql, int timeout);
        int ExecuteSql(string sql, string[] args, object[] values);
        DataTable Query(string sql);
        DataTable Query(string sql, int timeout);
        DataTable Query(string sql, string[] args, object[] values);

        int GetRecordCount(string sql);

        int UpdateTable(DataTable dataTable, string selectSql);
        int UpdateTable(DataTable[] listdt, string[] liststr);
    }
}
