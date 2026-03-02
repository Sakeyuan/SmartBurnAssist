using CommonLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartBurnAssist
{
    public partial class AddUserForm : Form
    {
        private DataView dvUsers;
        public AddUserForm(DataView users)
        {
            InitializeComponent();
            this.dvUsers = users;
        }

        private void AddUserForm_Shown(object sender, EventArgs e)
        {
            textBoxName.Focus();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            if (name == "")
            {
                AppHelper.MsgErr("用户名不能为空！");
                textBoxName.Focus();
                return;
            }

            if (!Regex.IsMatch(name, @"^[a-z]\w+$"))
            {
                AppHelper.MsgErr("用户名只是字母开头，且全部由字母数字和下划线组成！");
                return;
            }

            if (name.Length < 3 || name.Length > 30)
            {
                AppHelper.MsgErr("用户名的长度必须是3~30个字符！");
                return;
            }

            // 检查是否重名
            var dt = dvUsers.Table;
            if (dt.Rows.Find(name) != null)
            {
                AppHelper.MsgErr("用户名已存在！");
                return;
            }

            string department = textBoxDepart.Text.Trim();
            string team = textBoxTeam.Text.Trim();

            var dr = dvUsers.AddNew();
            dr[nameof(User.Name)] = name;
            dr[nameof(User.Password)] = Security.md5("111111");
            dr[nameof(User.Department)] = department;
            dr[nameof(User.Team)] = team;
            dr[nameof(User.SystemRole)] = 0;
            dr[nameof(User.AdminRole)] = 0;
            dr[nameof(User.Disabled)] = false;
            dr[nameof(User.CreateUser)] = LoginUser.User.Name;
            dr[nameof(User.CreateTime)] = DateTime.Now;
            dr[nameof(User.UpdateTime)] = DateTime.Now;
            dr["AddFlag"] = 1;
            dr.EndEdit();

            textBoxName.Clear();
            textBoxName.Focus();
        }

        private void textBoxName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            if (textBoxDepart.Text != String.Empty && textBoxTeam.Text != String.Empty)
            {
                buttonAdd_Click(null, null);
            }
            else
            {
                textBoxDepart.Focus();
            }
        }

        private void textBoxDepart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            textBoxTeam.Focus();
        }

        private void textBoxTeam_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            if (textBoxName.Text == String.Empty) textBoxName.Focus();
            else buttonAdd_Click(null, null);
        }
    }
}
