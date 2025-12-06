namespace GaraOtoApp
{
    partial class FormLichHen
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dataGridViewLichHen = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.dateTimePickerHen = new System.Windows.Forms.DateTimePicker();
            this.comboNhanVien = new System.Windows.Forms.ComboBox();
            this.comboKhachHang = new System.Windows.Forms.ComboBox();
            this.comboXe = new System.Windows.Forms.ComboBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.lblNgayHen = new System.Windows.Forms.Label();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.lblXe = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLichHen)).BeginInit();
            this.panelRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewLichHen
            // 
            this.dataGridViewLichHen.AllowUserToAddRows = false;
            this.dataGridViewLichHen.AllowUserToDeleteRows = false;
            this.dataGridViewLichHen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewLichHen.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            this.dataGridViewLichHen.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewLichHen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewLichHen.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewLichHen.Name = "dataGridViewLichHen";
            this.dataGridViewLichHen.ReadOnly = true;
            this.dataGridViewLichHen.RowHeadersVisible = false;
            this.dataGridViewLichHen.Size = new System.Drawing.Size(760, 430);
            this.dataGridViewLichHen.TabIndex = 0;
            this.dataGridViewLichHen.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewLichHen_CellContentClick_1);
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelRight.Controls.Add(this.btnXoa);
            this.panelRight.Controls.Add(this.btnSua);
            this.panelRight.Controls.Add(this.btnThem);
            this.panelRight.Controls.Add(this.txtGhiChu);
            this.panelRight.Controls.Add(this.dateTimePickerHen);
            this.panelRight.Controls.Add(this.comboNhanVien);
            this.panelRight.Controls.Add(this.comboKhachHang);
            this.panelRight.Controls.Add(this.comboXe);
            this.panelRight.Controls.Add(this.lblGhiChu);
            this.panelRight.Controls.Add(this.lblNgayHen);
            this.panelRight.Controls.Add(this.lblNhanVien);
            this.panelRight.Controls.Add(this.lblKhachHang);
            this.panelRight.Controls.Add(this.lblXe);
            this.panelRight.Location = new System.Drawing.Point(780, 12);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(300, 430);
            this.panelRight.TabIndex = 1;
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(110, 333);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 35);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(182, 270);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 35);
            this.btnSua.TabIndex = 11;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(35, 270);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 35);
            this.btnThem.TabIndex = 10;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(110, 200);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(165, 20);
            this.txtGhiChu.TabIndex = 9;
            // 
            // dateTimePickerHen
            // 
            this.dateTimePickerHen.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dateTimePickerHen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerHen.Location = new System.Drawing.Point(110, 160);
            this.dateTimePickerHen.Name = "dateTimePickerHen";
            this.dateTimePickerHen.Size = new System.Drawing.Size(165, 20);
            this.dateTimePickerHen.TabIndex = 8;
            // 
            // comboNhanVien
            // 
            this.comboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboNhanVien.Location = new System.Drawing.Point(110, 120);
            this.comboNhanVien.Name = "comboNhanVien";
            this.comboNhanVien.Size = new System.Drawing.Size(165, 21);
            this.comboNhanVien.TabIndex = 7;
            // 
            // comboKhachHang
            // 
            this.comboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKhachHang.Location = new System.Drawing.Point(110, 80);
            this.comboKhachHang.Name = "comboKhachHang";
            this.comboKhachHang.Size = new System.Drawing.Size(165, 21);
            this.comboKhachHang.TabIndex = 6;
            // 
            // comboXe
            // 
            this.comboXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboXe.Location = new System.Drawing.Point(110, 40);
            this.comboXe.Name = "comboXe";
            this.comboXe.Size = new System.Drawing.Size(165, 21);
            this.comboXe.TabIndex = 5;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.Location = new System.Drawing.Point(20, 200);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(70, 23);
            this.lblGhiChu.TabIndex = 4;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // lblNgayHen
            // 
            this.lblNgayHen.Location = new System.Drawing.Point(20, 160);
            this.lblNgayHen.Name = "lblNgayHen";
            this.lblNgayHen.Size = new System.Drawing.Size(70, 23);
            this.lblNgayHen.TabIndex = 3;
            this.lblNgayHen.Text = "Ngày hẹn:";
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.Location = new System.Drawing.Point(20, 120);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(70, 23);
            this.lblNhanVien.TabIndex = 2;
            this.lblNhanVien.Text = "Nhân viên:";
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.Location = new System.Drawing.Point(20, 80);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(90, 23);
            this.lblKhachHang.TabIndex = 1;
            this.lblKhachHang.Text = "Khách hàng:";
            // 
            // lblXe
            // 
            this.lblXe.Location = new System.Drawing.Point(20, 40);
            this.lblXe.Name = "lblXe";
            this.lblXe.Size = new System.Drawing.Size(70, 23);
            this.lblXe.TabIndex = 0;
            this.lblXe.Text = "Xe:";
            // 
            // FormLichHen
            // 
            this.ClientSize = new System.Drawing.Size(1092, 453);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.dataGridViewLichHen);
            this.Name = "FormLichHen";
            this.Text = "Quản lý lịch hẹn";
            this.Load += new System.EventHandler(this.FormLichHen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLichHen)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewLichHen;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.DateTimePicker dateTimePickerHen;
        private System.Windows.Forms.ComboBox comboNhanVien;
        private System.Windows.Forms.ComboBox comboKhachHang;
        private System.Windows.Forms.ComboBox comboXe;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.Label lblNgayHen;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.Label lblXe;
    }
}
