using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DataBase;
using DataBase.DAL;
using DataBase.Entyties;
using Guna.UI2.WinForms;
using OfficeOpenXml;


namespace QuanLyNhaSach.UC
{
    public partial class UC_QLDonHang : UserControl
    {
        private HoaDonDAL _hoaDonDAL;
        private NhanVienDAL _nhanVienDAL;
        private KhachHangDAL _khachHangDAL;
        private List<HoaDon> _danhSachHoaDon;
        private bool _isEditing = false;
        private int _currentHoaDonId = 0;

        public UC_QLDonHang()
        {
            InitializeComponent();
            _hoaDonDAL = new HoaDonDAL();
            _nhanVienDAL = new NhanVienDAL();
            _khachHangDAL = new KhachHangDAL();

            dtpTuNgay.Value = DateTime.Now.AddDays(-30);
            dtpDenNgay.Value = DateTime.Now;

            LoadNhanVien();
            LoadDonHang();
            CalculateStatistics();
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            try
            {
                dgvDonHang.Columns.Clear();
                dgvDonHang.AutoGenerateColumns = false;
                dgvDonHang.ColumnHeadersVisible = true;
                dgvDonHang.RowTemplate.Height = 35;

                dgvDonHang.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "MaHD",
                    HeaderText = "Mã HĐ",
                    DataPropertyName = "MaHD",
                    Width = 80
                });

