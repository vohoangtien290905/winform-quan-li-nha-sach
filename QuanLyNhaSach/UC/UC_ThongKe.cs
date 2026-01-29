using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DataBase.DAL;
using DataBase.Entyties;
using OfficeOpenXml.Style;
using OfficeOpenXml;

namespace QuanLyNhaSach.UC
{
    public partial class UC_ThongKe : UserControl
    {
        private HoaDonDAL _hoaDonDAL;
        private SachDAL _sachDAL;

        public UC_ThongKe()
        {
            InitializeComponent();
            _hoaDonDAL = new HoaDonDAL();
            _sachDAL = new SachDAL();

            InitializeComboBoxes();    
        }

        private void InitializeComboBoxes()
        {
            var listThang = new List<object>();
            for (int i = 1; i <= 12; i++)
            {
                listThang.Add(new { Value = i, Display = $"Tháng {i}" });
            }

            cboThang.DataSource = listThang;
            cboThang.DisplayMember = "Display";
            cboThang.ValueMember = "Value";
            cboThang.SelectedValue = DateTime.Now.Month;

            // ----------------------------
            // ComboBox Năm
            // ----------------------------
            int currentYear = DateTime.Now.Year;
            var years = Enumerable.Range(currentYear - 5, 7).ToList();

            cboNam.DataSource = years;
            cboNam.SelectedItem = currentYear;

            // ----------------------------
            // DateTime Picker
            // ----------------------------
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
        }


        // ============================
        // THỐNG KÊ DOANH THU
        // ============================

        private void btnThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboThang.SelectedValue == null || cboNam.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn tháng và năm!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int thang = Convert.ToInt32(cboThang.SelectedValue);
                int nam = Convert.ToInt32(cboNam.SelectedItem);
                Console.WriteLine(thang);
                Console.WriteLine(nam);
                var doanhThuData = _hoaDonDAL.ThongKeDoanhThuTheoThang(thang, nam);

                dgvDoanhThu.Columns.Clear();
                dgvDoanhThu.AutoGenerateColumns = false;

