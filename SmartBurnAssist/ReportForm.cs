using CommonLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartBurnAssist
{
    public partial class ReportForm : Form
    {
        private int queryDBS { get; set; }         // 查询数据源，0：烧录记录，1：验证记录，2：下载记录
        private DataTable dt = null;
        private bool isSingleCode = false;
        Dictionary<string, int> typeMap = new Dictionary<string, int>
        {
            {"烧录记录",0},
            {"验证记录",1},
            {"下载记录",2}
        };
        private DateTime inputCodeTime = DateTime.Now;
        private int quicklyInputCount = 0;  // 扫码枪扫码快速输入次数记录

        private CancellationTokenSource inputCodeCancellationTokenSource;

        public ReportForm()
        {
            InitializeComponent();

            startDateTimePicker.Format = DateTimePickerFormat.Custom;
            startDateTimePicker.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            endDateTimePicker.Format = DateTimePickerFormat.Custom;
            endDateTimePicker.CustomFormat = "yyyy-MM-dd HH:mm:ss";
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            textBoxInputCode.Clear();
            textBoxInputCode.Focus();
        }

        private void typeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectType = typeComboBox.SelectedItem.ToString();

            if(typeMap.TryGetValue(selectType,out int value))
            {
                queryDBS = value;
            }
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            this.typeComboBox.SelectedIndex = 0;
            this.queryTypeComboBox.SelectedIndex = 0;
            this.pageComboBox.SelectedIndex = 0;

            startDateTimePicker.Value = new DateTime(2024, 1, 1);
            endDateTimePicker.Value = DateTime.Now;     

            BeautifyDataGridView(dataGridView1);
            BeautifyDataGridView(dataGridView2);
        }

        private void BeautifyDataGridView(DataGridView dgv)
        {
            // 禁用系统默认样式
            dgv.EnableHeadersVisualStyles = false;

            // 设置整体字体
            dgv.Font = new Font("Segoe UI", 10);
            dgv.BackgroundColor = Color.FromArgb(240, 245, 249);

            // 设置列标题样式
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(205, 221, 236);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // 设置行样式
            dgv.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // 设置单元格样式
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            // 设置交替行背景色
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 249);

            // 设置边框和网格线
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single; 
            dgv.GridColor = Color.Gray;

            // 设置行高
            dgv.RowTemplate.Height = 65;  // 根据需要调整行高（这里设置为 35）

            // 自动调整列宽和行高
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // 取消行头显示
            dgv.RowHeadersVisible = true;
            dgv.RowHeadersWidth = 60;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            string inputCode = textBoxInputCode.Text.Trim();
            dt?.Clear();
            try
            {
                Cursor = Cursors.WaitCursor;
                switch ((QueryType)queryTypeComboBox.SelectedIndex)
                {
                    case QueryType.Barcode:
                        QueryByBarCode(inputCode);
                        break;
                    case QueryType.ModelName:
                        QueryByModelName(inputCode);
                        break;
                    case QueryType.Date:
                        QueryByDate();
                        break;
                    case QueryType.OpUser:
                        QueryByOpUser();
                        break;
                    case QueryType.FileName:
                        QueryByFileName();
                        break;
                    default:
                        break;
                }
            }
            catch(Exception ex)
            {
                AppHelper.MsgErr(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void QueryByBarCode(string inputCode)
        {
            var match = Regex.Match(inputCode, @"^([A-Z0-9]{16})$");
            if (match.Success)
            {
                isSingleCode = true;
            }
            else
            {
                isSingleCode = false;
            }

            switch (queryDBS)
            {
                case 0: // 烧录记录
                    dt = isSingleCode
                        ? Data.GetProgramBurnDataByCode(inputCode)
                        : Data.GetProgramBurnDataByBarCode(inputCode);
                    break;
                case 1: // 验证记录
                    dt = isSingleCode
                        ? Data.GetProgramVerifyDataByCode(inputCode)
                        : Data.GetProgramVerifyDataByBarCode(inputCode);
                    break;
                case 2: // 下载记录
                    dt = isSingleCode
                        ? Data.GetProgramDownloadDataByCode(inputCode)
                        : Data.GetProgramDownloadDataByBarCode(inputCode);
                    break;
            }

            DateTime startTime = startDateTimePicker.Value;
            DateTime endTime = endDateTimePicker.Value;

            if (startTime > endTime)
            {
                AppHelper.MsgWarn("开始时间不能晚于结束时间！");
                return;
            }

            if (dt != null)
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"FinishTime >= #{startTime:yyyy-MM-dd HH:mm:ss}# AND FinishTime <= #{endTime:yyyy-MM-dd HH:mm:ss}#";
                dv.Sort = "FinishTime DESC";
                if (queryDBS == 2)
                {
                    dataGridView2.DataSource = dv;
                    dataGridView2.Show();
                    dataGridView1.Hide();
                }
                else
                {
                    dataGridView1.DataSource = dv;
                    dataGridView1.Show();
                    dataGridView2.Hide();
                }
            }
            this.Refresh();
        }

        private void QueryByModelName(string inputCode)
        {
            switch (queryDBS)
            {
                case 0: // 烧录记录
                    dt = Data.GetProgramBurnDataByModelName(inputCode);
                    break;
                case 1: // 验证记录
                    dt = Data.GetProgramVerifyDataByModelName(inputCode);
                    break;
                case 2: // 下载记录
                    dt = Data.GetProgramDownloadDataByModelName(inputCode);
                    break;
            }

            DateTime startTime = startDateTimePicker.Value;
            DateTime endTime = endDateTimePicker.Value;

            if (startTime > endTime)
            {
                AppHelper.MsgWarn("开始时间不能晚于结束时间！");
                return;
            }

            if (dt != null)
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"FinishTime >= #{startTime:yyyy-MM-dd HH:mm:ss}# AND FinishTime <= #{endTime:yyyy-MM-dd HH:mm:ss}#";
                dv.Sort = "FinishTime DESC";

                if (queryDBS == 2)
                {
                    dataGridView2.DataSource = dv;
                    dataGridView2.Show();
                    dataGridView1.Hide();
                }
                else
                {
                    dataGridView1.DataSource = dv;
                    dataGridView1.Show();
                    dataGridView2.Hide();
                }
            }
            this.Refresh();
        }

        private void QueryByDate()
        {
            DateTime startTime = startDateTimePicker.Value;
            DateTime endTime = endDateTimePicker.Value;

            if (startTime > endTime)
            {
                AppHelper.MsgWarn("开始时间不能晚于结束时间！");
                return;
            }

            switch (queryDBS)
            {
                case 0: // 烧录记录
                    dt = Data.GetProgramBurnDataByDate(startTime, endTime);
                    break;
                case 1: // 验证记录
                    dt = Data.GetProgramVerifyDataByDate(startTime, endTime);
                    break;
                case 2: // 下载记录
                    dt = Data.GetProgramDownloadDataByDate(startTime, endTime);
                    break;
            }

            if (dt != null)
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"FinishTime >= #{startTime:yyyy-MM-dd HH:mm:ss}# AND FinishTime <= #{endTime:yyyy-MM-dd HH:mm:ss}#";
                dv.Sort = "FinishTime DESC";
                if (queryDBS == 2)
                {
                    dataGridView2.DataSource = dv;
                    dataGridView2.Show();
                    dataGridView1.Hide();
                }
                else
                {
                    dataGridView1.DataSource = dv;
                    dataGridView1.Show();
                    dataGridView2.Hide();
                }
            }
            this.Refresh();
        }

        private void QueryByOpUser()
        {
            string opUser = textBoxInputCode.Text.Trim();
            if (string.IsNullOrEmpty(opUser))
            {
                AppHelper.MsgWarn("请输入操作员！");
                return;
            }

            DateTime startTime = startDateTimePicker.Value;
            DateTime endTime = endDateTimePicker.Value;

            if (startTime > endTime)
            {
                AppHelper.MsgWarn("开始时间不能晚于结束时间！");
                return;
            }

            switch (queryDBS)
            {
                case 0: // 烧录记录
                    dt = Data.GetProgramBurnDataByOpUser(opUser, startTime, endTime);
                    break;
                case 1: // 验证记录
                    dt = Data.GetProgramVerifyDataByOpUser(opUser, startTime, endTime);
                    break;
                case 2: // 下载记录
                    dt = Data.GetProgramDownloadDataByOpUser(opUser, startTime, endTime);
                    break;
            }

            if (dt != null)
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"FinishTime >= #{startTime:yyyy-MM-dd HH:mm:ss}# AND FinishTime <= #{endTime:yyyy-MM-dd HH:mm:ss}#";
                dv.Sort = "FinishTime DESC";  // 添加按结束时间降序排序

                if (queryDBS == 2)
                {
                    dataGridView2.DataSource = dv;
                    dataGridView2.Show();
                    dataGridView1.Hide();
                }
                else
                {
                    dataGridView1.DataSource = dv;
                    dataGridView1.Show();
                    dataGridView2.Hide();
                }
            }
            this.Refresh();
        }

        private void QueryByFileName()
        {
            string fileName = textBoxInputCode.Text.Trim();
            if (string.IsNullOrEmpty(fileName))
            {
                AppHelper.MsgWarn("请输入文件名！");
                return;
            }

            DateTime startTime = startDateTimePicker.Value;
            DateTime endTime = endDateTimePicker.Value;

            if (startTime > endTime)
            {
                AppHelper.MsgWarn("开始时间不能晚于结束时间！");
                return;
            }

            switch (queryDBS)
            {
                case 0: // 烧录记录
                    dt = Data.GetProgramBurnDataByFileName(fileName);
                    break;
                case 1: // 验证记录
                    dt = Data.GetProgramVerifyDataByFileName(fileName);
                    break;
                case 2: // 下载记录
                    dt = Data.GetProgramDownloadDataByFileName(fileName);
                    break;
            }

            if (dt != null)
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"FinishTime >= #{startTime:yyyy-MM-dd HH:mm:ss}# AND FinishTime <= #{endTime:yyyy-MM-dd HH:mm:ss}#";
                dv.Sort = "FinishTime DESC";

                if (queryDBS == 2)
                {
                    dataGridView2.DataSource = dv;
                    dataGridView2.Show();
                    dataGridView1.Hide();
                }
                else
                {
                    dataGridView1.DataSource = dv;
                    dataGridView1.Show();
                    dataGridView2.Hide();
                }
            }
            this.Refresh();
        }

        private void dataGridView2_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView dgv = sender as DataGridView; 

            if (dgv == null) return; 

            string columnHeader = dgv.Columns[e.ColumnIndex].HeaderText;

            if (columnHeader.Equals("结果") || columnHeader.Equals("CPLD下载结果") || columnHeader.Equals("FPGA下载结果"))
            {
                if (e.Value != null)
                {
                    string valueStr = e.Value.ToString().Trim();

                    if (columnHeader.Equals("结果")) 
                    {
                        if (bool.TryParse(valueStr, out bool result))
                        {
                            e.Value = result ? "成功" : "失败";
                            e.FormattingApplied = true;
                            dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.ForeColor = result ? Color.Green : Color.Red;
                        }
                    }
                    else 
                    {
                        if (valueStr == "1")
                        {
                            e.Value = "成功";
                            e.FormattingApplied = true;
                            dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.ForeColor = Color.Green;
                        }
                        else if (valueStr == "0")
                        {
                            e.Value = "失败";
                            e.FormattingApplied = true;
                            dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.ForeColor = Color.Red;
                        }
                    }
                }
            }
        }

        private void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null) return;

            if (dgv.SelectedRows.Count > 0)
            {
                var selectedRow = dgv.SelectedRows[0];
                UpdateData(dgv, selectedRow);
            }
        }

        private void UpdateData(DataGridView dgv, DataGridViewRow selectedRow)
        {
            if (selectedRow == null || dgv == null)
            {
                ClearData();
                return;
            }

            barCodeTextBox.Text = GetCellValue(dgv, selectedRow, "条码") ?? GetCellValue(dgv, selectedRow, "条码2") ?? string.Empty;

            selectedModelTextBox.Text = GetCellValue(dgv, selectedRow, "选择的型号") ?? GetCellValue(dgv, selectedRow, "选择的型号2") ?? string.Empty;

            typeTextBox.Text = GetCellValue(dgv, selectedRow, "类型") ?? GetCellValue(dgv, selectedRow, "类型2") ?? string.Empty;

            selectedPathTextBox.Text = GetCellValue(dgv, selectedRow, "选择的路径") ?? GetCellValue(dgv, selectedRow, "选择的路径2") ?? string.Empty;

            labelOpUser.Text = GetCellValue(dgv, selectedRow, "操作人") ?? GetCellValue(dgv, selectedRow, "操作人2") ?? string.Empty;

            string result = GetCellValue(dgv, selectedRow, "结果") ?? GetCellValue(dgv, selectedRow, "结果2");
            if (result != null)
            {
                SetResultLabel(result);
            }
            else
            {
                labelResult.Text = string.Empty;
                labelResult.ForeColor = Color.Black;
            }
        }

        private string GetCellValue(DataGridView dgv, DataGridViewRow row, string columnName)
        {
            if (dgv.Columns.Contains(columnName) && row.Cells[columnName].Value != DBNull.Value && row.Cells[columnName].Value != null)
            {
                return row.Cells[columnName].Value.ToString();
            }
            return null;
        }

        private void SetResultLabel(string result)
        {
            if (result == "False")
            {
                labelResult.Text = "失败";
                labelResult.ForeColor = Color.Red; 
            }
            else
            {
                labelResult.Text = "成功";
                labelResult.ForeColor = Color.Green; 
            }
        }

        private void ClearData()
        {
            barCodeTextBox.Text = string.Empty;
            selectedModelTextBox.Text = string.Empty;
            typeTextBox.Text = string.Empty;
            selectedPathTextBox.Text = string.Empty;
            labelOpUser.Text = string.Empty;
            labelResult.Text = string.Empty;
            labelResult.ForeColor = Color.Black; 
        }

        private void textBoxInputCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (inputCodeCancellationTokenSource != null)
            {
                inputCodeCancellationTokenSource.Cancel();
                inputCodeCancellationTokenSource = null;
            }

            // 记录一下输入频率，以此判断是否为扫码枪扫码
            var span = DateTime.Now - inputCodeTime;
            // 扫码枪连续输入频率在10ms以下；人工输入通常大于这个值
            if (span.TotalMilliseconds < 10) quicklyInputCount++;
            else quicklyInputCount = 1;
            inputCodeTime = DateTime.Now;

            // 条码的长度最少为16
            if (quicklyInputCount >= 16 && e.KeyCode != Keys.Enter)
            {
                // 有些扫码枪不会自动输入Enter结束，这里用任务延迟方式自动输入Enter
                // 后续如果有新的输入则通过 CancellationToken 取消
                inputCodeCancellationTokenSource = new CancellationTokenSource();
                _ = SendEnterAfterDelayAsync(inputCodeCancellationTokenSource.Token);
            }

            if (e.KeyCode != Keys.Enter) return;
            quicklyInputCount = 0;
            e.Handled = true;

            buttonOK_Click(null, null);
        }

        private async Task SendEnterAfterDelayAsync(CancellationToken token)
        {
            try
            {
                await Task.Delay(100, token);
                SendKeys.Send("{Enter}");  
            }
            catch (TaskCanceledException)
            {
                // 取消发送任务，忽略
            }
        }

        private void DataGridView_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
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

        private void DataGridView_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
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

        private void DataGridView_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null) return;
            if (e.RowIndex < 0 || e.RowIndex >= dgv.RowCount) return;

            // 检查是否为新增行
            var row = dgv.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row != null && row.Row.RowState == DataRowState.Added)
            {
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Cyan;
                return;
            }

            // 检查结果显示
            string result = GetCellValue(dgv, dgv.Rows[e.RowIndex], "结果") ?? GetCellValue(dgv, dgv.Rows[e.RowIndex], "结果2");
            if (result != null)
            {
                // 找到结果列的索引
                int resultColumnIndex = -1;
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    if (dgv.Columns[i].HeaderText.Equals("结果") || dgv.Columns[i].HeaderText.Equals("结果2"))
                    {
                        resultColumnIndex = i;
                        break;
                    }
                }

                if (resultColumnIndex != -1)
                {
                    if (result.Equals("True", StringComparison.OrdinalIgnoreCase))
                    {
                        dgv.Rows[e.RowIndex].Cells[resultColumnIndex].Style.ForeColor = Color.Green;
                    }
                    else if (result.Equals("False", StringComparison.OrdinalIgnoreCase))
                    {
                        dgv.Rows[e.RowIndex].Cells[resultColumnIndex].Style.ForeColor = Color.Red;
                    }
                }
            }
        }

        private void queryTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch ((QueryType)queryTypeComboBox.SelectedIndex)
            {
                case QueryType.Barcode:
                    this.textBoxInputCode.Enabled = true;
                    break;
                case QueryType.ModelName:
                    this.textBoxInputCode.Enabled = true;
                    break;
                case QueryType.Date:
                    this.textBoxInputCode.Enabled = false;
                    break;
                case QueryType.OpUser:
                    this.textBoxInputCode.Enabled = true;
                    break;
                case QueryType.FileName:
                    this.textBoxInputCode.Enabled = true;
                    break;
                default:
                    this.textBoxInputCode.Enabled = false;
                    break;
            }
        }
    }
}