                dgvDonHang.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "NgayLap",
                    HeaderText = "Ngày Lập",
                    DataPropertyName = "NgayLap",
                    Width = 120
                });

                dgvDonHang.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "HoTenKH",
                    HeaderText = "Khách Hàng",
                    DataPropertyName = "HoTenKH",
                    Width = 200
                });

                dgvDonHang.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "HoTenNV",
                    HeaderText = "Nhân Viên",
                    DataPropertyName = "HoTenNV",
                    Width = 150
                });

                dgvDonHang.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TongTien",
                    HeaderText = "Tổng Tiền",
                    DataPropertyName = "TongTienM",
                    Width = 150,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Format = "N0"
                    }
                });

                dgvDonHang.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "SoLuongSanPham",
                    HeaderText = "SL Sản Phẩm",
                    DataPropertyName = "SoLuongSanPham",
                    Width = 100
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thiết lập DataGridView: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNhanVien()
        {
            try
            {
                var nhanViens = _nhanVienDAL.GetAll();

                var list = new List<NhanVien>();
                list.Add(new NhanVien { MaNV = 0, HoTen = "Tất cả nhân viên" });
                list.AddRange(nhanViens);

                cmbNhanVien.DataSource = list;
                cmbNhanVien.DisplayMember = "HoTen";
                cmbNhanVien.ValueMember = "MaNV";

                cmbNhanVien.SelectedValue = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu nhân viên: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadDonHang()
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1);

                int maNV = 0;
                if (cmbNhanVien.SelectedItem is NhanVien selectedNV && selectedNV.MaNV != 0)
                {
                    maNV = selectedNV.MaNV;
                }

                _danhSachHoaDon = _hoaDonDAL.GetHoaDonByFilter(tuNgay, denNgay, maNV);

                var dataSource = _danhSachHoaDon.Select(hd => new
                {
                    hd.MaHD,
                    NgayLap = hd.NgayLap.ToString("dd/MM/yyyy HH:mm"),
                    HoTenKH = hd.KhachHang?.HoTen ?? "Khách lẻ",
                    HoTenNV = hd.NhanVien?.HoTen ?? "N/A",
                    TongTienM = hd.TongTien,
                    SoLuongSanPham = hd.ChiTietHoaDons?.Sum(ct => ct.SoLuong) ?? 0
                }).ToList();

                dgvDonHang.DataSource = dataSource;
                dgvDonHang.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu đơn hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateStatistics()
        {
            try
            {
                if (_danhSachHoaDon == null || !_danhSachHoaDon.Any())
                {
                    lblTongDonHang.Text = "0";
                    lblTongDoanhThu.Text = "0";
                    return;
                }

                int tongDonHang = _danhSachHoaDon.Count;
                decimal tongDoanhThu = _danhSachHoaDon.Sum(hd => hd.TongTien);

                lblTongDonHang.Text = tongDonHang.ToString("N0");
                lblTongDoanhThu.Text = tongDoanhThu.ToString("N0") + " đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tính toán thống kê: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateFilter()
        {
            if (dtpTuNgay.Value > dtpDenNgay.Value)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }


        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (!ValidateFilter()) return;

            try
            {
                LoadDonHang();
                CalculateStatistics();

                MessageBox.Show("Lọc dữ liệu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lọc dữ liệu: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (_danhSachHoaDon == null || !_danhSachHoaDon.Any())
                {
                    MessageBox.Show("Không có dữ liệu để xuất Excel", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Files|*.xlsx";
                saveFileDialog.Title = "Xuất dữ liệu đơn hàng";
                saveFileDialog.FileName = $"BaoCaoDonHang_{DateTime.Now:ddMMyyyyHHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToExcel(saveFileDialog.FileName);
                    MessageBox.Show("Xuất Excel thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất Excel: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToExcel(string filePath)
        {
            try
            {
                ExcelPackage.License.SetNonCommercialPersonal("QuanLyNhaSach");
                using (var package = new OfficeOpenXml.ExcelPackage())
                {
                    // Tạo worksheet
                    var worksheet = package.Workbook.Worksheets.Add("BaoCaoDonHang");

                    // Tiêu đề báo cáo
                    worksheet.Cells["A1:F1"].Merge = true;
                    worksheet.Cells["A1"].Value = "BÁO CÁO ĐƠN HÀNG";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 16;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    // Thông tin lọc
                    worksheet.Cells["A2:F2"].Merge = true;
                    worksheet.Cells["A2"].Value = $"Từ ngày: {dtpTuNgay.Value:dd/MM/yyyy} đến ngày: {dtpDenNgay.Value:dd/MM/yyyy}";
                    worksheet.Cells["A2"].Style.Font.Italic = true;

                    string nhanVienFilter = "Tất cả nhân viên";
                    if (cmbNhanVien.SelectedItem is NhanVien selectedNV && selectedNV.MaNV != 0)
                    {
                        nhanVienFilter = selectedNV.HoTen;
                    }
                    worksheet.Cells["A3:F3"].Merge = true;
                    worksheet.Cells["A3"].Value = $"Nhân viên: {nhanVienFilter}";
                    worksheet.Cells["A3"].Style.Font.Italic = true;

                    // Dòng trống
                    worksheet.Cells["A4"].Value = "";

                    // Tiêu đề cột
                    string[] headers = { "Mã HĐ", "Ngày Lập", "Khách Hàng", "Nhân Viên", "Tổng Tiền", "SL Sản Phẩm" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cells[5, i + 1].Value = headers[i];
                        worksheet.Cells[5, i + 1].Style.Font.Bold = true;
                        worksheet.Cells[5, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[5, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                        worksheet.Cells[5, i + 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    }

                    // Dữ liệu
                    int row = 6;
                    foreach (var hd in _danhSachHoaDon)
                    {
                        worksheet.Cells[row, 1].Value = hd.MaHD;
                        worksheet.Cells[row, 2].Value = hd.NgayLap.ToString("dd/MM/yyyy HH:mm");
                        worksheet.Cells[row, 3].Value = hd.KhachHang?.HoTen ?? "Khách lẻ";
                        worksheet.Cells[row, 4].Value = hd.NhanVien?.HoTen ?? "N/A";
                        worksheet.Cells[row, 5].Value = hd.TongTien;
                        worksheet.Cells[row, 6].Value = hd.ChiTietHoaDons?.Sum(ct => ct.SoLuong) ?? 0;

                        // Định dạng số tiền
                        worksheet.Cells[row, 5].Style.Numberformat.Format = "#,##0";

                        // Border cho các ô
                        for (int col = 1; col <= 6; col++)
                        {
                            worksheet.Cells[row, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        }

                        row++;
                    }

                    // Dòng trống
                    row++;

                    // Tổng kết
                    worksheet.Cells[row, 1].Value = "TỔNG KẾT";
                    worksheet.Cells[row, 1].Style.Font.Bold = true;
                    worksheet.Cells[row, 1].Style.Font.Size = 12;

                    worksheet.Cells[row + 1, 1].Value = "Tổng số đơn hàng:";
                    worksheet.Cells[row + 1, 2].Value = _danhSachHoaDon.Count;
                    worksheet.Cells[row + 1, 1].Style.Font.Bold = true;

                    worksheet.Cells[row + 2, 1].Value = "Tổng doanh thu:";
                    worksheet.Cells[row + 2, 2].Value = _danhSachHoaDon.Sum(hd => hd.TongTien);
                    worksheet.Cells[row + 2, 2].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row + 2, 1].Style.Font.Bold = true;

                    // Định dạng cột tự động điều chỉnh độ rộng
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    // Lưu file
                    package.SaveAs(new FileInfo(filePath));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xuất Excel: {ex.Message}");
            }
        }


        private void dgvDonHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var row = dgvDonHang.Rows[e.RowIndex];
                int maHD = int.Parse(row.Cells["MaHD"].Value.ToString());

                // Có thể thêm chức năng xem chi tiết đơn hàng ở đây
                // ShowChiTietDonHang(maHD);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn đơn hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDonHang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                var row = dgvDonHang.Rows[e.RowIndex];
                int maHD = int.Parse(row.Cells["MaHD"].Value.ToString());

                ShowChiTietDonHang(maHD);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở chi tiết đơn hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowChiTietDonHang(int maHD)
        {
            try
            {
                var hoaDon = _hoaDonDAL.GetById(maHD);
                if (hoaDon != null)
                {
                    string chiTiet = $"Mã HĐ: {hoaDon.MaHD}\n" +
                                   $"Ngày lập: {hoaDon.NgayLap:dd/MM/yyyy HH:mm}\n" +
                                   $"Khách hàng: {hoaDon.KhachHang?.HoTen ?? "Khách lẻ"}\n" +
                                   $"Nhân viên: {hoaDon.NhanVien?.HoTen ?? "N/A"}\n" +
                                   $"Tổng tiền: {hoaDon.TongTien:N0} đ\n\n" +
                                   "Chi tiết sản phẩm:\n";

                    if (hoaDon.ChiTietHoaDons != null)
                    {
                        SachDAL sachDAL = new SachDAL();
                        foreach (var ct in hoaDon.ChiTietHoaDons)
                        {
                                string ten = sachDAL.GetById(ct.MaSach).TenSach;      
                                chiTiet += $"- {ten}: {ct.SoLuong} x {ct.DonGia:N0} = {(ct.SoLuong * ct.DonGia):N0} đ\n";
                        }
                    }

                    MessageBox.Show(chiTiet, "Chi tiết đơn hàng",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hiển thị chi tiết: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================
        //   SỰ KIỆN LOAD FORM
        // ============================

        private void UC_QuanLyDonHang_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            LoadDonHang();
            CalculateStatistics();
        }

        // ============================
        //   SỰ KIỆN KHÁC
        // ============================

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            // Tự động lọc lại khi thay đổi ngày
            if (dtpTuNgay.Focused || dtpDenNgay.Focused)
            {
                // Có thể thêm timer để tránh lọc quá nhiều lần
            }
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            // Tự động lọc lại khi thay đổi ngày
            if (dtpTuNgay.Focused || dtpDenNgay.Focused)
            {
                // Có thể thêm timer để tránh lọc quá nhiều lần
            }
        }
    }
}