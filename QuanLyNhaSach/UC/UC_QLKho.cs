using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DataBase.DAL;
using DataBase.Entyties;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using QuanLyNhaSach.Report;

namespace QuanLyNhaSach.UC
{
    public partial class UC_QLKho : UserControl
    {
        private NhaCungCapDAL _nhaCungCapDAL;
        private SachDAL _sachDAL;
        private PhieuNhapDAL _phieuNhapDAL;
        private ChiTietPhieuNhapDAL _chiTietPhieuNhapDAL;
        private NhanVien _nhanVienHienTai;
        private List<ChiTietPhieuNhap> _chiTietNhapHang;
        private bool _isEditingPhieuNhap = false;
        private int _currentPhieuNhapId = 0;

        public UC_QLKho(NhanVien nhanVien)
        {
            InitializeComponent();

            _nhaCungCapDAL = new NhaCungCapDAL();
            _sachDAL = new SachDAL();
            _phieuNhapDAL = new PhieuNhapDAL();
            _chiTietPhieuNhapDAL = new ChiTietPhieuNhapDAL();
            _chiTietNhapHang = new List<ChiTietPhieuNhap>();
            _nhanVienHienTai = nhanVien;

            LoadComboBoxData();
            LoadTonKhoData();
            ResetPhieuNhapForm();
        }

        private void LoadComboBoxData()
        {
            try
            {

                var nhaCungCaps = _nhaCungCapDAL.GetAll();
                cboNhaCungCap.DataSource = nhaCungCaps;
                cboNhaCungCap.DisplayMember = "TenNCC";
                cboNhaCungCap.ValueMember = "MaNCC";


                var sachs = _sachDAL.GetAll();
                cboSach.DataSource = sachs;
                cboSach.DisplayMember = "TenSach";
                cboSach.ValueMember = "MaSach";

                if (cboNhaCungCap.Items.Count > 0)
                    cboNhaCungCap.SelectedIndex = 0;
                if (cboSach.Items.Count > 0)
                    cboSach.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu combobox: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTonKhoData()
        {
            try
            {
                var sachs = _sachDAL.GetAllWithDetails();


                dgvTonKho.Columns.Clear();
                dgvTonKho.AutoGenerateColumns = false;


                dgvTonKho.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "MaSach",
                    HeaderText = "Mã Sách",
                    DataPropertyName = "MaSach",
                    Width = 80
                });

                dgvTonKho.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TenSach",
                    HeaderText = "Tên Sách",
                    DataPropertyName = "TenSach",
                    Width = 200
                });

