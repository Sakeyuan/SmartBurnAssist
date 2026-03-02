using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;
using CommonLibrary;
using MySql.Data.MySqlClient;
using System.Net;
using System.Text.RegularExpressions;
using System.Diagnostics;

namespace SmartBurnAssist
{
    public partial class ConfigurationForm : Form
    {
        public ConfigurationForm()
        {
            InitializeComponent();

            var serverIPList = AppConfiguration.Instance.ServerIp;
            comboBoxServerIP.Items.Clear();
            comboBoxServerIP.Items.AddRange(serverIPList.ToArray());
            if (comboBoxServerIP.Items.Count > 0)
            {
                comboBoxServerIP.SelectedIndex = 0;
            }

            textBoxAnlogicInstallPath.Text = AppConfiguration.Instance.AnlogicCommandToolPath;
            textBoxDownloadPath.Text = AppConfiguration.Instance.DownloadPath;
        }

        private void ConfigurationForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonConnectTest_Click(object sender, EventArgs e)
        {
            string server = comboBoxServerIP.Text.Trim();
            if (server == "") return;

            // 输入的是IP地址时，校验一下IP是否合法
            IPAddress _tmpip;
            if (Regex.IsMatch(server, @"^[\d.]+$") && !IPAddress.TryParse(server, out _tmpip))
            {
                AppHelper.MsgErr("输入IP不合法！");
                return;
            }

            int port = AppConfiguration.Instance.DBPort;
            string dbname = AppConfiguration.Instance.DBName;
            string username = AppConfiguration.Instance.DBUserName;
            string password = AppConfiguration.Instance.DBPassword;

            string connString = DBConnect.MakeConnString(server, port, dbname, username, password);
            this.Cursor = Cursors.AppStarting;
            bool result = DBConnect.TestConnect(connString);
            this.Cursor = Cursors.Default;
            if (result)
            {
                AppHelper.MsgOK("连接成功。");
                if (!comboBoxServerIP.Items.Contains(server))
                {
                    comboBoxServerIP.Items.Insert(0, server);
                    comboBoxServerIP.SelectedIndex = 0;
                }
            }
            else
            {
                AppHelper.MsgErr("连接失败。");
            }
        }

        private void btnSetAnlogicInstallPath_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "请选择烧录程序";
                dlg.Filter = "可执行文件(*.exe)|*.exe";
                dlg.Multiselect = false;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string exeFile = Path.GetFullPath(dlg.FileName);
                    string binPath = Path.GetDirectoryName(exeFile);
                    if (AppConfiguration.CheckAnlogicCommandTool(exeFile))
                    {
                        string currentPath = Environment.GetEnvironmentVariable("Path", EnvironmentVariableTarget.Process);
                        if (!currentPath.Contains(binPath))
                        {
                            string updatedPath = currentPath + ";" + binPath;
                            Environment.SetEnvironmentVariable("Path", updatedPath, EnvironmentVariableTarget.Process);
                        }

                        textBoxAnlogicInstallPath.Text = exeFile;
                        AppConfiguration.Instance.AnlogicCommandToolPath = exeFile;
                    }
                    else
                    {
                        AppHelper.MsgErr("无效命令行工具！");
                    }
                }
            }
        }

        private void btnSetDownloadPath_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "请选择一个目录";
                dlg.SelectedPath = AppConfiguration.Instance.DownloadPath;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string downloadPath = dlg.SelectedPath;
                    textBoxDownloadPath.Text = downloadPath;
                    AppConfiguration.Instance.DownloadPath = downloadPath;
                }


            }
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            string server = comboBoxServerIP.Text.Trim();
            if (server == "")
            {
                AppHelper.MsgErr("请选择服务器IP。");
                return;
            }

            int port = AppConfiguration.Instance.DBPort;
            string dbname = AppConfiguration.Instance.DBName;
            string username = AppConfiguration.Instance.DBUserName;
            string password = AppConfiguration.Instance.DBPassword;

            string connString = DBConnect.MakeConnString(server, port, dbname, username, password);
            this.Cursor = Cursors.AppStarting;
            if (!DBConnect.TestConnect(connString))
            {
                this.Cursor = Cursors.Default;
                AppHelper.MsgErr("连接服务器失败。");
                return;
            }
            this.Cursor = Cursors.Default;
            DBConnect.ConnectionString = connString;

            if (AppConfiguration.Instance.ServerIp.Contains(server))
            {
                AppConfiguration.Instance.ServerIp.Remove(server);
            }
            AppConfiguration.Instance.ServerIp.Insert(0, server);

            this.DialogResult = DialogResult.OK;
        }
    }
}
