using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomToolWindowsform
{
    public class Rectangle
    {
        private float x,y,width, height, radius;
        private Point location;
        private GraphicsPath graphics;

        public Rectangle( float width, float height, float radius, float x = 0F, float y = 0F)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
            this.radius = radius;
            if(radius < 1)
            {
                graphics.AddArc(new System.Drawing.RectangleF(x, y, 2F*radius, 2F*radius),180F,90F);
                graphics.AddArc(new System.Drawing.RectangleF(width-(2F*radius)-1F,x,2F*radius, 2F*radius),270F,90F);
                graphics.AddArc(new System.Drawing.RectangleF(width-(2F*radius)-1F,height-(2F*radius)-1F, 2F*radius, 2F*radius),0F,90F);
                graphics.AddArc(new System.Drawing.RectangleF(x,height-(2F*radius)-1F, 2F*radius, 2F*radius),90F,90F);
                graphics.CloseAllFigures();
            }    

        }

        public GraphicsPath path => graphics;
        public RectangleF rectangle => new RectangleF(x, y, width, height);
        public float Radius
        {
            get
            {
                return radius;
            }
            set
            {
                radius = value;
            }
        }

    }
}