                dgvTonKho.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TenLoai",
                    HeaderText = "Thể Loại",
                    DataPropertyName = "TenLoai",
                    Width = 150
                });

                dgvTonKho.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TenNXB",
                    HeaderText = "NXB",
                    DataPropertyName = "TenNXB",
                    Width = 150
                });

                dgvTonKho.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "SoLuongTon",
                    HeaderText = "Số Lượng Tồn",
                    DataPropertyName = "SoLuongTon",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

                dgvTonKho.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "DonGia",
                    HeaderText = "Đơn Giá",
                    DataPropertyName = "DonGia",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Format = "N0",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });


                dgvTonKho.DataSource = sachs.Select(s => new 
                {
                    MaSach = s.MaSach, 
                    TenSach = s.TenSach,
                    TenLoai = s.TheLoai.TenLoai,
                    TenNXB = s.NhaXuatBan.TenNXB,
                    SoLuongTon = s.SoLuongTon,
                    DonGia = s.DonGia
                }).ToList();
                dgvTonKho.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu tồn kho: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChiTietNhapData()
        {
            try
            {

                dgvChiTietNhap.Columns.Clear();
                dgvChiTietNhap.AutoGenerateColumns = false;


                dgvChiTietNhap.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TenSach",
                    HeaderText = "Tên Sách",
                    DataPropertyName = "TenSach",
                    Width = 250
                });

                dgvChiTietNhap.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "SoLuong",
                    HeaderText = "Số Lượng",
                    DataPropertyName = "SoLuong",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

                dgvChiTietNhap.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "DonGiaNhap",
                    HeaderText = "Đơn Giá Nhập",
                    DataPropertyName = "DonGiaNhap",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Format = "N0",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

                dgvChiTietNhap.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "ThanhTien",
                    HeaderText = "Thành Tiền",
                    DataPropertyName = "ThanhTien",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Format = "N0",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });


                dgvChiTietNhap.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "MaSach",
                    DataPropertyName = "MaSach",
                    Visible = false
                });

                dgvChiTietNhap.DataSource = _chiTietNhapHang.Select(ct => new
                {
                    ct.MaSach,
                    TenSach = GetTenSach(ct.MaSach),
                    ct.SoLuong,
                    ct.DonGiaNhap,
                    ThanhTien = ct.SoLuong * ct.DonGiaNhap
                }).ToList();

                CalculateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải chi tiết nhập hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetTenSach(int maSach)
        {
            var sach = _sachDAL.GetById(maSach);
            return sach?.TenSach ?? "Unknown";
        }

        private void CalculateTotal()
        {
            decimal tongTien = _chiTietNhapHang.Sum(ct => ct.SoLuong * ct.DonGiaNhap);
            lblTongTien.Text = $"{tongTien:N0} VND";
        }

        private void ResetPhieuNhapForm()
        {
            _chiTietNhapHang.Clear();
            LoadChiTietNhapData();

            if (cboNhaCungCap.Items.Count > 0)
                cboNhaCungCap.SelectedIndex = 0;
            if (cboSach.Items.Count > 0)
                cboSach.SelectedIndex = 0;

            txtSoLuong.Clear();
            txtDonGiaNhap.Clear();

            _isEditingPhieuNhap = false;
            _currentPhieuNhapId = 0;
        }

        private bool ValidateThemSach()
        {
            if (cboSach.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn sách!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập số lượng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDonGiaNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập đơn giá nhập!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtDonGiaNhap.Text, out decimal donGia) || donGia <= 0)
            {
                MessageBox.Show("Đơn giá nhập phải là số dương!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool ValidateXacNhanNhap()
        {
            if (cboNhaCungCap.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!_chiTietNhapHang.Any())
            {
                MessageBox.Show("Vui lòng thêm ít nhất một sách vào phiếu nhập!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnThemSach_Click(object sender, EventArgs e)
        {
            if (!ValidateThemSach()) return;

            try
            {
                var selectedSach = (Sach)cboSach.SelectedItem;
                int soLuong = int.Parse(txtSoLuong.Text);
                decimal donGiaNhap = decimal.Parse(txtDonGiaNhap.Text);

                var existingItem = _chiTietNhapHang.FirstOrDefault(ct => ct.MaSach == selectedSach.MaSach);
                if (existingItem != null)
                {
                    existingItem.SoLuong = soLuong;
                    existingItem.DonGiaNhap = donGiaNhap;
                }
                else
                {

                    _chiTietNhapHang.Add(new ChiTietPhieuNhap
                    {
                        MaSach = selectedSach.MaSach,
                        SoLuong = soLuong,
                        DonGiaNhap = donGiaNhap
                    });
                }

                LoadChiTietNhapData();

                if (cboSach.Items.Count > 0)
                    cboSach.SelectedIndex = 0;
                txtSoLuong.Clear();
                txtDonGiaNhap.Clear();

                MessageBox.Show("Đã thêm sách vào phiếu nhập!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm sách: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXacNhanNhap_Click(object sender, EventArgs e)
        {
            if (!ValidateXacNhanNhap()) return;

            try
            {
                var selectedNCC = (NhaCungCap)cboNhaCungCap.SelectedItem;
                


                var phieuNhap = new PhieuNhap
                {
                    MaNCC = selectedNCC.MaNCC,
                    MaNV = _nhanVienHienTai.MaNV,
                    NgayNhap = DateTime.Now,
                    TongTien = _chiTietNhapHang.Sum(ct => ct.SoLuong * ct.DonGiaNhap)
                };


                bool pnSaved = _phieuNhapDAL.Add(phieuNhap);

                if (!pnSaved)
                {
                    MessageBox.Show("Lưu phiếu nhập thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                foreach (var ct in _chiTietNhapHang)
                {
                    ct.MaPN = phieuNhap.MaPN;
                    
                    bool ctSaved = _chiTietPhieuNhapDAL.Add(ct);

                    if (!ctSaved)
                    {
                        MessageBox.Show("Lưu chi tiết phiếu nhập thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    var sach = _sachDAL.GetById(ct.MaSach);
                    sach.SoLuongTon += ct.SoLuong;
                    if(!_sachDAL.Update(sach))
                    {
                        return;
                    }    
                }

                MessageBox.Show("Nhập hàng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                FormBaoCaoPhieuNhap formBaoCaoPhieuNhap = new FormBaoCaoPhieuNhap(phieuNhap.MaPN, _nhanVienHienTai.MaNV);
                formBaoCaoPhieuNhap.ShowDialog();

                ResetPhieuNhapForm();
                LoadTonKhoData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi nhập hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Files|*.xlsx";
                saveFileDialog.Title = "Xuất báo cáo tồn kho";
                saveFileDialog.FileName = $"BaoCaoTonKho_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportTonKhoToExcel(saveFileDialog.FileName);
                    MessageBox.Show("Xuất báo cáo thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất báo cáo: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportTonKhoToExcel(string filePath)
        {
            try
            {
                ExcelPackage.License.SetNonCommercialPersonal("QuanLyNhaSach");
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("BaoCaoTonKho");

                    worksheet.Cells["A1:G1"].Merge = true;
                    worksheet.Cells["A1"].Value = "BÁO CÁO TỒN KHO";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 16;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightSteelBlue);

                    worksheet.Cells["A2:G2"].Merge = true;
                    worksheet.Cells["A2"].Value = $"Ngày xuất báo cáo: {DateTime.Now:dd/MM/yyyy HH:mm}";
                    worksheet.Cells["A2"].Style.Font.Italic = true;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    worksheet.Cells["A3"].Value = "";


                    string[] headers = { "Mã Sách", "Tên Sách", "Thể Loại", "Nhà Xuất Bản", "Số Lượng Tồn", "Đơn Giá", "Thành Tiền" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cells[4, i + 1].Value = headers[i];
                        worksheet.Cells[4, i + 1].Style.Font.Bold = true;
                        worksheet.Cells[4, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[4, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                        worksheet.Cells[4, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        worksheet.Cells[4, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    var sachs = _sachDAL.GetAllWithDetails();
                    var data = sachs.Select(s => new
                    {
                        MaSach = s.MaSach,
                        TenSach = s.TenSach,
                        TenLoai = s.TheLoai?.TenLoai ?? "N/A",
                        TenNXB = s.NhaXuatBan?.TenNXB ?? "N/A",
                        SoLuongTon = s.SoLuongTon,
                        DonGia = s.DonGia,
                        ThanhTien = s.SoLuongTon * s.DonGia
                    }).ToList();

                    // Dữ liệu
                    int row = 5;
                    foreach (var item in data)
                    {
                        worksheet.Cells[row, 1].Value = item.MaSach;
                        worksheet.Cells[row, 2].Value = item.TenSach;
                        worksheet.Cells[row, 3].Value = item.TenLoai;
                        worksheet.Cells[row, 4].Value = item.TenNXB;
                        worksheet.Cells[row, 5].Value = item.SoLuongTon;
                        worksheet.Cells[row, 6].Value = item.DonGia;
                        worksheet.Cells[row, 7].Value = item.ThanhTien;

                        worksheet.Cells[row, 5].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[row, 6].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[row, 7].Style.Numberformat.Format = "#,##0";

                        for (int col = 1; col <= 7; col++)
                        {
                            worksheet.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        if (item.SoLuongTon < 10)
                        {
                            worksheet.Cells[row, 5].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells[row, 5].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightCoral);
                        }
                        else if (item.SoLuongTon < 20)
                        {
                            worksheet.Cells[row, 5].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells[row, 5].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow);
                        }

                        row++;
                    }

                    row++;

                    worksheet.Cells[row, 1].Value = "TỔNG KẾT";
                    worksheet.Cells[row, 1].Style.Font.Bold = true;
                    worksheet.Cells[row, 1].Style.Font.Size = 12;
                    worksheet.Cells[row, 1, row, 2].Merge = true;

                    worksheet.Cells[row + 1, 1].Value = "Tổng số sách:";
                    worksheet.Cells[row + 1, 2].Value = data.Count;
                    worksheet.Cells[row + 1, 1].Style.Font.Bold = true;

                    worksheet.Cells[row + 2, 1].Value = "Tổng số lượng tồn:";
                    worksheet.Cells[row + 2, 2].Value = data.Sum(s => s.SoLuongTon);
                    worksheet.Cells[row + 2, 2].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row + 2, 1].Style.Font.Bold = true;

                    worksheet.Cells[row + 3, 1].Value = "Tổng giá trị tồn kho:";
                    worksheet.Cells[row + 3, 2].Value = data.Sum(s => s.ThanhTien);
                    worksheet.Cells[row + 3, 2].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row + 3, 1].Style.Font.Bold = true;

                    int soLuongCanhBao = data.Count(s => s.SoLuongTon < 10);
                    if (soLuongCanhBao > 0)
                    {
                        worksheet.Cells[row + 4, 1].Value = "Số sách cần nhập thêm (tồn < 10):";
                        worksheet.Cells[row + 4, 2].Value = soLuongCanhBao;
                        worksheet.Cells[row + 4, 1].Style.Font.Bold = true;
                        worksheet.Cells[row + 4, 1].Style.Font.Color.SetColor(System.Drawing.Color.Red);
                        worksheet.Cells[row + 4, 2].Style.Font.Bold = true;
                        worksheet.Cells[row + 4, 2].Style.Font.Color.SetColor(System.Drawing.Color.Red);
                    }

                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    package.SaveAs(new FileInfo(filePath));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xuất Excel: {ex.Message}");
            }
        }


        private void dgvChiTietNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var row = dgvChiTietNhap.Rows[e.RowIndex];
                int maSach = int.Parse(row.Cells["MaSach"].Value.ToString());

                var itemToRemove = _chiTietNhapHang.FirstOrDefault(ct => ct.MaSach == maSach);
                if (itemToRemove != null)
                {
                    _chiTietNhapHang.Remove(itemToRemove);
                    LoadChiTietNhapData();

                    MessageBox.Show("Đã xóa sách khỏi phiếu nhập!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa sách: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTonKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (dgvTonKho.Columns[e.ColumnIndex].Name == "SoLuongTon" && e.Value != null)
                {
                    int soLuongTon = Convert.ToInt32(e.Value);
                    if (soLuongTon < 10)
                    {
                        e.CellStyle.BackColor = Color.LightCoral;
                        e.CellStyle.ForeColor = Color.DarkRed;
                        e.CellStyle.Font = new Font(dgvTonKho.Font, FontStyle.Bold);
                    }
                    else if (soLuongTon < 20)
                    {
                        e.CellStyle.BackColor = Color.LightYellow;
                        e.CellStyle.ForeColor = Color.OrangeRed;
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
        }


        private void txtSearchTonKho_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearchTonKho.Text.Trim().ToLower();

                if (string.IsNullOrEmpty(searchText))
                {
                    LoadTonKhoData();
                }
                else
                {
                    var allSachs = _sachDAL.GetAllWithDetails();
                    var filteredSachs = allSachs.Where(s =>
                        s.TenSach.ToLower().Contains(searchText) ||
                        s.TheLoai.TenLoai.ToLower().Contains(searchText) ||
                        s.NhaXuatBan.TenNXB.ToLower().Contains(searchText))
                        .ToList();

                    dgvTonKho.DataSource = filteredSachs;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDonGiaNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            FormBaoCaoTonKho formBaoCaoTonKho = new FormBaoCaoTonKho();
            formBaoCaoTonKho.ShowDialog();
        }
    }
}