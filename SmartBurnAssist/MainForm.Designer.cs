
namespace SmartBurnAssist
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxCPLDPath = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxFPGAPath = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemLogin = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemUserManager = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemChangePwd = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuItemQuit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuConfiguration = new System.Windows.Forms.ToolStripMenuItem();
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.about = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.buttonDownload = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.buttonOpenPath2 = new System.Windows.Forms.Button();
            this.buttonOpenPath1 = new System.Windows.Forms.Button();
            this.textBoxSerial = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.localFileCheckBox = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.selectButton = new System.Windows.Forms.Button();
            this.comboBoxFlashSize = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboBoxMode = new System.Windows.Forms.ComboBox();
            this.ImmediateCheckBox = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.comboBoxWriteType = new System.Windows.Forms.ComboBox();
            this.progressLabel = new System.Windows.Forms.Label();
            this.textBoxBarCode = new System.Windows.Forms.TextBox();
            this.textBoxInputCode = new System.Windows.Forms.TextBox();
            this.downloadInfoLabel = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonDel = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusConnServerLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.userLoginLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.textBoxInfo = new System.Windows.Forms.RichTextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnClear = new System.Windows.Forms.ToolStripButton();
            this.btnViewWriteLog = new System.Windows.Forms.ToolStripButton();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.progressBar = new SmartBurnAssist.CustomProgressBar();
            this.menuItemRestart = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 10F);
            this.label3.Location = new System.Drawing.Point(9, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 14);
            this.label3.TabIndex = 3;
            this.label3.Text = "CPLD路径：";
            // 
            // textBoxCPLDPath
            // 
            this.textBoxCPLDPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.textBoxCPLDPath.Font = new System.Drawing.Font("宋体", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBoxCPLDPath.Location = new System.Drawing.Point(92, 54);
            this.textBoxCPLDPath.Multiline = true;
            this.textBoxCPLDPath.Name = "textBoxCPLDPath";
            this.textBoxCPLDPath.ReadOnly = true;
            this.textBoxCPLDPath.Size = new System.Drawing.Size(472, 35);
            this.textBoxCPLDPath.TabIndex = 12;
            this.textBoxCPLDPath.Tag = "CPLDPath";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10F);
            this.label4.Location = new System.Drawing.Point(9, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 14);
            this.label4.TabIndex = 3;
            this.label4.Text = "FPGA路径：";
            // 
            // textBoxFPGAPath
            // 
            this.textBoxFPGAPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.textBoxFPGAPath.Font = new System.Drawing.Font("宋体", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBoxFPGAPath.Location = new System.Drawing.Point(92, 107);
            this.textBoxFPGAPath.Multiline = true;
            this.textBoxFPGAPath.Name = "textBoxFPGAPath";
            this.textBoxFPGAPath.ReadOnly = true;
            this.textBoxFPGAPath.Size = new System.Drawing.Size(472, 35);
            this.textBoxFPGAPath.TabIndex = 13;
            this.textBoxFPGAPath.Tag = "FPGAPath";
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(221)))), ((int)(((byte)(236)))));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSystem,
            this.menuConfiguration,
            this.reportToolStripMenuItem,
            this.menuAbout});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1469, 25);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuSystem
            // 
            this.menuSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemLogin,
            this.menuItemUserManager,
            this.menuItemChangePwd,
            this.menuItemLogout,
            this.toolStripSeparator1,
            this.menuItemRestart,
            this.menuItemQuit});
            this.menuSystem.Name = "menuSystem";
            this.menuSystem.Size = new System.Drawing.Size(44, 21);
            this.menuSystem.Text = "系统";
            // 
            // menuItemLogin
            // 
            this.menuItemLogin.Name = "menuItemLogin";
            this.menuItemLogin.Size = new System.Drawing.Size(180, 22);
            this.menuItemLogin.Text = "登录";
            this.menuItemLogin.Click += new System.EventHandler(this.menuItemLogin_Click);
            // 
            // menuItemUserManager
            // 
            this.menuItemUserManager.Name = "menuItemUserManager";
            this.menuItemUserManager.Size = new System.Drawing.Size(180, 22);
            this.menuItemUserManager.Text = "用户管理";
            this.menuItemUserManager.Click += new System.EventHandler(this.menuItemUserManager_Click);
            // 
            // menuItemChangePwd
            // 
            this.menuItemChangePwd.Name = "menuItemChangePwd";
            this.menuItemChangePwd.Size = new System.Drawing.Size(180, 22);
            this.menuItemChangePwd.Text = "修改密码";
            this.menuItemChangePwd.Click += new System.EventHandler(this.menuItemChangePwd_Click);
            // 
            // menuItemLogout
            // 
            this.menuItemLogout.Name = "menuItemLogout";
            this.menuItemLogout.Size = new System.Drawing.Size(180, 22);
            this.menuItemLogout.Text = "注销";
            this.menuItemLogout.Click += new System.EventHandler(this.menuItemLogout_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // menuItemQuit
            // 
            this.menuItemQuit.Name = "menuItemQuit";
            this.menuItemQuit.Size = new System.Drawing.Size(180, 22);
            this.menuItemQuit.Text = "退出";
            this.menuItemQuit.Click += new System.EventHandler(this.menuItemQuit_Click);
            // 
            // menuConfiguration
            // 
            this.menuConfiguration.Name = "menuConfiguration";
            this.menuConfiguration.Size = new System.Drawing.Size(44, 21);
            this.menuConfiguration.Text = "设置";
            this.menuConfiguration.Click += new System.EventHandler(this.menuConfiguration_Click);
            // 
            // reportToolStripMenuItem
            // 
            this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            this.reportToolStripMenuItem.Size = new System.Drawing.Size(68, 21);
            this.reportToolStripMenuItem.Text = "数据回忆";
            this.reportToolStripMenuItem.Click += new System.EventHandler(this.reportToolStripMenuItem_Click);
            // 
            // menuAbout
            // 
            this.menuAbout.Name = "menuAbout";
            this.menuAbout.Size = new System.Drawing.Size(44, 21);
            this.menuAbout.Text = "关于";
            this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
            // 
            // about
            // 
            this.about.Name = "about";
            this.about.Size = new System.Drawing.Size(180, 22);
            this.about.Text = "About";
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // buttonDownload
            // 
            this.buttonDownload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonDownload.Font = new System.Drawing.Font("宋体", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonDownload.Location = new System.Drawing.Point(481, 703);
            this.buttonDownload.Name = "buttonDownload";
            this.buttonDownload.Size = new System.Drawing.Size(60, 25);
            this.buttonDownload.TabIndex = 1;
            this.buttonDownload.Text = "开始";
            this.buttonDownload.UseVisualStyleBackColor = true;
            this.buttonDownload.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.buttonDownload);
            this.panel1.Controls.Add(this.buttonCancel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(619, 748);
            this.panel1.TabIndex = 37;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.groupBox1.Controls.Add(this.panel4);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 282);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(0);
            this.groupBox1.Size = new System.Drawing.Size(619, 208);
            this.groupBox1.TabIndex = 42;
            this.groupBox1.TabStop = false;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.buttonOpenPath2);
            this.panel4.Controls.Add(this.buttonOpenPath1);
            this.panel4.Controls.Add(this.textBoxSerial);
            this.panel4.Controls.Add(this.textBoxCPLDPath);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.textBoxFPGAPath);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 14);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(619, 170);
            this.panel4.TabIndex = 37;
            // 
            // buttonOpenPath2
            // 
            this.buttonOpenPath2.Location = new System.Drawing.Point(568, 114);
            this.buttonOpenPath2.Name = "buttonOpenPath2";
            this.buttonOpenPath2.Size = new System.Drawing.Size(49, 23);
            this.buttonOpenPath2.TabIndex = 4;
            this.buttonOpenPath2.Tag = "FPGA";
            this.buttonOpenPath2.Text = "打开";
            this.buttonOpenPath2.UseVisualStyleBackColor = true;
            this.buttonOpenPath2.Click += new System.EventHandler(this.buttonOpenPath_Click);
            // 
            // buttonOpenPath1
            // 
            this.buttonOpenPath1.Location = new System.Drawing.Point(568, 61);
            this.buttonOpenPath1.Name = "buttonOpenPath1";
            this.buttonOpenPath1.Size = new System.Drawing.Size(49, 23);
            this.buttonOpenPath1.TabIndex = 3;
            this.buttonOpenPath1.Tag = "CPLD";
            this.buttonOpenPath1.Text = "打开";
            this.buttonOpenPath1.UseVisualStyleBackColor = true;
            this.buttonOpenPath1.Click += new System.EventHandler(this.buttonOpenPath_Click);
            // 
            // textBoxSerial
            // 
            this.textBoxSerial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.textBoxSerial.Font = new System.Drawing.Font("宋体", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBoxSerial.Location = new System.Drawing.Point(92, 13);
            this.textBoxSerial.Multiline = true;
            this.textBoxSerial.Name = "textBoxSerial";
            this.textBoxSerial.ReadOnly = true;
            this.textBoxSerial.Size = new System.Drawing.Size(472, 22);
            this.textBoxSerial.TabIndex = 11;
            this.textBoxSerial.Tag = "型号";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10F);
            this.label2.Location = new System.Drawing.Point(9, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 14);
            this.label2.TabIndex = 3;
            this.label2.Text = "匹配型号：";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panel3.Controls.Add(this.localFileCheckBox);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.selectButton);
            this.panel3.Controls.Add(this.comboBoxFlashSize);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.comboBoxMode);
            this.panel3.Controls.Add(this.ImmediateCheckBox);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.comboBoxWriteType);
            this.panel3.Controls.Add(this.progressLabel);
            this.panel3.Controls.Add(this.progressBar);
            this.panel3.Controls.Add(this.textBoxBarCode);
            this.panel3.Controls.Add(this.textBoxInputCode);
            this.panel3.Controls.Add(this.downloadInfoLabel);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.buttonDel);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(619, 282);
            this.panel3.TabIndex = 39;
            // 
            // localFileCheckBox
            // 
            this.localFileCheckBox.AutoSize = true;
            this.localFileCheckBox.Location = new System.Drawing.Point(92, 151);
            this.localFileCheckBox.Name = "localFileCheckBox";
            this.localFileCheckBox.Size = new System.Drawing.Size(15, 14);
            this.localFileCheckBox.TabIndex = 52;
            this.localFileCheckBox.UseVisualStyleBackColor = true;
            this.localFileCheckBox.CheckedChanged += new System.EventHandler(this.localFileCheckBox_CheckedChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("宋体", 10F);
            this.label8.Location = new System.Drawing.Point(11, 150);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 14);
            this.label8.TabIndex = 51;
            this.label8.Text = "本地文件：";
            // 
            // selectButton
            // 
            this.selectButton.Location = new System.Drawing.Point(113, 147);
            this.selectButton.Name = "selectButton";
            this.selectButton.Size = new System.Drawing.Size(80, 20);
            this.selectButton.TabIndex = 50;
            this.selectButton.Text = "选择文件";
            this.selectButton.UseVisualStyleBackColor = true;
            this.selectButton.Visible = false;
            this.selectButton.Click += new System.EventHandler(this.selectButton_Click);
            // 
            // comboBoxFlashSize
            // 
            this.comboBoxFlashSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFlashSize.FormattingEnabled = true;
            this.comboBoxFlashSize.Location = new System.Drawing.Point(178, 59);
            this.comboBoxFlashSize.Name = "comboBoxFlashSize";
            this.comboBoxFlashSize.Size = new System.Drawing.Size(80, 20);
            this.comboBoxFlashSize.TabIndex = 49;
            this.comboBoxFlashSize.Visible = false;
            this.comboBoxFlashSize.SelectedIndexChanged += new System.EventHandler(this.ComboBoxFlashSize_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 48;
            this.label5.Text = "模  式：";
            // 
            // comboBoxMode
            // 
            this.comboBoxMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMode.FormattingEnabled = true;
            this.comboBoxMode.Items.AddRange(new object[] {
            "烧录",
            "验证"});
            this.comboBoxMode.Location = new System.Drawing.Point(92, 16);
            this.comboBoxMode.Name = "comboBoxMode";
            this.comboBoxMode.Size = new System.Drawing.Size(80, 20);
            this.comboBoxMode.TabIndex = 47;
            this.comboBoxMode.SelectedIndexChanged += new System.EventHandler(this.comboBoxMode_SelectedIndexChanged);
            // 
            // ImmediateCheckBox
            // 
            this.ImmediateCheckBox.AutoSize = true;
            this.ImmediateCheckBox.Checked = true;
            this.ImmediateCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ImmediateCheckBox.Location = new System.Drawing.Point(178, 61);
            this.ImmediateCheckBox.Name = "ImmediateCheckBox";
            this.ImmediateCheckBox.Size = new System.Drawing.Size(132, 16);
            this.ImmediateCheckBox.TabIndex = 46;
            this.ImmediateCheckBox.Text = "下载完成后自动烧录";
            this.ImmediateCheckBox.UseVisualStyleBackColor = true;
            this.ImmediateCheckBox.CheckedChanged += new System.EventHandler(this.ImmediateCheckBox_CheckedChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(10, 62);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 14);
            this.label7.TabIndex = 45;
            this.label7.Text = "类  型：";
            // 
            // comboBoxWriteType
            // 
            this.comboBoxWriteType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxWriteType.FormattingEnabled = true;
            this.comboBoxWriteType.Location = new System.Drawing.Point(92, 59);
            this.comboBoxWriteType.Name = "comboBoxWriteType";
            this.comboBoxWriteType.Size = new System.Drawing.Size(80, 20);
            this.comboBoxWriteType.TabIndex = 44;
            this.comboBoxWriteType.SelectedIndexChanged += new System.EventHandler(this.comboBoxWriteType_SelectedIndexChanged);
            // 
            // progressLabel
            // 
            this.progressLabel.AutoSize = true;
            this.progressLabel.Location = new System.Drawing.Point(570, 242);
            this.progressLabel.Name = "progressLabel";
            this.progressLabel.Size = new System.Drawing.Size(29, 12);
            this.progressLabel.TabIndex = 37;
            this.progressLabel.Text = "100%";
            // 
            // textBoxBarCode
            // 
            this.textBoxBarCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.textBoxBarCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxBarCode.Font = new System.Drawing.Font("宋体", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBoxBarCode.Location = new System.Drawing.Point(92, 183);
            this.textBoxBarCode.Name = "textBoxBarCode";
            this.textBoxBarCode.ReadOnly = true;
            this.textBoxBarCode.Size = new System.Drawing.Size(472, 15);
            this.textBoxBarCode.TabIndex = 10;
            this.textBoxBarCode.Tag = "型号";
            // 
            // textBoxInputCode
            // 
            this.textBoxInputCode.Font = new System.Drawing.Font("宋体", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBoxInputCode.Location = new System.Drawing.Point(92, 106);
            this.textBoxInputCode.Name = "textBoxInputCode";
            this.textBoxInputCode.Size = new System.Drawing.Size(472, 22);
            this.textBoxInputCode.TabIndex = 0;
            this.textBoxInputCode.Text = "WB7262-A0{102CN} 2C24110570501882 V1.0.2 2024-11-27";
            this.textBoxInputCode.TextChanged += new System.EventHandler(this.textBoxBarCode_TextChanged);
            this.textBoxInputCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxBarCode_KeyDown);
            // 
            // downloadInfoLabel
            // 
            this.downloadInfoLabel.Font = new System.Drawing.Font("宋体", 9F);
            this.downloadInfoLabel.Location = new System.Drawing.Point(12, 219);
            this.downloadInfoLabel.Margin = new System.Windows.Forms.Padding(0);
            this.downloadInfoLabel.Name = "downloadInfoLabel";
            this.downloadInfoLabel.Size = new System.Drawing.Size(500, 20);
            this.downloadInfoLabel.TabIndex = 2;
            this.downloadInfoLabel.Text = "下载进度";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 10F);
            this.label6.Location = new System.Drawing.Point(12, 183);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 14);
            this.label6.TabIndex = 2;
            this.label6.Text = "条码信息：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 10F);
            this.label1.Location = new System.Drawing.Point(10, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 14);
            this.label1.TabIndex = 2;
            this.label1.Text = "输入条码：";
            // 
            // buttonDel
            // 
            this.buttonDel.BackColor = System.Drawing.Color.Transparent;
            this.buttonDel.FlatAppearance.BorderSize = 0;
            this.buttonDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDel.Image = global::SmartBurnAssist.Properties.Resources.delete;
            this.buttonDel.Location = new System.Drawing.Point(567, 106);
            this.buttonDel.Margin = new System.Windows.Forms.Padding(0);
            this.buttonDel.Name = "buttonDel";
            this.buttonDel.Size = new System.Drawing.Size(16, 16);
            this.buttonDel.TabIndex = 35;
            this.buttonDel.UseVisualStyleBackColor = false;
            this.buttonDel.Click += new System.EventHandler(this.buttonDel_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCancel.Font = new System.Drawing.Font("宋体", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonCancel.Location = new System.Drawing.Point(547, 703);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(60, 25);
            this.buttonCancel.TabIndex = 43;
            this.buttonCancel.Text = "取消";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel1,
            this.toolStripStatusLabel3,
            this.statusConnServerLabel,
            this.userLoginLabel,
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2});
            this.statusStrip1.Location = new System.Drawing.Point(0, 773);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1469, 25);
            this.statusStrip1.TabIndex = 39;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // statusLabel1
            // 
            this.statusLabel1.AutoSize = false;
            this.statusLabel1.Name = "statusLabel1";
            this.statusLabel1.Size = new System.Drawing.Size(240, 20);
            this.statusLabel1.Text = "就绪";
            this.statusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(56, 20);
            this.toolStripStatusLabel3.Text = "服务器：";
            // 
            // statusConnServerLabel
            // 
            this.statusConnServerLabel.AutoSize = false;
            this.statusConnServerLabel.Name = "statusConnServerLabel";
            this.statusConnServerLabel.Size = new System.Drawing.Size(200, 20);
            this.statusConnServerLabel.Text = "localhost";
            this.statusConnServerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // userLoginLabel
            // 
            this.userLoginLabel.AutoSize = false;
            this.userLoginLabel.Image = global::SmartBurnAssist.Properties.Resources.user_gray2_x16;
            this.userLoginLabel.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.userLoginLabel.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.userLoginLabel.Name = "userLoginLabel";
            this.userLoginLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.userLoginLabel.Size = new System.Drawing.Size(240, 20);
            this.userLoginLabel.Text = "用户未登录";
            this.userLoginLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(558, 20);
            this.toolStripStatusLabel1.Spring = true;
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.AutoSize = false;
            this.toolStripStatusLabel2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripStatusLabel2.Image")));
            this.toolStripStatusLabel2.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(160, 20);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.textBoxInfo);
            this.panel2.Controls.Add(this.toolStrip1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(846, 748);
            this.panel2.TabIndex = 39;
            // 
            // textBoxInfo
            // 
            this.textBoxInfo.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxInfo.ForeColor = System.Drawing.SystemColors.WindowText;
            this.textBoxInfo.Location = new System.Drawing.Point(0, 25);
            this.textBoxInfo.Name = "textBoxInfo";
            this.textBoxInfo.ReadOnly = true;
            this.textBoxInfo.Size = new System.Drawing.Size(846, 723);
            this.textBoxInfo.TabIndex = 50;
            this.textBoxInfo.Text = "";
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnClear,
            this.btnViewWriteLog});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(846, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnClear
            // 
            this.btnClear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnClear.Image = global::SmartBurnAssist.Properties.Resources.clear_32x32;
            this.btnClear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(23, 22);
            this.btnClear.Text = "清除";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnViewWriteLog
            // 
            this.btnViewWriteLog.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnViewWriteLog.Image = ((System.Drawing.Image)(resources.GetObject("btnViewWriteLog.Image")));
            this.btnViewWriteLog.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnViewWriteLog.Name = "btnViewWriteLog";
            this.btnViewWriteLog.Size = new System.Drawing.Size(84, 22);
            this.btnViewWriteLog.Text = "查看过程日志";
            this.btnViewWriteLog.Click += new System.EventHandler(this.btnViewWriteLog_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 25);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panel2);
            this.splitContainer1.Size = new System.Drawing.Size(1469, 748);
            this.splitContainer1.SplitterDistance = 619;
            this.splitContainer1.TabIndex = 40;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(13, 242);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(551, 18);
            this.progressBar.TabIndex = 36;
            this.progressBar.Value = 100;
            // 
            // menuItemRestart
            // 
            this.menuItemRestart.Name = "menuItemRestart";
            this.menuItemRestart.Size = new System.Drawing.Size(180, 22);
            this.menuItemRestart.Text = "重启";
            this.menuItemRestart.Click += new System.EventHandler(this.menuItemRestart_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1469, 798);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(200, 100);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "板件烧录助手";
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.Move += new System.EventHandler(this.MainForm_Move);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxCPLDPath;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxFPGAPath;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem about;
        private System.Windows.Forms.ToolStripMenuItem menuAbout;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button buttonDownload;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel1;
        private System.Windows.Forms.RichTextBox textBoxInfo;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnClear;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TextBox textBoxSerial;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonOpenPath2;
        private System.Windows.Forms.Button buttonOpenPath1;
        private System.Windows.Forms.ToolStripMenuItem menuSystem;
        private System.Windows.Forms.ToolStripMenuItem menuItemLogin;
        private System.Windows.Forms.ToolStripMenuItem menuItemLogout;
        private System.Windows.Forms.ToolStripMenuItem menuItemQuit;
        private System.Windows.Forms.ToolStripStatusLabel userLoginLabel;
        private System.Windows.Forms.ToolStripMenuItem menuConfiguration;
        private System.Windows.Forms.ToolStripButton btnViewWriteLog;
        private System.Windows.Forms.ToolStripMenuItem menuItemChangePwd;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripMenuItem menuItemUserManager;
        private System.Windows.Forms.ToolStripStatusLabel statusConnServerLabel;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button selectButton;
        private System.Windows.Forms.ComboBox comboBoxFlashSize;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboBoxMode;
        private System.Windows.Forms.CheckBox ImmediateCheckBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboBoxWriteType;
        private System.Windows.Forms.Label progressLabel;
        private CustomProgressBar progressBar;
        private System.Windows.Forms.TextBox textBoxBarCode;
        private System.Windows.Forms.TextBox textBoxInputCode;
        private System.Windows.Forms.Label downloadInfoLabel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonDel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.CheckBox localFileCheckBox;
        private System.Windows.Forms.ToolStripMenuItem menuItemRestart;
    }
}

