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
    public partial class SelectWriteFileForm : Form
    {
        private DataTable dtFiles = null;
        public int SelectedIndex { get; private set; }
        public static int PreSelectIndex = -1;
        public SelectWriteFileForm(string[] files, string tips,bool isFirstSelect)
        {
            InitializeComponent();
            labelTips.Text = tips;
            dtFiles = new DataTable();
            dtFiles.Columns.Add("FileName", typeof(string));
            foreach (string file in files)
            {
                dtFiles.Rows.Add(file);
            }

            dtFiles.DefaultView.Sort = "FileName ASC";
            dtFiles = dtFiles.DefaultView.ToTable();

            dataGridView1.AutoGenerateColumns = false;
            SelectedIndex = -1;

            if(!isFirstSelect && PreSelectIndex >= 0)
            {
                SelectedIndex = PreSelectIndex;
            }
        }

        private void SelectWriteFileForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = dtFiles;
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                this.SelectedIndex = dataGridView1.CurrentRow.Index;
            }

            var res = AppHelper.MsgAsk("确定选择此文件?");
            if (res != DialogResult.Yes) return;
            PreSelectIndex = this.SelectedIndex;

            this.DialogResult = DialogResult.OK;
        }
    }
}
