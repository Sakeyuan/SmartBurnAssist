using CommonLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SmartBurnAssist
{
    /// <summary>
    /// 数据操作类
    /// </summary>
    public class DBAdapter
    {
        private static IDbAdapter _db => DBConnect.Db;

        private static long snowFlakeIdSeqnum = 0;

        /// <summary>
        /// 生成雪花ID
        /// </summary>
        /// <returns></returns>
        public static long GetSnowFlakeId()
        {
            var result = _db.GetSnowFlakeIdTime();
            if (result == null || result.Rows.Count == 0)
            {
                LogUtils.Error("GetSnowFlakeId query db error.");
                return 0;
            }

            DateTime time = (DateTime)result.Rows[0]["CurrentTime"];
            DateTime lastTime = (DateTime)result.Rows[0]["LastTime"];
            //if (!DateTime.TryParse(result.Rows[0]["CurrentTime"].ToString(), out time)) return 0;
            //if (!DateTime.TryParse(result.Rows[0]["LastTime"].ToString(), out lastTime)) return 0;
            var ts = time - lastTime;
            long seconds = (long)ts.TotalSeconds;
            if (seconds < 0)
            {
                // 发生了时间回退
                LogUtils.Error("GetSnowFlakeId time rollback error.");
                return 0;
            }
            DateTime originTime = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            ts = time.ToUniversalTime() - originTime;
            if (ts.TotalMilliseconds < 0) return 0;

            // 雪花ID：1(占位) + 41(毫秒时间戳) + 16(IP地址后2位) + 6(序号)
            // 每一毫秒可以用 64 个ID
            long hid = (long)ts.TotalMilliseconds;
            long mid = 1;
            string dbserver = DBConnect.GetConnectServer();
            if (dbserver != "")
            {
                dbserver = AppHelper.GetHostIPAdress(dbserver);
                var ipsec = dbserver.Split('.');
                if (ipsec.Length == 4)
                {
                    mid = ((AppHelper.ToInt32(ipsec[2]) & 0xFF) << 8) | (AppHelper.ToInt32(ipsec[3]) & 0xFF);
                }
            }
            long lowid = snowFlakeIdSeqnum;
            snowFlakeIdSeqnum = (snowFlakeIdSeqnum + 1) % 0x040;
            long id = ((hid & 0x1FFFFFFFFFFL) << 22) | ((mid & 0xFFFFL) << 6) | (lowid & 0x3FL);
            return id;
        }

        #region 载入数据接口函数
        public static DataTable LoadData(string sql)
        {
            return _db.Query(sql);
        }

        public static int LoadDataCount(string sql)
        {
            return _db.GetRecordCount(sql);
        }

        public static DataTable LoadData(string sql, string[] strPara, object[] iVal)
        {
            if (strPara == null || iVal == null) return null;
            if (strPara.Length != iVal.Length) return null;

            return _db.Query(sql, strPara, iVal);
        }

        #endregion


        #region 保存数据

        public static int SaveData(string sql)
        {
            return _db.ExecuteSql(sql);
        }

        public static int SaveData(string sql, DataTable dt)
        {
            DataTable dt1 = dt.GetChanges();
            if (dt1 == null || dt1.Rows.Count == 0) return 0;

            return _db.UpdateTable(dt1, sql);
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

            return _db.ExecuteSql(sql, strPara, iVal);
        }
        #endregion
    }

}
