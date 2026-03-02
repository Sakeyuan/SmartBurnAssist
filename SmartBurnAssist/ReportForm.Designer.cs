
namespace SmartBurnAssist
{
    partial class ReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportForm));
            this.mainSplitContainer = new System.Windows.Forms.SplitContainer();
            this.topSplitContainer = new System.Windows.Forms.SplitContainer();
            this.barcodePanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxInputCode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.queryTypeComboBox = new System.Windows.Forms.ComboBox();
            this.buttonOK = new System.Windows.Forms.Button();
            this.typeComboBox = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.startDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.endDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.labelOpUser = new System.Windows.Forms.Label();
            this.labelResult = new System.Windows.Forms.Label();
            this.opUserLabel = new System.Windows.Forms.Label();
            this.resultLabel = new System.Windows.Forms.Label();
            this.selectedPathTextBox = new System.Windows.Forms.TextBox();
            this.selectedPath = new System.Windows.Forms.Label();
            this.typeTextBox = new System.Windows.Forms.TextBox();
            this.selectedModelTextBox = new System.Windows.Forms.TextBox();
            this.typeLabel = new System.Windows.Forms.Label();
            this.selectedModelLabel = new System.Windows.Forms.Label();
            this.barCodeLabel = new System.Windows.Forms.Label();
            this.barCodeTextBox = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.条码 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.型号 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.质控码 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.序列码 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.版本号 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.选择的型号 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.类型 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.选择的路径 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.文件名称 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.储存路径 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.结果 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.错误 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.操作人 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.开始时间 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.结束时间 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.条码2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.型号2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.质控码2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.序列码2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.版本2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.选择的型号2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.文件名称2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CPLD路径2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FPGA路径2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CPLD下载结果2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FPGA下载结果2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.结果2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.错误2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.操作人2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.开始时间2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.结束时间2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prePageBtn = new System.Windows.Forms.Button();
            this.nextPageBtn = new System.Windows.Forms.Button();
            this.pageComboBox = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplitContainer)).BeginInit();
            this.mainSplitContainer.Panel1.SuspendLayout();
            this.mainSplitContainer.Panel2.SuspendLayout();
            this.mainSplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.topSplitContainer)).BeginInit();
            this.topSplitContainer.Panel1.SuspendLayout();
            this.topSplitContainer.Panel2.SuspendLayout();
            this.topSplitContainer.SuspendLayout();
            this.barcodePanel.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // mainSplitContainer
            // 
            this.mainSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSplitContainer.Location = new System.Drawing.Point(0, 0);
            this.mainSplitContainer.Name = "mainSplitContainer";
            this.mainSplitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // mainSplitContainer.Panel1
            // 
            this.mainSplitContainer.Panel1.Controls.Add(this.topSplitContainer);
            // 
            // mainSplitContainer.Panel2
            // 
            this.mainSplitContainer.Panel2.Controls.Add(this.dataGridView1);
            this.mainSplitContainer.Panel2.Controls.Add(this.dataGridView2);
            this.mainSplitContainer.Size = new System.Drawing.Size(1265, 841);
            this.mainSplitContainer.SplitterDistance = 208;
            this.mainSplitContainer.TabIndex = 1;
            // 
            // topSplitContainer
            // 
            this.topSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.topSplitContainer.Location = new System.Drawing.Point(0, 0);
            this.topSplitContainer.Name = "topSplitContainer";
            this.topSplitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // topSplitContainer.Panel1
            // 
            this.topSplitContainer.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(221)))), ((int)(((byte)(236)))));
            this.topSplitContainer.Panel1.Controls.Add(this.barcodePanel);
            this.topSplitContainer.Panel1.Controls.Add(this.label4);
            this.topSplitContainer.Panel1.Controls.Add(this.queryTypeComboBox);
            this.topSplitContainer.Panel1.Controls.Add(this.buttonOK);
            this.topSplitContainer.Panel1.Controls.Add(this.typeComboBox);
            // 
            // topSplitContainer.Panel2
            // 
            this.topSplitContainer.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.topSplitContainer.Panel2.Controls.Add(this.pageComboBox);
            this.topSplitContainer.Panel2.Controls.Add(this.nextPageBtn);
            this.topSplitContainer.Panel2.Controls.Add(this.prePageBtn);
            this.topSplitContainer.Panel2.Controls.Add(this.panel1);
            this.topSplitContainer.Panel2.Controls.Add(this.labelOpUser);
            this.topSplitContainer.Panel2.Controls.Add(this.labelResult);
            this.topSplitContainer.Panel2.Controls.Add(this.opUserLabel);
            this.topSplitContainer.Panel2.Controls.Add(this.resultLabel);
            this.topSplitContainer.Panel2.Controls.Add(this.selectedPathTextBox);
            this.topSplitContainer.Panel2.Controls.Add(this.selectedPath);
            this.topSplitContainer.Panel2.Controls.Add(this.typeTextBox);
            this.topSplitContainer.Panel2.Controls.Add(this.selectedModelTextBox);
            this.topSplitContainer.Panel2.Controls.Add(this.typeLabel);
            this.topSplitContainer.Panel2.Controls.Add(this.selectedModelLabel);
            this.topSplitContainer.Panel2.Controls.Add(this.barCodeLabel);
            this.topSplitContainer.Panel2.Controls.Add(this.barCodeTextBox);
            this.topSplitContainer.Size = new System.Drawing.Size(1265, 208);
            this.topSplitContainer.SplitterDistance = 48;
            this.topSplitContainer.TabIndex = 0;
            // 
            // barcodePanel
            // 
            this.barcodePanel.Controls.Add(this.label1);
            this.barcodePanel.Controls.Add(this.textBoxInputCode);
            this.barcodePanel.Location = new System.Drawing.Point(205, 8);
            this.barcodePanel.Name = "barcodePanel";
            this.barcodePanel.Size = new System.Drawing.Size(567, 37);
            this.barcodePanel.TabIndex = 41;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 10F);
            this.label1.Location = new System.Drawing.Point(7, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 14);
            this.label1.TabIndex = 3;
            this.label1.Text = "输入条件：";
            // 
            // textBoxInputCode
            // 
            this.textBoxInputCode.Font = new System.Drawing.Font("宋体", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBoxInputCode.Location = new System.Drawing.Point(86, 8);
            this.textBoxInputCode.Name = "textBoxInputCode";
            this.textBoxInputCode.Size = new System.Drawing.Size(472, 22);
            this.textBoxInputCode.TabIndex = 1;
            this.textBoxInputCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxInputCode_KeyDown);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 12);
            this.label4.TabIndex = 40;
            this.label4.Text = "查询方式：";
            // 
            // queryTypeComboBox
            // 
            this.queryTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.queryTypeComboBox.FormattingEnabled = true;
            this.queryTypeComboBox.Items.AddRange(new object[] {
            "条码",
            "型号",
            "日期",
            "操作人",
            "文件名称"});
            this.queryTypeComboBox.Location = new System.Drawing.Point(108, 17);
            this.queryTypeComboBox.Name = "queryTypeComboBox";
            this.queryTypeComboBox.Size = new System.Drawing.Size(78, 20);
            this.queryTypeComboBox.TabIndex = 39;
            this.queryTypeComboBox.SelectedIndexChanged += new System.EventHandler(this.queryTypeComboBox_SelectedIndexChanged);
            // 
            // buttonOK
            // 
            this.buttonOK.Location = new System.Drawing.Point(778, 16);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(60, 22);
            this.buttonOK.TabIndex = 38;
            this.buttonOK.Text = "查询";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // typeComboBox
            // 
            this.typeComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.typeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.typeComboBox.FormattingEnabled = true;
            this.typeComboBox.Items.AddRange(new object[] {
            "烧录记录",
            "验证记录",
            "下载记录"});
            this.typeComboBox.Location = new System.Drawing.Point(1174, 12);
            this.typeComboBox.Name = "typeComboBox";
            this.typeComboBox.Size = new System.Drawing.Size(79, 20);
            this.typeComboBox.TabIndex = 37;
            this.typeComboBox.SelectedIndexChanged += new System.EventHandler(this.typeComboBox_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.startDateTimePicker);
            this.panel1.Controls.Add(this.endDateTimePicker);
            this.panel1.Location = new System.Drawing.Point(1021, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(232, 100);
            this.panel1.TabIndex = 15;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 12);
            this.label3.TabIndex = 16;
            this.label3.Text = "开始时间：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 15;
            this.label2.Text = "结束时间：";
            // 
            // startDateTimePicker
            // 
            this.startDateTimePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.startDateTimePicker.Location = new System.Drawing.Point(102, 11);
            this.startDateTimePicker.Name = "startDateTimePicker";
            this.startDateTimePicker.Size = new System.Drawing.Size(127, 21);
            this.startDateTimePicker.TabIndex = 13;
            // 
            // endDateTimePicker
            // 
            this.endDateTimePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.endDateTimePicker.Location = new System.Drawing.Point(102, 58);
            this.endDateTimePicker.Name = "endDateTimePicker";
            this.endDateTimePicker.Size = new System.Drawing.Size(127, 21);
            this.endDateTimePicker.TabIndex = 14;
            // 
            // labelOpUser
            // 
            this.labelOpUser.AutoSize = true;
            this.labelOpUser.Location = new System.Drawing.Point(646, 98);
            this.labelOpUser.Name = "labelOpUser";
            this.labelOpUser.Size = new System.Drawing.Size(41, 12);
            this.labelOpUser.TabIndex = 12;
            this.labelOpUser.Text = "UNKOWN";
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(646, 134);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(41, 12);
            this.labelResult.TabIndex = 11;
            this.labelResult.Text = "UNKOWN";
            // 
            // opUserLabel
            // 
            this.opUserLabel.AutoSize = true;
            this.opUserLabel.Location = new System.Drawing.Point(563, 98);
            this.opUserLabel.Name = "opUserLabel";
            this.opUserLabel.Size = new System.Drawing.Size(59, 12);
            this.opUserLabel.TabIndex = 9;
            this.opUserLabel.Text = "操 作 人:";
            // 
            // resultLabel
            // 
            this.resultLabel.AutoSize = true;
            this.resultLabel.Location = new System.Drawing.Point(563, 134);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(65, 12);
            this.resultLabel.TabIndex = 7;
            this.resultLabel.Text = "结    果：";
            // 
            // selectedPathTextBox
            // 
            this.selectedPathTextBox.Location = new System.Drawing.Point(646, 21);
            this.selectedPathTextBox.Multiline = true;
            this.selectedPathTextBox.Name = "selectedPathTextBox";
            this.selectedPathTextBox.ReadOnly = true;
            this.selectedPathTextBox.Size = new System.Drawing.Size(360, 51);
            this.selectedPathTextBox.TabIndex = 6;
            // 
            // selectedPath
            // 
            this.selectedPath.AutoSize = true;
            this.selectedPath.Location = new System.Drawing.Point(563, 24);
            this.selectedPath.Name = "selectedPath";
            this.selectedPath.Size = new System.Drawing.Size(77, 12);
            this.selectedPath.TabIndex = 5;
            this.selectedPath.Text = "选择的路径：";
            // 
            // typeTextBox
            // 
            this.typeTextBox.Location = new System.Drawing.Point(108, 125);
            this.typeTextBox.Name = "typeTextBox";
            this.typeTextBox.ReadOnly = true;
            this.typeTextBox.Size = new System.Drawing.Size(203, 21);
            this.typeTextBox.TabIndex = 4;
            // 
            // selectedModelTextBox
            // 
            this.selectedModelTextBox.Location = new System.Drawing.Point(108, 71);
            this.selectedModelTextBox.Name = "selectedModelTextBox";
            this.selectedModelTextBox.ReadOnly = true;
            this.selectedModelTextBox.Size = new System.Drawing.Size(203, 21);
            this.selectedModelTextBox.TabIndex = 3;
            // 
            // typeLabel
            // 
            this.typeLabel.AutoSize = true;
            this.typeLabel.Location = new System.Drawing.Point(25, 128);
            this.typeLabel.Name = "typeLabel";
            this.typeLabel.Size = new System.Drawing.Size(71, 12);
            this.typeLabel.TabIndex = 2;
            this.typeLabel.Text = "类     型：";
            // 
            // selectedModelLabel
            // 
            this.selectedModelLabel.AutoSize = true;
            this.selectedModelLabel.Location = new System.Drawing.Point(25, 74);
            this.selectedModelLabel.Name = "selectedModelLabel";
            this.selectedModelLabel.Size = new System.Drawing.Size(77, 12);
            this.selectedModelLabel.TabIndex = 2;
            this.selectedModelLabel.Text = "选择的型号：";
            // 
            // barCodeLabel
            // 
            this.barCodeLabel.AutoSize = true;
            this.barCodeLabel.Location = new System.Drawing.Point(25, 24);
            this.barCodeLabel.Name = "barCodeLabel";
            this.barCodeLabel.Size = new System.Drawing.Size(77, 12);
            this.barCodeLabel.TabIndex = 1;
            this.barCodeLabel.Text = "输入的条码：";
            // 
            // barCodeTextBox
            // 
            this.barCodeTextBox.Location = new System.Drawing.Point(108, 21);
            this.barCodeTextBox.Name = "barCodeTextBox";
            this.barCodeTextBox.ReadOnly = true;
            this.barCodeTextBox.Size = new System.Drawing.Size(203, 21);
            this.barCodeTextBox.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.条码,
            this.型号,
            this.质控码,
            this.序列码,
            this.版本号,
            this.选择的型号,
            this.类型,
            this.选择的路径,
            this.文件名称,
            this.储存路径,
            this.结果,
            this.错误,
            this.操作人,
            this.开始时间,
            this.结束时间});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1265, 629);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView2_CellFormatting);
            this.dataGridView1.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.DataGridView_RowPrePaint);
            this.dataGridView1.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.DataGridView_RowsAdded);
            this.dataGridView1.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.DataGridView_RowsRemoved);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.DataGridView_SelectionChanged);
            // 
            // 条码
            // 
            this.条码.DataPropertyName = "BarCode";
            this.条码.HeaderText = "条码";
            this.条码.Name = "条码";
            this.条码.ReadOnly = true;
            this.条码.Width = 81;
            // 
            // 型号
            // 
            this.型号.DataPropertyName = "ModelName";
            this.型号.HeaderText = "型号";
            this.型号.Name = "型号";
            this.型号.ReadOnly = true;
            this.型号.Width = 81;
            // 
            // 质控码
            // 
            this.质控码.DataPropertyName = "QcCode";
            this.质控码.HeaderText = "质控码";
            this.质控码.Name = "质控码";
            this.质控码.ReadOnly = true;
            this.质控码.Width = 81;
            // 
            // 序列码
            // 
            this.序列码.DataPropertyName = "Code";
            this.序列码.HeaderText = "序列码";
            this.序列码.Name = "序列码";
            this.序列码.ReadOnly = true;
            // 
            // 版本号
            // 
            this.版本号.DataPropertyName = "ChipVersion";
            this.版本号.HeaderText = "版本号";
            this.版本号.Name = "版本号";
            this.版本号.ReadOnly = true;
            this.版本号.Width = 81;
            // 
            // 选择的型号
            // 
            this.选择的型号.DataPropertyName = "SelectedModel";
            this.选择的型号.HeaderText = "选择的型号";
            this.选择的型号.Name = "选择的型号";
            this.选择的型号.ReadOnly = true;
            this.选择的型号.Width = 81;
            // 
            // 类型
            // 
            this.类型.DataPropertyName = "ArcType";
            this.类型.HeaderText = "类型";
            this.类型.Name = "类型";
            this.类型.ReadOnly = true;
            this.类型.Width = 81;
            // 
            // 选择的路径
            // 
            this.选择的路径.DataPropertyName = "SelectedPath";
            this.选择的路径.HeaderText = "选择的路径";
            this.选择的路径.Name = "选择的路径";
            this.选择的路径.ReadOnly = true;
            this.选择的路径.Width = 81;
            // 
            // 文件名称
            // 
            this.文件名称.DataPropertyName = "FileName";
            this.文件名称.HeaderText = "文件名称";
            this.文件名称.Name = "文件名称";
            this.文件名称.ReadOnly = true;
            this.文件名称.Width = 80;
            // 
            // 储存路径
            // 
            this.储存路径.DataPropertyName = "FileStoragePath";
            this.储存路径.HeaderText = "储存路径";
            this.储存路径.Name = "储存路径";
            this.储存路径.ReadOnly = true;
            this.储存路径.Width = 81;
            // 
            // 结果
            // 
            this.结果.DataPropertyName = "Result";
            this.结果.HeaderText = "结果";
            this.结果.Name = "结果";
            this.结果.ReadOnly = true;
            this.结果.Width = 81;
            // 
            // 错误
            // 
            this.错误.DataPropertyName = "Error";
            this.错误.HeaderText = "错误";
            this.错误.Name = "错误";
            this.错误.ReadOnly = true;
            this.错误.Width = 81;
            // 
            // 操作人
            // 
            this.操作人.DataPropertyName = "OpUser";
            this.操作人.HeaderText = "操作人";
            this.操作人.Name = "操作人";
            this.操作人.ReadOnly = true;
            this.操作人.Width = 81;
            // 
            // 开始时间
            // 
            this.开始时间.DataPropertyName = "StartTime";
            this.开始时间.HeaderText = "开始时间";
            this.开始时间.Name = "开始时间";
            this.开始时间.ReadOnly = true;
            this.开始时间.Width = 81;
            // 
            // 结束时间
            // 
            this.结束时间.DataPropertyName = "FinishTime";
            this.结束时间.HeaderText = "结束时间";
            this.结束时间.Name = "结束时间";
            this.结束时间.ReadOnly = true;
            this.结束时间.Width = 81;
            // 
            // dataGridView2
            // 
            this.dataGridView2.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.条码2,
            this.型号2,
            this.质控码2,
            this.序列码2,
            this.版本2,
            this.选择的型号2,
            this.文件名称2,
            this.CPLD路径2,
            this.FPGA路径2,
            this.CPLD下载结果2,
            this.FPGA下载结果2,
            this.结果2,
            this.错误2,
            this.操作人2,
            this.开始时间2,
            this.结束时间2});
            this.dataGridView2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView2.Location = new System.Drawing.Point(0, 0);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.RowTemplate.Height = 23;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView2.Size = new System.Drawing.Size(1265, 629);
            this.dataGridView2.TabIndex = 1;
            this.dataGridView2.Visible = false;
            this.dataGridView2.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView2_CellFormatting);
            this.dataGridView2.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.DataGridView_RowPrePaint);
            this.dataGridView2.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.DataGridView_RowsAdded);
            this.dataGridView2.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.DataGridView_RowsRemoved);
            this.dataGridView2.SelectionChanged += new System.EventHandler(this.DataGridView_SelectionChanged);
            // 
            // 条码2
            // 
            this.条码2.DataPropertyName = "BarCode";
            this.条码2.HeaderText = "条码";
            this.条码2.Name = "条码2";
            this.条码2.ReadOnly = true;
            // 
            // 型号2
            // 
            this.型号2.DataPropertyName = "ModelName";
            this.型号2.HeaderText = "型号";
            this.型号2.Name = "型号2";
            this.型号2.ReadOnly = true;
            // 
            // 质控码2
            // 
            this.质控码2.DataPropertyName = "QcCode";
            this.质控码2.HeaderText = "质控码";
            this.质控码2.Name = "质控码2";
            this.质控码2.ReadOnly = true;
            // 
            // 序列码2
            // 
            this.序列码2.DataPropertyName = "Code";
            this.序列码2.HeaderText = "序列码";
            this.序列码2.Name = "序列码2";
            this.序列码2.ReadOnly = true;
            // 
            // 版本2
            // 
            this.版本2.DataPropertyName = "ChipVersion";
            this.版本2.HeaderText = "版本";
            this.版本2.Name = "版本2";
            this.版本2.ReadOnly = true;
            // 
            // 选择的型号2
            // 
            this.选择的型号2.DataPropertyName = "SelectedModel";
            this.选择的型号2.HeaderText = "选择的型号";
            this.选择的型号2.Name = "选择的型号2";
            this.选择的型号2.ReadOnly = true;
            // 
            // 文件名称2
            // 
            this.文件名称2.DataPropertyName = "VersionSpecFile";
            this.文件名称2.HeaderText = "文件名称";
            this.文件名称2.Name = "文件名称2";
            this.文件名称2.ReadOnly = true;
            // 
            // CPLD路径2
            // 
            this.CPLD路径2.DataPropertyName = "CPLDPath";
            this.CPLD路径2.HeaderText = "CPLD路径";
            this.CPLD路径2.Name = "CPLD路径2";
            this.CPLD路径2.ReadOnly = true;
            // 
            // FPGA路径2
            // 
            this.FPGA路径2.DataPropertyName = "FPGAPath";
            this.FPGA路径2.HeaderText = "FPGA路径";
            this.FPGA路径2.Name = "FPGA路径2";
            this.FPGA路径2.ReadOnly = true;
            // 
            // CPLD下载结果2
            // 
            this.CPLD下载结果2.DataPropertyName = "CPLDResult";
            this.CPLD下载结果2.HeaderText = "CPLD下载结果";
            this.CPLD下载结果2.Name = "CPLD下载结果2";
            this.CPLD下载结果2.ReadOnly = true;
            // 
            // FPGA下载结果2
            // 
            this.FPGA下载结果2.DataPropertyName = "FPGAResult";
            this.FPGA下载结果2.HeaderText = "FPGA下载结果";
            this.FPGA下载结果2.Name = "FPGA下载结果2";
            this.FPGA下载结果2.ReadOnly = true;
            // 
            // 结果2
            // 
            this.结果2.DataPropertyName = "Result";
            this.结果2.HeaderText = "结果";
            this.结果2.Name = "结果2";
            this.结果2.ReadOnly = true;
            // 
            // 错误2
            // 
            this.错误2.DataPropertyName = "Error";
            this.错误2.HeaderText = "错误";
            this.错误2.Name = "错误2";
            this.错误2.ReadOnly = true;
            // 
            // 操作人2
            // 
            this.操作人2.DataPropertyName = "OpUser";
            this.操作人2.HeaderText = "操作人";
            this.操作人2.Name = "操作人2";
            this.操作人2.ReadOnly = true;
            // 
            // 开始时间2
            // 
            this.开始时间2.DataPropertyName = "StartTime";
            this.开始时间2.HeaderText = "开始时间";
            this.开始时间2.Name = "开始时间2";
            this.开始时间2.ReadOnly = true;
            // 
            // 结束时间2
            // 
            this.结束时间2.DataPropertyName = "FinishTime";
            this.结束时间2.HeaderText = "结束时间";
            this.结束时间2.Name = "结束时间2";
            this.结束时间2.ReadOnly = true;
            // 
            // prePageBtn
            // 
            this.prePageBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.prePageBtn.Location = new System.Drawing.Point(1037, 121);
            this.prePageBtn.Name = "prePageBtn";
            this.prePageBtn.Size = new System.Drawing.Size(60, 23);
            this.prePageBtn.TabIndex = 2;
            this.prePageBtn.Text = "上一页";
            this.prePageBtn.UseVisualStyleBackColor = true;
            // 
            // nextPageBtn
            // 
            this.nextPageBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nextPageBtn.Location = new System.Drawing.Point(1103, 120);
            this.nextPageBtn.Name = "nextPageBtn";
            this.nextPageBtn.Size = new System.Drawing.Size(56, 24);
            this.nextPageBtn.TabIndex = 16;
            this.nextPageBtn.Text = "下一页";
            this.nextPageBtn.UseVisualStyleBackColor = true;
            // 
            // pageComboBox
            // 
            this.pageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.pageComboBox.FormattingEnabled = true;
            this.pageComboBox.Items.AddRange(new object[] {
            "500条/页",
            "1000条/页",
            "2000条/页",
            "3000条/页",
            "4000条/页",
            "5000条/页"});
            this.pageComboBox.Location = new System.Drawing.Point(1165, 122);
            this.pageComboBox.Name = "pageComboBox";
            this.pageComboBox.Size = new System.Drawing.Size(85, 20);
            this.pageComboBox.TabIndex = 17;
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1265, 841);
            this.Controls.Add(this.mainSplitContainer);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ReportForm";
            this.Text = "数据回忆";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            this.mainSplitContainer.Panel1.ResumeLayout(false);
            this.mainSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSplitContainer)).EndInit();
            this.mainSplitContainer.ResumeLayout(false);
            this.topSplitContainer.Panel1.ResumeLayout(false);
            this.topSplitContainer.Panel1.PerformLayout();
            this.topSplitContainer.Panel2.ResumeLayout(false);
            this.topSplitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.topSplitContainer)).EndInit();
            this.topSplitContainer.ResumeLayout(false);
            this.barcodePanel.ResumeLayout(false);
            this.barcodePanel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SplitContainer mainSplitContainer;
        private System.Windows.Forms.SplitContainer topSplitContainer;
        private System.Windows.Forms.TextBox textBoxInputCode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox typeComboBox;
        private System.Windows.Forms.Label barCodeLabel;
        private System.Windows.Forms.TextBox barCodeTextBox;
        private System.Windows.Forms.Label selectedModelLabel;
        private System.Windows.Forms.TextBox selectedModelTextBox;
        private System.Windows.Forms.Label typeLabel;
        private System.Windows.Forms.TextBox typeTextBox;
        private System.Windows.Forms.Label selectedPath;
        private System.Windows.Forms.TextBox selectedPathTextBox;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.Label opUserLabel;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 条码;
        private System.Windows.Forms.DataGridViewTextBoxColumn 型号;
        private System.Windows.Forms.DataGridViewTextBoxColumn 质控码;
        private System.Windows.Forms.DataGridViewTextBoxColumn 序列码;
        private System.Windows.Forms.DataGridViewTextBoxColumn 版本号;
        private System.Windows.Forms.DataGridViewTextBoxColumn 选择的型号;
        private System.Windows.Forms.DataGridViewTextBoxColumn 类型;
        private System.Windows.Forms.DataGridViewTextBoxColumn 选择的路径;
        private System.Windows.Forms.DataGridViewTextBoxColumn 文件名称;
        private System.Windows.Forms.DataGridViewTextBoxColumn 储存路径;
        private System.Windows.Forms.DataGridViewTextBoxColumn 结果;
        private System.Windows.Forms.DataGridViewTextBoxColumn 错误;
        private System.Windows.Forms.DataGridViewTextBoxColumn 操作人;
        private System.Windows.Forms.DataGridViewTextBoxColumn 开始时间;
        private System.Windows.Forms.DataGridViewTextBoxColumn 结束时间;
        private System.Windows.Forms.DataGridViewTextBoxColumn 条码2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 型号2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 质控码2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 序列码2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 版本2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 选择的型号2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 文件名称2;
        private System.Windows.Forms.DataGridViewTextBoxColumn CPLD路径2;
        private System.Windows.Forms.DataGridViewTextBoxColumn FPGA路径2;
        private System.Windows.Forms.DataGridViewTextBoxColumn CPLD下载结果2;
        private System.Windows.Forms.DataGridViewTextBoxColumn FPGA下载结果2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 结果2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 错误2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 操作人2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 开始时间2;
        private System.Windows.Forms.DataGridViewTextBoxColumn 结束时间2;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Label labelOpUser;
        private System.Windows.Forms.DateTimePicker endDateTimePicker;
        private System.Windows.Forms.DateTimePicker startDateTimePicker;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox queryTypeComboBox;
        private System.Windows.Forms.Panel barcodePanel;
        private System.Windows.Forms.Button prePageBtn;
        private System.Windows.Forms.Button nextPageBtn;
        private System.Windows.Forms.ComboBox pageComboBox;
    }
}