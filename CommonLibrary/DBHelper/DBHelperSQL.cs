using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Data.Common;
using System.Collections.Generic;

namespace CommonLibrary
{
    /// <summary>
    /// sql数据访问类
    /// </summary>
    public class DBHelperSQL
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
            return String.Format("Server={0};Database={1};User Id={2};Password={3};", Serve, Database, UserId, Password);
        }

        /// <summary>
        /// 获取sql参数信息
        /// </summary>
        /// <param name="strPara"></param>
        /// <param name="iVal"></param>
        /// <returns></returns>
        public SqlParameter[] GetParameter(string [] strPara, object [] val)
        {
            if (strPara.Length != val.Length) return new SqlParameter[0];
            if (strPara.Length == 0) return new SqlParameter[0];

            SqlParameter[] sqlpara = new SqlParameter[strPara.Length];
            for (int i = 0; i < strPara.Length; i++)
            {
                sqlpara[i] = new SqlParameter(strPara[i], val[i]);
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
            using (SqlConnection connection = new SqlConnection(connStr))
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

        #region  执行简单SQL语句

        /// <summary>
        /// 执行SQL语句，返回影响的记录数
        /// </summary>
        /// <param name="SQLString">SQL语句</param>
        /// <returns>影响的记录数</returns>
        public int ExecuteSql(string SQLString)
        {
            int rt;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(SQLString, connection))
                {
                    try
                    {
                        connection.Open();
                        rt = cmd.ExecuteNonQuery();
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

        public int ExecuteSqlByTime(string SQLString, int Times)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                int rt;

                using (SqlCommand cmd = new SqlCommand(SQLString, connection))
                {
                    try
                    {
                        connection.Open();
                        cmd.CommandTimeout = Times;
                        rt = cmd.ExecuteNonQuery();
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
        public int ExecuteSqlTran(List<String> SQLStringList)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = connection;
                SqlTransaction tx = connection.BeginTransaction();
                cmd.Transaction = tx;
                try
                {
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
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                DataTable dt = new DataTable();
                try
                {
                    connection.Open();
                    SqlDataAdapter command = new SqlDataAdapter(SQLString, connection);
                    command.Fill(dt);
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
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                DataTable dt = new DataTable();
                try
                {
                    connection.Open();
                    SqlDataAdapter command = new SqlDataAdapter(SQLString, connection);
                    command.SelectCommand.CommandTimeout = Times;
                    command.Fill(dt);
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
        public int ExecuteSql(string SQLString, params SqlParameter[] cmdParms)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    try
                    {
                        PrepareCommand(cmd, connection, null, SQLString, cmdParms);
                        int rows = cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();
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
        public int ExecuteSqlTran(Hashtable SQLStringList)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction trans = connection.BeginTransaction())
                {
                    SqlCommand cmd = new SqlCommand();
                    try
                    {
                        foreach (DictionaryEntry myDE in SQLStringList)
                        {
                            string cmdText = myDE.Key.ToString();
                            SqlParameter[] cmdParms = (SqlParameter[])myDE.Value;
                            PrepareCommand(cmd, connection, trans, cmdText, cmdParms);
                            int val = cmd.ExecuteNonQuery();
                            cmd.Parameters.Clear();
                        }
                        trans.Commit();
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
        public DataTable Query(string SQLString, params SqlParameter[] cmdParms)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand();
                PrepareCommand(cmd, connection, null, SQLString, cmdParms);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    try
                    {
                        da.Fill(dt);
                        cmd.Parameters.Clear();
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


        private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, string cmdText, SqlParameter[] cmdParms)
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
                foreach (SqlParameter parameter in cmdParms)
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

        #region 存储过程操作

        /// <summary>
        /// 执行存储过程，返回DataTable
        /// </summary>
        /// <param name="storedProcName">存储过程名</param>
        /// <param name="parameters">存储过程参数</param>
        /// <returns>DataTable</returns>
        public DataTable OpenProcedure(string storedProcName, IDataParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                DataTable dt = new DataTable();
                connection.Open();
                SqlDataAdapter sqlDA = new SqlDataAdapter();
                sqlDA.SelectCommand = BuildQueryCommand(connection, storedProcName, parameters);
                sqlDA.Fill(dt);
                connection.Close();
                return dt;
            }
        }
        public DataTable OpenProcedure(string storedProcName, IDataParameter[] parameters, int Times)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                DataTable dt = new DataTable();
                connection.Open();
                SqlDataAdapter sqlDA = new SqlDataAdapter();
                sqlDA.SelectCommand = BuildQueryCommand(connection, storedProcName, parameters);
                sqlDA.SelectCommand.CommandTimeout = Times;
                sqlDA.Fill(dt);
                connection.Close();
                return dt;
            }
        }


        /// <summary>
        /// 构建 SqlCommand 对象(用来返回一个结果集，而不是一个整数值)
        /// </summary>
        /// <param name="connection">数据库连接</param>
        /// <param name="storedProcName">存储过程名</param>
        /// <param name="parameters">存储过程参数</param>
        /// <returns>SqlCommand</returns>
        private static SqlCommand BuildQueryCommand(SqlConnection connection, string storedProcName, IDataParameter[] parameters)
        {
            SqlCommand command = new SqlCommand(storedProcName, connection);
            command.CommandType = CommandType.StoredProcedure;
            foreach (SqlParameter parameter in parameters)
            {
                if (parameter != null)
                {
                    // 检查未分配值的输出参数,将其分配以DBNull.Value.
                    if ((parameter.Direction == ParameterDirection.InputOutput || parameter.Direction == ParameterDirection.Input) &&
                        (parameter.Value == null))
                    {
                        parameter.Value = DBNull.Value;
                    }
                    command.Parameters.Add(parameter);
                }
            }

            return command;
        }

        /// <summary>
        /// 执行存储过程		
        /// </summary>
        /// <param name="storedProcName">存储过程名</param>
        /// <param name="parameters">存储过程参数</param>
        /// <returns></returns>
        public int RunProcedure(string storedProcName, IDataParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                int result, rowsAffected;
                connection.Open();
                SqlCommand command = BuildIntCommand(connection, storedProcName, parameters);
                rowsAffected = command.ExecuteNonQuery();
                result = (int)command.Parameters["ReturnValue"].Value;
                connection.Close();

                return result;
            }
        }

        /// <summary>
        /// 创建 SqlCommand 对象实例(用来返回一个整数值)	
        /// </summary>
        /// <param name="storedProcName">存储过程名</param>
        /// <param name="parameters">存储过程参数</param>
        /// <returns>SqlCommand 对象实例</returns>
        private static SqlCommand BuildIntCommand(SqlConnection connection, string storedProcName, IDataParameter[] parameters)
        {
            SqlCommand command = BuildQueryCommand(connection, storedProcName, parameters);
            command.Parameters.Add(new SqlParameter("ReturnValue",
                SqlDbType.Int, 4, ParameterDirection.ReturnValue,
                false, 0, 0, string.Empty, DataRowVersion.Default, null));
            return command;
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
            using (SqlConnection connection = new SqlConnection(connectionString))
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
                    SqlDataAdapter command = new SqlDataAdapter(str, connection);
                    SqlCommandBuilder sqlCmdBuilder = new SqlCommandBuilder(command);
                    rt = command.Update(dataTable);
                }
                catch (SqlException)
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
        /// <param name="listdt">用来更新的数据源表</param>
        /// <param name="liststr">数据表名或select语句</param>
        /// <returns>（0 成功,-1 更新失败）</returns>
        public int UpdateTable(DataTable[] listdt, string[] liststr)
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

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction ts = connection.BeginTransaction())
                {
                    int rt;
                    try
                    {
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

                            SqlDataAdapter command = new SqlDataAdapter(str, connection);
                            SqlCommandBuilder sqlCmdBuilder = new SqlCommandBuilder(command);

                            command.SelectCommand = new SqlCommand(str, connection, ts);
                            command.InsertCommand = new SqlCommand(" ", connection, ts);
                            command.UpdateCommand = new SqlCommand(" ", connection, ts);
                            command.DeleteCommand = new SqlCommand(" ", connection, ts);
                            command.InsertCommand = sqlCmdBuilder.GetInsertCommand();
                            command.UpdateCommand = sqlCmdBuilder.GetUpdateCommand();
                            command.DeleteCommand = sqlCmdBuilder.GetDeleteCommand(); 

                            rt = command.Update(listdt[i]);
                        }
                        ts.Commit();
                        rt = 0;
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

        #region 插入文件包进数据库
        /// <summary>
        /// 向数据库里插入图像格式的字段(和上面情况类似的另一种实例)
        /// </summary>
        /// <param name="strSQL">SQL语句</param>
        /// <param name="fs">图像字节,数据库的字段类型为image的情况</param>
        /// <returns>影响的记录数</returns>
        public int ExecuteSqlInsertImg(string strSQL, byte[] fs, params SqlParameter[] list)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(strSQL, connection);
                System.Data.SqlClient.SqlParameter myParameter = new System.Data.SqlClient.SqlParameter("@fs", SqlDbType.Image);
                myParameter.Value = fs;
                cmd.Parameters.Add(myParameter);
                foreach (SqlParameter par in list)
                {
                    cmd.Parameters.Add(par);
                }
                try
                {
                    connection.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows;
                }
                catch (System.Data.SqlClient.SqlException e)
                {
                    throw e;
                }
                finally
                {
                    cmd.Dispose();
                    connection.Close();
                }
            }
        }
        #endregion
    }
}
