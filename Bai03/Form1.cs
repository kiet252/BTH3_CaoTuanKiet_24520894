using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai03
{
    public partial class FormChangeColor : Form
    {
        public FormChangeColor()
        {
            InitializeComponent();
        }

        private void bChangeColor_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            int NewRed = random.Next(0, 256);
            int NewGreen = random.Next(0, 256);
            int NewBlue = random.Next(0, 256);

            this.BackColor = Color.FromArgb(NewRed, NewGreen, NewBlue);
        }
    }
}
