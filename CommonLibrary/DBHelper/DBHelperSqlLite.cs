using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SQLite;

namespace CommonLibrary
{
    /// <summary>
    /// 数据访问抽象基础类
    /// </summary>
    public class DBHelperSqlLite
    {

        //数据库连接字符串(*.config来配置)		
        public string connectionString
        {
            get
            {
                return DBConnect.ConnectionString;
            }
        }


        /// <summary>
        /// 生成连接
        /// </summary>
        /// <param name="Serve"></param>
        /// <param name="Database"></param>
        /// <param name="UserId"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        public string MakeConnString(string Serve, string Database, string UserId, string Password)
        {
            return String.Format(@"Data Source={0}", Database);
        }

        /// <summary>
        /// 获取sql参数信息
        /// </summary>
        /// <param name="strPara"></param>
        /// <param name="iVal"></param>
        /// <returns></returns>
        public SQLiteParameter[] GetParameter(string[] strPara, object[] val)
        {
            if (strPara.Length != val.Length) return new SQLiteParameter[0];
            if (strPara.Length == 0) return new SQLiteParameter[0];

            SQLiteParameter[] sqlpara = new SQLiteParameter[strPara.Length];
            for (int i = 0; i < strPara.Length; i++)
            {
                sqlpara[i] = new SQLiteParameter(strPara[i], val[i]);
            }

            return sqlpara;

        }
        /// <summary>
        /// 获取sql函数信息
        /// </summary>
        /// <param name="strPara"></param>
        /// <param name="iVal"></param>
        /// <returns></returns>
        public string GetFunc(string str)
        {
            return str;
        }
        /// <summary>
        /// 测试连接
        /// </summary>
        /// <param name="connStr"></param>
        /// <returns></returns>
        public bool TestConnect(string connStr)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connStr))
            {
                try
                {
                    connection.Open();
                    connection.Close();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }


        #region SQLite事务封装，提高操作效率
        public static void SqlBegin(SQLiteConnection connection)
        {
            SQLiteCommand sqlComm = new SQLiteCommand("begin", connection);
            sqlComm.ExecuteNonQuery();
        }

        public static void SqlEnd(SQLiteConnection connection)
        {
            SQLiteCommand sqlComm = new SQLiteCommand("end", connection);
            sqlComm.ExecuteNonQuery();
        }
        #endregion

        #region  执行简单SQL语句


        /// <summary>
        /// 执行SQL语句，返回影响的记录数
        /// </summary>
        /// <param name="SQLString">SQL语句</param>
        /// <returns>影响的记录数</returns>
        public int ExecuteSql(string SQLString)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                using (SQLiteCommand cmd = new SQLiteCommand(SQLString, connection))
                {
                    int rt;

                    try
                    {
                        connection.Open();


                        SqlBegin(connection);

                        rt = cmd.ExecuteNonQuery();

                        SqlEnd(connection);
                    }
                    catch
                    {
                        rt = -1;
                    }
                    finally
                    {
                        cmd.Dispose();
                        connection.Close();
                    }

                    return rt;
                }
            }
        }
        public int ExecuteSql(string SQLString, int Times)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                using (SQLiteCommand cmd = new SQLiteCommand(SQLString, connection))
                {
                    int rt;

                    try
                    {
                        connection.Open();
                        cmd.CommandTimeout = Times;

                        SqlBegin(connection);
                        rt = cmd.ExecuteNonQuery();
                        SqlEnd(connection);
                    }
                    catch
                    {
                        rt = 0;
                    }
                    finally
                    {
                        cmd.Dispose();
                        connection.Close();
                    }

                    return rt;
                }
            }
        }

        /// <summary>
        /// 执行多条SQL语句，实现数据库事务。
        /// </summary>
        /// <param name="SQLStringList">多条SQL语句</param>		
        public int ExecuteSql(List<String> SQLStringList)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                SQLiteCommand cmd = new SQLiteCommand();
                cmd.Connection = connection;
                SQLiteTransaction tx = connection.BeginTransaction();
                cmd.Transaction = tx;

                try
                {
                    SqlBegin(connection);
                    int count = 0;
                    for (int n = 0; n < SQLStringList.Count; n++)
                    {
                        string strsql = SQLStringList[n];
                        if (strsql.Trim().Length > 1)
                        {
                            cmd.CommandText = strsql;
                            count += cmd.ExecuteNonQuery();
                        }
                    }
                    SqlEnd(connection);
                    tx.Commit();
                    return count;
                }
                catch
                {
                    tx.Rollback();
                    return 0;
                }
                finally
                {
                    cmd.Dispose();
                    connection.Close();
                }
            }
        }

        /// <summary>
        /// 执行查询语句，返回DataTable
        /// </summary>
        /// <param name="SQLString">查询语句</param>
        /// <returns>DataTable</returns>
        public DataTable Query(string SQLString)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                DataTable dt = new DataTable();

                try
                {
                    connection.Open();
                    SqlBegin(connection);
                    SQLiteDataAdapter command = new SQLiteDataAdapter(SQLString, connection);
                    command.Fill(dt);
                    SqlEnd(connection);
                }
                catch
                {
                    dt = null;
                }
                finally
                {
                    connection.Close();
                }

                return dt;
            }
        }
        public DataTable Query(string SQLString, int Times)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                DataTable dt = new DataTable();

                try
                {
                    connection.Open();
                    SqlBegin(connection);
                    SQLiteDataAdapter command = new SQLiteDataAdapter(SQLString, connection);
                    command.SelectCommand.CommandTimeout = Times;
                    command.Fill(dt);
                    SqlEnd(connection);
                }
                catch
                {
                    dt = null;
                }
                finally
                {
                    connection.Close();
                }

                return dt;
            }
        }

        #endregion

        #region 执行带参数的SQL语句

        /// <summary>
        /// 执行SQL语句，返回影响的记录数
        /// </summary>
        /// <param name="SQLString">SQL语句</param>
        /// <returns>影响的记录数</returns>
        public int ExecuteSql(string SQLString, params SQLiteParameter[] cmdParms)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                using (SQLiteCommand cmd = new SQLiteCommand())
                {
                    try
                    {
                        connection.Open();
                        SqlBegin(connection);
                        PrepareCommand(cmd, connection, null, SQLString, cmdParms);
                        int rows = cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();
                        SqlEnd(connection);
                        return rows;
                    }
                    catch
                    {
                        return 0;
                    }
                    finally
                    {
                        cmd.Dispose();
                        connection.Close();
                    }
                }
            }
        }

        /// <summary>
        /// 执行多条SQL语句，实现数据库事务。
        /// </summary>
        /// <param name="SQLStringList">SQL语句的哈希表（key为sql语句，value是该语句的SqlParameter[]）</param>
        /// <returns>执行结果（0 成功，-1 失败）</returns>
        public int ExecuteSql(Hashtable SQLStringList)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteTransaction trans = connection.BeginTransaction())
                {
                    SQLiteCommand cmd = new SQLiteCommand();
                    try
                    {
                        SqlBegin(connection);
                        foreach (DictionaryEntry myDE in SQLStringList)
                        {
                            string cmdText = myDE.Key.ToString();
                            SQLiteParameter[] cmdParms = (SQLiteParameter[])myDE.Value;
                            PrepareCommand(cmd, connection, trans, cmdText, cmdParms);
                            int val = cmd.ExecuteNonQuery();
                            cmd.Parameters.Clear();
                        }
                        
                        trans.Commit();
                        SqlEnd(connection);
                        return 0;
                    }
                    catch
                    {
                        trans.Rollback();
                        return -1;
                    }
                    finally
                    {
                        cmd.Dispose();
                        connection.Close();
                    }
                }
            }
        }

        /// <summary>
        /// 执行查询语句，返回DataTable
        /// </summary>
        /// <param name="SQLString">查询语句</param>
        /// <returns>DataTable</returns>
        public DataTable Query(string SQLString, params SQLiteParameter[] cmdParms)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                SQLiteCommand cmd = new SQLiteCommand();
                PrepareCommand(cmd, connection, null, SQLString, cmdParms);
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    try
                    {
                        SqlBegin(connection);
                        da.Fill(dt);
                        cmd.Parameters.Clear();
                        SqlEnd(connection);
                    }
                    catch
                    {
                        dt = null;
                    }
                    finally
                    {
                        cmd.Dispose();
                        connection.Close();
                    }
                    return dt;
                }
            }
        }


        private void PrepareCommand(SQLiteCommand cmd, SQLiteConnection conn, SQLiteTransaction trans, string cmdText, SQLiteParameter[] cmdParms)
        {
            if (conn.State != ConnectionState.Open)
            {
                try
                {
                    conn.Open();
                }
                catch
                {
                    return;
                }
            }
            cmd.Connection = conn;
            cmd.CommandText = cmdText;
            if (trans != null)
                cmd.Transaction = trans;
            cmd.CommandType = CommandType.Text;//cmdType;
            if (cmdParms != null)
            {
                foreach (SQLiteParameter parameter in cmdParms)
                {
                    if ((parameter.Direction == ParameterDirection.InputOutput || parameter.Direction == ParameterDirection.Input) &&
                        (parameter.Value == null))
                    {
                        parameter.Value = DBNull.Value;
                    }
                    cmd.Parameters.Add(parameter);
                }
            }
        }

        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据表
        /// </summary>
        /// <param name="tableName">数据表名或select语句</param>
        /// <param name="dataTable">用来更新的数据源表</param>
        /// <returns>成功更新的行数（-1 表示更新失败）</returns>
        public int UpdateTable(string selectStr, DataTable dataTable)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                int rt;
                string str;

                if (selectStr.Length > 6 && selectStr.Trim().Substring(0, 6).ToLower() == "select" && selectStr.Contains("from"))
                {
                    str = selectStr;
                }
                else
                {
                    str = "select * from " + selectStr;
                }

                try
                {

                    connection.Open();

                    SqlBegin(connection);

                    SQLiteDataAdapter command = new SQLiteDataAdapter(str, connection);
                    SQLiteCommandBuilder sqlCmdBuilder = new SQLiteCommandBuilder(command);
                    rt = command.Update(dataTable);

                    SqlEnd(connection);

                }
                catch (SQLiteException)
                {
                    rt = -1;
                }
                catch
                {
                    rt = -2;
                }
                finally
                {
                    connection.Close();
                }

                return rt;
            }
        }

        /// <summary>
        /// 事务更新数据表
        /// </summary>
        /// <param name="liststr">数据表名或select语句</param>
        /// <param name="listdt">用来更新的数据源表</param>
        /// <returns>（0 成功,-1 更新失败）</returns>
        public int UpdateTable(string[] liststr, DataTable[] listdt)
        {
            //验证
            if (listdt.Length == 0 || liststr.Length == 0)
            {
                return -1;
            }
            if (liststr.Length != listdt.Length)
            {
                return -1;
            }

            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteTransaction ts = connection.BeginTransaction())
                {
                    int rt;
                    try
                    {
                        SqlBegin(connection);
                        for (int i = 0; i < listdt.Length; i++)
                        {
                            string str;

                            if (liststr[i].Length > 6 && liststr[i].Trim().Substring(0, 6).ToLower() == "select" && liststr[i].Contains("from"))
                            {
                                str = liststr[i];
                            }
                            else
                            {
                                str = "select * from " + liststr[i];
                            }

                            SQLiteDataAdapter command = new SQLiteDataAdapter(str, connection);
                            SQLiteCommandBuilder sqlCmdBuilder = new SQLiteCommandBuilder(command);

                            command.SelectCommand = new SQLiteCommand(str, connection, ts);
                            command.InsertCommand = new SQLiteCommand(" ", connection, ts);
                            command.UpdateCommand = new SQLiteCommand(" ", connection, ts);
                            command.DeleteCommand = new SQLiteCommand(" ", connection, ts);
                            command.InsertCommand = sqlCmdBuilder.GetInsertCommand();
                            command.UpdateCommand = sqlCmdBuilder.GetUpdateCommand();
                            command.DeleteCommand = sqlCmdBuilder.GetDeleteCommand();

                            rt = command.Update(listdt[i]);
                        }
                        ts.Commit();
                        rt = 0;
                        SqlEnd(connection);
                    }
                    catch
                    {
                        ts.Rollback();
                        rt = -1;
                    }
                    finally
                    {
                        connection.Close();
                    }
                    return rt;
                }
            }
        }

        #endregion
    }
}
