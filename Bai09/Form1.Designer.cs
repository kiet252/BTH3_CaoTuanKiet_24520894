namespace Bai09
{
    partial class FormNhapTTSV
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxTTSV = new System.Windows.Forms.GroupBox();
            this.comboBoxChuyenNganh = new System.Windows.Forms.ComboBox();
            this.buttonXoaChon = new System.Windows.Forms.Button();
            this.buttonLuuThongTin = new System.Windows.Forms.Button();
            this.listBoxDanhSachMonDaChon = new System.Windows.Forms.ListBox();
            this.buttonUnselect = new System.Windows.Forms.Button();
            this.buttonChoose = new System.Windows.Forms.Button();
            this.listBoxDanhSachMonChon = new System.Windows.Forms.ListBox();
            this.labelChonMon = new System.Windows.Forms.Label();
            this.checkBoxNu = new System.Windows.Forms.CheckBox();
            this.checkBoxNam = new System.Windows.Forms.CheckBox();
            this.labelGioiTinh = new System.Windows.Forms.Label();
            this.textBoxHoTen = new System.Windows.Forms.TextBox();
            this.textBoxMaSV = new System.Windows.Forms.TextBox();
            this.labelChuyenNganh = new System.Windows.Forms.Label();
            this.labelHoTen = new System.Windows.Forms.Label();
            this.labelMaSV = new System.Windows.Forms.Label();
            this.dataGridViewTTSV = new System.Windows.Forms.DataGridView();
            this.MSSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChuyenNganh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxTTSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTTSV)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxTTSV
            // 
            this.groupBoxTTSV.Controls.Add(this.comboBoxChuyenNganh);
            this.groupBoxTTSV.Controls.Add(this.buttonXoaChon);
            this.groupBoxTTSV.Controls.Add(this.buttonLuuThongTin);
            this.groupBoxTTSV.Controls.Add(this.listBoxDanhSachMonDaChon);
            this.groupBoxTTSV.Controls.Add(this.buttonUnselect);
            this.groupBoxTTSV.Controls.Add(this.buttonChoose);
            this.groupBoxTTSV.Controls.Add(this.listBoxDanhSachMonChon);
            this.groupBoxTTSV.Controls.Add(this.labelChonMon);
            this.groupBoxTTSV.Controls.Add(this.checkBoxNu);
            this.groupBoxTTSV.Controls.Add(this.checkBoxNam);
            this.groupBoxTTSV.Controls.Add(this.labelGioiTinh);
            this.groupBoxTTSV.Controls.Add(this.textBoxHoTen);
            this.groupBoxTTSV.Controls.Add(this.textBoxMaSV);
            this.groupBoxTTSV.Controls.Add(this.labelChuyenNganh);
            this.groupBoxTTSV.Controls.Add(this.labelHoTen);
            this.groupBoxTTSV.Controls.Add(this.labelMaSV);
            this.groupBoxTTSV.Location = new System.Drawing.Point(35, 29);
            this.groupBoxTTSV.Name = "groupBoxTTSV";
            this.groupBoxTTSV.Size = new System.Drawing.Size(705, 374);
            this.groupBoxTTSV.TabIndex = 0;
            this.groupBoxTTSV.TabStop = false;
            this.groupBoxTTSV.Text = "Thông tin sinh viên";
            // 
            // comboBoxChuyenNganh
            // 
            this.comboBoxChuyenNganh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxChuyenNganh.FormattingEnabled = true;
            this.comboBoxChuyenNganh.Items.AddRange(new object[] {
            "Hệ thống thông tin",
            "Khoa học máy tính",
            "Mạng máy tính và truyền thông dữ liệu",
            "Kỹ thuật phần mềm",
            "Kỹ thuật máy tính",
            "Công nghệ Thông tin",
            "An toàn thông tin",
            "Trí tuệ nhân tạo",
            "Thiết kế vi mạch",
            "Thương mại điện tử",
            "Khoa học dữ liệu",
            "Truyền thông đa phương tiện"});
            this.comboBoxChuyenNganh.Location = new System.Drawing.Point(258, 104);
            this.comboBoxChuyenNganh.Name = "comboBoxChuyenNganh";
            this.comboBoxChuyenNganh.Size = new System.Drawing.Size(275, 28);
            this.comboBoxChuyenNganh.TabIndex = 16;
            this.comboBoxChuyenNganh.Text = "Hệ thống thông tin";
            // 
            // buttonXoaChon
            // 
            this.buttonXoaChon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonXoaChon.Location = new System.Drawing.Point(402, 324);
            this.buttonXoaChon.Name = "buttonXoaChon";
            this.buttonXoaChon.Size = new System.Drawing.Size(108, 31);
            this.buttonXoaChon.TabIndex = 15;
            this.buttonXoaChon.Text = "Xóa chọn";
            this.buttonXoaChon.UseVisualStyleBackColor = true;
            this.buttonXoaChon.Click += new System.EventHandler(this.buttonXoaChon_Click);
            // 
            // buttonLuuThongTin
            // 
            this.buttonLuuThongTin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLuuThongTin.Location = new System.Drawing.Point(233, 324);
            this.buttonLuuThongTin.Name = "buttonLuuThongTin";
            this.buttonLuuThongTin.Size = new System.Drawing.Size(153, 31);
            this.buttonLuuThongTin.TabIndex = 14;
            this.buttonLuuThongTin.Text = "Lưu thông tin";
            this.buttonLuuThongTin.UseVisualStyleBackColor = true;
            this.buttonLuuThongTin.Click += new System.EventHandler(this.buttonLuuThongTin_Click);
            // 
            // listBoxDanhSachMonDaChon
            // 
            this.listBoxDanhSachMonDaChon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxDanhSachMonDaChon.FormattingEnabled = true;
            this.listBoxDanhSachMonDaChon.ItemHeight = 20;
            this.listBoxDanhSachMonDaChon.Location = new System.Drawing.Point(427, 213);
            this.listBoxDanhSachMonDaChon.Name = "listBoxDanhSachMonDaChon";
            this.listBoxDanhSachMonDaChon.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.listBoxDanhSachMonDaChon.Size = new System.Drawing.Size(246, 84);
            this.listBoxDanhSachMonDaChon.TabIndex = 13;
            // 
            // buttonUnselect
            // 
            this.buttonUnselect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonUnselect.Location = new System.Drawing.Point(376, 261);
            this.buttonUnselect.Name = "buttonUnselect";
            this.buttonUnselect.Size = new System.Drawing.Size(45, 36);
            this.buttonUnselect.TabIndex = 12;
            this.buttonUnselect.Text = "<";
            this.buttonUnselect.UseVisualStyleBackColor = true;
            this.buttonUnselect.Click += new System.EventHandler(this.buttonUnselect_Click);
            // 
            // buttonChoose
            // 
            this.buttonChoose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonChoose.Location = new System.Drawing.Point(376, 213);
            this.buttonChoose.Name = "buttonChoose";
            this.buttonChoose.Size = new System.Drawing.Size(45, 36);
            this.buttonChoose.TabIndex = 11;
            this.buttonChoose.Text = ">";
            this.buttonChoose.UseVisualStyleBackColor = true;
            this.buttonChoose.Click += new System.EventHandler(this.buttonChoose_Click);
            // 
            // listBoxDanhSachMonChon
            // 
            this.listBoxDanhSachMonChon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxDanhSachMonChon.FormattingEnabled = true;
            this.listBoxDanhSachMonChon.ItemHeight = 20;
            this.listBoxDanhSachMonChon.Items.AddRange(new object[] {
            "Cơ sở dữ liệu",
            "Cơ sở dữ liệu nâng cao",
            "PTTK Hệ thống thông tin",
            "Lập trình trực quan",
            "Hệ điều hành",
            "Nhập môn mạng máy tính",
            "Kỹ năng nghề nghiệp",
            "Chủ nghĩa xã hội khoa học",
            "Xác suất thống kê",
            "Cấu trúc rời rạc",
            "Cấu trúc dữ liệu và giải thuật",
            "Lập tình hướng đối tượng",
            "Triết học Mác - Lênin",
            "Pháp luật đại cương",
            "Tổ chức và cấu trúc máy tính",
            "Nhập môn lập trình",
            "Giải tích",
            "Đại số tuyến tính"});
            this.listBoxDanhSachMonChon.Location = new System.Drawing.Point(129, 213);
            this.listBoxDanhSachMonChon.Name = "listBoxDanhSachMonChon";
            this.listBoxDanhSachMonChon.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.listBoxDanhSachMonChon.Size = new System.Drawing.Size(241, 84);
            this.listBoxDanhSachMonChon.TabIndex = 10;
            // 
            // labelChonMon
            // 
            this.labelChonMon.AutoSize = true;
            this.labelChonMon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelChonMon.Location = new System.Drawing.Point(125, 182);
            this.labelChonMon.Name = "labelChonMon";
            this.labelChonMon.Size = new System.Drawing.Size(206, 20);
            this.labelChonMon.TabIndex = 9;
            this.labelChonMon.Text = "Chọn các môn học tham gia";
            // 
            // checkBoxNu
            // 
            this.checkBoxNu.AutoSize = true;
            this.checkBoxNu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxNu.Location = new System.Drawing.Point(347, 145);
            this.checkBoxNu.Name = "checkBoxNu";
            this.checkBoxNu.Size = new System.Drawing.Size(48, 24);
            this.checkBoxNu.TabIndex = 8;
            this.checkBoxNu.Text = "Nữ";
            this.checkBoxNu.UseVisualStyleBackColor = true;
            this.checkBoxNu.CheckedChanged += new System.EventHandler(this.checkBoxNu_CheckedChanged);
            // 
            // checkBoxNam
            // 
            this.checkBoxNam.AutoSize = true;
            this.checkBoxNam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxNam.Location = new System.Drawing.Point(258, 145);
            this.checkBoxNam.Name = "checkBoxNam";
            this.checkBoxNam.Size = new System.Drawing.Size(61, 24);
            this.checkBoxNam.TabIndex = 7;
            this.checkBoxNam.Text = "Nam";
            this.checkBoxNam.UseVisualStyleBackColor = true;
            this.checkBoxNam.CheckedChanged += new System.EventHandler(this.checkBoxNam_CheckedChanged);
            // 
            // labelGioiTinh
            // 
            this.labelGioiTinh.AutoSize = true;
            this.labelGioiTinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGioiTinh.Location = new System.Drawing.Point(125, 145);
            this.labelGioiTinh.Name = "labelGioiTinh";
            this.labelGioiTinh.Size = new System.Drawing.Size(67, 20);
            this.labelGioiTinh.TabIndex = 6;
            this.labelGioiTinh.Text = "Giới tính";
            // 
            // textBoxHoTen
            // 
            this.textBoxHoTen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxHoTen.Location = new System.Drawing.Point(258, 62);
            this.textBoxHoTen.Name = "textBoxHoTen";
            this.textBoxHoTen.Size = new System.Drawing.Size(275, 26);
            this.textBoxHoTen.TabIndex = 4;
            // 
            // textBoxMaSV
            // 
            this.textBoxMaSV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMaSV.Location = new System.Drawing.Point(258, 24);
            this.textBoxMaSV.Name = "textBoxMaSV";
            this.textBoxMaSV.Size = new System.Drawing.Size(275, 26);
            this.textBoxMaSV.TabIndex = 3;
            // 
            // labelChuyenNganh
            // 
            this.labelChuyenNganh.AutoSize = true;
            this.labelChuyenNganh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelChuyenNganh.Location = new System.Drawing.Point(125, 107);
            this.labelChuyenNganh.Name = "labelChuyenNganh";
            this.labelChuyenNganh.Size = new System.Drawing.Size(112, 20);
            this.labelChuyenNganh.TabIndex = 2;
            this.labelChuyenNganh.Text = "Chuyên ngành";
            // 
            // labelHoTen
            // 
            this.labelHoTen.AutoSize = true;
            this.labelHoTen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHoTen.Location = new System.Drawing.Point(125, 64);
            this.labelHoTen.Name = "labelHoTen";
            this.labelHoTen.Size = new System.Drawing.Size(57, 20);
            this.labelHoTen.TabIndex = 1;
            this.labelHoTen.Text = "Họ tên";
            // 
            // labelMaSV
            // 
            this.labelMaSV.AutoSize = true;
            this.labelMaSV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMaSV.Location = new System.Drawing.Point(125, 26);
            this.labelMaSV.Name = "labelMaSV";
            this.labelMaSV.Size = new System.Drawing.Size(96, 20);
            this.labelMaSV.TabIndex = 0;
            this.labelMaSV.Text = "Mã sinh viên";
            // 
            // dataGridViewTTSV
            // 
            this.dataGridViewTTSV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTTSV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MSSV,
            this.HoTen,
            this.ChuyenNganh,
            this.GioiTinh,
            this.SoMon});
            this.dataGridViewTTSV.Location = new System.Drawing.Point(35, 409);
            this.dataGridViewTTSV.Name = "dataGridViewTTSV";
            this.dataGridViewTTSV.Size = new System.Drawing.Size(705, 202);
            this.dataGridViewTTSV.TabIndex = 1;
            // 
            // MSSV
            // 
            this.MSSV.HeaderText = "MSSV";
            this.MSSV.Name = "MSSV";
            this.MSSV.Width = 90;
            // 
            // HoTen
            // 
            this.HoTen.HeaderText = "Họ tên";
            this.HoTen.Name = "HoTen";
            this.HoTen.Width = 200;
            // 
            // ChuyenNganh
            // 
            this.ChuyenNganh.HeaderText = "Chuyên ngành";
            this.ChuyenNganh.Name = "ChuyenNganh";
            this.ChuyenNganh.Width = 200;
            // 
            // GioiTinh
            // 
            this.GioiTinh.HeaderText = "Giới tính";
            this.GioiTinh.Name = "GioiTinh";
            // 
            // SoMon
            // 
            this.SoMon.HeaderText = "Số môn";
            this.SoMon.Name = "SoMon";
            this.SoMon.Width = 70;
            // 
            // FormNhapTTSV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(773, 636);
            this.Controls.Add(this.dataGridViewTTSV);
            this.Controls.Add(this.groupBoxTTSV);
            this.Name = "FormNhapTTSV";
            this.Text = "Nhập liệu sinh viên";
            this.Load += new System.EventHandler(this.FormNhapTTSV_Load);
            this.groupBoxTTSV.ResumeLayout(false);
            this.groupBoxTTSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTTSV)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxTTSV;
        private System.Windows.Forms.Label labelGioiTinh;
        private System.Windows.Forms.TextBox textBoxHoTen;
        private System.Windows.Forms.TextBox textBoxMaSV;
        private System.Windows.Forms.Label labelChuyenNganh;
        private System.Windows.Forms.Label labelHoTen;
        private System.Windows.Forms.Label labelMaSV;
        private System.Windows.Forms.Button buttonXoaChon;
        private System.Windows.Forms.Button buttonLuuThongTin;
        private System.Windows.Forms.ListBox listBoxDanhSachMonDaChon;
        private System.Windows.Forms.Button buttonUnselect;
        private System.Windows.Forms.Button buttonChoose;
        private System.Windows.Forms.ListBox listBoxDanhSachMonChon;
        private System.Windows.Forms.Label labelChonMon;
        private System.Windows.Forms.CheckBox checkBoxNu;
        private System.Windows.Forms.CheckBox checkBoxNam;
        private System.Windows.Forms.ComboBox comboBoxChuyenNganh;
        private System.Windows.Forms.DataGridView dataGridViewTTSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn MSSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn ChuyenNganh;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoMon;
    }
}