                dgvDoanhThu.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Ngay",
                    HeaderText = "Ngày",
                    DataPropertyName = "Ngay",
                    Width = 120
                });

                dgvDoanhThu.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "SoHoaDon",
                    HeaderText = "Số Hóa Đơn",
                    DataPropertyName = "SoHoaDon",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

                dgvDoanhThu.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TongTien",
                    HeaderText = "Tổng Tiền",
                    DataPropertyName = "TongTien",
                    Width = 150,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Format = "N0",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

                dgvDoanhThu.DataSource = doanhThuData;

                decimal tongDoanhThu = doanhThuData.Sum(x => x.TongTien);

                MessageBox.Show(
                    $"Tổng doanh thu tháng {thang}/{nam}: {tongDoanhThu:N0} VND",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thống kê doanh thu: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================
        // THỐNG KÊ SẢN PHẨM BÁN CHẠY
        // ============================

        private void btnThongKeSanPham_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value;
                DateTime denNgay = dtpDenNgay.Value;

                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Từ ngày không được lớn hơn đến ngày!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var sanPhamData = _hoaDonDAL.ThongKeSanPhamBanChay(tuNgay, denNgay);

                dgvSanPham.Columns.Clear();
                dgvSanPham.AutoGenerateColumns = false;

                dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TenSach",
                    HeaderText = "Tên Sách",
                    DataPropertyName = "TenSach",
                    Width = 250
                });

                dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TheLoai",
                    HeaderText = "Thể Loại",
                    DataPropertyName = "TheLoai",
                    Width = 150
                });

                dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "SoLuongBan",
                    HeaderText = "Số Lượng Bán",
                    DataPropertyName = "SoLuongBan",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

                dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "DoanhThu",
                    HeaderText = "Doanh Thu",
                    DataPropertyName = "DoanhThu",
                    Width = 150,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Format = "N0",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

                dgvSanPham.DataSource = sanPhamData;

                int tongSoLuong = sanPhamData.Sum(x => x.SoLuongBan);
                decimal tongDoanhThu = sanPhamData.Sum(x => x.DoanhThu);

                MessageBox.Show(
                    $"Tổng số lượng bán: {tongSoLuong}\nTổng doanh thu: {tongDoanhThu:N0} VND",
                    "Thống kê sản phẩm",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thống kê sản phẩm: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================
        // XUẤT BÁO CÁO
        // ============================

        private void btnXuatBaoCaoDoanhThu_Click(object sender, EventArgs e)
        {
            XuatBaoCaoExcel(dgvDoanhThu,
                $"BaoCaoDoanhThu_{cboThang.SelectedValue}_{cboNam.SelectedItem}");
        }

        private void btnXuatBaoCaoSanPham_Click(object sender, EventArgs e)
        {
            XuatBaoCaoExcel(dgvSanPham,
                $"BaoCaoSanPham_{dtpTuNgay.Value:yyyyMMdd}_{dtpDenNgay.Value:yyyyMMdd}");
        }

        private void XuatBaoCaoExcel(DataGridView dataGridView, string fileName)
        {
            try
            {
                if (dataGridView.DataSource == null || dataGridView.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất báo cáo!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Files|*.xlsx";
                saveFileDialog.Title = "Xuất báo cáo";
                saveFileDialog.FileName = $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (dataGridView == dgvDoanhThu)
                    {
                        ExportDoanhThuToExcel(saveFileDialog.FileName);
                    }
                    else if (dataGridView == dgvSanPham)
                    {
                        ExportSanPhamToExcel(saveFileDialog.FileName);
                    }

                    MessageBox.Show("Xuất báo cáo thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất báo cáo: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportDoanhThuToExcel(string filePath)
        {
            try
            {
                ExcelPackage.License.SetNonCommercialPersonal("QuanLyNhaSach");
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("BaoCaoDoanhThu");

                    // Tiêu đề báo cáo
                    worksheet.Cells["A1:C1"].Merge = true;
                    worksheet.Cells["A1"].Value = "BÁO CÁO DOANH THU";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 16;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightSteelBlue);

                    // Thông tin thống kê
                    int thang = Convert.ToInt32(cboThang.SelectedValue);
                    int nam = Convert.ToInt32(cboNam.SelectedItem);

                    worksheet.Cells["A2:C2"].Merge = true;
                    worksheet.Cells["A2"].Value = $"Tháng {thang}/{nam}";
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    worksheet.Cells["A3:C3"].Merge = true;
                    worksheet.Cells["A3"].Value = $"Ngày xuất báo cáo: {DateTime.Now:dd/MM/yyyy HH:mm}";
                    worksheet.Cells["A3"].Style.Font.Italic = true;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Dòng trống
                    worksheet.Cells["A4"].Value = "";

                    // Tiêu đề cột
                    string[] headers = { "Ngày", "Số Hóa Đơn", "Tổng Tiền (VND)" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cells[5, i + 1].Value = headers[i];
                        worksheet.Cells[5, i + 1].Style.Font.Bold = true;
                        worksheet.Cells[5, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[5, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                        worksheet.Cells[5, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        worksheet.Cells[5, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    // Dữ liệu
                    var doanhThuData = _hoaDonDAL.ThongKeDoanhThuTheoThang(thang, nam);
                    int row = 6;

                    foreach (var item in doanhThuData)
                    {
                        worksheet.Cells[row, 1].Value = item.Ngay.ToString("dd/MM/yyyy HH:mm");
                        worksheet.Cells[row, 2].Value = item.SoHoaDon;
                        worksheet.Cells[row, 3].Value = item.TongTien;

                        // Định dạng số
                        worksheet.Cells[row, 3].Style.Numberformat.Format = "#,##0";

                        // Border cho các ô
                        for (int col = 1; col <= 3; col++)
                        {
                            worksheet.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // Tô màu cho các ngày có doanh thu cao
                        if (item.TongTien > doanhThuData.Average(x => x.TongTien) * 1.5m)
                        {
                            worksheet.Cells[row, 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells[row, 3].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen);
                        }

                        row++;
                    }

                    // Dòng trống
                    row++;

                    // Tổng kết
                    decimal tongDoanhThu = doanhThuData.Sum(x => x.TongTien);
                    int tongHoaDon = doanhThuData.Sum(x => x.SoHoaDon);
                    decimal doanhThuTrungBinh = doanhThuData.Average(x => x.TongTien);

                    worksheet.Cells[row, 1].Value = "TỔNG KẾT";
                    worksheet.Cells[row, 1].Style.Font.Bold = true;
                    worksheet.Cells[row, 1].Style.Font.Size = 12;
                    worksheet.Cells[row, 1, row, 2].Merge = true;

                    worksheet.Cells[row + 1, 1].Value = "Tổng số hóa đơn:";
                    worksheet.Cells[row + 1, 2].Value = tongHoaDon;
                    worksheet.Cells[row + 1, 1].Style.Font.Bold = true;

                    worksheet.Cells[row + 2, 1].Value = "Tổng doanh thu:";
                    worksheet.Cells[row + 2, 2].Value = tongDoanhThu;
                    worksheet.Cells[row + 2, 2].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row + 2, 1].Style.Font.Bold = true;

                    worksheet.Cells[row + 3, 1].Value = "Doanh thu trung bình/ngày:";
                    worksheet.Cells[row + 3, 2].Value = doanhThuTrungBinh;
                    worksheet.Cells[row + 3, 2].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row + 3, 1].Style.Font.Bold = true;

                    // Ngày có doanh thu cao nhất
                    var ngayCaoNhat = doanhThuData.OrderByDescending(x => x.TongTien).FirstOrDefault();
                    if (ngayCaoNhat != null)
                    {
                        worksheet.Cells[row + 4, 1].Value = "Ngày doanh thu cao nhất:";
                        worksheet.Cells[row + 4, 2].Value = $"{ngayCaoNhat.Ngay} ({ngayCaoNhat.TongTien:N0} VND)";
                        worksheet.Cells[row + 4, 1].Style.Font.Bold = true;
                        worksheet.Cells[row + 4, 1].Style.Font.Color.SetColor(System.Drawing.Color.DarkGreen);
                    }

                    // Auto-fit columns
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    // Lưu file
                    package.SaveAs(new FileInfo(filePath));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xuất báo cáo doanh thu: {ex.Message}");
            }
        }

        private void ExportSanPhamToExcel(string filePath)
        {
            try
            {
                ExcelPackage.License.SetNonCommercialPersonal("QuanLyNhaSach");
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("BaoCaoSanPham");

                    // Tiêu đề báo cáo
                    worksheet.Cells["A1:D1"].Merge = true;
                    worksheet.Cells["A1"].Value = "BÁO CÁO SẢN PHẨM BÁN CHẠY";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 16;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightSteelBlue);

                    // Thông tin thống kê
                    DateTime tuNgay = dtpTuNgay.Value;
                    DateTime denNgay = dtpDenNgay.Value;

                    worksheet.Cells["A2:D2"].Merge = true;
                    worksheet.Cells["A2"].Value = $"Từ ngày {tuNgay:dd/MM/yyyy} đến ngày {denNgay:dd/MM/yyyy}";
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    worksheet.Cells["A3:D3"].Merge = true;
                    worksheet.Cells["A3"].Value = $"Ngày xuất báo cáo: {DateTime.Now:dd/MM/yyyy HH:mm}";
                    worksheet.Cells["A3"].Style.Font.Italic = true;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Dòng trống
                    worksheet.Cells["A4"].Value = "";

                    // Tiêu đề cột
                    string[] headers = { "Tên Sách", "Thể Loại", "Số Lượng Bán", "Doanh Thu (VND)" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cells[5, i + 1].Value = headers[i];
                        worksheet.Cells[5, i + 1].Style.Font.Bold = true;
                        worksheet.Cells[5, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[5, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                        worksheet.Cells[5, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        worksheet.Cells[5, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    // Dữ liệu
                    var sanPhamData = _hoaDonDAL.ThongKeSanPhamBanChay(tuNgay, denNgay);
                    int row = 6;

                    foreach (var item in sanPhamData)
                    {
                        worksheet.Cells[row, 1].Value = item.TenSach;
                        worksheet.Cells[row, 2].Value = item.TheLoai;
                        worksheet.Cells[row, 3].Value = item.SoLuongBan;
                        worksheet.Cells[row, 4].Value = item.DoanhThu;

                        // Định dạng số
                        worksheet.Cells[row, 4].Style.Numberformat.Format = "#,##0";

                        // Border cho các ô
                        for (int col = 1; col <= 4; col++)
                        {
                            worksheet.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // Top 3 sản phẩm bán chạy nhất
                        if (row <= 8) // Top 3 (row 6,7,8)
                        {
                            worksheet.Cells[row, 1].Style.Font.Bold = true;
                            worksheet.Cells[row, 1].Style.Font.Color.SetColor(System.Drawing.Color.DarkBlue);

                            // Tô màu nền cho top sản phẩm
                            System.Drawing.Color[] topColors = { System.Drawing.Color.Gold, System.Drawing.Color.Silver, System.Drawing.Color.SandyBrown };
                            if (row - 6 < topColors.Length)
                            {
                                worksheet.Cells[row, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[row, 1].Style.Fill.BackgroundColor.SetColor(topColors[row - 6]);
                            }
                        }

                        row++;
                    }

                    // Dòng trống
                    row++;

                    // Tổng kết
                    int tongSoLuong = sanPhamData.Sum(x => x.SoLuongBan);
                    decimal tongDoanhThu = sanPhamData.Sum(x => x.DoanhThu);
                    int soSanPham = sanPhamData.Count;

                    worksheet.Cells[row, 1].Value = "TỔNG KẾT";
                    worksheet.Cells[row, 1].Style.Font.Bold = true;
                    worksheet.Cells[row, 1].Style.Font.Size = 12;
                    worksheet.Cells[row, 1, row, 2].Merge = true;

                    worksheet.Cells[row + 1, 1].Value = "Tổng số sản phẩm:";
                    worksheet.Cells[row + 1, 2].Value = soSanPham;
                    worksheet.Cells[row + 1, 1].Style.Font.Bold = true;

                    worksheet.Cells[row + 2, 1].Value = "Tổng số lượng bán:";
                    worksheet.Cells[row + 2, 2].Value = tongSoLuong;
                    worksheet.Cells[row + 2, 1].Style.Font.Bold = true;

                    worksheet.Cells[row + 3, 1].Value = "Tổng doanh thu:";
                    worksheet.Cells[row + 3, 2].Value = tongDoanhThu;
                    worksheet.Cells[row + 3, 2].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row + 3, 1].Style.Font.Bold = true;

                    // Top 3 sản phẩm
                    var top3 = sanPhamData.Take(3).ToList();
                    if (top3.Any())
                    {
                        worksheet.Cells[row + 4, 1].Value = "TOP 3 SẢN PHẨM BÁN CHẠY:";
                        worksheet.Cells[row + 4, 1].Style.Font.Bold = true;
                        worksheet.Cells[row + 4, 1].Style.Font.Color.SetColor(System.Drawing.Color.DarkGreen);
                        worksheet.Cells[row + 4, 1, row + 4, 2].Merge = true;

                        for (int i = 0; i < top3.Count; i++)
                        {
                            worksheet.Cells[row + 5 + i, 1].Value = $"{i + 1}. {top3[i].TenSach}";
                            worksheet.Cells[row + 5 + i, 2].Value = $"{top3[i].SoLuongBan} sp - {top3[i].DoanhThu:N0} VND";
                        }
                    }

                    // Auto-fit columns
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    // Lưu file
                    package.SaveAs(new FileInfo(filePath));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xuất báo cáo sản phẩm: {ex.Message}");
            }
        }

        // ============================
        // LOAD CONTROL
        // ============================

        private void UC_ThongKe_Load(object sender, EventArgs e)
        {
            // ❌ KHÔNG ĐƯỢC GỌI LẠI InitializeComboBoxes() nữa!
        }
    }
}
