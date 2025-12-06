using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace GaraOtoApp
{
    public partial class FormKho : Form
    {
        string connectionString = @"Data Source=WINDOWS-PC\SQLEXPRESS;Initial Catalog=GaraOto;Integrated Security=True;Trust Server Certificate=True";

        public FormKho()
        {
            InitializeComponent();
        }

        private void FormKho_Load(object sender, EventArgs e)
        {
            LoadPhuTung();
        }

        private void LoadPhuTung()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM PhuTung", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewKho.DataSource = dt;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTen.Text.Trim() == "" ||
                txtDonGia.Text.Trim() == "" ||
                txtSoLuong.Text.Trim() == "" ||
                txtDonVi.Text.Trim() == "")
            {
                MessageBox.Show("Hãy nhập đủ thông tin trước khi thêm!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO PhuTung (TenPhuTung, DonGia, SoLuongTon, DonVi) VALUES (@ten,@gia,@sl,@dv)", conn);

                cmd.Parameters.AddWithValue("@ten", txtTen.Text);
                cmd.Parameters.AddWithValue("@gia", txtDonGia.Text);
                cmd.Parameters.AddWithValue("@sl", txtSoLuong.Text);
                cmd.Parameters.AddWithValue("@dv", txtDonVi.Text);

                cmd.ExecuteNonQuery();
            }

            LoadPhuTung();
            MessageBox.Show("Thêm phụ tùng thành công!");
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridViewKho.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridViewKho.SelectedRows[0].Cells["PhuTungId"].Value);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM PhuTung WHERE PhuTungId=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LoadPhuTung();
                MessageBox.Show("Xóa phụ tùng thành công!");
            }
        }
        private void dataGridViewKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtTen.Text = dataGridViewKho.Rows[e.RowIndex].Cells["TenPhuTung"].Value.ToString();
                txtDonGia.Text = dataGridViewKho.Rows[e.RowIndex].Cells["DonGia"].Value.ToString();
                txtSoLuong.Text = dataGridViewKho.Rows[e.RowIndex].Cells["SoLuongTon"].Value.ToString();
                txtDonVi.Text = dataGridViewKho.Rows[e.RowIndex].Cells["DonVi"].Value.ToString();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra đã chọn hàng chưa
            if (dataGridViewKho.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn phụ tùng cần sửa!");
                return;
            }

            // Kiểm tra nhập đủ thông tin chưa
            if (txtTen.Text.Trim() == "" ||
                txtDonGia.Text.Trim() == "" ||
                txtSoLuong.Text.Trim() == "" ||
                txtDonVi.Text.Trim() == "")
            {
                MessageBox.Show("Hãy nhập đủ thông tin trước khi sửa!");
                return;
            }

            int id = Convert.ToInt32(dataGridViewKho.SelectedRows[0].Cells["PhuTungId"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE PhuTung SET TenPhuTung=@ten, DonGia=@gia, SoLuongTon=@sl, DonVi=@dv WHERE PhuTungId=@id", conn);

                cmd.Parameters.AddWithValue("@ten", txtTen.Text);
                cmd.Parameters.AddWithValue("@gia", txtDonGia.Text);
                cmd.Parameters.AddWithValue("@sl", txtSoLuong.Text);
                cmd.Parameters.AddWithValue("@dv", txtDonVi.Text);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            LoadPhuTung();
            MessageBox.Show("Sửa phụ tùng thành công!");
        }

        private void txtDonVi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDonGia_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTen_Click(object sender, EventArgs e)
        {

        }

        private void lblDonVi_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewKho_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
