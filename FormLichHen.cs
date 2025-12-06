using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace GaraOtoApp
{
    public partial class FormLichHen : Form
    {
        string connectionString = @"Data Source=WINDOWS-PC\SQLEXPRESS;Initial Catalog=GaraOto;Integrated Security=True;Trust Server Certificate=True";

        private int selectedId = -1;

        public FormLichHen()
        {
            InitializeComponent();

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            dataGridViewLichHen.CellClick += dataGridViewLichHen_CellClick;
        }

        private void FormLichHen_Load(object sender, EventArgs e)
        {
            LoadLichHen();
            LoadXe();
            LoadKhachHang();
            LoadNhanVien();
        }

        // ============================
        // LOAD DATA
        // ============================
        private void LoadLichHen()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT LichHenId, XeId, KhachHangId, NhanVienId, ThoiGianHen, GhiChu, TrangThai FROM LichHen",
                    conn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewLichHen.DataSource = dt;
            }
        }

        private void LoadXe()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT XeId, BienSo FROM Xe", conn);
                SqlDataReader rd = cmd.ExecuteReader();

                comboXe.Items.Clear();
                while (rd.Read())
                {
                    comboXe.Items.Add(new ComboBoxItem(rd["BienSo"].ToString(), rd["XeId"]));
                }
            }
        }

        private void LoadKhachHang()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT NguoiDungId, HoTen FROM NguoiDung WHERE VaiTro=2", conn);
                SqlDataReader rd = cmd.ExecuteReader();

                comboKhachHang.Items.Clear();
                while (rd.Read())
                {
                    comboKhachHang.Items.Add(new ComboBoxItem(rd["HoTen"].ToString(), rd["NguoiDungId"]));
                }
            }
        }

        private void LoadNhanVien()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT NguoiDungId, HoTen FROM NguoiDung WHERE VaiTro=1", conn);
                SqlDataReader rd = cmd.ExecuteReader();

                comboNhanVien.Items.Clear();
                while (rd.Read())
                {
                    comboNhanVien.Items.Add(new ComboBoxItem(rd["HoTen"].ToString(), rd["NguoiDungId"]));
                }
            }
        }

        // =====================================================
        // HÀM LẤY GIÁ TRỊ COMBOBOX
        // =====================================================
        private int GetComboValue(ComboBox combo)
        {
            if (combo.SelectedItem is ComboBoxItem item)
                return item.Value;

            int id;
            if (int.TryParse(combo.Text, out id))
                return id;

            MessageBox.Show("Giá trị nhập không hợp lệ: " + combo.Text);
            throw new Exception("Invalid combo input");
        }

        // =====================================================
        // THÊM
        // =====================================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            int xeId = GetComboValue(comboXe);
            int khId = GetComboValue(comboKhachHang);

            int nv;
            int? nvId = null;

            if (comboNhanVien.SelectedItem is ComboBoxItem nvItem)
                nvId = nvItem.Value;
            else if (int.TryParse(comboNhanVien.Text, out nv))
                nvId = nv;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO LichHen (XeId, KhachHangId, NhanVienId, ThoiGianHen, GhiChu, TrangThai) VALUES (@Xe, @Kh, @Nv, @TG, @GC, 0)",
                    conn);

                cmd.Parameters.AddWithValue("@Xe", xeId);
                cmd.Parameters.AddWithValue("@Kh", khId);
                cmd.Parameters.AddWithValue("@Nv", nvId.HasValue ? (object)nvId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@TG", dateTimePickerHen.Value);
                cmd.Parameters.AddWithValue("@GC", txtGhiChu.Text);

                cmd.ExecuteNonQuery();
            }

            LoadLichHen();
            MessageBox.Show("Thêm lịch hẹn thành công!");
        }

        // =====================================================
        // CELL CLICK
        // =====================================================
        private void dataGridViewLichHen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridViewLichHen.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["LichHenId"].Value);

            LoadComboValue(comboXe, Convert.ToInt32(row.Cells["XeId"].Value));
            LoadComboValue(comboKhachHang, Convert.ToInt32(row.Cells["KhachHangId"].Value));
            LoadComboValue(comboNhanVien, Convert.ToInt32(row.Cells["NhanVienId"].Value));

            dateTimePickerHen.Value = Convert.ToDateTime(row.Cells["ThoiGianHen"].Value);
            txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString();
        }

        private void LoadComboValue(ComboBox combo, int value)
        {
            int index = combo.Items.Cast<ComboBoxItem>()
                .ToList()
                .FindIndex(x => x.Value == value);

            if (index >= 0)
                combo.SelectedIndex = index;
            else
                combo.Text = value.ToString();
        }

        // =====================================================
        // SỬA
        // =====================================================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Hãy chọn lịch hẹn để sửa!");
                return;
            }

            int xeId = GetComboValue(comboXe);
            int khId = GetComboValue(comboKhachHang);

            int nv;
            int? nvId = null;

            if (comboNhanVien.SelectedItem is ComboBoxItem nvItem)
                nvId = nvItem.Value;
            else if (int.TryParse(comboNhanVien.Text, out nv))
                nvId = nv;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    @"UPDATE LichHen 
                      SET XeId=@Xe, KhachHangId=@Kh, NhanVienId=@Nv, ThoiGianHen=@TG, GhiChu=@GC 
                      WHERE LichHenId=@Id",
                    conn);

                cmd.Parameters.AddWithValue("@Xe", xeId);
                cmd.Parameters.AddWithValue("@Kh", khId);
                cmd.Parameters.AddWithValue("@Nv", nvId.HasValue ? (object)nvId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@TG", dateTimePickerHen.Value);
                cmd.Parameters.AddWithValue("@GC", txtGhiChu.Text);
                cmd.Parameters.AddWithValue("@Id", selectedId);

                cmd.ExecuteNonQuery();
            }

            LoadLichHen();
            MessageBox.Show("Sửa thành công!");
        }

        // =====================================================
        // XÓA
        // =====================================================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Hãy chọn lịch hẹn để xóa!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM LichHen WHERE LichHenId=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", selectedId);

                cmd.ExecuteNonQuery();
            }

            LoadLichHen();
            MessageBox.Show("Xóa thành công!");
        }

        private void dataGridViewLichHen_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panelRight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridViewLichHen_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    public class ComboBoxItem
    {
        public string Text { get; set; }
        public int Value { get; set; }

        public ComboBoxItem(string text, object value)
        {
            Text = text;
            Value = Convert.ToInt32(value);
        }

        public override string ToString()
        {
            return Text;
        }
    }
}
