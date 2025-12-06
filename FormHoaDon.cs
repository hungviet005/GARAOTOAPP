using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace GaraOtoApp
{
    public partial class FormHoaDon : Form
    {
        string connectionString = @"Data Source=WINDOWS-PC\SQLEXPRESS;Initial Catalog=GaraOto;Integrated Security=True;Trust Server Certificate=True";

        public FormHoaDon()
        {
            InitializeComponent();
        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            LoadHoaDon();
            LoadPhieuSuaChua();
        }

        // ================================================
        // LOAD HÓA ĐƠN + TÊN KHÁCH + NỘI DUNG SỬA
        // ================================================
        private void LoadHoaDon()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT " +
                    "   hd.HoaDonId, " +
                    "   hd.PhieuId, " +
                    "   hd.TongTien, " +
                    "   hd.NgayThanhToan, " +
                    "   hd.PhuongThucTT, " +
                    "   nd.HoTen AS TenKhach, " +
                    "   p.MoTa AS NoiDung " +
                    "FROM HoaDon hd " +
                    "JOIN PhieuSuaChua p ON hd.PhieuId = p.PhieuId " +
                    "JOIN Xe x ON x.XeId = p.XeId " +
                    "JOIN NguoiDung nd ON nd.NguoiDungId = x.ChuSoHuuId",
                    conn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewHoaDon.DataSource = dt;

                dataGridViewHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        // ================================================
        // LOAD DANH SÁCH PHIẾU VÀO COMBOBOX
        // ================================================
        private void LoadPhieuSuaChua()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT PhieuId FROM PhieuSuaChua", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                comboPhieu.Items.Clear();
                while (reader.Read())
                {
                    comboPhieu.Items.Add(new ComboBoxItem("Phiếu " + reader["PhieuId"].ToString(), reader["PhieuId"]));
                }
            }
        }

        // ================================================
        // CLICK DÒNG HÓA ĐƠN → LOAD THÔNG TIN
        // ================================================
        private void dataGridViewHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridViewHoaDon.Rows[e.RowIndex];

            txtTongTien.Text = row.Cells["TongTien"].Value?.ToString() ?? "";
            comboPhuongThuc.Text = row.Cells["PhuongThucTT"].Value?.ToString() ?? "";

            string phieuId = row.Cells["PhieuId"].Value.ToString();
            foreach (ComboBoxItem item in comboPhieu.Items)
            {
                if (item.Value.ToString() == phieuId)
                {
                    comboPhieu.SelectedItem = item;
                    break;
                }
            }

            // Load khách hàng + nội dung sửa từ bảng
            txtKhachHang.Text = row.Cells["TenKhach"].Value?.ToString() ?? "";
            txtNoiDung.Text = row.Cells["NoiDung"].Value?.ToString() ?? "";
        }

        // ================================================
        // THÊM HÓA ĐƠN
        // ================================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (comboPhieu.SelectedItem == null || txtTongTien.Text.Trim() == "")
            {
                MessageBox.Show("Chọn phiếu và nhập tổng tiền!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO HoaDon (PhieuId, TongTien, NgayThanhToan, PhuongThucTT) " +
                    "VALUES (@phieu, @tong, GETDATE(), @pt)", conn);

                cmd.Parameters.AddWithValue("@phieu", ((ComboBoxItem)comboPhieu.SelectedItem).Value);
                cmd.Parameters.AddWithValue("@tong", float.Parse(txtTongTien.Text));
                cmd.Parameters.AddWithValue("@pt", comboPhuongThuc.SelectedItem?.ToString() ?? "Tiền mặt");

                cmd.ExecuteNonQuery();
            }

            LoadHoaDon();
            MessageBox.Show("Thêm hóa đơn thành công!");
        }

        // ================================================
        // SỬA HÓA ĐƠN
        // ================================================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn hóa đơn cần sửa!");
                return;
            }

            int id = Convert.ToInt32(dataGridViewHoaDon.SelectedRows[0].Cells["HoaDonId"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE HoaDon SET PhieuId=@phieu, TongTien=@tong, PhuongThucTT=@pt WHERE HoaDonId=@id",
                    conn);

                cmd.Parameters.AddWithValue("@phieu", ((ComboBoxItem)comboPhieu.SelectedItem).Value);
                cmd.Parameters.AddWithValue("@tong", float.Parse(txtTongTien.Text));
                cmd.Parameters.AddWithValue("@pt", comboPhuongThuc.SelectedItem?.ToString());
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            LoadHoaDon();
            MessageBox.Show("Cập nhật hóa đơn thành công!");
        }

        // ================================================
        // XÓA HÓA ĐƠN
        // ================================================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridViewHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn hóa đơn cần xóa!");
                return;
            }

            int id = Convert.ToInt32(dataGridViewHoaDon.SelectedRows[0].Cells["HoaDonId"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM HoaDon WHERE HoaDonId=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            LoadHoaDon();
            MessageBox.Show("Xóa hóa đơn thành công!");
        }

        // ================================================
        // BÁO CÁO DOANH THU
        // ================================================
        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT SUM(TongTien) FROM HoaDon WHERE NgayThanhToan BETWEEN @from AND @to",
                    conn);

                cmd.Parameters.AddWithValue("@from", dtpFrom.Value.Date);
                cmd.Parameters.AddWithValue("@to", dtpTo.Value.Date);

                object result = cmd.ExecuteScalar();
                float total = 0;

                if (result != DBNull.Value && result != null)
                    total = float.Parse(result.ToString());

                lblTongDoanhThu.Text = "Tổng doanh thu: " + total.ToString("N0") + " VNĐ";
            }
        }

        private void comboPhieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Không cần load thêm vì tất cả đã có trong bảng
        }
    }
}
