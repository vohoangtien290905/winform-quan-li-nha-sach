using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DataBase.DAL;
using DataBase.Entyties;

namespace QuanLyNhaSach.UC
{
    public partial class UC_QLKhachHang : UserControl
    {
        private KhachHangDAL _khachHangDAL;
        private bool _isEditing = false;
        private int _currentKhachHangId = 0;

        public UC_QLKhachHang()
        {
            InitializeComponent();
            _khachHangDAL = new KhachHangDAL();
            LoadKhachHangData();
            ResetForm();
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

            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtHoTen.Text, @"^[a-zA-ZÀ-ỹ\s]+$"))
            {
                MessageBox.Show("Họ tên không hợp lệ (không được chứa số hoặc ký tự đặc biệt)",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập email", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Email không đúng định dạng!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDienThoai.Text))
            {
                MessageBox.Show("Vui lòng nhập điện thoại", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtDienThoai.Text, @"^[0-9]{9,11}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ (chỉ chứa số, 9–11 ký tự)",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtDiaChi.Text, @"[a-zA-Z0-9À-ỹ]"))
            {
                MessageBox.Show("Địa chỉ không hợp lệ!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            txtDiaChi.Enabled = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_currentKhachHangId == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để sửa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            txtDiaChi.Enabled = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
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

        private void btnSave_Click(object sender, EventArgs e)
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }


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
                    txtHoTen.Text = khachHang.HoTen;
                    txtEmail.Text = khachHang.Email;
                    txtDienThoai.Text = khachHang.DienThoai;
                    txtDiaChi.Text = khachHang.DiaChi;

                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn khách hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadKhachHangData();
            }
            else
            {
                var allKhachHangs = _khachHangDAL.GetAll();
                var filteredKhachHangs = allKhachHangs.Where(kh =>
                    kh.HoTen.ToLower().Contains(searchText) ||
                    kh.Email.ToLower().Contains(searchText) ||
                    kh.DienThoai.ToLower().Contains(searchText) ||
                    kh.DiaChi.ToLower().Contains(searchText))
                    .Select(kh => new
                    {
                        kh.MaKH,
                        kh.HoTen,
                        kh.Email,
                        kh.DienThoai,
                        kh.DiaChi
                    }).ToList();

                dgvKhachHang.DataSource = filteredKhachHangs;
            }
        }

        private void UC_QLKhachHang_Load(object sender, EventArgs e)
        {
            LoadKhachHangData();
        }
    }
}