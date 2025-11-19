using System;
using System.Data;
using DTOHangHoa;
using DAOHangHoa;

namespace BUSHangHoa
{
    public class HangHoaBUS
    {
        private HangHoaDAO dao = new HangHoaDAO();

        // 🟢 Lấy danh sách tất cả hàng hóa
        public DataTable LayDanhSachHangHoa()
        {
            return dao.LayDanhSachHangHoa();
        }

        // 🟢 Thêm hàng hóa
        public bool ThemHangHoa(HangHoaDTO hang)
        {
            // Có thể thêm xử lý nghiệp vụ trước khi gọi DAO
            if (string.IsNullOrEmpty(hang.MaHang) || string.IsNullOrEmpty(hang.TenHang))
                throw new Exception("Mã hàng và Tên hàng không được để trống.");

            return dao.ThemHangHoa(hang);
        }

        // 🟢 Cập nhật hàng hóa
        public bool CapNhatHangHoa(HangHoaDTO hang)
        {
            if (string.IsNullOrEmpty(hang.MaHang))
                throw new Exception("Phải có mã hàng để cập nhật.");

            return dao.CapNhatHangHoa(hang);
        }

  
        public bool XoaHangHoa(string maHang)
        {
            if (string.IsNullOrEmpty(maHang))
                throw new Exception("Phải có mã hàng để xóa.");

            return dao.XoaHangHoa(maHang);
        }

    
        public DataTable TimKiemHangHoa(string keyword)
        {
            // Tìm theo cả MaHang và TenHang
            return dao.TimKiemHangHoa(keyword);
        }

        // 🟢 Lấy danh sách chất liệu
        public DataTable LayDanhSachChatLieu()
        {
            return dao.LayDanhSachChatLieu();
        }
    }
}
