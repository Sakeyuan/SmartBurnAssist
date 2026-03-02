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
    public partial class ChangePasswordForm : Form
    {
        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        private void ChangePasswordForm_Shown(object sender, EventArgs e)
        {
            textBoxOldPwd.Focus();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (!LoginUser.IsLogin)
            {
                AppHelper.MsgErr("用户未登录！");
                return;
            }

            string rawOldPassword = textBoxOldPwd.Text.Trim();
            string rawNewPassword = textBoxNewPwd.Text.Trim();
            string rawNewPassword2 = textBoxNewPwd2.Text.Trim();

            if (rawOldPassword == String.Empty)
            {
                AppHelper.MsgErr("旧密码不能为空！");
                return;
            }

            if (rawNewPassword == String.Empty)
            {
                AppHelper.MsgErr("新密码不能为空！");
                return;
            }

            if (rawNewPassword != rawNewPassword2)
            {
                AppHelper.MsgErr("两次输入的新密码不一致！");
                return;
            }

            if (!Regex.IsMatch(rawNewPassword, @"^[\x21-\x7E]+$"))
            {
                AppHelper.MsgErr("密码只能是字母、数字或其他英文标点字符");
                return;
            }

            if (rawNewPassword.Length < 6)
            {
                AppHelper.MsgErr("密码长度至少6个字符！");
                return;
            }

            string password = Security.md5(rawOldPassword);
            string oldPassword = LoginUser.User.Password;

            if (!String.IsNullOrEmpty(oldPassword) && password != oldPassword)
            {
                AppHelper.MsgErr("旧密码不正确！");
                return;
            }

            if (!DBConnect.TestConnect())
            {
                AppHelper.MsgErr("修改密码失败，无法连接服务器！");
                return;
            }

            // 更新当前用户的密码
            LoginUser.User.Password = Security.md5(rawNewPassword);
            int ret = Data.UpdateUser(LoginUser.User);
            if (ret <= 0)
            {
                LoginUser.User.Password = oldPassword;
                AppHelper.MsgErr("修改密码失败！");
                return;
            }

            AppHelper.MsgOK("修改密码成功！");
            this.DialogResult = DialogResult.OK;
        }
    }
}
