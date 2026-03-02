using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Net;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Reflection;

using System.Linq;
using System.Xml.Linq;
using System.Xml;
using Newtonsoft.Json;
using System.Xml.Serialization;
using System.Collections;
using System.Text.RegularExpressions;

namespace CommonLibrary
{
    public class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding { get { return Encoding.UTF8; } }
        public Utf8StringWriter(StringBuilder sb)
            : base(sb)
        {

        }
    }

    public class AppHelper
    {

        #region 对MessageBox进行简单封装
        public static DialogResult MsgOK(String msg)
        {
            Cursor.Current = Cursors.Default;
            return MessageBox.Show(msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static DialogResult MsgWarn(String msg)
        {
            Cursor.Current = Cursors.Default;
            return MessageBox.Show(msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        public static DialogResult MsgErr(String msg)
        {
            Cursor.Current = Cursors.Default;
            return MessageBox.Show(msg, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static DialogResult MsgAsk(String msg)
        {
            Cursor.Current = Cursors.Default;
            return MessageBox.Show(msg, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        }

        public static DialogResult MsgAskYes(String msg)
        {
            Cursor.Current = Cursors.Default;
            return MessageBox.Show(msg, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult MsgAskWarn(String msg)
        {
            Cursor.Current = Cursors.Default;
            return MessageBox.Show(msg, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        }

        public static DialogResult MsgSave(String msg)
        {
            Cursor.Current = Cursors.Default;
            return MessageBox.Show(msg, "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        }

        #endregion


        #region 类型转换，转换失败返回默认值

        public static byte ToByte(object obj)
        {
            if (obj == DBNull.Value || obj == null) return 0;
            try
            {
                return Convert.ToByte(obj);
            }
            catch
            {
                return 0;
            }
        }
        public static byte ToByte(object obj, byte value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToByte(obj);
            }
            catch
            {
                return value;
            }
        }

        public static short ToInt16(object obj)
        {
            if (obj == DBNull.Value || obj == null) return 0;
            try
            {
                return Convert.ToInt16(obj);
            }
            catch
            {
                return 0;
            }
        }
        public static short ToInt16(object obj, short value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToInt16(obj);
            }
            catch
            {
                return value;
            }
        }

        public static int ToInt32(object obj)
        {
            if (obj == DBNull.Value || obj == null) return 0;
            try
            {
                return Convert.ToInt32(obj);
            }
            catch
            {
                return 0;
            }
        }
        public static int ToInt32(object obj, int value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToInt32(obj);
            }
            catch
            {
                return value;
            }
        }

        public static long ToInt64(object obj)
        {
            if (obj == DBNull.Value || obj == null) return 0;
            try
            {
                return Convert.ToInt64(obj);
            }
            catch
            {
                return 0;
            }
        }
        public static long ToInt64(object obj, long value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToInt64(obj);
            }
            catch
            {
                return value;
            }
        }

        public static sbyte ToSByte(object obj)
        {
            if (obj == DBNull.Value || obj == null) return 0;
            try
            {
                return Convert.ToSByte(obj);
            }
            catch
            {
                return 0;
            }
        }
        public static sbyte ToSByte(object obj, sbyte value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToSByte(obj);
            }
            catch
            {
                return value;
            }
        }

        public static ushort ToUInt16(object obj)
        {
            if (obj == DBNull.Value || obj == null) return 0;
            try
            {
                return Convert.ToUInt16(obj);
            }
            catch
            {
                return 0;
            }
        }
        public static ushort ToUInt16(object obj, ushort value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToUInt16(obj);
            }
            catch
            {
                return value;
            }
        }

        public static uint ToUInt32(object obj)
        {
            if (obj == DBNull.Value || obj == null) return 0;
            try
            {
                return Convert.ToUInt32(obj);
            }
            catch
            {
                return 0;
            }
        }
        public static uint ToUInt32(object obj, uint value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToUInt32(obj);
            }
            catch
            {
                return value;
            }
        }

        public static ulong ToUInt64(object obj)
        {
            if (obj == DBNull.Value || obj == null) return 0;
            try
            {
                return Convert.ToUInt64(obj);
            }
            catch
            {
                return 0;
            }
        }
        public static ulong ToUInt64(object obj, ulong value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToUInt64(obj);
            }
            catch
            {
                return value;
            }
        }

        public static float ToFloat(object obj)
        {
            if (obj == DBNull.Value || obj == null) return 0.0f;
            try
            {
                return Convert.ToSingle(obj);
            }
            catch
            {
                return 0.0f;
            }
        }
        public static float ToFloat(object obj, float value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToSingle(obj);
            }
            catch
            {
                return value;
            }
        }
        public static float ToFloat(object obj, out bool bAck)
        {
            bAck = false;
            if (obj == DBNull.Value || obj == null) return 0.0f;
            try
            {
                bAck = true;
                return Convert.ToSingle(obj);
            }
            catch
            {
                bAck = false;
                return 0.0f;
            }
        }
        public static float ToFloat(object obj, float value, float limit1, float limit2)
        {
            if (obj == DBNull.Value || obj == null) return value;

            float f;
            try
            {
                f = Convert.ToSingle(obj);
                if (f < limit1 || f > limit2) f = value;
            }
            catch
            {
                f = value;
            }

            return f;
        }

        public static double ToDouble(object obj)
        {
            if (obj == DBNull.Value || obj == null) return 0.0d;
            try
            {
                return Convert.ToDouble(obj);
            }
            catch
            {
                return 0.0d;
            }
        }
        public static double ToDouble(object obj, double value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToDouble(obj);
            }
            catch
            {
                return value;
            }
        }
        public static double ToDouble(object obj, double value, double limit1, double limit2)
        {
            if (obj == DBNull.Value || obj == null) return value;

            double d;
            try
            {
                d = Convert.ToDouble(obj);
                if (d < limit1 || d > limit2) d = value;
            }
            catch
            {
                d = value;
            }

            return d;
        }

        public static string ToString(object obj)
        {
            if (obj == DBNull.Value || obj == null) return "";
            try
            {
                return Convert.ToString(obj);
            }
            catch
            {
                return "";
            }
        }
        public static string ToString(object obj, string value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToString(obj);
            }
            catch
            {
                return value;
            }
        }

        public static bool ToBool(object obj)
        {
            if (obj == DBNull.Value || obj == null) return false;
            try
            {
                return Convert.ToBoolean(obj);
            }
            catch
            {
                return false;
            }
        }
        public static bool ToBool(object obj, bool value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToBoolean(obj);
            }
            catch
            {
                return value;
            }
        }

        public static DateTime ToDateTime(object obj)
        {
            if (obj == DBNull.Value || obj == null) return DateTime.Now;
            try
            {
                return Convert.ToDateTime(obj);
            }
            catch
            {
                return DateTime.Now;
            }
        }
        public static DateTime ToDateTime(object obj, DateTime value)
        {
            if (obj == DBNull.Value || obj == null) return value;
            try
            {
                return Convert.ToDateTime(obj);
            }
            catch
            {
                return value;
            }
        }

        #endregion


        #region 控件绑定数据、设置只读

        /// <summary>
        /// 组合框列表绑定数据源
        /// </summary>
        /// <param name="cb"></param>
        /// <param name="t"></param>
        public static void SetComboboxBind(object obj, DataTable dt, string show, string value)
        {
            if (obj is ComboBox)
            {
                ComboBox cb = (ComboBox)obj;
                cb.DataBindings.Clear();
                cb.DataSource = dt;
                cb.DisplayMember = show;
                cb.ValueMember = value;
            }
            else if (obj is DataGridViewComboBoxColumn)
            {
                DataGridViewComboBoxColumn cb = (DataGridViewComboBoxColumn)obj;
                cb.DataSource = dt;
                cb.DisplayMember = show;
                cb.ValueMember = value;
            }
        }
        public static void SetComboboxBind(object obj, DataTable dt)
        {
            SetComboboxBind(obj, dt, "Name", "Code");
        }

        /// <summary>
        /// 控件绑定数据项（根据控件名）
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="panel"></param>
        public static void SetBindModel(Object obj, Control contorl)
        {
            System.Reflection.PropertyInfo[] properties = obj.GetType().GetProperties();

            foreach (Control c in contorl.Controls)
            {
                if (c.HasChildren)
                {
                    SetBindModel(obj, c);
                }
                else
                {
                    string cTag = AppHelper.ToString(c.Tag);
                    if (cTag == "") continue;

                    for (int i = 0; i < properties.Length; i++)
                    {
                        if (cTag == properties[i].Name)
                        {
                            c.DataBindings.Clear();
                            if (c is TextBox)
                            {
                                if (((TextBox)c).ReadOnly)   // 只读模式，有线程间更新需求
                                {
                                    ((TextBox)c).DataBindings.Add(AsyncBindingHelper.GetBinding((TextBox)c, "Text", (System.ComponentModel.INotifyPropertyChanged)obj, cTag));
                                }
                                else
                                {
                                    ((TextBox)c).DataBindings.Add("Text", obj, cTag);
                                }

                            }
                            else if (c is ComboBox)
                            {
                                ((ComboBox)c).DataBindings.Add("SelectedValue", obj, cTag);
                            }
                            else if (c is CheckBox)
                            {
                                ((CheckBox)c).DataBindings.Add("Checked", obj, cTag, true, DataSourceUpdateMode.OnValidation);
                            }
                            else if (c is Label)
                            {
                                ((Label)c).DataBindings.Add("Text", obj, cTag);
                            }
                            else if (c is DateTimePicker)
                            {
                                ((DateTimePicker)c).DataBindings.Add("Value", obj, cTag, true, DataSourceUpdateMode.OnValidation);
                            }
                            else if (c is CheckedListBox)
                            {
                                ((CheckedListBox)c).DataBindings.Add("SelectedValue", obj, cTag);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 控件绑定数据项（根据控件名）
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="panel"></param>
        public static void SetBind(DataTable dt, Control panel)
        {
            foreach (Control c in panel.Controls)
            {
                if (c.HasChildren)
                {
                    SetBind(dt, c);
                }
                else
                {
                    string cTag = AppHelper.ToString(c.Tag);
                    if (cTag == String.Empty) continue;

                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string cname = dt.Columns[i].ColumnName;
                        if (cTag == cname)
                        {
                            c.DataBindings.Clear();
                            if (c is TextBox)
                            {
                                ((TextBox)c).DataBindings.Add("Text", dt, cname);
                            }
                            else if (c is ComboBox)
                            {
                                ((ComboBox)c).DataBindings.Add("SelectedValue", dt, cname);
                            }
                            else if (c is CheckBox)
                            {
                                ((CheckBox)c).DataBindings.Add("Checked", dt, cname, true, DataSourceUpdateMode.OnValidation);
                            }
                            else if (c is Label)
                            {
                                ((Label)c).DataBindings.Add("Text", dt, cname);
                            }
                            else if (c is DateTimePicker)
                            {
                                ((DateTimePicker)c).DataBindings.Add("Value", dt, cname, true, DataSourceUpdateMode.OnValidation);
                            }
                            else if (c is CheckedListBox)
                            {
                                ((CheckedListBox)c).DataBindings.Add("SelectedValue", dt, cname);
                            }
                            else if (c is RichTextBox)
                            {
                                ((RichTextBox)c).DataBindings.Add("Text", dt, cname);
                            } 
                            else if (c is ProgressBar)
                            {
                                ((ProgressBar)c).DataBindings.Add("Value", dt, cname);
                            }
                            break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 控件绑定数据项（根据控件名）
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="control"></param>
        public static void SetBind(BindingSource bindingSource, Control control)
        {
            foreach (Control c in control.Controls)
            {
                if (c.HasChildren)
                {
                    SetBind(bindingSource, c);
                }
                else
                {
                    string cTag = AppHelper.ToString(c.Tag);
                    if (cTag == String.Empty) continue;

                    if (bindingSource.DataSource is DataTable)
                    {
                        var dt = bindingSource.DataSource as DataTable;
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            string cname = dt.Columns[i].ColumnName;
                            if (cTag == cname)
                            {
                                SetControlBind(c, bindingSource, cname);
                                break;
                            }
                        }
                    } 
                    else if (bindingSource.DataSource is IList) 
                    {
                        var list = bindingSource.DataSource as IList;
                        IQueryable queryable = list.AsQueryable();
                        Type type = queryable.ElementType;
                        var properties = type.GetProperties();
                        for (int i = 0; i < properties.Length; i++)
                        {
                            if (cTag == properties[i].Name)
                            {
                                SetControlBind(c, bindingSource, cTag);
                                break;
                            }
                        }
                    }
                    else
                    {
                        Type type = bindingSource.DataSource.GetType();
                        var properties = type.GetProperties();
                        for (int i = 0; i < properties.Length; i++)
                        {
                            if (cTag == properties[i].Name)
                            {
                                SetControlBind(c, bindingSource, cTag);
                                break;
                            }
                        }
                    } 
                }
            }
        }

        private static void SetControlBind(Control c, object data, string member)
        {
            c.DataBindings.Clear();
            if (c is TextBox)
            {
                c.DataBindings.Add("Text", data, member);
            }
            else if (c is ComboBox)
            {
                c.DataBindings.Add("SelectedValue", data, member);
            }
            else if (c is CheckBox)
            {
                ((CheckBox)c).DataBindings.Add("Checked", data, member, true, DataSourceUpdateMode.OnValidation);
            }
            else if (c is Label)
            {
                c.DataBindings.Add("Text", data, member);
            }
            else if (c is DateTimePicker)
            {
                c.DataBindings.Add("Value", data, member, true, DataSourceUpdateMode.OnValidation);
            }
            else if (c is CheckedListBox)
            {
                c.DataBindings.Add("SelectedValue", data, member);
            }
            else if (c is RichTextBox)
            {
                c.DataBindings.Add("Text", data, member);
            }
            else if (c is ProgressBar)
            {
                c.DataBindings.Add("Value", data, member);
            }
        }

        /// <summary>
        /// 设置控件只读
        /// </summary>
        /// <param name="panel"></param>
        /// <param name="index"></param>
        public static void SetReadOnly(Control control)
        {
            if (control is Panel)
            {
                foreach (Control c in control.Controls)
                {
                    SetReadOnly(c);
                }
            }
            else if (control is TextBox)
            {
                ((TextBox)control).ReadOnly = true;
                ((TextBox)control).BackColor = SystemColors.ControlLight;
            }
            else if (control is ComboBox || control is DateTimePicker)
            {
                control.Visible = false;
                TextBox t = new TextBox();
                t.Parent = control.Parent;
                t.Location = control.Location;
                t.Size = control.Size;
                t.Text = control.Text;
                t.ReadOnly = true;
                t.BackColor = SystemColors.ControlLight;
            }
        }

        #endregion


        #region DataGridView控件

        /// <summary>
        /// 在dgv中选中数据行dr对应的行
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="dr"></param>
        public static void SelectRows(DataGridView dgv, DataRow dr)
        {
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ClearSelection();
            dgv.CurrentCell = null;

            for (int j = 0; j < dgv.Rows.Count; j++)
            {
                if ((dgv.Rows[j].DataBoundItem as DataRowView).Row == dr)
                {
                    dgv.Rows[j].Selected = true;
                    break;
                }
            }
        }

        /// <summary>
        /// 在dgv中选中drs中的数据行对应的行
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="drs"></param>
        public static void SelectRows(DataGridView dgv, DataRow[] drs)
        {
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ClearSelection();
            dgv.CurrentCell = null;

            for (int i = 0; i < drs.Length; i++)
            {
                for (int j = 0; j < dgv.Rows.Count; j++)
                {
                    if ((dgv.Rows[j].DataBoundItem as DataRowView).Row == drs[i])
                    {
                        dgv.Rows[j].Selected = true;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// 在dgv中选中drList中的数据行对应的行
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="list"></param>
        public static void SelectRows(DataGridView dgv, List<DataRow> drList)
        {
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ClearSelection();
            dgv.CurrentCell = null;

            for (int i = 0; i < drList.Count; i++)
            {
                for (int j = 0; j < dgv.Rows.Count; j++)
                {
                    if ((dgv.Rows[j].DataBoundItem as DataRowView).Row == drList[i])
                    {
                        dgv.Rows[j].Selected = true;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// 清除选中
        /// </summary>
        public static void SetDataGridView(DataGridView dgv)
        {
            dgv.ClearSelection();
            dgv.CurrentCell = null;
        }

        /// <summary>
        /// 根据指定单元格设置dgv的选中模式（单元格只读则设为选中行，否则设为选中单元格，并选中该单元格或该行）
        /// </summary>
        public static void SetDataGridView(DataGridView dgv, int row, int col)
        {
            if (row >= 0 && col >= 0)   //有效单元格
            {
                if (dgv.Rows[row].Cells[col].ReadOnly)
                {
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                }
                else
                {
                    dgv.SelectionMode = DataGridViewSelectionMode.CellSelect;
                }

                if (!dgv.Rows[row].Cells[col].Selected)
                {
                    dgv.ClearSelection();
                    dgv.CurrentCell = dgv.Rows[row].Cells[col];
                }
            }
        }

        /// <summary>
        /// 设置控件中包含的所有dataGridView是否自动创建列
        /// </summary>
        public static void SetDataGridView(Control control, bool generateColumns)
        {
            foreach (Control c in control.Controls)
            {
                if (c is DataGridView)
                {
                    ((DataGridView)c).AutoGenerateColumns = generateColumns;
                }
                else if (c.HasChildren)
                {
                    SetDataGridView(c, generateColumns);
                }
            }
        }

        /// <summary>
        /// 设置控件中包含的所有dataGridView的列排序模式
        /// </summary>
        /// <param name="control"></param>
        public static void SetDataGridView(Control control, DataGridViewColumnSortMode sortMode)
        {
            foreach (Control c in control.Controls)
            {
                if (c is DataGridView)
                {
                    DataGridView dgv = (DataGridView)c;
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        dgv.Columns[i].SortMode = sortMode;
                    }
                }
                else if (c.HasChildren)
                {
                    SetDataGridView(c, sortMode);
                }
            }
        }

        #endregion


        #region 控件通用

        /// <summary>
        /// 获取树节点的所有子节点（含自身）
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        public static List<TreeNode> GetAllNodes(TreeNode node)
        {
            List<TreeNode> list = new List<TreeNode>();

            if (node != null)
            {
                getNodes(node, list);
            }

            return list;
        }
        private static void getNodes(TreeNode node, List<TreeNode> list)
        {
            list.Add(node);
            for (int i = 0; i < node.Nodes.Count; i++)
            {
                getNodes(node.Nodes[i], list);
            }
        }

        /// <summary>
        /// 获取活动控件
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public static Control GetActiveControl(Control control)
        {
            Control c = control;
            while (c is SplitContainer)
            {
                c = (c as SplitContainer).ActiveControl;
            }
            return c;
        }

        #endregion

        #region 配置处理相关
        public static object LoadCfg(string fileName)
        {
            object obj;
            if (!File.Exists(fileName))
            {
                return null;
            }
            FileStream fs = new FileStream(fileName, FileMode.Open);
            try
            {
                BinaryFormatter bf = new BinaryFormatter();
                obj = bf.Deserialize(fs);
            }
            catch
            {
                fs.Close();
                return null;
            }
            finally
            {
                fs.Close();
            }
            return obj;
        }
        public static bool SaveCfg(string fileName, object obj)
        {
            //int i, j, index;
            //i = fileName.LastIndexOf("\\");
            //j = fileName.LastIndexOf("/");
            //index = (i > j ? i : j);
            //if (index < 0 || obj == null)
            //{
            //    return false;
            //}
            //string strDir = fileName.Substring(0, index);

            string strDir = Path.GetDirectoryName(fileName);

            if (!Directory.Exists(strDir)) Directory.CreateDirectory(strDir);
            FileStream fs = new FileStream(fileName, FileMode.Create);
            try
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, obj);
            }
            catch
            {
            }
            finally
            {
                fs.Close();
            }
            return true;
        }

        public static T LoadCfgJson<T>(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return default(T);
            }

            string json = File.ReadAllText(fileName, Encoding.UTF8);
            try
            {
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch(Exception ex)
            {
                LogUtils.Error(ex.Message);
                return default(T);
            }

        }
        public static bool SaveCfgJson(string fileName, object obj)
        {

            string strDir = Path.GetDirectoryName(fileName);

            if (!Directory.Exists(strDir)) Directory.CreateDirectory(strDir);

            string json = JsonConvert.SerializeObject(obj, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(fileName, json, Encoding.UTF8);

            return true;
        }

        public static T LoadCfgXml<T>(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return default(T);
            }

            FileStream fs = new FileStream(fileName, FileMode.Open);
            try
            {
                using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
                {
                    XmlSerializer xz = new XmlSerializer(typeof(T));
                    return (T)xz.Deserialize(sr);
                  
                }
            }
            catch (Exception ex)
            {
                string errmsg = ex.Message;
                if (ex.InnerException != null) errmsg = ex.InnerException.Message;
                LogUtils.Error($"load xml file error: {errmsg}");
                return default(T);
            }

        }
        public static bool SaveCfgXml(string fileName, object obj)
        {

            string strDir = Path.GetDirectoryName(fileName);

            if (!Directory.Exists(strDir)) Directory.CreateDirectory(strDir);

            using (FileStream fs = new FileStream(fileName, FileMode.Create))
            {
                StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);
                XmlSerializer xz = new XmlSerializer(obj.GetType());
                xz.Serialize(sw, obj);

            }

            return true;
        }

        public static T LoadCfgXmlStr<T>(string xml)
        {
            try
            {
                using (StringReader sr = new StringReader(xml))
                {
                    XmlSerializer xz = new XmlSerializer(typeof(T));
                    return (T)xz.Deserialize(sr);

                }
            }
            catch (Exception ex)
            {
                string errmsg = ex.Message;
                if (ex.InnerException != null) errmsg = ex.InnerException.Message;
                LogUtils.Error($"load xml error: {errmsg}");
                return default(T);
            }

        }
        public static string SaveCfgXmlStr(object obj)
        {
            StringBuilder sb = new StringBuilder();
            using (Utf8StringWriter sw = new Utf8StringWriter(sb))
            {
                XmlSerializer xz = new XmlSerializer(obj.GetType());
                xz.Serialize(sw, obj);

            }
            return sb.ToString();
        }

        /// <summary>
        /// 对象深度拷贝
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static T DeepCopy<T>(T obj)
        {
            //如果是字符串或值类型则直接返回
            if (obj is string || obj.GetType().IsValueType) return obj;

            object retval = Activator.CreateInstance(obj.GetType());
            FieldInfo[] fields = obj.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
            foreach (FieldInfo field in fields)
            {
                try { field.SetValue(retval, DeepCopy(field.GetValue(obj))); }
                catch { }
            }
            return (T)retval;
        }

        public static void CopyValue(object origin, object target)
        {
            System.Reflection.PropertyInfo[] properties = (target.GetType()).GetProperties();
            System.Reflection.PropertyInfo[] propertiesO = (origin.GetType()).GetProperties();

            for (int i = 0; i < properties.Length; i++)
            {
                for (int j = 0; j < propertiesO.Length; j++)
                {
                    if (propertiesO[j].Name == properties[i].Name && propertiesO[j].PropertyType == properties[i].PropertyType)
                    {
                        properties[i].SetValue(target, propertiesO[j].GetValue(origin, null), null);
                    }
                }
            }
        }
        #endregion

        #region 浮点数比较
        // Fields 浮点型的误差
        private const double DOUBLE_DELTA = 1E-06;

        public static bool AreEqual(float value1, float value2)
        {
            return (value1 == value2)
             || Math.Abs(value1 - value2) < DOUBLE_DELTA;
        }

        public static bool GreaterThan(float value1, float value2)
        {
            return ((value1 > value2) && !AreEqual(value1, value2));
        }

        public static bool GreaterThanOrEqual(float value1, float value2)
        {
            return (value1 > value2) || AreEqual(value1, value2);
        }
        public static bool IsZero(float value)
        {
            return (Math.Abs(value) < DOUBLE_DELTA);
        }

        public static bool LessThan(float value1, float value2)
        {
            return ((value1 < value2) && !AreEqual(value1, value2));
        }

        public static bool LessThanOrEqual(float value1, float value2)
        {
            return (value1 < value2) || AreEqual(value1, value2);
        }
        #endregion

        #region 数据类型、数组转换

        public static void ValueToBytes(UInt16 value, byte[] buf, int start)
        {
            byte[] bt = BitConverter.GetBytes(value);
            Buffer.BlockCopy(bt, 0, buf, start, bt.Length);
        }
        public static void ValueToBytes(Int16 value, byte[] buf, int start)
        {
            byte[] bt = BitConverter.GetBytes(value);
            Buffer.BlockCopy(bt, 0, buf, start, bt.Length);
        }
        public static void ValueToBytes(UInt32 value, byte[] buf, int start)
        {
            byte[] bt = BitConverter.GetBytes(value);
            Buffer.BlockCopy(bt, 0, buf, start, bt.Length);
        }
        public static void ValueToBytes(Int32 value, byte[] buf, int start)
        {
            byte[] bt = BitConverter.GetBytes(value);
            Buffer.BlockCopy(bt, 0, buf, start, bt.Length);
        }
        public static void ValueToBytes(float value, byte[] buf, int start)
        {
            byte[] bt = BitConverter.GetBytes(value);
            Buffer.BlockCopy(bt, 0, buf, start, bt.Length);
        }

        //将Byte转换为结构体类型
        public static object BytesToStruct(byte[] bytes, int startIndex, Type type)
        {
            int size = Marshal.SizeOf(type);
            if (startIndex + size > bytes.Length)
            {
                return null;
            }
            //分配结构体内存空间
            IntPtr structPtr = Marshal.AllocHGlobal(size);
            //将byte数组拷贝到分配好的内存空间
            Marshal.Copy(bytes, startIndex, structPtr, size);
            //将内存空间转换为目标结构体
            object obj = Marshal.PtrToStructure(structPtr, type);
            //释放内存空间
            Marshal.FreeHGlobal(structPtr);
            return obj;
        }

        //Struct 转 Bytes
        public static byte[] StructToBytes(object structObj, Type type)
        {
            int size = Marshal.SizeOf(type);
            byte[] bytes = new byte[size];
            IntPtr structPtr = Marshal.AllocHGlobal(size);
            //将结构体拷到分配好的内存空间
            Marshal.StructureToPtr(structObj, structPtr, true);
            //从内存空间拷贝到byte 数组
            Marshal.Copy(structPtr, bytes, 0, size);
            //释放内存空间
            Marshal.FreeHGlobal(structPtr);
            return bytes;
        }

        /// <summary>
        /// xml转字节数组
        /// </summary>
        /// <param name="XDoc"></param>
        /// <returns></returns>
        public static byte[] XmlToBinary(XDocument XDoc)
        {
            var utf8WithBom = new System.Text.UTF8Encoding(false);  // 用true来指定包含bom
            var settings = new XmlWriterSettings { OmitXmlDeclaration = false, Encoding = utf8WithBom, Indent = true };
            using (var memoryStream = new MemoryStream())
            using (var xmlWriter = XmlWriter.Create(memoryStream, settings))
            {
                XDoc.WriteTo(xmlWriter);
                xmlWriter.Flush();
                byte[] XmlBinary = memoryStream.ToArray();
                return XmlBinary;
            }
        }

        /// <summary>
        /// 字节数组转xml
        /// </summary>
        /// <param name="XmlBinary"></param>
        /// <returns></returns>
        public static XDocument BinaryToXml(byte[] XmlBinary)
        {
            using (var memoryStream = new MemoryStream(XmlBinary))
            using (var xmlReader = XmlReader.Create(memoryStream))
            {
                var xml = XDocument.Load(xmlReader);
                return xml;
            }
        }
        #endregion

        #region 其他

        /// <summary>
        /// 判断字符串是否是IP地址串
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static bool IsIPString(string text)
        {
            IPAddress ip;
            if (text == null) return false;
            if (text == "" || text.Split('.').Length != 4 || !IPAddress.TryParse(text, out ip))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 队列处理 读取
        /// </summary>
        /// <param name="src"></param>
        /// <param name="dst"></param>
        /// <param name="wHead"></param>
        /// <param name="wMsgLen"></param>
        /// <param name="wQueueSize"></param>
        /// <returns></returns>
        public static bool QueueBufRead(Array src, Array dst, UInt16 wHead, UInt16 wMsgLen, UInt16 wQueueSize)
        {
            if (wHead >= wQueueSize) return false;
            if (wMsgLen >= wQueueSize) return false;
            UInt16 wTemp = (UInt16)(wQueueSize - wHead);

            if (wMsgLen <= wTemp)
            {
                Array.Copy(src, wHead, dst, 0, wMsgLen);
            }
            else
            {
                Array.Copy(src, wHead, dst, 0, wTemp);
                Array.Copy(src, 0, dst, wTemp, wMsgLen - wTemp);
            }
            return true;
        }

        /// <summary>
        /// 队列处理 存储
        /// </summary>
        /// <param name="src"></param>
        /// <param name="dst"></param>
        /// <param name="wHead"></param>
        /// <param name="wMsgLen"></param>
        /// <param name="wQueueSize"></param>
        /// <returns></returns>
        public static bool QueueBufSave(Array src, Array dst, UInt16 wHead, UInt16 wMsgLen, UInt16 wQueueSize)
        {
            if (wHead >= wQueueSize) return false;
            if (wMsgLen >= wQueueSize) return false;
            UInt16 wTemp = (UInt16)(wQueueSize - wHead);

            if (wMsgLen <= wTemp)
            {
                Array.Copy(src, 0, dst, wHead, wMsgLen);
            }
            else
            {
                Array.Copy(src, 0, dst, wHead, wTemp);
                Array.Copy(src, wTemp, dst, 0, wMsgLen - wTemp);
            }
            return true;
        }


        /// <summary>
        /// 测试结果显示
        /// </summary>
        /// <param name="strInfoShow"></param>
        /// <returns></returns>
        public static string ResultToString(Dictionary<string, string> dicResult)
        {
            // 0             1            2      3            4       5        6         7           8       9          10        11       12
            // 类型        设备          通道  预期时间    预期值  允许误差  预期品质  实际时间    实际值  实际误差  实际品质  验证结果  通道名称
            int[] iWidth = new int[] { 14, 14, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 20 };

            if (dicResult.Count > iWidth.Length) return "";

            StringBuilder strB = new StringBuilder(100);

            int i = 0;
            foreach (var item in dicResult)
            {
                string str;
                if (iWidth[i] < Encoding.GetEncoding("gb2312").GetBytes(item.Value).Length)
                {
                    byte[] byStr = new byte[iWidth[i]];
                    Buffer.BlockCopy(Encoding.GetEncoding("gb2312").GetBytes(item.Value), 0, byStr, 0, iWidth[i]);
                    str = Encoding.GetEncoding("gb2312").GetString(byStr);

                    //str = item.Value.Substring(0, iWidth[i]);
                }
                else str = item.Value;

                strB.Append(str + new string(' ', iWidth[i] - Encoding.GetEncoding("gb2312").GetBytes(str).Length));

                i++;
            }

            strB.Append(Environment.NewLine);

            return strB.ToString();

        }

        public static void ClearResult(Dictionary<string, string> dicResult)
        {
            List<string> listKeys = new List<string>();

            foreach (var item in dicResult)
            {
                listKeys.Add(item.Key);
            }

            foreach (var key in listKeys)
            {
                dicResult[key] = "";
            }
        }

        /// <summary>
        /// 解析域名所属IPv4地址
        /// </summary>
        /// <param name="hostname"></param>
        /// <returns>
        /// 解析成功，返回IPv4地址；解析失败返回 String.Empty。 如果hostname 是IPv4地址，返回 hostname 自身
        /// </returns>
        public static string GetHostIPAdress(string hostname)
        {
            if (IsIPString(hostname)) return hostname;
            try
            {
                IPHostEntry hostEntry = Dns.GetHostEntry(hostname);
                foreach (IPAddress ip in hostEntry.AddressList)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
            }
            catch
            {
            }

            return String.Empty;
        }

        /// <summary>
        /// 去掉大括号
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string RemoveBrackets(string str)
        {
            int start = str.IndexOf('{');
            int end = str.IndexOf('}');

            if (start != -1 && end != -1 && start < end)
            {
                string insideBrackets = str.Substring(start + 1, end - start - 1);
                return str.Remove(start, end - start + 1).Insert(start, insideBrackets).Trim();
            }
            return str;
        }
        
        /// <summary>
        /// 添加大括号
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string AddBrackets(string str)
        {
            if (!string.IsNullOrEmpty(str) && !str.StartsWith("{") && !str.EndsWith("}"))
            {
                return "{" + str + "}";
            }
            return str;
        }

        #endregion
    }
}