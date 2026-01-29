using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DataBase.DAL;
using DataBase.Entyties;
using Guna.UI2.WinForms;
using System.Drawing;

namespace QuanLyNhaSach
{
    public partial class FormBanHang : Form
    {
        private SachDAL _sachDAL;
        private KhachHangDAL _khachHangDAL;
        private HoaDonDAL _hoaDonDAL;
        private ChiTietHoaDonDAL _chiTietHoaDonDAL;
        private NhanVien _nhanVienHienTai;

        private List<ChiTietHoaDon> _gioHang;
        private KhachHang _khachHangHienTai;
        private decimal _tongTien = 0;
        private bool _isEditing = false;
        private int _currentKhachHangId = 0;

        public FormBanHang(NhanVien nhanVien)
        {
            InitializeComponent();
            _nhanVienHienTai = nhanVien;
            _sachDAL = new SachDAL();
            _khachHangDAL = new KhachHangDAL();
            _hoaDonDAL = new HoaDonDAL();
            _chiTietHoaDonDAL = new ChiTietHoaDonDAL();
            _gioHang = new List<ChiTietHoaDon>();

            SetupDataGridViews();
            LoadData();
            HienThiThongTinNhanVien();
            LoadKhachHangData();
            LoadAvatar();
        }

        private void LoadAvatar()
        {
            try
            {
                // Lấy đường dẫn gốc Debug
                string debugPath = Application.StartupPath;

                // Ghép thành đường dẫn ảnh đầy đủ
                string avatarPath = Path.Combine(debugPath, "AnhDaiDien", _nhanVienHienTai.Anh);

                if (File.Exists(avatarPath))
                {
                    picAnhDaiDien.Image = Image.FromFile(avatarPath);
                    picADD.Image = Image.FromFile(avatarPath);
                }
                else
                {
                    picAnhDaiDien.Image = null; // ảnh mặc định
                    picADD.Image = null; // ảnh mặc định
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load avatar: " + ex.Message);
            }
        }

        private void HienThiThongTinNhanVien()
        {
            lblTenNhanVien.Text = _nhanVienHienTai.HoTen;
            lblHoTen.Text = _nhanVienHienTai.HoTen;
            lblEmail.Text = _nhanVienHienTai.Email ?? "Chưa có email";
            lblChucVu.Text = "Nhân viên bán hàng";
        }

        private void SetupDataGridViews()
        {
            // Setup columns for dgvSach
            dgvSach.Columns.Clear();
            dgvSach.Columns.Add("MaSach", "Mã Sách");
            dgvSach.Columns.Add("TenSach", "Tên Sách");
            dgvSach.Columns.Add("TacGia", "Tác Giả");
            dgvSach.Columns.Add("TheLoai", "Thể Loại");
            dgvSach.Columns.Add("DonGia", "Đơn Giá");
            dgvSach.Columns.Add("SoLuongTon", "Tồn Kho");

            // Setup columns for dgvGioHang
            dgvGioHang.Columns.Clear();
            dgvGioHang.Columns.Add("MaSach", "Mã Sách");
            dgvGioHang.Columns.Add("TenSach", "Tên Sách");
            dgvGioHang.Columns.Add("SoLuong", "Số Lượng");
            dgvGioHang.Columns.Add("DonGia", "Đơn Giá");
            dgvGioHang.Columns.Add("ThanhTien", "Thành Tiền");
        }

        private void LoadKhachHangData()
        {
            try
            {
                var khachHangs = _khachHangDAL.GetAll();

                dgvKhachHang.Columns.Clear();
                dgvKhachHang.AutoGenerateColumns = false;
                dgvKhachHang.ColumnHeadersVisible = true;
                dgvKhachHang.RowTemplate.Height = 35;
                dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "MaKH",
                    HeaderText = "Mã KH",
                    DataPropertyName = "MaKH",
                    Width = 80
                });

                dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "HoTen",
                    HeaderText = "Họ Tên",
                    DataPropertyName = "HoTen",
                    Width = 200
                });

                dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Email",
                    HeaderText = "Email",
                    DataPropertyName = "Email",
                    Width = 200
                });

                dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "DienThoai",
                    HeaderText = "Điện Thoại",
                    DataPropertyName = "DienThoai",
                    Width = 120
                });

                dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "DiaChi",
                    HeaderText = "Địa Chỉ",
                    DataPropertyName = "DiaChi",
                    Width = 250
                });

                dgvKhachHang.DataSource = khachHangs.Select(kh => new
                {
                    kh.MaKH,
                    kh.HoTen,
                    kh.Email,
                    kh.DienThoai,
                    kh.DiaChi
                }).ToList();

                dgvKhachHang.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu khách hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            txtMaKH.Clear();
            txtHoTen.Clear();
            txtEmail.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();

            txtHoTen.Enabled = false;
            txtEmail.Enabled = false;
            txtDienThoai.Enabled = false;
            txtDiaChi.Enabled = false;

            _isEditing = false;
            _currentKhachHangId = 0;

            btnAddKH.Enabled = true;
            btnUpdateKH.Enabled = false;
            btnDeleteKH.Enabled = false;
            btnSaveKH.Enabled = false;
            btnCancelKH.Enabled = false;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập email", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDienThoai.Text))
            {
                MessageBox.Show("Vui lòng nhập điện thoại", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // ============================
        //   SỰ KIỆN CLICK CÁC NÚT
        // ============================

        private void btnAddKH_Click(object sender, EventArgs e)
        {
            ResetForm();
            txtMaKH.Text = "Tự động";
            _isEditing = false;
            btnSaveKH.Enabled = true;
            btnCancelKH.Enabled = true;
            btnAddKH.Enabled = false;

            txtHoTen.Enabled = true;
            txtEmail.Enabled = true;
            txtDienThoai.Enabled = true;
            txtDiaChi.Enabled = true;
        }

        private void btnUpdateKH_Click(object sender, EventArgs e)
        {
            if (_currentKhachHangId == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để sửa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isEditing = true;
            btnSaveKH.Enabled = true;
            btnCancelKH.Enabled = true;
            btnUpdateKH.Enabled = false;
            btnDeleteKH.Enabled = false;
            btnAddKH.Enabled = false;

            txtHoTen.Enabled = true;
            txtEmail.Enabled = true;
            txtDienThoai.Enabled = true;
            txtDiaChi.Enabled = true;
        }

        private void btnDeleteKH_Click(object sender, EventArgs e)
        {
            if (_currentKhachHangId == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để xóa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (_khachHangDAL.Delete(_currentKhachHangId))
                {
                    MessageBox.Show("Xóa khách hàng thành công", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadKhachHangData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Xóa khách hàng thất bại", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSaveKH_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                var khachHang = new KhachHang
                {
                    HoTen = txtHoTen.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    DienThoai = txtDienThoai.Text.Trim(),
                    DiaChi = txtDiaChi.Text.Trim()
                };

                bool result;
                if (_isEditing)
                {
                    khachHang.MaKH = _currentKhachHangId;
                    result = _khachHangDAL.Update(khachHang);
                }
                else
                {
                    result = _khachHangDAL.Add(khachHang);
                }

                if (result)
                {
                    string message = _isEditing ? "Cập nhật khách hàng thành công" : "Thêm khách hàng thành công";
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadKhachHangData();
                    ResetForm();
                }
                else
                {
                    string message = _isEditing ? "Cập nhật khách hàng thất bại" : "Thêm khách hàng thất bại";
                    MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelKH_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        // ============================
        //   SỰ KIỆN DATAGRIDVIEW
        // ============================

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || _isEditing) return;

                var row = dgvKhachHang.Rows[e.RowIndex];
                _currentKhachHangId = int.Parse(row.Cells["MaKH"].Value.ToString());

                var khachHang = _khachHangDAL.GetById(_currentKhachHangId);
                if (khachHang != null)
                {
                    txtMaKH.Text = khachHang.MaKH.ToString();
                    txtHoTen.Text = khachHang.HoTen;
                    txtEmail.Text = khachHang.Email;
                    txtDienThoai.Text = khachHang.DienThoai;
                    txtDiaChi.Text = khachHang.DiaChi;

                    btnUpdateKH.Enabled = true;
                    btnDeleteKH.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn khách hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================
        //   SỰ KIỆN TÌM KIẾM
        // ============================

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }


        private void LoadData()
        {
            LoadSach();
            LoadGioHang();
        }

        private void LoadSach()
        {
            try
            {
                var sachList = _sachDAL.GetAll();
                dgvSach.Rows.Clear();

                foreach (var sach in sachList)
                {
                    dgvSach.Rows.Add(
                        sach.MaSach,
                        sach.TenSach,
                        sach.TacGia,
                        sach.TheLoai?.TenLoai ?? "N/A",
                        sach.DonGia.ToString("N0"),
                        sach.SoLuongTon
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu sách: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGioHang()
        {
            dgvGioHang.Rows.Clear();
            _tongTien = 0;

            foreach (var ct in _gioHang)
            {
                decimal thanhTien = ct.SoLuong * ct.DonGia;
                _tongTien += thanhTien;

                dgvGioHang.Rows.Add(
                    ct.MaSach,
                    ct.Sach?.TenSach ?? "N/A",
                    ct.SoLuong,
                    ct.DonGia.ToString("N0"),
                    thanhTien.ToString("N0")
                );
            }

            lblTongTien.Text = _tongTien.ToString("N0") + " VNĐ";
        }

        // ============================
        //   XỬ LÝ SỰ KIỆN BÁN HÀNG
        // ============================

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string searchText = txtTuKhoa.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadSach();
                return;
            }

            try
            {
                var sachList = _sachDAL.GetAll();
                var filteredSach = sachList.Where(s =>
                    s.TenSach.ToLower().Contains(searchText) ||
                    s.TacGia.ToLower().Contains(searchText) ||
                    s.TheLoai?.TenLoai.ToLower().Contains(searchText) == true
                ).ToList();

                dgvSach.Rows.Clear();
                foreach (var sach in filteredSach)
                {
                    dgvSach.Rows.Add(
                        sach.MaSach,
                        sach.TenSach,
                        sach.TacGia,
                        sach.TheLoai?.TenLoai ?? "N/A",
                        sach.DonGia.ToString("N0"),
                        sach.SoLuongTon
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm sách: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = row.Cells["MaSach"].Value.ToString();
                txtTenSach.Text = row.Cells["TenSach"].Value.ToString();
                txtGiaBan.Text = row.Cells["DonGia"].Value.ToString();
                numSoLuong.Value = 1;
                numSoLuong.Maximum = Convert.ToInt32(row.Cells["SoLuongTon"].Value);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSach.Text))
            {
                MessageBox.Show("Vui lòng chọn sách từ danh sách", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int maSach = Convert.ToInt32(txtMaSach.Text);
                var sach = _sachDAL.GetById(maSach);

                if (sach == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin sách", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int soLuong = (int)numSoLuong.Value;

                // Kiểm tra số lượng tồn
                if (sach.SoLuongTon < soLuong)
                {
                    MessageBox.Show($"Số lượng tồn không đủ. Chỉ còn {sach.SoLuongTon} sản phẩm", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra xem sách đã có trong giỏ hàng chưa
                var existingItem = _gioHang.FirstOrDefault(ct => ct.MaSach == maSach);
                if (existingItem != null)
                {
                    // Cập nhật số lượng nếu đã có
                    existingItem.SoLuong += soLuong;
                }
                else
                {
                    // Thêm mới vào giỏ hàng
                    var chiTiet = new ChiTietHoaDon
                    {
                        MaSach = maSach,
                        Sach = sach,
                        SoLuong = soLuong,
                        DonGia = sach.DonGia
                    };
                    _gioHang.Add(chiTiet);
                }

                LoadGioHang();
                MessageBox.Show("Đã thêm sách vào giỏ hàng", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset form
                txtMaSach.Clear();
                txtTenSach.Clear();
                txtGiaBan.Clear();
                numSoLuong.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm sách vào giỏ hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sách để xóa khỏi giỏ hàng", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int maSach = Convert.ToInt32(dgvGioHang.CurrentRow.Cells["MaSach"].Value);
                var itemToRemove = _gioHang.FirstOrDefault(ct => ct.MaSach == maSach);

                if (itemToRemove != null)
                {
                    _gioHang.Remove(itemToRemove);
                    LoadGioHang();
                    MessageBox.Show("Đã xóa sách khỏi giỏ hàng", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa sách khỏi giỏ hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaHet_Click(object sender, EventArgs e)
        {
            if (_gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc muốn xóa toàn bộ giỏ hàng?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _gioHang.Clear();
                LoadGioHang();
                MessageBox.Show("Đã xóa toàn bộ giỏ hàng", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Kiểm tra tồn kho trước khi thanh toán
                foreach (var chiTiet in _gioHang)
                {
                    var sach = _sachDAL.GetById(chiTiet.MaSach);
                    if (sach.SoLuongTon < chiTiet.SoLuong)
                    {
                        MessageBox.Show($"Sách '{sach.TenSach}' chỉ còn {sach.SoLuongTon} sản phẩm", "Cảnh báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Tạo hóa đơn mới
                var hoaDon = new HoaDon
                {
                    MaNV = _nhanVienHienTai.MaNV,
                    NgayLap = DateTime.Now,
                    TongTien = _tongTien
                };

                // Lấy mã khách hàng nếu có nhập
                if (!string.IsNullOrEmpty(txtMaKH.Text))
                {
                    if (int.TryParse(txtMaKH.Text, out int maKH))
                    {
                        var khachHang = _khachHangDAL.GetById(maKH);
                        if (khachHang != null)
                        {
                            hoaDon.MaKH = maKH;
                        }
                    }
                }

                // Thêm hóa đơn vào database
                if (_hoaDonDAL.Add(hoaDon))
                {
                    int maHD = hoaDon.MaHD;

                    // Thêm chi tiết hóa đơn và cập nhật tồn kho
                    foreach (var chiTiet in _gioHang)
                    {
                        // Thêm chi tiết hóa đơn
                        var chiTietHoaDon = new ChiTietHoaDon
                        {
                            MaHD = maHD,
                            MaSach = chiTiet.MaSach,
                            SoLuong = chiTiet.SoLuong,
                            DonGia = chiTiet.DonGia
                        };

                        _chiTietHoaDonDAL.Add(chiTietHoaDon);

                        // Cập nhật số lượng tồn kho
                        UpdateSoLuongTon(chiTiet.MaSach, chiTiet.SoLuong);
                    }

                    

                    MessageBox.Show($"Thanh toán thành công!\nMã hóa đơn: {maHD}\nTổng tiền: {_tongTien:N0} VNĐ",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FormBaoCaoHoaDon formBaoCaoHoaDon = new FormBaoCaoHoaDon(maHD, _nhanVienHienTai.MaNV);
                    formBaoCaoHoaDon.ShowDialog();

                    _gioHang.Clear();
                    LoadGioHang();
                    LoadSach();
                    txtMaKH.Clear();
                    lblTenKH.Text = "Khách vãng lai";
                }
                else
                {
                    MessageBox.Show("Lỗi khi tạo hóa đơn", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thanh toán: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSoLuongTon(int maSach, int soLuong)
        {
            var sach = _sachDAL.GetById(maSach);
            sach.SoLuongTon -= soLuong;
            _sachDAL.Update(sach);
        }

        private void txtMaKH_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMaKH.Text) && int.TryParse(txtMaKH.Text, out int maKH))
            {
                var khachHang = _khachHangDAL.GetById(maKH);
                if (khachHang != null)
                {
                    lblTenKH.Text = khachHang.HoTen;
                }
                else
                {
                    lblTenKH.Text = "Không tìm thấy KH";
                }
            }
            else
            {
                lblTenKH.Text = "Khách vãng lai";
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
                FormLogin formLogin = new FormLogin();
                formLogin.Show();
            }
        }
    }
}


