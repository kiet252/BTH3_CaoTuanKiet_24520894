using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai02
{
    public partial class FormPaintEvent : Form
    {
        public FormPaintEvent()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        { 
            Random random = new Random();
            int RandomX = random.Next(0, 500);
            int RandomY = random.Next(0, 500);
            lblPaintEvent.Location = new Point(RandomX, RandomY);

            int NewRed = random.Next(0, 256);
            int NewGreen = random.Next(0, 256);
            int NewBlue = random.Next(0, 256);

            lblPaintEvent.ForeColor = Color.FromArgb(NewRed, NewGreen, NewBlue);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Update();
        }
    }
}
