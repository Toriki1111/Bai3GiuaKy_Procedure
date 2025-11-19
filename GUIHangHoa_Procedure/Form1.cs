using System;
using System.Data;
using System.Windows.Forms;
using BUSHangHoa;
using DTOHangHoa;
using System.IO;
using System.Drawing;

namespace GUIHangHoa_Procedure
{
    public partial class Form1 : Form
    {
        private HangHoaBUS bus = new HangHoaBUS();
        private DataTable dtHangHoa;
        private string maHangDangChon = "";
        private bool dangSua = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDanhSachHangHoa();
            LoadChatLieuVaoComboBox();
        }

        // TẢI DANH SÁCH HÀNG HÓA
        private void LoadDanhSachHangHoa()
        {
            try
            {
                dtHangHoa = bus.LayDanhSachHangHoa();
                dataGridView1.DataSource = dtHangHoa;

                // Đặt tiêu đề cột
                dataGridView1.Columns["MaHang"].HeaderText = "Mã Hàng";
                dataGridView1.Columns["TenHang"].HeaderText = "Tên Hàng";
                dataGridView1.Columns["SoLuong"].HeaderText = "Số Lượng";
                dataGridView1.Columns["DonGiaNhap"].HeaderText = "Giá Nhập";
                dataGridView1.Columns["DonGiaBan"].HeaderText = "Giá Bán";
                dataGridView1.Columns["Hinh"].HeaderText = "Đường Dẫn Ảnh";
                dataGridView1.Columns["GhiChu"].HeaderText = "Ghi Chú";
                dataGridView1.Columns["MaCLieu"].HeaderText = "Mã Chất Liệu";

                // Format
                dataGridView1.Columns["DonGiaNhap"].DefaultCellStyle.Format = "";
                dataGridView1.Columns["DonGiaBan"].DefaultCellStyle.Format = "";
                dataGridView1.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // TẢI CHẤT LIỆU VÀO COMBOBOX
        private void LoadChatLieuVaoComboBox()
        {
            try
            {
                DataTable dt = bus.LayDanhSachChatLieu();
                ChatLieu_comboBox.DataSource = dt;
                ChatLieu_comboBox.DisplayMember = "TenCLieu";
                ChatLieu_comboBox.ValueMember = "MaCLieu";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chất liệu: " + ex.Message);
            }
        }

        // NÚT MỞ ẢNH (TÊN: AnhPath_Button)
        private void AnhPath_Button_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Chọn ảnh hàng hóa";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.Text = ofd.FileName; // Hiện path
                    try
                    {
                        pictureBox1.Image = Image.FromFile(ofd.FileName); // Hiện ảnh
                    }
                    catch
                    {
                        MessageBox.Show("Không thể tải ảnh.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        // KHI CHỌN DÒNG TRONG DATAGRIDVIEW
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                maHangDangChon = row.Cells["MaHang"].Value.ToString();

                MaHang_textBox.Text = row.Cells["MaHang"].Value.ToString();
                TenHang_textBox.Text = row.Cells["TenHang"].Value.ToString();
                SoLuong_textBox.Text = row.Cells["SoLuong"].Value.ToString();
                GiaNhap_textBox.Text = row.Cells["DonGiaNhap"].Value.ToString();
                GiaBan_textBox.Text = row.Cells["DonGiaBan"].Value.ToString();
                richTextBox1.Text = row.Cells["Hinh"].Value?.ToString() ?? "";
                richTextBox2.Text = row.Cells["GhiChu"].Value?.ToString() ?? "";
                ChatLieu_comboBox.SelectedValue = row.Cells["MaCLieu"].Value?.ToString() ?? "";

                // Hiện ảnh nếu có
                if (!string.IsNullOrEmpty(richTextBox1.Text) && File.Exists(richTextBox1.Text))
                {
                    try { pictureBox1.Image = Image.FromFile(richTextBox1.Text); }
                    catch { pictureBox1.Image = null; }
                }
                else
                {
                    pictureBox1.Image = null;
                }
                dangSua = true;
                MaHang_textBox.ReadOnly = true;
            }
        }

        // NÚT THÊM
        private void Them_Button_Click(object sender, EventArgs e)
        {
            try
            {
                HangHoaDTO hang = LayDuLieuTuForm();
                if (bus.ThemHangHoa(hang))
                {
                    MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachHangHoa();
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dangSua = false;
            MaHang_textBox.ReadOnly = false;
        }

        // NÚT SỬA
        private void Sua_Button_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maHangDangChon))
            {
                MessageBox.Show("Vui lòng chọn hàng hóa để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                HangHoaDTO hang = LayDuLieuTuForm();
                if (bus.CapNhatHangHoa(hang))
                {
                    MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachHangHoa();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // NÚT XÓA
        private void Xoa_Button_Click(object sender, EventArgs e)
        {
            // Ưu tiên: Dùng Mã Hàng từ ô nhập (nếu có)
            string maHangNhap = MaHang_textBox.Text.Trim();

            if (!string.IsNullOrEmpty(maHangNhap))
            {
                // Xác nhận xóa theo mã nhập
                if (MessageBox.Show($"Xóa hàng hóa có mã '{maHangNhap}'?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (bus.XoaHangHoa(maHangNhap))
                        {
                            MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDanhSachHangHoa();
                            LamMoiForm();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy mã hàng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (!string.IsNullOrEmpty(maHangDangChon))
            {
                // Nếu không nhập mã → dùng dòng đang chọn (giữ chức năng cũ)
                if (MessageBox.Show($"Xóa hàng hóa '{maHangDangChon}'?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (bus.XoaHangHoa(maHangDangChon))
                        {
                            MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDanhSachHangHoa();
                            LamMoiForm();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập Mã Hàng hoặc chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void HienThiChiTietTuDong(DataGridViewRow row) // Ham hỗ trợ cho nút tìm kiếm show 1 dòng
        {
            maHangDangChon = row.Cells["MaHang"].Value.ToString();

            MaHang_textBox.Text = row.Cells["MaHang"].Value.ToString();
            TenHang_textBox.Text = row.Cells["TenHang"].Value.ToString();
            SoLuong_textBox.Text = row.Cells["SoLuong"].Value.ToString();
            GiaNhap_textBox.Text = row.Cells["DonGiaNhap"].Value.ToString();
            GiaBan_textBox.Text = row.Cells["DonGiaBan"].Value.ToString();
            richTextBox1.Text = row.Cells["Hinh"].Value?.ToString() ?? "";
            richTextBox2.Text = row.Cells["GhiChu"].Value?.ToString() ?? "";
            ChatLieu_comboBox.SelectedValue = row.Cells["MaCLieu"].Value?.ToString() ?? "";

            // Hiện ảnh
            if (!string.IsNullOrEmpty(richTextBox1.Text) && File.Exists(richTextBox1.Text))
            {
                try { pictureBox1.Image = Image.FromFile(richTextBox1.Text); }
                catch { pictureBox1.Image = null; }
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        // NÚT TÌM KIẾM
        private void TimKiem_Button_Click(object sender, EventArgs e)
        {
            string maHang = MaHang_textBox.Text.Trim();

            if (string.IsNullOrEmpty(maHang))
            {
                LoadDanhSachHangHoa();
                return;
            }

            try
            {
                DataTable dt = bus.TimKiemHangHoa(maHang);
                dataGridView1.DataSource = dt;

                if (dt.Rows.Count > 0)
                {
                    // TỰ ĐỘNG CHỌN + HIỂN THỊ CHI TIẾT
                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[0].Selected = true;
                    dataGridView1.CurrentCell = dataGridView1.Rows[0].Cells[0];

                    HienThiChiTietTuDong(dataGridView1.Rows[0]);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy mã hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // HỖ TRỢ: LÀM MỚI FORM
        private void LamMoiForm()
        {
            MaHang_textBox.Clear();
            TenHang_textBox.Clear();
            SoLuong_textBox.Clear();
            GiaNhap_textBox.Clear();
            GiaBan_textBox.Clear();
            richTextBox1.Clear();
            richTextBox2.Clear();
            ChatLieu_comboBox.SelectedIndex = -1;
            pictureBox1.Image = null;
            maHangDangChon = "";
            MaHang_textBox.Focus();
        }

        // NÚT BỎ QUA
        private void BoQua_Button_Click(object sender, EventArgs e)
        {
           
            LamMoiForm();
            LoadDanhSachHangHoa();

            // 3. Xóa chọn trong DataGridView
            dataGridView1.ClearSelection();
        }

        // NÚT THOÁT
        private void Thoat_Button_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // HỖ TRỢ: LẤY DỮ LIỆU TỪ FORM
        private HangHoaDTO LayDuLieuTuForm()
        {
            if (string.IsNullOrEmpty(MaHang_textBox.Text.Trim()))
                throw new Exception("Mã hàng không được để trống.");
            if (string.IsNullOrEmpty(TenHang_textBox.Text.Trim()))
                throw new Exception("Tên hàng không được để trống.");

            return new HangHoaDTO
            {
                MaHang = MaHang_textBox.Text.Trim(),
                TenHang = TenHang_textBox.Text.Trim(),
                SoLuong = int.TryParse(SoLuong_textBox.Text, out int sl) ? sl : 0,
                DonGiaNhap = decimal.TryParse(GiaNhap_textBox.Text, out decimal nhap) ? nhap : 0,
                DonGiaBan = decimal.TryParse(GiaBan_textBox.Text, out decimal ban) ? ban : 0,
                Hinh = string.IsNullOrEmpty(richTextBox1.Text.Trim()) ? null : richTextBox1.Text.Trim(),
                GhiChu = richTextBox2.Text,
                MaChatLieu = ChatLieu_comboBox.SelectedValue?.ToString() ?? ""
            };
        }

        
        // CÁC HÀM RỖNG (GIỮ LẠI)
        private void richTextBox2_TextChanged(object sender, EventArgs e) { }
        private void MaHang_textBox_TextChanged(object sender, EventArgs e) { }
        private void TenHang_textBox_TextChanged(object sender, EventArgs e) { }
        private void ChatLieu_comboBox_SelectedIndexChanged(object sender, EventArgs e) { }
        private void SoLuong_textBox_TextChanged(object sender, EventArgs e) { }
        private void GiaNhap_textBox_TextChanged(object sender, EventArgs e) { }
        private void GiaBan_textBox_TextChanged(object sender, EventArgs e) { }
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
    }
}