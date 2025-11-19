using DTOHangHoa;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAOHangHoa
{
    public class HangHoaDAO
    {
        // Chuỗi kết nối riêng trong DAO
        private string StringConnection = "Data Source=DESKTOP-I9IRUBC;Initial Catalog=QLHangHoa;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        // 🟢 Lấy toàn bộ danh sách hàng hóa
        public DataTable LayDanhSachHangHoa()
        {
            using (SqlConnection conn = new SqlConnection(StringConnection))
            {
                SqlDataAdapter boThichUng = new SqlDataAdapter("sp_GetAllHang", conn);
                boThichUng.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable bangHang = new DataTable();
                boThichUng.Fill(bangHang);
                return bangHang;
            }
        }

        // 🟢 Thêm hàng hóa mới
        public bool ThemHangHoa(HangHoaDTO hang)
        {
            using (SqlConnection conn = new SqlConnection(StringConnection))
            {
                try
                {
                    conn.Open();
                    SqlCommand lenh = new SqlCommand("sp_InsertHang", conn);
                    lenh.CommandType = CommandType.StoredProcedure;

                    lenh.Parameters.AddWithValue("@MaHang", hang.MaHang);
                    lenh.Parameters.AddWithValue("@TenHang", hang.TenHang);
                    lenh.Parameters.AddWithValue("@SoLuong", hang.SoLuong);
                    lenh.Parameters.AddWithValue("@DonGiaNhap", hang.DonGiaNhap);
                    lenh.Parameters.AddWithValue("@DonGiaBan", hang.DonGiaBan);
                    lenh.Parameters.AddWithValue("@Hinh", string.IsNullOrEmpty(hang.Hinh) ? (object)DBNull.Value : hang.Hinh);
                    lenh.Parameters.AddWithValue("@GhiChu", string.IsNullOrEmpty(hang.GhiChu) ? (object)DBNull.Value : hang.GhiChu);
                    lenh.Parameters.AddWithValue("@MaCLieu", hang.MaChatLieu);

                    return lenh.ExecuteNonQuery() > 0;
                }
                catch (Exception loi)
                {
                    throw new Exception("Lỗi khi thêm hàng hóa: " + loi.Message);
                }
            }
        }

        // 🟢 Cập nhật hàng hóa
        public bool CapNhatHangHoa(HangHoaDTO hang)
        {
            using (SqlConnection conn = new SqlConnection(StringConnection))
            {
                try
                {
                    conn.Open();
                    SqlCommand lenh = new SqlCommand("sp_UpdateHang", conn);
                    lenh.CommandType = CommandType.StoredProcedure;

                    lenh.Parameters.AddWithValue("@MaHang", hang.MaHang);
                    lenh.Parameters.AddWithValue("@TenHang", hang.TenHang);
                    lenh.Parameters.AddWithValue("@SoLuong", hang.SoLuong);
                    lenh.Parameters.AddWithValue("@DonGiaNhap", hang.DonGiaNhap);
                    lenh.Parameters.AddWithValue("@DonGiaBan", hang.DonGiaBan);
                    lenh.Parameters.AddWithValue("@Hinh", string.IsNullOrEmpty(hang.Hinh) ? (object)DBNull.Value : hang.Hinh);
                    lenh.Parameters.AddWithValue("@GhiChu", string.IsNullOrEmpty(hang.GhiChu) ? (object)DBNull.Value : hang.GhiChu);
                    lenh.Parameters.AddWithValue("@MaCLieu", hang.MaChatLieu);

                    return lenh.ExecuteNonQuery() > 0;
                }
                catch (Exception loi)
                {
                    throw new Exception("Lỗi khi cập nhật hàng hóa: " + loi.Message);
                }
            }
        }

        // 🟢 Xóa hàng hóa
        public bool XoaHangHoa(string maHang)
        {
            using (SqlConnection conn = new SqlConnection(StringConnection))
            {
                try
                {
                    conn.Open();
                    SqlCommand lenh = new SqlCommand("sp_DeleteHang", conn);
                    lenh.CommandType = CommandType.StoredProcedure;
                    lenh.Parameters.AddWithValue("@MaHang", maHang);

                    return lenh.ExecuteNonQuery() > 0;
                }
                catch (Exception loi)
                {
                    throw new Exception("Lỗi khi xóa hàng hóa: " + loi.Message);
                }
            }
        }

        // 🟢 Tìm kiếm hàng hóa theo tên
        public DataTable TimKiemHangHoa(string maHang)
        {
            using (SqlConnection conn = new SqlConnection(StringConnection))
            {
                string query = "SELECT * FROM DMHang WHERE MaHang = @MaHang";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@MaHang", maHang);

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // 🟢 Lấy danh sách chất liệu
        public DataTable LayDanhSachChatLieu()
        {
            using (SqlConnection conn = new SqlConnection(StringConnection))
            {
                SqlDataAdapter boThichUng = new SqlDataAdapter("sp_GetAllChatLieu", conn);
                boThichUng.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable bangChatLieu = new DataTable();
                boThichUng.Fill(bangChatLieu);
                return bangChatLieu;
            }
        }
    }
}
