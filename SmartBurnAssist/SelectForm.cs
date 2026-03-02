using CommonLibrary;
using System;
using System.Data;
using System.Windows.Forms;

namespace SmartBurnAssist
{
    public partial class SelectForm : Form
    {
        private BindingSource bs = null;
        public int SelectIndex { get; private set; }
        public static int PreSelectIndex = -1;

        public SelectForm(DataView dv, string tips,bool isFirstSelect)
        {
            InitializeComponent();
            labelTips.Text = tips;
            this.bs = new BindingSource();
            this.bs.DataSource = dv;
            this.dataGridView1.AutoGenerateColumns = false;
            this.SelectIndex = -1;
            if (isFirstSelect && PreSelectIndex >= 0 && PreSelectIndex < dv.Count)
            {
                this.SelectIndex = AppHelper.ToInt32(dv[PreSelectIndex]["Index"]);
            }
        }

        private void SelectForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = this.bs;
            var dv = this.bs.DataSource as DataView;
            if (dv != null && dv.Count > 0)
            {
                dataGridView1.Rows[0].Cells[0].Selected = true;
            }
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var rv = dataGridView1.CurrentRow.DataBoundItem as DataRowView;
                string serial = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                var res = AppHelper.MsgAsk($"确定选择型号“{serial}”?");
                if (res != DialogResult.Yes) return;

                this.SelectIndex = AppHelper.ToInt32(rv["Index"]);
                PreSelectIndex = dataGridView1.CurrentRow.Index;
            }

            this.DialogResult = DialogResult.OK;
        }
    }
}
