using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace WinFormsApp1
{   

    abstract class Shape
    {
        protected int x, y;
        protected static int R;
        protected bool mov = false;
        public bool IsMoving
        {
            set { bool mov = value; }
            get { return mov; }
        }
        public int X
        {
            set { int x = value; }
            get { return x; }
        }
        public int Y
        {
            set { int y = value; }
            get { return y; }
        }
        public Shape(int xx, int yy)
        {
            x = xx; y = yy;
        }
        static Shape()
        {
            R = 100;
        }
        public abstract void Draw(Graphics g);
        public abstract bool Isinside(int Curx, int Cury);
    }
    class Circle : Shape
    {
        public Circle(int xx, int yy) : base(xx, yy) { }
        public override void Draw(Graphics g) {
            g.DrawEllipse(new Pen(Color.Red), x-R/2, y-R/2, R, R);
        }
        public override bool Isinside(int Curx, int Cury)
        {
            if(Math.Pow(Curx, 2) + Math.Pow(Cury,2) <= Math.Pow(R, 2))
            {
                return true;
            }
            return false;
        }
    }

    class Triangle : Shape
    {
        public Triangle(int xx, int yy) : base(xx, yy) { }
        public override void Draw(Graphics g)
        {
            double a = (R * Math.Sqrt(3));
            int y1 = y + R / 2;
            int x1 = Convert.ToInt32(x - a / 2);
            int y2 = y - R;
            int x3 = Convert.ToInt32(x + a / 2);
            g.DrawLine(new Pen(Color.Red), x, y1, x1, y2);
            g.DrawLine(new Pen(Color.Red), x, y1, x3, y2);
            g.DrawLine(new Pen(Color.Red), x1, y2, x3, y2);
        }
        public override bool Isinside(int Curx, int Cury)
        {
            double a = R * Math.Sqrt(3);
            double y1 = this.y - R / 2;
            double x1 = this.x - a / 2;
            double y2 = this.y + R;
            double x3 = this.x + a / 2;
            if((Cury > y1) && (Cury - y1 <= Math.Sqrt(3) * y2) && (Cury - y1 <= Math.Sqrt(3) * y2))
            {
                return true;
            }
            return false;
        }
    }

    class Square : Shape
    {
        public Square(int xx, int yy) : base(xx, yy) { }
        public override void Draw(Graphics g) {
            int a = (int)(R / Math.Sqrt(2));
            int x1 = this.x - a / 2;
            int x2 = this.x + a / 2;
            int y1 = this.y - a / 2;
            int y2 = this.y + a / 2;
            g.DrawLine(new Pen(Color.Red), x1, y1, x2, y1);
            g.DrawLine(new Pen(Color.Red), x1, y1, x1, y2);
            g.DrawLine(new Pen(Color.Red), x2, y2, x2, y1);
            g.DrawLine(new Pen(Color.Red), x2, y2, x1, y2);
        }
        public override bool Isinside(int Curx, int Cury)
        {
            double a = R / Math.Sqrt(2);
            double x1 = this.x - a / 2;
            double x2 = this.x + a / 2;
            double y1 = this.y - a / 2;
            double y2 = this.y + a / 2;
            if ((Curx >= x1) && (Curx <= x2 ) && (Cury >= y1) && (Cury <= y2))
            {
                return true;
            }
            return false;
        }

    }

}
