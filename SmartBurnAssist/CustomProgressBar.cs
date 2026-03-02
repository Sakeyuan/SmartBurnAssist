using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartBurnAssist
{
    public class CustomProgressBar : ProgressBar
    {
        private int blockPosition = 0;
        private int blockWidth = 120;
        private int direction = 1; // 1 for right, -1 for left

        private int highlightWidth = 60;   // 高亮块的宽度
        private int highlightPosition = -60; // 高亮块的位置
        private int highlightIntervalTick = 0;

        private bool _enableWaiForStyle = false;

        private Timer animationTimer = null;

        public CustomProgressBar()
        {
            this.DoubleBuffered = true; // 减少闪烁
            this.SetStyle(ControlStyles.UserPaint, true); // 启用自定义绘制
            this.Size = new Size(200, 23);

            animationTimer = new Timer();
            animationTimer.Interval = 10; // 控制速度
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        public void Reset()
        {
            blockPosition = 0;
            direction = 1;
            highlightPosition = 0 - highlightWidth;
            EnableWaitForStyle = false;
            Value = 0;
        }

        [Category("Appearance")] // 在属性窗口中的分类
        [Description("使用等待模式")] // 属性的描述
        [DefaultValue(false)] // 默认值
        public bool EnableWaitForStyle 
        { 
            get => _enableWaiForStyle; 
            set 
            {
                if (value != _enableWaiForStyle)
                {
                    _enableWaiForStyle = value;
                    this.Invalidate();
                }
            }
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (EnableWaitForStyle) // 仅在 EnableWaitForStyle == true 时运行动画
            {
                // 更新绿色块的位置
                blockPosition += direction * 5; // 控制移动速度

                // 边界检测
                if (blockPosition + blockWidth > this.Width)
                {
                    blockPosition = this.Width - blockWidth;
                    direction = -1; // 反向
                }
                else if (blockPosition < 0)
                {
                    blockPosition = 0;
                    direction = 1; // 反向
                }

                this.Invalidate(); // 触发重绘
            }
            else if (Value > 0 && Value < Maximum)
            {
                highlightIntervalTick++;
                if (highlightIntervalTick <= 70) return;  // 一个循环结束后等待一下后再重新开始
                // 更新高亮块的位置
                highlightPosition += direction * 3; // 控制移动速度

                // 边界检测
                int fillWidth = (int)((double)Value / Maximum * this.Width);
                if (highlightPosition > fillWidth)
                {
                    highlightPosition = 0 - highlightWidth;
                    highlightIntervalTick = 0;
                }
                direction = 1;

                this.Invalidate(); // 触发重绘
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (EnableWaitForStyle)
            {
                // 绘制系统进度条背景
                ProgressBarRenderer.DrawHorizontalBar(e.Graphics, ClientRectangle);

                // 计算滑块的位置和大小
                Rectangle blockRect = new Rectangle(blockPosition, 0, blockWidth, this.Height);

                // 使用系统样式绘制进度块
                ProgressBarRenderer.DrawHorizontalChunks(e.Graphics, blockRect);
            }
            else
            {
                // 使用系统默认的进度条绘制逻辑
                ProgressBarRenderer.DrawHorizontalBar(e.Graphics, ClientRectangle);

                // 计算进度填充区域
                int fillWidth = (int)((double)Value / Maximum * this.Width);
                Rectangle fillRect = new Rectangle(0, 0, fillWidth, this.Height);

                // 绘制进度填充区域（系统样式）
                if (fillWidth > 0)
                {
                    ProgressBarRenderer.DrawHorizontalChunks(e.Graphics, fillRect);
                }

                // 绘制高亮块
                if (Value > 0 && Value < Maximum)
                {
                    Rectangle highlightRect = new Rectangle(highlightPosition, 0, highlightWidth, this.Height);

                    // 使用半透明的白色作为高亮块
                    using (var brush = new LinearGradientBrush(highlightRect,
                                                               Color.FromArgb(128, Color.White), // 半透明白色
                                                               Color.FromArgb(0, Color.White),   // 完全透明
                                                               LinearGradientMode.Horizontal))   // 水平渐变
                    {

                        ColorBlend blend = new ColorBlend();
                        blend.Colors = new Color[] {
                            Color.FromArgb(0, Color.White),
                            Color.FromArgb(80, Color.White),
                            Color.FromArgb(128, Color.White),
                            Color.FromArgb(80, Color.White),
                            Color.FromArgb(0, Color.White)
                        };
                        blend.Positions = new float[] { 0.0f, 0.25f, 0.5f, 0.75f, 1.0f };
                        brush.InterpolationColors = blend;
                        e.Graphics.SetClip(fillRect);
                        e.Graphics.FillRectangle(brush, highlightRect);
                        e.Graphics.ResetClip();
                    }
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (animationTimer != null)
                {
                    animationTimer.Stop();
                    animationTimer.Dispose();
                    animationTimer = null;
                }
            }
            base.Dispose(disposing);
        }
    }
}

