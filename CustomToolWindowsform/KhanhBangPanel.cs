using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomToolWindowsform
{
    public class KhanhBangPanel:Panel
    {
        private int borderRadius = 30;
        private float gradientDeg = 90f;
        private Color gradientTopColor = ColorTranslator.FromHtml("#12dba8");
        private Color gradientBottomColor = ColorTranslator.FromHtml("#e722ef");

        public KhanhBangPanel()
        {
            this.BackColor = Color.White;
            this.ForeColor = Color.Black;
            this.Size = new Size(350, 200);
        }

        public int BorderRadius { get => borderRadius; set { borderRadius = value; this.Invalidate(); } }
        public float GradientDeg { get => gradientDeg; set { gradientDeg = value; this.Invalidate(); } }
        public Color GradientTopColor { get => gradientTopColor; set { gradientTopColor = value; this.Invalidate(); } }
        public Color GradientBottomColor {
            get => gradientBottomColor;
            set { gradientBottomColor = value; this.Invalidate(); }
            }

        private GraphicsPath GetKhanhBangPath(RectangleF rectangle, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(rectangle.Width-radius, rectangle.Height-radius, radius, radius, 0, 90);
            path.AddArc(rectangle.X, rectangle.Height-radius, radius, radius, 90, 90);
            path.AddArc(rectangle.X, rectangle.Y, radius, radius, 180, 90);
            path.AddArc(rectangle.Width - radius, rectangle.Y, radius, radius, 270, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, gradientTopColor, gradientBottomColor, gradientDeg);
            Graphics graphics = e.Graphics;
            graphics.FillRectangle(brush, this.ClientRectangle);

            //radius
            RectangleF rectangle = new RectangleF(0, 0, this.Width, this.Height);
            if (borderRadius > 1)
            {
                using (GraphicsPath path = GetKhanhBangPath(rectangle, borderRadius))
                {
                    using (Pen pen = new Pen(this.Parent.BackColor, 2))
                    {
                        this.Region = new Region(path);
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            }
            else
            {
                this.Region = new Region(rectangle);
            }

        }
    }
}
