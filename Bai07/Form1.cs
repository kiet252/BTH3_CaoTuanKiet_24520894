using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai07
{
    public partial class Form1 : Form
    {
        private int[,] TinhTrangGhe = new int[3, 5];
        private Button[,] Ghe = new Button[3, 5];

        private const int GiaVeLoA = 5000;
        private const int GiaVeLoB = 6500;
        private const int GiaVeLoC = 8000;
        public Form1()
        {
            InitializeComponent();
            AddSeat();
        }
        private void AddSeat()
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    int seatNumber = row * 5 + col + 1;
                    string buttonName = $"buttonSeat{seatNumber}";
                    Ghe[row, col] = this.Controls.Find(buttonName, true).FirstOrDefault() as Button;
                }
            }
        }
        private void SelectSeat(Point ViTriGhe)
        {
            int i = ViTriGhe.X;
            int j = ViTriGhe.Y;

            Ghe[i, j].BackColor = Color.Blue;
            TinhTrangGhe[ViTriGhe.X, ViTriGhe.Y] = 1;
        }
        private void UnselectSeat(Point ViTriGhe)
        {
            int i = ViTriGhe.X;
            int j = ViTriGhe.Y;

            Ghe[i, j].BackColor = Color.Transparent;
            TinhTrangGhe[ViTriGhe.X, ViTriGhe.Y] = 0;
        }

        private void OccupySeat(Point ViTriGhe)
        {
            int i = ViTriGhe.X;
            int j = ViTriGhe.Y;

            TinhTrangGhe[i, j] = 2;
            Ghe[i, j].BackColor = Color.Yellow;
        }

        private void ThaoTacGhe(Point ViTriGhe)
        {
            switch (TinhTrangGhe[ViTriGhe.X, ViTriGhe.Y])
            {
                case 0:
                    SelectSeat(ViTriGhe);
                    break;
                case 1:
                    UnselectSeat(ViTriGhe);
                    break;
                case 2:
                    MessageBox.Show("Ghế " + ((ViTriGhe.X * 5) + ViTriGhe.Y + 1) + " đã có người đặt!", "Có người đặt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }

        private void buttonSeat1_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(0, 0));
        }

        private void buttonSeat2_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(0, 1));
        }

        private void buttonSeat3_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(0, 2));
        }

        private void buttonSeat4_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(0, 3));
        }

        private void buttonSeat5_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(0, 4));
        }

        private void buttonSeat6_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(1, 0));
        }

        private void buttonSeat7_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(1, 1));
        }

        private void buttonSeat8_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(1, 2));
        }

        private void buttonSeat9_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(1, 3));
        }

        private void buttonSeat10_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(1, 4));
        }

        private void buttonSeat11_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(2, 0));
        }

        private void buttonSeat12_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(2, 1));
        }

        private void buttonSeat13_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(2, 2));
        }

        private void buttonSeat14_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(2, 3));
        }

        private void buttonSeat15_Click(object sender, EventArgs e)
        {
            ThaoTacGhe(new Point(2, 4));
        }

        private void buttonChon_Click(object sender, EventArgs e)
        {
            int TongTien = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    switch (i)
                    {
                        case 0:
                            if (TinhTrangGhe[i, j] == 1)
                            {
                                TongTien += GiaVeLoA;
                                OccupySeat(new Point(i, j));
                            }
                            break;
                        case 1:
                            if (TinhTrangGhe[i, j] == 1)
                            {
                                TongTien += GiaVeLoB;
                                OccupySeat(new Point(i, j));
                            }
                            break;
                        case 2:
                            if (TinhTrangGhe[i, j] == 1)
                            {
                                TongTien += GiaVeLoC;
                                OccupySeat(new Point(i, j));
                            }
                            break;
                    }
                }
            }

            labelThanhTienDisplay.Text = TongTien.ToString();
        }

        private void buttonHuyBo_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (TinhTrangGhe[i, j] == 1)
                    {
                        UnselectSeat(new Point(i, j));
                    }
                }
            }

            labelThanhTienDisplay.Text = "0";
        }

        private void buttonKetThuc_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
