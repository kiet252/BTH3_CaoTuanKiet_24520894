using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBoxNum1_TextChanged(object sender, EventArgs e)
        {
            errorProviderNum1.Clear();
            if (!double.TryParse(textBoxNum1.Text, out double Num1))
            {
                errorProviderNum1.SetError(textBoxNum1, "Số thứ nhất không hợp lệ! Xin hãy nhập lại.");
            }
        }

        private void textBoxNum2_TextChanged(object sender, EventArgs e)
        {
            errorProviderNum2.Clear();
            if (!double.TryParse(textBoxNum2.Text, out double Num2))
            {
                errorProviderNum2.SetError(textBoxNum2, "Số thứ hai không hợp lệ! Xin hãy nhập lại.");
            }
        }

        private void buttonCong_Click(object sender, EventArgs e)
        {
            double Num1, Num2;
            if (!double.TryParse(textBoxNum1.Text, out Num1) || !double.TryParse(textBoxNum2.Text, out Num2))
            {
                MessageBox.Show("Số đã nhập không hợp lệ! Xin hãy nhập lại.", "Không hợp lệ!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            textBoxAnswer.Text = Num1 + " + " + Num2 + " = " + (Num1 + Num2);
        }

        private void buttonTru_Click(object sender, EventArgs e)
        {
            double Num1, Num2;
            if (!double.TryParse(textBoxNum1.Text, out Num1) || !double.TryParse(textBoxNum2.Text, out Num2))
            {
                MessageBox.Show("Số đã nhập không hợp lệ! Xin hãy nhập lại.", "Không hợp lệ!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            textBoxAnswer.Text = Num1 + " - " + Num2 + " = " + (Num1 - Num2);
        }

        private void buttonNhan_Click(object sender, EventArgs e)
        {
            double Num1, Num2;
            if (!double.TryParse(textBoxNum1.Text, out Num1) || !double.TryParse(textBoxNum2.Text, out Num2))
            {
                MessageBox.Show("Số đã nhập không hợp lệ! Xin hãy nhập lại.", "Không hợp lệ!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            textBoxAnswer.Text = Num1 + " x " + Num2 + " = " + (Num1 * Num2);
        }

        private void buttonChia_Click(object sender, EventArgs e)
        {
            double Num1, Num2;
            if (!double.TryParse(textBoxNum1.Text, out Num1) || !double.TryParse(textBoxNum2.Text, out Num2))
            {
                MessageBox.Show("Số đã nhập không hợp lệ! Xin hãy nhập lại.", "Không hợp lệ!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            textBoxAnswer.Text = Num1 + " / " + Num2 + " = " + (Num1 / Num2);
        }
    }
}
