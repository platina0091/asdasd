using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        Circle c;
        Triangle t;
        Square s;

        public Form1()
        {
            InitializeComponent();
            c = new Circle(200, 200);
            t = new Triangle(200, 200);
            s = new Square(200, 200);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (s.Isinside(e.X, e.Y))
            {
                s.IsMoving = true;
            }
        }



        private void Form1_Paint_1(object sender, PaintEventArgs e)
        {
            c.Draw(e.Graphics);
            t.Draw(e.Graphics);
            s.Draw(e.Graphics);
        }


        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (s.IsMoving)
            {
                s.X = e.X;
                s.Y = e.Y;
                Refresh();
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            s.IsMoving = false;
        }
    }
}
