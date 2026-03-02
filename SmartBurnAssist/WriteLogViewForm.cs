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
    public partial class WriteLogViewForm : Form
    {
        private List<string> contentLines;
        private bool closed = false;
        public WriteLogViewForm(List<string> messages)
        {
            InitializeComponent();
            contentLines = messages;
        }

        private void WriteLogViewForm_Load(object sender, EventArgs e)
        {
            UpdateContent();
        }

        public void Clear()
        {
            contentLines.Clear();
            textBoxContent.Clear();
        }

        public void SetContent(List<string> messages)
        {
            contentLines = messages;
            UpdateContent();
        }

        private void UpdateContent()
        {
            textBoxContent.SuspendLayout();
            textBoxContent.Clear();
            foreach (string line in contentLines)
            {
                Color color = textBoxContent.ForeColor;
                if (line.Contains("ERROR"))
                {
                    color = Color.Red;
                }

                textBoxContent.SelectionStart = textBoxContent.TextLength;
                textBoxContent.SelectionLength = 0;
                textBoxContent.SelectionColor = color;
                //textBoxContent.SelectionFont = font;
                textBoxContent.AppendText($"{line}{Environment.NewLine}");
                textBoxContent.SelectionColor = textBoxContent.ForeColor;
            }
            textBoxContent.ResumeLayout();
        }

        private void WriteLogViewForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 父窗口关闭时会触发2次此事件
            // 第一次 FormOwnerClosing， 第二次 UserClosing
            if (closed) return;

            if (e.CloseReason == CloseReason.UserClosing)
            {
                Hide();
                e.Cancel = true;
                return;
            }

            closed = true;
        }
    }
}
