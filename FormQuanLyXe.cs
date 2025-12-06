using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GaraOtoApp
{
    public partial class FormQuanLyXe : Form
    {
        string connectionString = @"Data Source=WINDOWS-PC\SQLEXPRESS;Initial Catalog=GaraOto;Integrated Security=True;Trust Server Certificate=True";

        public FormQuanLyXe()
        {
            InitializeComponent();
        }

        private void FormQuanLyXe_Load(object sender, EventArgs e)
        {
            LoadXe();
            LoadComboBox();
            SetPlaceholders();
        }

        private void LoadXe()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT XeId, BienSo, HangXe, MauXe, NamSanXuat FROM Xe", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewXe.DataSource = dt;
            }
        }

        private void LoadComboBox()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                // Chu sở hữu
                SqlDataAdapter da1 = new SqlDataAdapter("SELECT NguoiDungId, HoTen FROM NguoiDung WHERE VaiTro=2", conn);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                comboChuSoHuu.DataSource = dt1;
                comboChuSoHuu.DisplayMember = "HoTen";
                comboChuSoHuu.ValueMember = "NguoiDungId";

                // Loại xe
                SqlDataAdapter da2 = new SqlDataAdapter("SELECT LoaiXeId, TenLoai FROM LoaiXe", conn);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                comboLoaiXe.DataSource = dt2;
                comboLoaiXe.DisplayMember = "TenLoai";
                comboLoaiXe.ValueMember = "LoaiXeId";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {

            if (txtBienSo.Text == "Biển số" || txtBienSo.Text.Trim() == "")
            {
                MessageBox.Show("⚠️ Bạn chưa nhập Biển số!", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtHang.Text == "Hãng xe" || txtHang.Text.Trim() == "")
            {
                MessageBox.Show("⚠️ Bạn chưa nhập Hãng xe!", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtMau.Text == "Màu xe" || txtMau.Text.Trim() == "")
            {
                MessageBox.Show("⚠️ Bạn chưa nhập Màu xe!", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtNam.Text == "Năm sản xuất" || txtNam.Text.Trim() == "")
            {
                MessageBox.Show("⚠️ Bạn chưa nhập Năm sản xuất!", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtNam.Text, out int namSX))
            {
                MessageBox.Show("⚠️ Năm sản xuất phải là số!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Xe (ChuSoHuuId, LoaiXeId, BienSo, HangXe, MauXe, NamSanXuat) " +
                    "VALUES (@chu, @loai, @bien, @hang, @mau, @nam)", conn);

                cmd.Parameters.AddWithValue("@chu", comboChuSoHuu.SelectedValue);
                cmd.Parameters.AddWithValue("@loai", comboLoaiXe.SelectedValue);
                cmd.Parameters.AddWithValue("@bien", txtBienSo.Text);
                cmd.Parameters.AddWithValue("@hang", txtHang.Text);
                cmd.Parameters.AddWithValue("@mau", txtMau.Text);
                cmd.Parameters.AddWithValue("@nam", namSX);

                cmd.ExecuteNonQuery();
            }

            LoadXe();

            MessageBox.Show("✔️ Thêm xe thành công!", "Hoàn tất",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridViewXe.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn xe cần xóa!");
                return;
            }

            int xeId = Convert.ToInt32(dataGridViewXe.SelectedRows[0].Cells["XeId"].Value);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Xe WHERE XeId=@id", conn);
                cmd.Parameters.AddWithValue("@id", xeId);
                cmd.ExecuteNonQuery();
            }
            LoadXe();
            MessageBox.Show("Xóa xe thành công!");
        }

        private void SetPlaceholders()
        {
            SetPlaceholder(txtBienSo, "Biển số");
            SetPlaceholder(txtHang, "Hãng xe");
            SetPlaceholder(txtMau, "Màu xe");
            SetPlaceholder(txtNam, "Năm sản xuất");
        }

        private void SetPlaceholder(TextBox txt, string text)
        {
            txt.Text = text;
            txt.ForeColor = Color.Gray;
            txt.Enter += (s, e) =>
            {
                if (txt.Text == text)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };
            txt.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = text;
                    txt.ForeColor = Color.Gray;
                }
            };
        }

        private void txtBienSo_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridViewXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewXe.Rows[e.RowIndex];

                txtBienSo.Text = row.Cells["BienSo"].Value.ToString();
                txtHang.Text = row.Cells["HangXe"].Value.ToString();
                txtMau.Text = row.Cells["MauXe"].Value.ToString();
                txtNam.Text = row.Cells["NamSanXuat"].Value.ToString();

                comboChuSoHuu.SelectedValue = row.Cells["ChuSoHuuId"].Value;
                comboLoaiXe.SelectedValue = row.Cells["LoaiXeId"].Value;
            }
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewXe.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chưa chọn xe để sửa!");
                return;
            }

            // Kiểm tra nhập chưa
            if (txtBienSo.Text.Trim() == "" || txtBienSo.Text == "Biển số")
            {
                MessageBox.Show("Vui lòng nhập Biển số!");
                return;
            }
            if (txtHang.Text.Trim() == "" || txtHang.Text == "Hãng xe")
            {
                MessageBox.Show("Vui lòng nhập Hãng xe!");
                return;
            }
            if (txtMau.Text.Trim() == "" || txtMau.Text == "Màu xe")
            {
                MessageBox.Show("Vui lòng nhập Màu xe!");
                return;
            }
            if (txtNam.Text.Trim() == "" || txtNam.Text == "Năm sản xuất")
            {
                MessageBox.Show("Vui lòng nhập Năm sản xuất!");
                return;
            }

            int xeId = Convert.ToInt32(dataGridViewXe.SelectedRows[0].Cells["XeId"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Xe SET ChuSoHuuId=@chu, LoaiXeId=@loai, BienSo=@bien, HangXe=@hang, MauXe=@mau, NamSanXuat=@nam " +
                    "WHERE XeId=@id", conn);

                cmd.Parameters.AddWithValue("@chu", comboChuSoHuu.SelectedValue);
                cmd.Parameters.AddWithValue("@loai", comboLoaiXe.SelectedValue);
                cmd.Parameters.AddWithValue("@bien", txtBienSo.Text);
                cmd.Parameters.AddWithValue("@hang", txtHang.Text);
                cmd.Parameters.AddWithValue("@mau", txtMau.Text);
                cmd.Parameters.AddWithValue("@nam", int.Parse(txtNam.Text));
                cmd.Parameters.AddWithValue("@id", xeId);

                cmd.ExecuteNonQuery();
            }

            LoadXe();
            MessageBox.Show("Sửa xe thành công!");
        }

        private void dataGridViewXe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
