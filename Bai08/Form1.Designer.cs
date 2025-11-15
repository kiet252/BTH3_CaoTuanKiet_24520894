namespace Bai08
{
    partial class Form1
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
            this.labelQLTTTK = new System.Windows.Forms.Label();
            this.labelSTK = new System.Windows.Forms.Label();
            this.labelTenKH = new System.Windows.Forms.Label();
            this.labelDiaChiKH = new System.Windows.Forms.Label();
            this.labelSoTienTK = new System.Windows.Forms.Label();
            this.textBoxSTK = new System.Windows.Forms.TextBox();
            this.textBoxTenKH = new System.Windows.Forms.TextBox();
            this.textBoxDiaChiKH = new System.Windows.Forms.TextBox();
            this.textBoxSoTienTK = new System.Windows.Forms.TextBox();
            this.buttonThemHoacUpdate = new System.Windows.Forms.Button();
            this.buttonXoa = new System.Windows.Forms.Button();
            this.buttonThoat = new System.Windows.Forms.Button();
            this.listViewDanhSachTK = new System.Windows.Forms.ListView();
            this.columnSTT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnMaTK = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnTenKH = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnDiaChi = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnSoTien = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.labelTongTien = new System.Windows.Forms.Label();
            this.labelTongTienDisplay = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelQLTTTK
            // 
            this.labelQLTTTK.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelQLTTTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelQLTTTK.ForeColor = System.Drawing.Color.Blue;
            this.labelQLTTTK.Location = new System.Drawing.Point(0, 0);
            this.labelQLTTTK.Name = "labelQLTTTK";
            this.labelQLTTTK.Size = new System.Drawing.Size(901, 88);
            this.labelQLTTTK.TabIndex = 0;
            this.labelQLTTTK.Text = "QUẢN LÝ THÔNG TIN TÀI KHOẢN";
            this.labelQLTTTK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelSTK
            // 
            this.labelSTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSTK.Location = new System.Drawing.Point(83, 91);
            this.labelSTK.Name = "labelSTK";
            this.labelSTK.Size = new System.Drawing.Size(192, 23);
            this.labelSTK.TabIndex = 1;
            this.labelSTK.Text = "Số tài khoản";
            this.labelSTK.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTenKH
            // 
            this.labelTenKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTenKH.Location = new System.Drawing.Point(83, 136);
            this.labelTenKH.Name = "labelTenKH";
            this.labelTenKH.Size = new System.Drawing.Size(192, 23);
            this.labelTenKH.TabIndex = 2;
            this.labelTenKH.Text = "Tên khách hàng";
            this.labelTenKH.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelDiaChiKH
            // 
            this.labelDiaChiKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDiaChiKH.Location = new System.Drawing.Point(83, 184);
            this.labelDiaChiKH.Name = "labelDiaChiKH";
            this.labelDiaChiKH.Size = new System.Drawing.Size(192, 23);
            this.labelDiaChiKH.TabIndex = 3;
            this.labelDiaChiKH.Text = "Địa chỉ khách hàng";
            this.labelDiaChiKH.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelSoTienTK
            // 
            this.labelSoTienTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSoTienTK.Location = new System.Drawing.Point(83, 230);
            this.labelSoTienTK.Name = "labelSoTienTK";
            this.labelSoTienTK.Size = new System.Drawing.Size(192, 23);
            this.labelSoTienTK.TabIndex = 4;
            this.labelSoTienTK.Text = "Số tiền trong tài khoản";
            this.labelSoTienTK.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // textBoxSTK
            // 
            this.textBoxSTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxSTK.Location = new System.Drawing.Point(309, 89);
            this.textBoxSTK.Name = "textBoxSTK";
            this.textBoxSTK.Size = new System.Drawing.Size(490, 26);
            this.textBoxSTK.TabIndex = 5;
            // 
            // textBoxTenKH
            // 
            this.textBoxTenKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxTenKH.Location = new System.Drawing.Point(309, 134);
            this.textBoxTenKH.Name = "textBoxTenKH";
            this.textBoxTenKH.Size = new System.Drawing.Size(490, 26);
            this.textBoxTenKH.TabIndex = 6;
            // 
            // textBoxDiaChiKH
            // 
            this.textBoxDiaChiKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxDiaChiKH.Location = new System.Drawing.Point(309, 182);
            this.textBoxDiaChiKH.Name = "textBoxDiaChiKH";
            this.textBoxDiaChiKH.Size = new System.Drawing.Size(490, 26);
            this.textBoxDiaChiKH.TabIndex = 7;
            // 
            // textBoxSoTienTK
            // 
            this.textBoxSoTienTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxSoTienTK.Location = new System.Drawing.Point(309, 228);
            this.textBoxSoTienTK.Name = "textBoxSoTienTK";
            this.textBoxSoTienTK.Size = new System.Drawing.Size(490, 26);
            this.textBoxSoTienTK.TabIndex = 8;
            // 
            // buttonThemHoacUpdate
            // 
            this.buttonThemHoacUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonThemHoacUpdate.Location = new System.Drawing.Point(396, 260);
            this.buttonThemHoacUpdate.Name = "buttonThemHoacUpdate";
            this.buttonThemHoacUpdate.Size = new System.Drawing.Size(149, 33);
            this.buttonThemHoacUpdate.TabIndex = 9;
            this.buttonThemHoacUpdate.Text = "Thêm / cập nhật";
            this.buttonThemHoacUpdate.UseVisualStyleBackColor = true;
            this.buttonThemHoacUpdate.Click += new System.EventHandler(this.buttonThemHoacUpdate_Click);
            // 
            // buttonXoa
            // 
            this.buttonXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonXoa.Location = new System.Drawing.Point(588, 260);
            this.buttonXoa.Name = "buttonXoa";
            this.buttonXoa.Size = new System.Drawing.Size(89, 33);
            this.buttonXoa.TabIndex = 10;
            this.buttonXoa.Text = "Xóa";
            this.buttonXoa.UseVisualStyleBackColor = true;
            this.buttonXoa.Click += new System.EventHandler(this.buttonXoa_Click);
            // 
            // buttonThoat
            // 
            this.buttonThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonThoat.Location = new System.Drawing.Point(710, 260);
            this.buttonThoat.Name = "buttonThoat";
            this.buttonThoat.Size = new System.Drawing.Size(89, 33);
            this.buttonThoat.TabIndex = 11;
            this.buttonThoat.Text = "Thoát";
            this.buttonThoat.UseVisualStyleBackColor = true;
            this.buttonThoat.Click += new System.EventHandler(this.buttonThoat_Click);
            // 
            // listViewDanhSachTK
            // 
            this.listViewDanhSachTK.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnSTT,
            this.columnMaTK,
            this.columnTenKH,
            this.columnDiaChi,
            this.columnSoTien});
            this.listViewDanhSachTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listViewDanhSachTK.HideSelection = false;
            this.listViewDanhSachTK.Location = new System.Drawing.Point(12, 301);
            this.listViewDanhSachTK.Name = "listViewDanhSachTK";
            this.listViewDanhSachTK.Size = new System.Drawing.Size(877, 287);
            this.listViewDanhSachTK.TabIndex = 12;
            this.listViewDanhSachTK.UseCompatibleStateImageBehavior = false;
            this.listViewDanhSachTK.View = System.Windows.Forms.View.Details;
            this.listViewDanhSachTK.SelectedIndexChanged += new System.EventHandler(this.listViewDanhSachTK_SelectedIndexChanged);
            // 
            // columnSTT
            // 
            this.columnSTT.Text = "STT";
            // 
            // columnMaTK
            // 
            this.columnMaTK.Text = "Mã tài khoản";
            this.columnMaTK.Width = 113;
            // 
            // columnTenKH
            // 
            this.columnTenKH.Text = "Tên khách hàng";
            this.columnTenKH.Width = 181;
            // 
            // columnDiaChi
            // 
            this.columnDiaChi.Text = "Địa chỉ";
            this.columnDiaChi.Width = 317;
            // 
            // columnSoTien
            // 
            this.columnSoTien.Text = "Số tiền";
            this.columnSoTien.Width = 201;
            // 
            // labelTongTien
            // 
            this.labelTongTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTongTien.Location = new System.Drawing.Point(460, 602);
            this.labelTongTien.Name = "labelTongTien";
            this.labelTongTien.Size = new System.Drawing.Size(108, 28);
            this.labelTongTien.TabIndex = 13;
            this.labelTongTien.Text = "Tổng tiền:";
            this.labelTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelTongTienDisplay
            // 
            this.labelTongTienDisplay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelTongTienDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTongTienDisplay.Location = new System.Drawing.Point(574, 602);
            this.labelTongTienDisplay.Name = "labelTongTienDisplay";
            this.labelTongTienDisplay.Size = new System.Drawing.Size(315, 28);
            this.labelTongTienDisplay.TabIndex = 14;
            this.labelTongTienDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(901, 639);
            this.Controls.Add(this.labelTongTienDisplay);
            this.Controls.Add(this.labelTongTien);
            this.Controls.Add(this.listViewDanhSachTK);
            this.Controls.Add(this.buttonThoat);
            this.Controls.Add(this.buttonXoa);
            this.Controls.Add(this.buttonThemHoacUpdate);
            this.Controls.Add(this.textBoxSoTienTK);
            this.Controls.Add(this.textBoxDiaChiKH);
            this.Controls.Add(this.textBoxTenKH);
            this.Controls.Add(this.textBoxSTK);
            this.Controls.Add(this.labelSoTienTK);
            this.Controls.Add(this.labelDiaChiKH);
            this.Controls.Add(this.labelTenKH);
            this.Controls.Add(this.labelSTK);
            this.Controls.Add(this.labelQLTTTK);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelQLTTTK;
        private System.Windows.Forms.Label labelSTK;
        private System.Windows.Forms.Label labelTenKH;
        private System.Windows.Forms.Label labelDiaChiKH;
        private System.Windows.Forms.Label labelSoTienTK;
        private System.Windows.Forms.TextBox textBoxSTK;
        private System.Windows.Forms.TextBox textBoxTenKH;
        private System.Windows.Forms.TextBox textBoxDiaChiKH;
        private System.Windows.Forms.TextBox textBoxSoTienTK;
        private System.Windows.Forms.Button buttonThemHoacUpdate;
        private System.Windows.Forms.Button buttonXoa;
        private System.Windows.Forms.Button buttonThoat;
        private System.Windows.Forms.ListView listViewDanhSachTK;
        private System.Windows.Forms.Label labelTongTien;
        private System.Windows.Forms.Label labelTongTienDisplay;
        private System.Windows.Forms.ColumnHeader columnSTT;
        private System.Windows.Forms.ColumnHeader columnMaTK;
        private System.Windows.Forms.ColumnHeader columnTenKH;
        private System.Windows.Forms.ColumnHeader columnDiaChi;
        private System.Windows.Forms.ColumnHeader columnSoTien;
    }
}

