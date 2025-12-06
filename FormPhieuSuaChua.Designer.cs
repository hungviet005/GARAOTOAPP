using System.Windows.Forms;

namespace GaraOtoApp
{
    partial class FormPhieuSuaChua
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewPSC;
        private System.Windows.Forms.ComboBox comboXe, comboNhanVien, comboTrangThai;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Button btnThem, btnXoa;
        private System.Windows.Forms.Label lblXe, lblNhanVien, lblTrangThai, lblMoTa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label lblNgayTao;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label lblNgayXong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewPSC = new System.Windows.Forms.DataGridView();
            this.comboXe = new System.Windows.Forms.ComboBox();
            this.comboNhanVien = new System.Windows.Forms.ComboBox();
            this.comboTrangThai = new System.Windows.Forms.ComboBox();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.lblXe = new System.Windows.Forms.Label();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.btnSua = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lblNgayTao = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.lblNgayXong = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPSC)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewPSC
            // 
            this.dataGridViewPSC.ColumnHeadersHeight = 29;
            this.dataGridViewPSC.GridColor = System.Drawing.Color.Black;
            this.dataGridViewPSC.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewPSC.Name = "dataGridViewPSC";
            this.dataGridViewPSC.ReadOnly = true;
            this.dataGridViewPSC.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridViewPSC.RowHeadersWidth = 51;
            this.dataGridViewPSC.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPSC.Size = new System.Drawing.Size(753, 300);
            this.dataGridViewPSC.TabIndex = 0;
            this.dataGridViewPSC.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPSC_CellClick);
            this.dataGridViewPSC.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPSC_CellContentClick);
            // 
            // comboXe
            // 
            this.comboXe.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.comboXe.Location = new System.Drawing.Point(929, 22);
            this.comboXe.Name = "comboXe";
            this.comboXe.Size = new System.Drawing.Size(150, 21);
            this.comboXe.TabIndex = 1;
            this.comboXe.SelectedIndexChanged += new System.EventHandler(this.comboXe_SelectedIndexChanged);
            // 
            // comboNhanVien
            // 
            this.comboNhanVien.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.comboNhanVien.Location = new System.Drawing.Point(929, 62);
            this.comboNhanVien.Name = "comboNhanVien";
            this.comboNhanVien.Size = new System.Drawing.Size(150, 21);
            this.comboNhanVien.TabIndex = 2;
            this.comboNhanVien.SelectedIndexChanged += new System.EventHandler(this.comboNhanVien_SelectedIndexChanged);
            // 
            // comboTrangThai
            // 
            this.comboTrangThai.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.comboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTrangThai.Items.AddRange(new object[] {
            "Chờ",
            "Đang sửa",
            "Hoàn tất"});
            this.comboTrangThai.Location = new System.Drawing.Point(929, 102);
            this.comboTrangThai.Name = "comboTrangThai";
            this.comboTrangThai.Size = new System.Drawing.Size(150, 21);
            this.comboTrangThai.TabIndex = 3;
            this.comboTrangThai.SelectedIndexChanged += new System.EventHandler(this.comboTrangThai_SelectedIndexChanged);
            // 
            // txtMoTa
            // 
            this.txtMoTa.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMoTa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMoTa.Location = new System.Drawing.Point(929, 142);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(150, 23);
            this.txtMoTa.TabIndex = 4;
            this.txtMoTa.TextChanged += new System.EventHandler(this.txtMoTa_TextChanged);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.Location = new System.Drawing.Point(791, 267);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(63, 38);
            this.btnThem.TabIndex = 5;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.Location = new System.Drawing.Point(1015, 267);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(63, 38);
            this.btnXoa.TabIndex = 6;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // lblXe
            // 
            this.lblXe.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblXe.Location = new System.Drawing.Point(787, 22);
            this.lblXe.Name = "lblXe";
            this.lblXe.Size = new System.Drawing.Size(100, 23);
            this.lblXe.TabIndex = 7;
            this.lblXe.Text = "Xe:";
            this.lblXe.Click += new System.EventHandler(this.lblXe_Click);
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblNhanVien.Location = new System.Drawing.Point(787, 63);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(100, 23);
            this.lblNhanVien.TabIndex = 8;
            this.lblNhanVien.Text = "Nhân viên:";
            this.lblNhanVien.Click += new System.EventHandler(this.lblNhanVien_Click);
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblTrangThai.Location = new System.Drawing.Point(787, 103);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(100, 23);
            this.lblTrangThai.TabIndex = 9;
            this.lblTrangThai.Text = "Trạng thái:";
            this.lblTrangThai.Click += new System.EventHandler(this.lblTrangThai_Click);
            // 
            // lblMoTa
            // 
            this.lblMoTa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblMoTa.Location = new System.Drawing.Point(787, 142);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(100, 23);
            this.lblMoTa.TabIndex = 10;
            this.lblMoTa.Text = "Mô tả:";
            this.lblMoTa.Click += new System.EventHandler(this.lblMoTa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.Location = new System.Drawing.Point(907, 267);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(63, 38);
            this.btnSua.TabIndex = 11;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(907, 181);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(172, 20);
            this.dateTimePicker1.TabIndex = 12;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // lblNgayTao
            // 
            this.lblNgayTao.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblNgayTao.Location = new System.Drawing.Point(787, 183);
            this.lblNgayTao.Name = "lblNgayTao";
            this.lblNgayTao.Size = new System.Drawing.Size(78, 23);
            this.lblNgayTao.TabIndex = 13;
            this.lblNgayTao.Text = "Ngày tạo";
            this.lblNgayTao.Click += new System.EventHandler(this.lblNgayTao_Click);
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(907, 222);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(171, 20);
            this.dateTimePicker2.TabIndex = 14;
            this.dateTimePicker2.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
            // 
            // lblNgayXong
            // 
            this.lblNgayXong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblNgayXong.Location = new System.Drawing.Point(787, 221);
            this.lblNgayXong.Name = "lblNgayXong";
            this.lblNgayXong.Size = new System.Drawing.Size(100, 23);
            this.lblNgayXong.TabIndex = 15;
            this.lblNgayXong.Text = "Ngày xong";
            // 
            // FormPhieuSuaChua
            // 
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1094, 330);
            this.Controls.Add(this.lblNgayXong);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.lblNgayTao);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.dataGridViewPSC);
            this.Controls.Add(this.comboXe);
            this.Controls.Add(this.comboNhanVien);
            this.Controls.Add(this.comboTrangThai);
            this.Controls.Add(this.txtMoTa);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.lblXe);
            this.Controls.Add(this.lblNhanVien);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.lblMoTa);
            this.Name = "FormPhieuSuaChua";
            this.Text = "Quản lý Phiếu sửa chữa";
            this.Load += new System.EventHandler(this.FormPhieuSuaChua_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPSC)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


    }
}
