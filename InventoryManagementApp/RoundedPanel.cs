using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace InventoryManagementApp
{
    public class RoundedPanel : Panel
    {
        public int CornerRadius { get; set; } = 20;
        public Color ShadowColor { get; set; } = Color.FromArgb(100, 0, 0, 0);
        public int ShadowDepth { get; set; } = 5;

        public RoundedPanel()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint |
                         ControlStyles.DoubleBuffer |
                         ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Create graphics path for rounded rectangle
            GraphicsPath path = new GraphicsPath();
            Rectangle shadowRect = new Rectangle(ShadowDepth, ShadowDepth,
                                               Width - ShadowDepth * 2,
                                               Height - ShadowDepth * 2);

            // Draw shadow
            for (int i = 0; i < ShadowDepth; i++)
            {
                Rectangle shadow = new Rectangle(i, i, Width - i * 2, Height - i * 2);
                using (GraphicsPath shadowPath = CreateRoundedPath(shadow, CornerRadius))
                {
                    using (Pen shadowPen = new Pen(Color.FromArgb(50 - i * 10, ShadowColor), 1))
                    {
                        e.Graphics.DrawPath(shadowPen, shadowPath);
                    }
                }
            }

            // Draw main panel
            Rectangle mainRect = new Rectangle(0, 0, Width - ShadowDepth, Height - ShadowDepth);
            using (GraphicsPath mainPath = CreateRoundedPath(mainRect, CornerRadius))
            {
                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    e.Graphics.FillPath(brush, mainPath);
                }

                // Draw border
                if (this.BorderStyle != BorderStyle.None)
                {
                    using (Pen borderPen = new Pen(this.ForeColor, 1))
                    {
                        e.Graphics.DrawPath(borderPen, mainPath);
                    }
                }
            }
        }

        private GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}