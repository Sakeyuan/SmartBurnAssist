using CommonLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartBurnAssist
{
    public partial class UserManagerForm : Form
    {
        private DataTable dtUsers = null;
        private DataView dvUsers = null;
        public UserManagerForm()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;

            // 禁用排序功能
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                dataGridView1.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("Value", typeof(int));
            dt.Columns.Add("Text", typeof(string));
            dt.Rows.Add(0, "否");
            dt.Rows.Add(1, "是");
            AppHelper.SetComboboxBind(dataGridView1.Columns["ColumnSystemRole"], dt, "Text", "Value");
            AppHelper.SetComboboxBind(dataGridView1.Columns["ColumnAdminRole"], dt, "Text", "Value");
            DataTable dt1 = new DataTable();
            dt1.Columns.Add("Value", typeof(bool));
            dt1.Columns.Add("Text", typeof(string));
            dt1.Rows.Add(false, "否");
            dt1.Rows.Add(true, "是");
            AppHelper.SetComboboxBind(dataGridView1.Columns["ColumnDisabled"], dt1, "Text", "Value");

            if (LoginUser.User.SystemRole == 1)
            {
                this.Width = 1026;
                dataGridView1.Columns["ColumnAdminRole"].Visible = true;
                dataGridView1.Columns["ColumnAdminRole"].ReadOnly = false;
                dataGridView1.Columns["ColumnAdminRole"].DefaultCellStyle.BackColor = dataGridView1.DefaultCellStyle.BackColor;
            }
            else
            {
                this.Width = 930;
                dataGridView1.Columns["ColumnAdminRole"].Visible = false;
                dataGridView1.Columns["ColumnAdminRole"].ReadOnly = true;
                dataGridView1.Columns["ColumnAdminRole"].DefaultCellStyle.BackColor = Color.LightGray;
            }
        }

        private void UserManagerForm_Load(object sender, EventArgs e)
        {
            dtUsers = Data.GetAllUsers();
            if (dtUsers == null)
            {
                AppHelper.MsgErr("加载用户数据失败！");
                Close();
                return;
            }
            dtUsers.PrimaryKey = new DataColumn[] { dtUsers.Columns[nameof(User.Name)] };
            dtUsers.Columns.Add("RoleLevel", typeof(int));
            dtUsers.Columns.Add("AddFlag", typeof(int));  // 标记新增的行
            UpdateUsersRoleLevel();
            dtUsers.AcceptChanges();

            dvUsers = new DataView(dtUsers);
            // 排序，新增的放最后
            dvUsers.Sort = "AddFlag ASC,SystemRole DESC,AdminRole DESC,Name ASC";
            dataGridView1.DataSource = dvUsers;
        }

        private void UpdateUsersRoleLevel()
        {
            foreach (DataRow dr in dtUsers.Rows)
            {
                if ((int)dr[nameof(User.SystemRole)] == 1) dr["RoleLevel"] = 2;
                else if ((int)dr[nameof(User.AdminRole)] == 1) dr["RoleLevel"] = 1;
                else dr["RoleLevel"] = 0;

                dr["AddFlag"] = 0;
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using(var dlg = new AddUserForm(dvUsers))
            {
                dlg.ShowDialog();
            }
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            if (dataGridView1.SelectedRows == null || dataGridView1.SelectedRows.Count == 0)
            {
                AppHelper.MsgOK("请先选择要删除的行。");
                return;
            }

            // 需要考虑刚Add, 还未保存的情况下就 Delete 的场景
            //foreach (DataGridViewRow row in dataGridView1.SelectedRows) 
            //{
            //    var drv = row.DataBoundItem as DataRowView;
            //    if (drv == null) continue;
            //    if (drv.Row.RowState == DataRowState.Added)
            //    {
            //        drv.Delete();
            //        continue;
            //    }
            //    drv["DelFlag"] = 1;
            //}

            //dataGridView1.Refresh();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            if (dtUsers.GetChanges() == null) return;

            SaveUsers();
        }

        private int SaveUsers()
        {
            int ret = Data.UpdateUser(dtUsers);
            if (ret < 0)
            {
                AppHelper.MsgErr("保存失败！");
                return -1;
            }
            UpdateUsersRoleLevel();
            dtUsers.AcceptChanges();
            AppHelper.MsgOK("保存成功！");
            return 0;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            if (dtUsers.GetChanges() != null)
            {
                var result = AppHelper.MsgAsk("数据已被修改，是否保存?");
                if (result == DialogResult.Yes)
                {
                    if (SaveUsers() != 0)
                    {
                        this.DialogResult = DialogResult.None;
                        return;
                    }
                }
            }
        }

        #region DataGridView Events
        private void dataGridView_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null) return;

            if (dgv.RowHeadersVisible)
            {
                // 设置行号
                for (int i = 0; i < e.RowCount; i++)
                {
                    dgv.Rows[e.RowIndex + i].HeaderCell.Value = (e.RowIndex + i + 1).ToString();
                }

                for (int i = e.RowIndex + e.RowCount; i < dgv.Rows.Count; i++)
                {
                    dgv.Rows[i].HeaderCell.Value = (i + 1).ToString();
                }
            }
        }

        private void dataGridView_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null) return;

            if (dgv.RowHeadersVisible)
            {
                // 设置行号
                for (int i = e.RowIndex; i < dgv.Rows.Count; i++)
                {
                    dgv.Rows[i].HeaderCell.Value = (i + 1).ToString();
                }
            }
        }

        private void dataGridView_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null) return;
            if (e.RowIndex < 0 || e.RowIndex >= dgv.RowCount) return;

            var row = dgv.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;

            if (AppHelper.ToInt32(row["RoleLevel"]) >= LoginUser.RoleLevel)
            {
                dgv.Rows[e.RowIndex].ReadOnly = true;
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGray;
            }

            if (row.Row.RowState == DataRowState.Added)
            {
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Cyan;
            }
        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //var dgv = sender as DataGridView;
            //if (dgv == null) return;

            //if (e.RowIndex < 0 || e.RowIndex >= dgv.RowCount) return;
            //if (e.ColumnIndex < 0 || e.ColumnIndex >= dgv.ColumnCount) return;
            //var column = dgv.Columns[e.ColumnIndex];
            //if (column.DataPropertyName == null) return;

            //if (column.DataPropertyName == "SystemRole" || column.DataPropertyName == "AdminRole")
            //{
            //    var role = AppHelper.ToInt32(e.Value);
            //    if (role == 1)
            //    {
            //        e.Value = "是";
            //    }
            //    else
            //    {
            //        e.Value = "否";
            //    }
            //}
        }

        private void dataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = false;
        }

        #endregion DataGridView Events

        
    }
}
