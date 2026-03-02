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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            textBoxUser.Text = AppConfiguration.Instance.LastLoginUser;
            try
            {
                if (!string.IsNullOrEmpty(AppConfiguration.Instance.LastLoginPassword))
                {
                    textBoxPwd.Text = Security.Decrypt(AppConfiguration.Instance.LastLoginPassword);
                    rememberCheckBox.Checked = true;
                }
            }
            catch
            {
                // 解密失败，可能是数据损坏或篡改
                textBoxPwd.Text = "";
                rememberCheckBox.Checked = false;
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            textBoxUser.Focus();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            string username = textBoxUser.Text.Trim();
            string rawpassword = textBoxPwd.Text.Trim();

            if (username == String.Empty || rawpassword == String.Empty)
            {
                AppHelper.MsgErr("用户名或密码不能为空！");
                return;
            }

            if (!DBConnect.TestConnect())
            {
                AppHelper.MsgErr("登录失败，无法连接服务器！");
                return;
            }

            var user = Data.GetUser(username);
            if (user == null)
            {
                AppHelper.MsgErr("登录失败，用户名或密码错误！");
                return;
            }

            string password = Security.md5(rawpassword);
            if (user.Password != password)
            {
                AppHelper.MsgErr("登录失败，用户名或密码错误！");
                return;
            }

            if (user.Disabled)
            {
                AppHelper.MsgErr("用户已被禁用，请联系管理员！");
                return;
            }

            LoginUser.Login(user);
            AppConfiguration.Instance.LastLoginUser = username;
            
            if (rememberCheckBox.Checked)
            {
                AppConfiguration.Instance.LastLoginPassword = Security.Encrypt(rawpassword);
            }
            else
            {
                AppConfiguration.Instance.LastLoginPassword = "";
            }
            //AppHelper.MsgOK("登录成功。");

            this.DialogResult = DialogResult.OK;
        }
    }
}
