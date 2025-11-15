using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Bai09
{
    public partial class FormNhapTTSV : Form
    {
        public FormNhapTTSV()
        {
            InitializeComponent();
        }

        private void buttonLuuThongTin_Click(object sender, EventArgs e)
        {
            if (textBoxMaSV.Text == "" || textBoxHoTen.Text == "")
            {
                MessageBox.Show("Xin hãy nhập đầy đủ thông tin!", "Thiếu thông tin!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string GioiTinh;

            if (checkBoxNam.Checked)
            {
                GioiTinh = "Nam";
            } else if (checkBoxNu.Checked) 
            {
                GioiTinh = "Nữ";
            }
            else
            {
                GioiTinh = string.Empty;
            }

            dataGridViewTTSV.Rows.Add(textBoxMaSV.Text, textBoxHoTen.Text, comboBoxChuyenNganh.Text, GioiTinh, listBoxDanhSachMonDaChon.Items.Count);
        }

        private void checkBoxNu_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxNu.Checked && checkBoxNam.Checked)
            {
                checkBoxNam.Checked = false;
            }
        }

        private void checkBoxNam_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxNu.Checked && checkBoxNam.Checked)
            {
                checkBoxNu.Checked = false;
            }
        }

        private void buttonXoaChon_Click(object sender, EventArgs e)
        {
            listBoxDanhSachMonChon.SelectedIndices.Clear();
            listBoxDanhSachMonDaChon.SelectedIndices.Clear();
        }

        private void buttonChoose_Click(object sender, EventArgs e)
        {
            if (listBoxDanhSachMonChon.SelectedItems.Count > 0)
            {
                foreach (int index in listBoxDanhSachMonChon.SelectedIndices)
                {
                    listBoxDanhSachMonDaChon.Items.Add(listBoxDanhSachMonChon.Items[index]);
                }

                ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(listBoxDanhSachMonChon);
                selectedItems = listBoxDanhSachMonChon.SelectedItems;

                for (int i = selectedItems.Count - 1; i >= 0; i--)
                    listBoxDanhSachMonChon.Items.Remove(selectedItems[i]);
            }
        }

        private void buttonUnselect_Click(object sender, EventArgs e)
        {
            if (listBoxDanhSachMonDaChon.SelectedItems.Count > 0)
            {
                foreach (int index in listBoxDanhSachMonDaChon.SelectedIndices)
                {
                    listBoxDanhSachMonChon.Items.Add(listBoxDanhSachMonDaChon.Items[index]);
                }

                ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(listBoxDanhSachMonChon);
                selectedItems = listBoxDanhSachMonDaChon.SelectedItems;

                for (int i = selectedItems.Count - 1; i >= 0; i--)
                    listBoxDanhSachMonDaChon.Items.Remove(selectedItems[i]);
            }
        }

        private void FormNhapTTSV_Load(object sender, EventArgs e)
        {
            comboBoxChuyenNganh.DropDownStyle = ComboBoxStyle.DropDownList;
        }
    }
}
