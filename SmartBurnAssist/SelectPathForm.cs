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
    public partial class SelectPathForm : Form
    {
        private BindingSource bs1 = null;
        private BindingSource bs2 = null;
        private DataTable dt1;
        private DataTable dt2;

        public int SelectedCPLDIndex { get; private set; }
        public int SelectedFPGAIndex { get; private set; }

        public SelectPathForm(List<string> cplds, List<string> fpgas, string tips)
        {
            InitializeComponent();
            //labelTips.Text = tips;
            this.bs1 = new BindingSource();
            this.bs2 = new BindingSource();

            dt1 = new DataTable();
            dt1.Columns.Add("CPLDPath", typeof(string));
            dt2 = new DataTable();
            dt2.Columns.Add("FPGAPath", typeof(string));

            foreach(string s in cplds)
            {
                dt1.Rows.Add(s);
            }

            foreach (string s in fpgas)
            {
                dt2.Rows.Add(s);
            }

            this.bs1.DataSource = dt1;
            this.bs2.DataSource = dt2;

            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView2.AutoGenerateColumns = false;

            this.SelectedCPLDIndex = -1;
            this.SelectedFPGAIndex = -1;
        }

        private void SelectPathForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = this.bs1;
            dataGridView2.DataSource = this.bs2;
            var dv1 = this.bs1.DataSource as DataView;
            if (dv1 != null && dv1.Count > 0)
            {
                dataGridView1.Rows[0].Cells[0].Selected = true;
            }

            var dv2 = this.bs1.DataSource as DataView;
            if (dv2 != null && dv2.Count > 0)
            {
                dataGridView2.Rows[0].Cells[0].Selected = true;
            }
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                this.SelectedCPLDIndex = dataGridView1.CurrentRow.Index;
            }

            if (dataGridView2.CurrentRow != null)
            {
                this.SelectedFPGAIndex = dataGridView2.CurrentRow.Index;
            }

            var res = AppHelper.MsgAsk("确定选择此路径?");
            if (res != DialogResult.Yes) return;

            this.DialogResult = DialogResult.OK;
        }

    }
}
