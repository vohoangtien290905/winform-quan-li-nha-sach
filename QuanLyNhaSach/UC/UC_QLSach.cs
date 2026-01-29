using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DataBase.DAL;
using DataBase.Entyties;

namespace QuanLyNhaSach.UC
{
    public partial class UC_QLSach : UserControl
    {
        private SachDAL _sachDAL;
        private TheLoaiDAL _theLoaiDAL;
        private NhaXuatBanDAL _nhaXuatBanDAL;
        private string _currentImagePath = "";
        private bool _isEditing = false;
        private int _currentSachId = 0;

        // Đường dẫn thư mục ảnh
        private readonly string _imageFolderPath = Path.Combine(Application.StartupPath, "AnhSach");
        private const string ImageColumnName = "AnhSachDisplay";

        public UC_QLSach()
        {
            InitializeComponent();

            if (!Directory.Exists(_imageFolderPath))
                Directory.CreateDirectory(_imageFolderPath);

            _sachDAL = new SachDAL();
            _theLoaiDAL = new TheLoaiDAL();
            _nhaXuatBanDAL = new NhaXuatBanDAL();

            LoadComboBoxData();
            LoadSachData();
            ResetForm();
        }

        private void LoadComboBoxData()
        {
            var theLoais = _theLoaiDAL.GetAll();
            cbbTheLoai.DataSource = theLoais;
            cbbTheLoai.DisplayMember = "TenLoai";
            cbbTheLoai.ValueMember = "MaLoai";

            var nhaXuatBans = _nhaXuatBanDAL.GetAll();
            cbbNXB.DataSource = nhaXuatBans;
            cbbNXB.DisplayMember = "TenNXB";
            cbbNXB.ValueMember = "MaNXB";
        }

        private void LoadSachData()
        {
            try
            {
                var sachs = _sachDAL.GetAll();

                dgvSach.Columns.Clear();
                dgvSach.AutoGenerateColumns = false;

                DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();
                imageColumn.Name = ImageColumnName;
                imageColumn.HeaderText = "Ảnh";
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imageColumn.Width = 80;
                dgvSach.Columns.Add(imageColumn);

                dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "MaSach",
                    HeaderText = "Mã Sách",
                    DataPropertyName = "MaSach",
                    Width = 80
                });

                dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TenSach",
                    HeaderText = "Tên Sách",
                    DataPropertyName = "TenSach",
                    Width = 200
                });

                dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TacGia",
                    HeaderText = "Tác Giả",
                    DataPropertyName = "TacGia",
                    Width = 150
                });

                dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TheLoai",
                    HeaderText = "Thể Loại",
                    DataPropertyName = "TheLoai",
                    Width = 120
                });

                dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "NhaXuatBan",
                    HeaderText = "Nhà Xuất Bản",
                    DataPropertyName = "NhaXuatBan",
                    Width = 150
                });

                dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "DonGia",
                    HeaderText = "Đơn Giá",
                    DataPropertyName = "DonGia",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Format = "N0",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

                dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "SoLuongTon",
                    HeaderText = "Số Lượng",
                    DataPropertyName = "SoLuongTon",
                    Width = 80,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

                // Cột ẩn chứa tên file ảnh
                dgvSach.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    DataPropertyName = "Anh",
                    Name = "AnhBia",
                    Visible = false
                });

                // Set data source
                dgvSach.DataSource = sachs.Select(s => new
                {
                    s.MaSach,
                    s.TenSach,
                    s.TacGia,
                    TheLoai = s.TheLoai?.TenLoai,
                    NhaXuatBan = s.NhaXuatBan?.TenNXB,
                    s.DonGia,
                    s.SoLuongTon,
                    s.Anh
                }).ToList();

                // Set chiều cao dòng
                dgvSach.RowTemplate.Height = 80;
                dgvSach.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu sách: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvSach_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (dgvSach.Columns[e.ColumnIndex].Name != ImageColumnName)
                    return;

                if (!dgvSach.Columns.Contains("AnhBia"))
                    return;

                string fileName = dgvSach.Rows[e.RowIndex].Cells["AnhBia"].Value as string;
                if (string.IsNullOrEmpty(fileName))
                {
                    e.Value = null;
                    return;
                }

                string fullPath = Path.Combine(_imageFolderPath, fileName);
                if (!File.Exists(fullPath))
                {
                    e.Value = null;
                    return;
                }

                using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                {
                    e.Value = Image.FromStream(fs);
                    e.FormattingApplied = true;
                }
            }
            catch (Exception ex)
            {
                e.Value = null;
                e.FormattingApplied = true;
            }
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || _isEditing) return;

                var row = dgvSach.Rows[e.RowIndex];

                _currentSachId = int.Parse(row.Cells["MaSach"].Value.ToString());

                var sach = _sachDAL.GetById(_currentSachId);
                if (sach != null)
                {
                    txtTenSach.Text = sach.TenSach;
                    txtTacGia.Text = sach.TacGia;
                    txtDonGia.Text = sach.DonGia.ToString("N0");
                    cbbTheLoai.SelectedValue = sach.MaLoai;
                    cbbNXB.SelectedValue = sach.MaNXB;

                    if (!string.IsNullOrEmpty(sach.Anh))
                    {
                        string fullPath = Path.Combine(_imageFolderPath, sach.Anh);
                        if (File.Exists(fullPath))
                        {
                            using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                            {
                                picAnhSach.Image = Image.FromStream(fs);
                            }
                            picAnhSach.Tag = sach.Anh;
                            _currentImagePath = null;
                        }
                        else
                        {
                            picAnhSach.Image = null;
                            picAnhSach.Tag = null;
                            _currentImagePath = "";
                        }
                    }
                    else
                    {
                        picAnhSach.Image = null;
                        picAnhSach.Tag = null;
                        _currentImagePath = "";
                    }

                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn sách: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAnh_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                    openFileDialog.Title = "Chọn ảnh sách";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        FileInfo fileInfo = new FileInfo(openFileDialog.FileName);
                        if (fileInfo.Length > 5 * 1024 * 1024)
                        {
                            MessageBox.Show("Kích thước file ảnh không được vượt quá 5MB!", "Cảnh báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        _currentImagePath = openFileDialog.FileName;

                        using (var fs = new FileStream(_currentImagePath, FileMode.Open, FileAccess.Read))
                        {
                            picAnhSach.Image = Image.FromStream(fs);
                        }
                        picAnhSach.Tag = null; 

                        MessageBox.Show("Đã chọn ảnh thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn ảnh: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ProcessImageForSave()
        {
            string savedImageName = "";

            try
            {
                if (!string.IsNullOrEmpty(_currentImagePath) && File.Exists(_currentImagePath))
                {
                    string extension = Path.GetExtension(_currentImagePath);
                    string newFileName = $"{Guid.NewGuid()}{extension}";
                    string destinationPath = Path.Combine(_imageFolderPath, newFileName);

                    File.Copy(_currentImagePath, destinationPath, true);
                    savedImageName = newFileName;
                }
                else if (picAnhSach.Tag is string oldFileName)
                {
                    savedImageName = oldFileName;
                }

                return savedImageName;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xử lý ảnh: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
        }

        private void ResetForm()
        {
            txtTenSach.Clear();
            txtTacGia.Clear();
            txtDonGia.Clear();

            txtTenSach.Enabled = false;
            txtTacGia.Enabled = false;
            txtDonGia.Enabled = false;
            cbbNXB.Enabled = false;
            cbbTheLoai.Enabled = false;

            if (picAnhSach.Image != null)
            {
                picAnhSach.Image.Dispose();
                picAnhSach.Image = null;
            }
            picAnhSach.Tag = null;
            _currentImagePath = "";

            _isEditing = false;
            _currentSachId = 0;

            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            btnAnh.Enabled = false;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtTenSach.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sách", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTacGia.Text))
            {
                MessageBox.Show("Vui lòng nhập tác giả", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtDonGia.Text, out decimal donGia) || donGia <= 0)
            {
                MessageBox.Show("Đơn giá phải là số dương", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ResetForm();
            _isEditing = false;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            btnAdd.Enabled = false;
            txtTenSach.Enabled = true;
            txtTacGia.Enabled = true;
            txtDonGia.Enabled = true;
            cbbNXB.Enabled = true;
            cbbTheLoai.Enabled = true;
            btnAnh.Enabled = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_currentSachId == 0)
            {
                MessageBox.Show("Vui lòng chọn sách để sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isEditing = true;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = false;
            txtTenSach.Enabled = true;
            txtTacGia.Enabled = true;
            txtDonGia.Enabled = true;
            cbbNXB.Enabled = true;
            cbbTheLoai.Enabled = true;
            btnAnh.Enabled = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentSachId == 0)
            {
                MessageBox.Show("Vui lòng chọn sách để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var sach = _sachDAL.GetById(_currentSachId);
            string anhBia = sach?.Anh;

            var result = MessageBox.Show("Bạn có chắc muốn xóa sách này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (picAnhSach.Image != null)
                {
                    picAnhSach.Image.Dispose();
                    picAnhSach.Image = null;
                }

                if (_sachDAL.Delete(_currentSachId))
                {
                    if (!string.IsNullOrEmpty(anhBia))
                    {
                        string imagePath = Path.Combine(_imageFolderPath, anhBia);
                        try
                        {
                            if (File.Exists(imagePath))
                                File.Delete(imagePath);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Đã xóa sách nhưng không thể xóa file ảnh: {ex.Message}",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    MessageBox.Show("Xóa sách thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSachData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Xóa sách thất bại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                string savedImagePath = ProcessImageForSave();

                var sach = new Sach
                {
                    TenSach = txtTenSach.Text.Trim(),
                    TacGia = txtTacGia.Text.Trim(),
                    DonGia = decimal.Parse(txtDonGia.Text),
                    SoLuongTon = 0,
                    MaLoai = (int)cbbTheLoai.SelectedValue,
                    MaNXB = (int)cbbNXB.SelectedValue,
                    Anh = savedImagePath
                };

                bool result;
                if (_isEditing)
                {
                    sach.MaSach = _currentSachId;
                    result = _sachDAL.Update(sach);
                }
                else
                {
                    result = _sachDAL.Add(sach);
                }

                if (result)
                {
                    string message = _isEditing ? "Cập nhật sách thành công" : "Thêm sách thành công";
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSachData();
                    ResetForm();
                }
                else
                {
                    string message = _isEditing ? "Cập nhật sách thất bại" : "Thêm sách thất bại";
                    MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadSachData();
            }
            else
            {
                var allSachs = _sachDAL.GetAll();
                var filteredSachs = allSachs.Where(s =>
                    s.TenSach.ToLower().Contains(searchText) ||
                    s.TacGia.ToLower().Contains(searchText))
                    .Select(s => new
                    {
                        s.MaSach,
                        s.TenSach,
                        s.TacGia,
                        TheLoai = s.TheLoai?.TenLoai,
                        NhaXuatBan = s.NhaXuatBan?.TenNXB,
                        s.DonGia,
                        s.SoLuongTon,
                        s.Anh
                    }).ToList();

                dgvSach.DataSource = filteredSachs;
            }
        }
    }
}