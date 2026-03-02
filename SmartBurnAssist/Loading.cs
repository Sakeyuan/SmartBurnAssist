using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartBurnAssist
{
    public class Loading : Form
    {
        private IContainer components = null;
        private PictureBox pictureBox1;

        public bool AutoClose { get; set; }

        /// <summary>
        /// 获取或设置loading 图片的大小。最大为(256,256)
        /// </summary>
        public Size ImageSize
        {
            get
            {
                return this.pictureBox1.Size;
            }
            set
            {
                var size = value;
                if (size.Width > 0 && size.Height > 0 && size.Width < 256 && size.Height < 256)
                {
                    this.pictureBox1.Size = value;
                }
            }
        }
        /// <summary>
        /// 获取或设置loading 图片的背景颜色
        /// </summary>
        public Color ImageBackColor
        {
            get
            {
                return this.pictureBox1.BackColor;
            }
            set
            {
                this.pictureBox1.BackColor = value;
            }
        }
        /// <summary>
        /// 获取或设置loading 图片，推荐用 GIF 动图, 可以用Properties.Resources.xxx，也可以用Image.FromFile加载图片
        /// </summary>
        public Image Image
        {
            get
            {
                return this.pictureBox1.Image;
            }
            set
            {
                this.pictureBox1.Image = value;
            }
        }

        /// <summary>
        /// 在loading过程中需要运行的事件
        /// </summary>
        public event Action LoadingEventHandle;

        public Loading(Form owner)
        {
            InitializeComponent();
            this.Owner = owner;
            this.AutoSize = false;
            this.AutoScaleMode = AutoScaleMode.None;
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.AllowTransparency = true;
            //this.Opacity = 0.8;
            this.BackColor = Color.Lime;
            this.TransparencyKey = Color.Lime;
            //pictureBox1.BackColor = Color.White;

            // 设置为分层窗体
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            this.UpdateStyles();
        }

        /// <summary>
        /// 从文件设置背景图片
        /// </summary>
        /// <param name="imgfile">图片文件路径</param>
        public void SetImage(string imgfile)
        {
            this.pictureBox1.Image = Image.FromFile(imgfile);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (this.Owner != null)
            {
                this.Location = new Point(
                    this.Owner.Left + (this.Owner.Width - this.Width) / 2,
                    this.Owner.Top + (this.Owner.Height - this.Height) / 2
                );
                //this.Owner.Enabled = false;
            }

            // load 后，再调整一下 pictureBox 的 location 使其居中
            pictureBox1.Location = new Point(
                    (this.Width - pictureBox1.Width) / 2,
                    (this.Height - pictureBox1.Height) / 2
            );

            if (this.Modal) AutoClose = true;

            Task.Factory.StartNew(() => {
                if (LoadingEventHandle != null)
                {
                    LoadingEventHandle();
                }

                if (AutoClose)
                {
                    this.BeginInvoke(new Action(() => { Close(); }));
                }
            });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // TODO: User Paint
            //
        }

        protected override CreateParams CreateParams
        {
            get
            {
                // 让蒙层窗体忽略鼠标点击，可以通过修改窗体的样式来实现。
                const int WS_EX_TRANSPARENT = 0x20;
                const int WS_EX_LAYERED = 0x80000;
                const int WS_EX_NOACTIVATE = 0x08000000;

                var cp = base.CreateParams;
                cp.ExStyle |= WS_EX_TRANSPARENT | WS_EX_LAYERED | WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            if (!e.Cancel && this.Owner != null)
            {
                //this.Owner.Enabled = true;
            }
        }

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
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Loading));
            this.pictureBox1 = new PictureBox();
            ((ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            //
            // pictureBox1
            //
            this.pictureBox1.BackColor = Color.Transparent;
            this.pictureBox1.Image = ((Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new Point(96, 96);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(64, 64);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            //
            // Loading
            //
            this.AutoScaleDimensions = new SizeF(6F, 12F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(256, 256);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Loading";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = SizeGripStyle.Hide;
            this.StartPosition = FormStartPosition.CenterParent;
            ((ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
