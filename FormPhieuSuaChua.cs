using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace GaraOtoApp
{
    public partial class FormPhieuSuaChua : Form
    {
        string connectionString = @"Data Source=WINDOWS-PC\SQLEXPRESS;Initial Catalog=GaraOto;Integrated Security=True;Trust Server Certificate=True";

        public FormPhieuSuaChua()
        {
            InitializeComponent();
        }

        private void FormPhieuSuaChua_Load(object sender, EventArgs e)
        {
            LoadPhieuSuaChua();
            LoadXe();
            LoadNhanVien();
        }

        private void LoadPhieuSuaChua()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT PhieuId, XeId, NhanVienId, TrangThai, MoTa, NgayTao, NgayHoanThanh FROM PhieuSuaChua", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewPSC.DataSource = dt;
            }
        }

        private void LoadXe()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT XeId, BienSo FROM Xe", conn);
                SqlDataReader reader = cmd.ExecuteReader();
                comboXe.Items.Clear();
                while (reader.Read())
                {
                    comboXe.Items.Add(new ComboBoxItem(reader["BienSo"].ToString(), reader["XeId"]));
                }
            }
        }

        private void LoadNhanVien()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT NguoiDungId, HoTen FROM NguoiDung WHERE VaiTro=1", conn);
                SqlDataReader reader = cmd.ExecuteReader();
                comboNhanVien.Items.Clear();
                while (reader.Read())
                {
                    comboNhanVien.Items.Add(new ComboBoxItem(reader["HoTen"].ToString(), reader["NguoiDungId"]));
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (comboXe.SelectedItem == null)
            {
                MessageBox.Show("Chọn xe!");
                return;
            }

            if (comboNhanVien.SelectedItem == null)
            {
                MessageBox.Show("Chọn nhân viên!");
                return;
            }

            if (txtMoTa.Text.Trim() == "")
            {
                MessageBox.Show("Nhập mô tả!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO PhieuSuaChua (XeId, NhanVienId, TrangThai, MoTa, NgayTao, NgayHoanThanh) " +
                    "VALUES (@xe,@nv,@tt,@mo,@ngayTao,@ngayXong)", conn);

                cmd.Parameters.AddWithValue("@xe", ((ComboBoxItem)comboXe.SelectedItem).Value);
                cmd.Parameters.AddWithValue("@nv", ((ComboBoxItem)comboNhanVien.SelectedItem).Value);
                cmd.Parameters.AddWithValue("@tt", comboTrangThai.SelectedIndex);
                cmd.Parameters.AddWithValue("@mo", txtMoTa.Text);
                cmd.Parameters.AddWithValue("@ngayTao", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@ngayXong", dateTimePicker2.Value);

                cmd.ExecuteNonQuery();
            }

            LoadPhieuSuaChua();
            MessageBox.Show("Thêm phiếu thành công!");
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridViewPSC.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridViewPSC.SelectedRows[0].Cells["PhieuId"].Value);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM PhieuSuaChua WHERE PhieuId=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LoadPhieuSuaChua();
                MessageBox.Show("Xóa phiếu sửa chữa thành công!");
            }
        }
        private void dataGridViewPSC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridViewPSC.Rows[e.RowIndex];

                // load combo xe
                foreach (var item in comboXe.Items)
                {
                    if (((ComboBoxItem)item).Value.ToString() == row.Cells["XeId"].Value.ToString())
                    {
                        comboXe.SelectedItem = item;
                        break;
                    }
                }

                // load combo nhân viên
                foreach (var item in comboNhanVien.Items)
                {
                    if (((ComboBoxItem)item).Value.ToString() == row.Cells["NhanVienId"].Value.ToString())
                    {
                        comboNhanVien.SelectedItem = item;
                        break;
                    }
                }

                comboTrangThai.SelectedIndex = Convert.ToInt32(row.Cells["TrangThai"].Value);
                txtMoTa.Text = row.Cells["MoTa"].Value.ToString();

                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["NgayTao"].Value);

                if (row.Cells["NgayHoanThanh"].Value != DBNull.Value)
                    dateTimePicker2.Value = Convert.ToDateTime(row.Cells["NgayHoanThanh"].Value);
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewPSC.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn phiếu cần sửa!");
                return;
            }

            if (comboXe.SelectedItem == null || comboNhanVien.SelectedItem == null)
            {
                MessageBox.Show("Chọn xe và nhân viên!");
                return;
            }

            if (txtMoTa.Text.Trim() == "")
            {
                MessageBox.Show("Nhập mô tả!");
                return;
            }

            int id = Convert.ToInt32(dataGridViewPSC.SelectedRows[0].Cells["PhieuId"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE PhieuSuaChua SET XeId=@xe, NhanVienId=@nv, TrangThai=@tt, MoTa=@mo, " +
                    "NgayTao=@ngayTao, NgayHoanThanh=@ngayXong WHERE PhieuId=@id", conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@xe", ((ComboBoxItem)comboXe.SelectedItem).Value);
                cmd.Parameters.AddWithValue("@nv", ((ComboBoxItem)comboNhanVien.SelectedItem).Value);
                cmd.Parameters.AddWithValue("@tt", comboTrangThai.SelectedIndex);
                cmd.Parameters.AddWithValue("@mo", txtMoTa.Text);
                cmd.Parameters.AddWithValue("@ngayTao", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@ngayXong", dateTimePicker2.Value);

                cmd.ExecuteNonQuery();
            }

            LoadPhieuSuaChua();
            MessageBox.Show("Sửa phiếu thành công!");
        }

        private void comboNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblXe_Click(object sender, EventArgs e)
        {

        }

        private void comboXe_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblNhanVien_Click(object sender, EventArgs e)
        {

        }

        private void lblTrangThai_Click(object sender, EventArgs e)
        {

        }

        private void comboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtMoTa_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMoTa_Click(object sender, EventArgs e)
        {

        }

        private void lblNgayTao_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblNgayxong_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewPSC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
