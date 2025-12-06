namespace GaraOtoApp
{
    partial class FormQuanLyXe
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewXe;
        private System.Windows.Forms.TextBox txtBienSo, txtHang, txtMau, txtNam;
        private System.Windows.Forms.ComboBox comboChuSoHuu, comboLoaiXe;
        private System.Windows.Forms.Button btnThem, btnXoa;
        private System.Windows.Forms.Button btnSua;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewXe = new System.Windows.Forms.DataGridView();
            this.txtBienSo = new System.Windows.Forms.TextBox();
            this.txtHang = new System.Windows.Forms.TextBox();
            this.txtMau = new System.Windows.Forms.TextBox();
            this.txtNam = new System.Windows.Forms.TextBox();
            this.comboChuSoHuu = new System.Windows.Forms.ComboBox();
            this.comboLoaiXe = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewXe)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewXe
            // 
            this.dataGridViewXe.ColumnHeadersHeight = 29;
            this.dataGridViewXe.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewXe.Name = "dataGridViewXe";
            this.dataGridViewXe.ReadOnly = true;
            this.dataGridViewXe.RowHeadersWidth = 51;
            this.dataGridViewXe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewXe.Size = new System.Drawing.Size(553, 325);
            this.dataGridViewXe.TabIndex = 0;
            this.dataGridViewXe.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewXe_CellContentClick);
            // 
            // txtBienSo
            // 
            this.txtBienSo.Location = new System.Drawing.Point(585, 24);
            this.txtBienSo.Multiline = true;
            this.txtBienSo.Name = "txtBienSo";
            this.txtBienSo.Size = new System.Drawing.Size(189, 25);
            this.txtBienSo.TabIndex = 1;
            this.txtBienSo.TextChanged += new System.EventHandler(this.txtBienSo_TextChanged);
            // 
            // txtHang
            // 
            this.txtHang.Location = new System.Drawing.Point(585, 62);
            this.txtHang.Name = "txtHang";
            this.txtHang.Size = new System.Drawing.Size(189, 20);
            this.txtHang.TabIndex = 2;
            // 
            // txtMau
            // 
            this.txtMau.Location = new System.Drawing.Point(585, 102);
            this.txtMau.Name = "txtMau";
            this.txtMau.Size = new System.Drawing.Size(189, 20);
            this.txtMau.TabIndex = 3;
            // 
            // txtNam
            // 
            this.txtNam.Location = new System.Drawing.Point(585, 142);
            this.txtNam.Name = "txtNam";
            this.txtNam.Size = new System.Drawing.Size(189, 20);
            this.txtNam.TabIndex = 4;
            // 
            // comboChuSoHuu
            // 
            this.comboChuSoHuu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboChuSoHuu.Location = new System.Drawing.Point(585, 182);
            this.comboChuSoHuu.Name = "comboChuSoHuu";
            this.comboChuSoHuu.Size = new System.Drawing.Size(189, 21);
            this.comboChuSoHuu.TabIndex = 5;
            // 
            // comboLoaiXe
            // 
            this.comboLoaiXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLoaiXe.Location = new System.Drawing.Point(585, 222);
            this.comboLoaiXe.Name = "comboLoaiXe";
            this.comboLoaiXe.Size = new System.Drawing.Size(189, 21);
            this.comboLoaiXe.TabIndex = 6;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(585, 297);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(189, 29);
            this.btnThem.TabIndex = 7;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(704, 261);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(70, 30);
            this.btnXoa.TabIndex = 8;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(585, 261);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(70, 30);
            this.btnSua.TabIndex = 9;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // FormQuanLyXe
            // 
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(790, 348);
            this.Controls.Add(this.dataGridViewXe);
            this.Controls.Add(this.txtBienSo);
            this.Controls.Add(this.txtHang);
            this.Controls.Add(this.txtMau);
            this.Controls.Add(this.txtNam);
            this.Controls.Add(this.comboChuSoHuu);
            this.Controls.Add(this.comboLoaiXe);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Name = "FormQuanLyXe";
            this.Text = "Quản lý xe";
            this.Load += new System.EventHandler(this.FormQuanLyXe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewXe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


    }
}
