using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai01
{
    public partial class FormLifeCycleDisplayer : Form
    {
        public FormLifeCycleDisplayer()
        {
            InitializeComponent();
            lbEventDisplayer.Items.Add(this.Name + ": Form được khởi tạo!");
        }

        private void FormLifeCycleDisplayer_Activated(object sender, EventArgs e)
        {
            lbEventDisplayer.Items.Add(this.Name + ": Form vừa có sự tương tác của người dùng (Activated)!");
        }

        private void FormLifeCycleDisplayer_Click(object sender, EventArgs e)
        {
            lbEventDisplayer.Items.Add(this.Name + ": Form vừa được nhấp chuột vào.");
        }

        private void FormLifeCycleDisplayer_Move(object sender, EventArgs e)
        {
            lbEventDisplayer.Items.Add(this.Name + ": Form vừa được duy chuyển!");
        }

        private void FormLifeCycleDisplayer_Load(object sender, EventArgs e)
        {
            lbEventDisplayer.Items.Add(this.Name + ": Form vừa được load!");
        }

        private void FormLifeCycleDisplayer_Deactivate(object sender, EventArgs e)
        {
            lbEventDisplayer.Items.Add(this.Name + ": Form mất sự tương tác của người dùng (Deactivated)!"); ;
        }

        private void FormLifeCycleDisplayer_Resize(object sender, EventArgs e)
        {
            lbEventDisplayer.Items.Add(this.Name + ": Người dùng thay đổi kích thước của form!");
        }

        private void FormLifeCycleDisplayer_FormClosing(object sender, FormClosingEventArgs e)
        {
            lbEventDisplayer.Items.Add(this.Name + ": Form đang được đóng.");
            MessageBox.Show("Form đang được đóng.", "Exit", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void bNewMessageBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đây là một Message Box.", "MessageBox", MessageBoxButtons.OK);
        }

        private void bExit_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Bạn có muốn thoát không?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes) 
            { 
                Application.Exit();
            }
        }
    }
}
