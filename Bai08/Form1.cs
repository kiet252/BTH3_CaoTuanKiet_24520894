using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai08
{
    public partial class Form1 : Form
    {
        private Int64 TongTien = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonThemHoacUpdate_Click(object sender, EventArgs e)
        {
            bool AlreadyExist = false;
            Int64 SoTienTK = 0;

            if (textBoxSTK.Text == "" || textBoxTenKH.Text == "" || textBoxDiaChiKH.Text == "" || textBoxSoTienTK.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thiếu thông tin!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Int64.TryParse(textBoxSoTienTK.Text, out SoTienTK) || SoTienTK < 0)
            {
                MessageBox.Show("Số tiền trong tài khoản không hợp lệ! Xin hãy nhập lại.", "Số tiền không hợp lệ!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            

            foreach (ListViewItem item in listViewDanhSachTK.Items)
            {
                if (item.SubItems[1].Text == textBoxSTK.Text) 
                {
                    AlreadyExist = true;
                    TongTien -= Int64.Parse(item.SubItems[4].Text);
                    item.SubItems[4].Text = textBoxSoTienTK.Text;
                    TongTien += SoTienTK;
                    MessageBox.Show("Cập nhật dữ liệu thành công!", "Cập nhật!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;  
                }
            }

            if (!AlreadyExist)
            {
                ListViewItem NewSTK = new ListViewItem((listViewDanhSachTK.Items.Count + 1).ToString());
                NewSTK.SubItems.Add(textBoxSTK.Text);
                NewSTK.SubItems.Add(textBoxTenKH.Text);
                NewSTK.SubItems.Add(textBoxDiaChiKH.Text);
                NewSTK.SubItems.Add(textBoxSoTienTK.Text);

                TongTien += SoTienTK;

                listViewDanhSachTK.Items.Add(NewSTK);
                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thêm mới!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            labelTongTienDisplay.Text = TongTien.ToString();
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            bool Exist = false;

            if (textBoxSTK.Text == "")
            {
                MessageBox.Show("Vui lòng nhập số tài khoản cần xóa!", "Thiếu thông tin!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (ListViewItem item in listViewDanhSachTK.Items)
            {
                if (item.SubItems[1].Text == textBoxSTK.Text)
                {
                    DialogResult = MessageBox.Show("Bạn có chắc muốn xóa số tài khoản " + textBoxSTK.Text + " không?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (DialogResult == DialogResult.Yes)
                    {
                        listViewDanhSachTK.Items.Remove(item);
                    }
                    Exist = true;
                    break;
                }
            }

            if (!Exist)
            {
                MessageBox.Show("Số tài khoản cần xóa không tồn tại!", "Không tồn tại!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listViewDanhSachTK_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewDanhSachTK.SelectedItems.Count > 0)
            {
                ListViewItem CurrentChosenItem = listViewDanhSachTK.Items[listViewDanhSachTK.SelectedIndices[0]];
                
                textBoxSTK.Text = CurrentChosenItem.SubItems[1].Text;
                textBoxTenKH.Text = CurrentChosenItem.SubItems[2].Text;
                textBoxDiaChiKH.Text = CurrentChosenItem.SubItems[3].Text;
                textBoxSoTienTK.Text = CurrentChosenItem.SubItems[4].Text;
            }
        }

        private void buttonThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
