using CommonLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SmartBurnAssist
{
    enum EN_APP_MESSAGE
    {
        //用户自定义消息
        MSG_USER1 = 0x0401,

        CHECK_UPDATE_VERSION_ERROR,   // 检查版本更新错误信息
        CHECK_UPDATE_VERSION_RESULT,   // 版本更新检查结果

        SELECT_CODE_SERIAL,
        DOWNLOAD_PROGRESS,
        DOWNLOAD_FINISHED,
        LOCAL_PROGRAM_FINISHED,
        TEST_PROGRESS,
        TEST_FINISHED

    }

    enum EN_SHOWTEXT_TYPE
    {
        INFO = 0,
        WARN = 1,
        ERROR = 2,
        SUCCESS = 3     // 烧录成功
    }

    enum DownloadResult
    {
        CPLDEmpty_FPGAFULL = -2,
        CPLDFULL_FPGAEmpty = -3,
        CPLDFailed_FPGASuccess = -4,
        CPLDSuccess_FPGAFailed = -5,
        ALLDownloadFailed = -1
    }

    public enum FlashSize
    {
        [Description("4 Mbits")]
        Size4 = 4,

        [Description("8 Mbits")]
        Size8 = 8,

        [Description("16 Mbits")]
        Size16 = 16,

        [Description("32 Mbits")]
        Size32 = 32,

        [Description("64 Mbits")]
        Size64 = 64,

        [Description("128 Mbits")]
        Size128 = 128
    }

    public enum QueryType
    {
        Barcode = 0,

        ModelName = 1,

        Date = 2,

        OpUser = 3,

        FileName = 4,
    }

    /// <summary>
    /// 获取枚举的描述
    /// </summary>
    public static class EnumHelper
    {
        public static string GetEnumDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
            return attribute == null ? value.ToString() : attribute.Description;
        }
    }

    public class Data
    {
        public static bool UserAuthentication(string username, string password)
        {
            int result = DBAdapter.LoadDataCount($"select count(1) from User where Name = '{username}' and Password = '{password}'");
            return result == 1;
        }

        #region 用户数据
        public static User GetUser(string username)
        {
            var dt = DBAdapter.LoadData($"select * from User where Name = '{username}'");
            if (dt == null) return null;

            var user = TableToEntity<User>(dt);
            return user;
        }

        public static DataTable GetAllUsers()
        {
            var dt = DBAdapter.LoadData("select * from User");
            return dt;
        }

        public static int UpdateUser(User user)
        {
            var dt = ToDataTable(user);
            dt.AcceptChanges();
            dt.Rows[0][nameof(User.UpdateTime)] = DateTime.Now;

            int ret = DBAdapter.SaveData($"select * from User where Name = '{user.Name}'", dt);
            return ret;
        }

        public static int UpdateUser(DataTable dtUser)
        {
            foreach (DataRow dr in dtUser.Rows)
            {
                if (dr.RowState == DataRowState.Unchanged) continue;
                dr[nameof(User.UpdateTime)] = DateTime.Now;
                if (dr.RowState == DataRowState.Added)
                {
                    if (dr[nameof(User.CreateTime)] == DBNull.Value)
                    {
                        dr[nameof(User.CreateTime)] = DateTime.Now;
                    }
                }
            }
            int ret = DBAdapter.SaveData("select * from User where 1=0", dtUser);
            return ret;
        }

        public static int AddUser(User user)
        {
            var dt = ToDataTable(user);
            dt.Rows[0][nameof(User.CreateTime)] = DateTime.Now;
            dt.Rows[0][nameof(User.UpdateTime)] = DateTime.Now;

            int ret = DBAdapter.SaveData($"select * from User where 1=0", dt);
            return ret;
        }

        public static int AddUser(DataTable dtUser)
        {
            foreach (DataRow dr in dtUser.Rows)
            {
                if (dr.RowState == DataRowState.Unchanged) continue;
                dr[nameof(User.UpdateTime)] = DateTime.Now;
                if (dr.RowState == DataRowState.Added) dr[nameof(User.CreateTime)] = DateTime.Now;
            }
            int ret = DBAdapter.SaveData("select * from User where 1=0", dtUser);
            return ret;
        }
        #endregion

        #region 烧录 & 验证 & 下载数据
        public static DataTable GetProgramData(string tableName, string columnName, string value)
        {
            if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(columnName) || string.IsNullOrEmpty(value))
            {
                return new DataTable(); 
            }

            string sql = $"SELECT * FROM {tableName} WHERE {columnName} = @Value";
            string[] args = { "@Value" };
            object[] values = { value };
            return DBAdapter.LoadData(sql, args, values);
        }

        public static DataTable GetProgramDataByModelName(string tableName, string modelName)
        {
            if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(modelName))
            {
                return new DataTable();
            }

            string sql = $"SELECT * FROM {tableName} WHERE ModelName = @ModelName";
            string[] args = { "@ModelName" };
            object[] values = { modelName };
            return DBAdapter.LoadData(sql, args, values);
        }

        public static DataTable GetProgramDataByDate(string tableName, DateTime startTime, DateTime endTime)
        {
            if (string.IsNullOrEmpty(tableName))
            {
                return new DataTable();
            }

            string sql = $"SELECT * FROM {tableName} WHERE FinishTime BETWEEN @StartTime AND @EndTime";
            string[] args = { "@StartTime", "@EndTime" };
            object[] values = { startTime, endTime };
            return DBAdapter.LoadData(sql, args, values);
        }

        public static DataTable GetProgramDataByOpUser(string tableName, string opUser, DateTime startTime, DateTime endTime)
        {
            if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(opUser))
            {
                return new DataTable();
            }

            string sql = $"SELECT * FROM {tableName} WHERE OpUser = @OpUser AND FinishTime BETWEEN @StartTime AND @EndTime";
            string[] args = { "@OpUser", "@StartTime", "@EndTime" };
            object[] values = { opUser, startTime, endTime };
            return DBAdapter.LoadData(sql, args, values);
        }

        public static DataTable GetProgramDataByFileName(string tableName, string fileName)
        {
            if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(fileName))
            {
                return new DataTable();
            }

            string sql = $"SELECT * FROM {tableName} WHERE FileName LIKE @FileName";
            string[] args = { "@FileName" };
            object[] values = { $"%{fileName}%" };
            return DBAdapter.LoadData(sql, args, values);
        }

        public static DataTable GetProgramBurnDataByBarCode(string barCode)
            => GetProgramData("ProgramFlashLog", "BarCode", barCode);

        public static DataTable GetProgramBurnDataByCode(string code)
            => GetProgramData("ProgramFlashLog", "Code", code);

        public static DataTable GetProgramVerifyDataByBarCode(string barCode)
            => GetProgramData("ProgramVerifyLog", "BarCode", barCode);

        public static DataTable GetProgramVerifyDataByCode(string code)
            => GetProgramData("ProgramVerifyLog", "Code", code);

        public static DataTable GetProgramDownloadDataByBarCode(string barCode)
        => GetProgramData("DownloadLog", "BarCode", barCode);

        public static DataTable GetProgramDownloadDataByCode(string code)
            => GetProgramData("DownloadLog", "Code", code);

        public static DataTable GetProgramBurnDataByModelName(string modelName)
            => GetProgramDataByModelName("ProgramFlashLog", modelName);

        public static DataTable GetProgramVerifyDataByModelName(string modelName)
            => GetProgramDataByModelName("ProgramVerifyLog", modelName);

        public static DataTable GetProgramDownloadDataByModelName(string modelName)
            => GetProgramDataByModelName("DownloadLog", modelName);

        public static DataTable GetProgramBurnDataByDate(DateTime startTime, DateTime endTime)
            => GetProgramDataByDate("ProgramFlashLog", startTime, endTime);

        public static DataTable GetProgramVerifyDataByDate(DateTime startTime, DateTime endTime)
            => GetProgramDataByDate("ProgramVerifyLog", startTime, endTime);

        public static DataTable GetProgramDownloadDataByDate(DateTime startTime, DateTime endTime)
            => GetProgramDataByDate("DownloadLog", startTime, endTime);

        public static DataTable GetProgramBurnDataByOpUser(string opUser, DateTime startTime, DateTime endTime)
            => GetProgramDataByOpUser("ProgramFlashLog", opUser, startTime, endTime);

        public static DataTable GetProgramVerifyDataByOpUser(string opUser, DateTime startTime, DateTime endTime)
            => GetProgramDataByOpUser("ProgramVerifyLog", opUser, startTime, endTime);

        public static DataTable GetProgramDownloadDataByOpUser(string opUser, DateTime startTime, DateTime endTime)
            => GetProgramDataByOpUser("DownloadLog", opUser, startTime, endTime);

        public static DataTable GetProgramBurnDataByFileName(string fileName)
             => GetProgramDataByFileName("ProgramFlashLog", fileName);

        public static DataTable GetProgramVerifyDataByFileName(string fileName)
            => GetProgramDataByFileName("ProgramVerifyLog", fileName);

        public static DataTable GetProgramDownloadDataByFileName(string fileName)
            => GetProgramDataByFileName("DownloadLog", fileName);


        public static int AddDownloadLog(DownloadLog downloadLog)
        {
            //long id = DBData.GetSnowFlakeId();
            //if (id == 0)
            //{
            //    LogUtils.Error("GetSnowFlakeId error.");
            //    return -1;
            //}
            //downloadLog.Id = id;
            var dt = ToDataTable(downloadLog);
            int ret = DBAdapter.SaveData("select * from DownloadLog where 1=0", dt);
            return ret;
        }

        public static int AddProgramFlashLog(ProgramFlashLog programLog)
        {
            //long id = DBData.GetSnowFlakeId();
            //if (id == 0)
            //{
            //    LogUtils.Error("GetSnowFlakeId error.");
            //    return -1;
            //}
            //programLog.Id = id;
            var dt = ToDataTable(programLog);
            int ret = DBAdapter.SaveData("select * from ProgramFlashLog where 1=0", dt);
            return ret;
        }

        public static int AddProgramVerifyLog(ProgramVerifyLog verifyLog)
        {
            //long id = DBData.GetSnowFlakeId();
            //if (id == 0)
            //{
            //    LogUtils.Error("GetSnowFlakeId error.");
            //    return -1;
            //}
            //programLog.Id = id;
            var dt = ToDataTable(verifyLog);
            int ret = DBAdapter.SaveData("select * from ProgramVerifyLog where 1=0", dt);
            return ret;
        }
        #endregion


        #region 数据处理
        public static T TableToEntity<T>(DataTable table) where T : class, new()
        {
            if (table == null || table.Rows.Count == 0) return default(T);

            PropertyInfo[] oProps = typeof(T).GetProperties();
            DataRow dr = table.Rows[0];
            T entity = new T();
            foreach (var pi in oProps)
            {
                string tempName = pi.Name;
                if (table.Columns.Contains(tempName))
                {
                    if (!pi.CanWrite) continue;
                    object value;
                    if (dr.RowState == DataRowState.Deleted) value = dr[tempName, DataRowVersion.Original];
                    else value = dr[tempName];

                    if (value != DBNull.Value) pi.SetValue(entity, value);
                }
            }

            return entity;
        }

        public static DataTable ToDataTable<T>(T entity) where T : class, new()
        {
            DataTable dt = new DataTable();

            PropertyInfo[] oProps = typeof(T).GetProperties();
            foreach (var pi in oProps)
            {
                Type colType = pi.PropertyType;
                if (colType.IsGenericType && (colType.GetGenericTypeDefinition() == typeof(Nullable<>)))
                {
                    colType = colType.GenericTypeArguments[0];
                }
                dt.Columns.Add(new DataColumn(pi.Name, colType));
            }

            if (entity != null)
            {
                DataRow dr = dt.NewRow();
                foreach (var pi in oProps)
                {
                    if (!pi.CanRead) continue;
                    dr[pi.Name] = pi.GetValue(entity) ?? DBNull.Value;
                }
                dt.Rows.Add(dr);
            }
            return dt;
        }

        /// <summary>
        /// List转化DataTable
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public static DataTable ToDataTable<T>(List<T> entityList) where T : class, new()
        {
            DataTable dt = new DataTable();

            PropertyInfo[] oProps = typeof(T).GetProperties();
            foreach (var pi in oProps)
            {
                Type colType = pi.PropertyType;
                if (colType.IsGenericType && (colType.GetGenericTypeDefinition() == typeof(Nullable<>)))
                {
                    colType = colType.GenericTypeArguments[0];
                }
                dt.Columns.Add(new DataColumn(pi.Name, colType));
            }

            if (entityList != null)
            {
                foreach (T rec in entityList)
                {
                    DataRow dr = dt.NewRow();
                    foreach (var pi in oProps)
                    {
                        if (!pi.CanRead) continue;
                        dr[pi.Name] = pi.GetValue(rec) ?? DBNull.Value;
                    }
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        /// <summary>
        /// DataTable转化为List
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static List<T> TableToList<T>(DataTable dt) where T : class, new()
        {
            List<T> ts = new List<T>();

            if (dt != null)
            {
                PropertyInfo[] oProps = typeof(T).GetProperties();
                foreach (DataRow dr in dt.Rows)
                {
                    T t = new T();
                    foreach (var pi in oProps)
                    {
                        string tempName = pi.Name;
                        if (dt.Columns.Contains(tempName))
                        {
                            if (!pi.CanWrite) continue;
                            object value;
                            if (dr.RowState == DataRowState.Deleted) value = dr[tempName, DataRowVersion.Original];
                            else value = dr[tempName];

                            if (value != DBNull.Value) pi.SetValue(t, value);
                        }
                    }
                    ts.Add(t);
                }
            }
            return ts;
        }


        #endregion
    }
}
