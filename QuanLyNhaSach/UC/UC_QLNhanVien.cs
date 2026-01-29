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
    public partial class UC_QLNhanVien : UserControl
    {
        private NhanVienDAL _nhanVienDAL;
        private string _currentImagePath = "";
        private bool _isEditing = false;
        private int _currentNhanVienId = 0;

        private readonly string _imageFolderPath = Path.Combine(Application.StartupPath, "AnhDaiDien");
        private const string ImageColumnName = "AnhNVDisplay";

        public UC_QLNhanVien()
        {
            InitializeComponent();

            if (!Directory.Exists(_imageFolderPath))
                Directory.CreateDirectory(_imageFolderPath);

            Console.WriteLine(_imageFolderPath);
            _nhanVienDAL = new NhanVienDAL();
            LoadNhanVienData();
            ResetForm();
        }

        private void LoadNhanVienData()
        {
            try
            {
                var nhanViens = _nhanVienDAL.GetAll();

                dgvNhanVien.Columns.Clear();
                dgvNhanVien.AutoGenerateColumns = false;

                DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();
                imageColumn.Name = ImageColumnName;
                imageColumn.HeaderText = "Ảnh";
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imageColumn.Width = 80;
                dgvNhanVien.Columns.Add(imageColumn);

                dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "MaNV",
                    HeaderText = "Mã NV",
                    DataPropertyName = "MaNV",
                    Width = 80
                });

                dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "HoTen",
                    HeaderText = "Họ Tên",
                    DataPropertyName = "HoTen",
                    Width = 200
                });

                dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Email",
                    HeaderText = "Email",
                    DataPropertyName = "Email",
                    Width = 200
                });

                dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "DienThoai",
                    HeaderText = "Điện Thoại",
                    DataPropertyName = "DienThoai",
                    Width = 120
                });

                dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Luong",
                    HeaderText = "Lương",
                    DataPropertyName = "Luong",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Format = "N0",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

                dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    DataPropertyName = "Anh",
                    Name = "AnhNV",
                    Visible = false
                });

                dgvNhanVien.DataSource = nhanViens.Select(nv => new
                {
                    nv.MaNV,
                    nv.HoTen,
                    nv.Email,
                    nv.DienThoai,
                    nv.Luong,
                    nv.Anh
                }).ToList();

                dgvNhanVien.RowTemplate.Height = 60;
                dgvNhanVien.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu nhân viên: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (dgvNhanVien.Columns[e.ColumnIndex].Name != ImageColumnName)
                    return;

                if (!dgvNhanVien.Columns.Contains("AnhNV"))
                    return;

                string fileName = dgvNhanVien.Rows[e.RowIndex].Cells["AnhNV"].Value as string;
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

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || _isEditing) return;

                var row = dgvNhanVien.Rows[e.RowIndex];

                _currentNhanVienId = int.Parse(row.Cells["MaNV"].Value.ToString());

                var nhanVien = _nhanVienDAL.GetById(_currentNhanVienId);
                if (nhanVien != null)
                {
                    txtHoTen.Text = nhanVien.HoTen;
                    txtEmail.Text = nhanVien.Email;
                    txtDienThoai.Text = nhanVien.DienThoai;
                    txtLuong.Text = nhanVien.Luong.ToString("N0");

                    if (!string.IsNullOrEmpty(nhanVien.Anh))
                    {
                        string fullPath = Path.Combine(_imageFolderPath, nhanVien.Anh);
                        if (File.Exists(fullPath))
                        {
                            using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                            {
                                picAnhNV.Image = Image.FromStream(fs);
                            }
                            picAnhNV.Tag = nhanVien.Anh; 
                            _currentImagePath = null;
                        }
                        else
                        {
                            picAnhNV.Image = null;
                            picAnhNV.Tag = null;
                            _currentImagePath = "";
                        }
                    }
                    else
                    {
                        picAnhNV.Image = null;
                        picAnhNV.Tag = null;
                        _currentImagePath = "";
                    }

                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn nhân viên: {ex.Message}", "Lỗi",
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
                    openFileDialog.Title = "Chọn ảnh nhân viên";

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
                            picAnhNV.Image = Image.FromStream(fs);
                        }
                        picAnhNV.Tag = null;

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
                    string newFileName = $"NV_{_currentNhanVienId}_{Guid.NewGuid()}{extension}";
                    string destinationPath = Path.Combine(_imageFolderPath, newFileName);

                    File.Copy(_currentImagePath, destinationPath, true);
                    savedImageName = newFileName;
                }
                else if (picAnhNV.Tag is string oldFileName)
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
            txtHoTen.Clear();
            txtEmail.Clear();
            txtDienThoai.Clear();
            txtLuong.Clear();

            txtHoTen.Enabled = false;
            txtEmail.Enabled = false;
            txtDienThoai.Enabled = false;
            txtLuong.Enabled = false;

            if (picAnhNV.Image != null)
            {
                picAnhNV.Image.Dispose();
                picAnhNV.Image = null;
            }
            picAnhNV.Tag = null;
            _currentImagePath = "";

            _isEditing = false;
            _currentNhanVienId = 0;

            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            btnAnh.Enabled = false;
        }

        private bool ValidateForm()
        {

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtHoTen.Text, @"^[a-zA-ZÀ-ỹ\s]+$"))
            {
                MessageBox.Show("Họ tên không hợp lệ. Không được chứa số hoặc ký tự đặc biệt.",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập email", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Email không đúng định dạng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


            if (string.IsNullOrWhiteSpace(txtDienThoai.Text))
            {
                MessageBox.Show("Vui lòng nhập điện thoại", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtDienThoai.Text, @"^[0-9]{9,11}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ (chỉ chứa số, 9-11 ký tự).",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


            if (!decimal.TryParse(txtLuong.Text, out decimal luong) || luong <= 0)
            {
                MessageBox.Show("Lương phải là số dương", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            txtHoTen.Enabled = true;
            txtEmail.Enabled = true;
            txtDienThoai.Enabled = true;
            txtLuong.Enabled = true;
            btnAnh.Enabled = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_currentNhanVienId == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên để sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isEditing = true;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = false;
            txtHoTen.Enabled = true;
            txtEmail.Enabled = true;
            txtDienThoai.Enabled = true;
            txtLuong.Enabled = true;
            btnAnh.Enabled = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentNhanVienId == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            var nhanVien = _nhanVienDAL.GetById(_currentNhanVienId);
            string anhNV = nhanVien?.Anh;

            var result = MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

                if (picAnhNV.Image != null)
                {
                    picAnhNV.Image.Dispose();
                    picAnhNV.Image = null;
                }

                if (_nhanVienDAL.Delete(_currentNhanVienId))
                {
                    if (!string.IsNullOrEmpty(anhNV))
                    {
                        string imagePath = Path.Combine(_imageFolderPath, anhNV);
                        try
                        {
                            if (File.Exists(imagePath))
                                File.Delete(imagePath);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Đã xóa nhân viên nhưng không thể xóa file ảnh: {ex.Message}",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    MessageBox.Show("Xóa nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhanVienData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Xóa nhân viên thất bại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                string savedImagePath = ProcessImageForSave();

                var nhanVien = new NhanVien
                {
                    HoTen = txtHoTen.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    DienThoai = txtDienThoai.Text.Trim(),
                    Luong = decimal.Parse(txtLuong.Text.Replace(",", "")),
                    Anh = savedImagePath
                };

                bool result;
                if (_isEditing)
                {
                    nhanVien.MaNV = _currentNhanVienId;
                    result = _nhanVienDAL.Update(nhanVien);
                }
                else
                {
                    result = _nhanVienDAL.Add(nhanVien);
                }

                if (result)
                {
                    string message = _isEditing ? "Cập nhật nhân viên thành công" : "Thêm nhân viên thành công";
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhanVienData();
                    ResetForm();
                }
                else
                {
                    string message = _isEditing ? "Cập nhật nhân viên thất bại" : "Thêm nhân viên thất bại";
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
                LoadNhanVienData();
            }
            else
            {
                var allNhanViens = _nhanVienDAL.GetAll();
                var filteredNhanViens = allNhanViens.Where(nv =>
                    nv.HoTen.ToLower().Contains(searchText))
                    .Select(nv => new
                    {
                        nv.MaNV,
                        nv.HoTen,
                        nv.Email,
                        nv.DienThoai,
                        nv.Luong,
                        nv.Anh
                    }).ToList();

                dgvNhanVien.DataSource = filteredNhanViens;
            }
        }


        private void txtLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}