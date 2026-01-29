using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DataBase.DAL;
using DataBase.Entyties;

namespace QuanLyNhaSach.UC
{
    public partial class UC_QLTaiKhoan : UserControl
    {
        private TaiKhoanDAL _taiKhoanDAL;
        private NhanVienDAL _nhanVienDAL;
        private bool _isEditing = false;
        private int _currentTaiKhoanId = 0;

        public UC_QLTaiKhoan()
        {
            InitializeComponent();
            _taiKhoanDAL = new TaiKhoanDAL();
            _nhanVienDAL = new NhanVienDAL();
            LoadNhanVienData();
            LoadTaiKhoanData();
            ResetForm();
        }

        private void LoadNhanVienData()
        {
            try
            {
                var nhanViens = _nhanVienDAL.GetAll();
                cboNhanVien.DataSource = nhanViens;
                cboNhanVien.DisplayMember = "HoTen";
                cboNhanVien.ValueMember = "MaNV";

                if (cboNhanVien.Items.Count > 0)
                    cboNhanVien.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu nhân viên: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTaiKhoanData()
        {
            try
            {
                var taiKhoans = _taiKhoanDAL.GetAllWithDetails();

                dgvTaiKhoan.Columns.Clear();
                dgvTaiKhoan.AutoGenerateColumns = false;
                dgvTaiKhoan.ColumnHeadersVisible = true;
                dgvTaiKhoan.RowTemplate.Height = 35;
                dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "MaTK",
                    HeaderText = "Mã TK",
                    DataPropertyName = "MaTK",
                    Width = 80
                });

                dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TenDangNhap",
                    HeaderText = "Tên Đăng Nhập",
                    DataPropertyName = "TenDangNhap",
                    Width = 150
                });

                dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "HoTen",
                    HeaderText = "Nhân Viên",
                    DataPropertyName = "HoTen",
                    Width = 200
                });

                dgvTaiKhoan.Columns.Add(new DataGridViewCheckBoxColumn()
                {
                    Name = "QuanTriVien",
                    HeaderText = "Quản Trị",
                    DataPropertyName = "QuanTriVien",
                    Width = 80
                });

                dgvTaiKhoan.DataSource = taiKhoans.Select(tk => new
                {
                    tk.MaTK,
                    tk.TenDangNhap,
                    HoTen = tk.NhanVien?.HoTen ?? "N/A",
                    tk.QuanTriVien
                }).ToList();

                dgvTaiKhoan.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu tài khoản: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtXacNhanMatKhau.Clear();
            chkQuanTriVien.Checked = false;

            if (cboNhanVien.Items.Count > 0)
                cboNhanVien.SelectedIndex = 0;

            txtTenDangNhap.Enabled = false;
            txtMatKhau.Enabled = false;
            txtXacNhanMatKhau.Enabled = false;
            cboNhanVien.Enabled = false;
            chkQuanTriVien.Enabled = false;

            _isEditing = false;
            _currentTaiKhoanId = 0;

            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
        }

        private bool ValidateForm()
        {
            if (cboNhanVien.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!_isEditing && string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!_isEditing && string.IsNullOrWhiteSpace(txtXacNhanMatKhau.Text))
            {
                MessageBox.Show("Vui lòng xác nhận mật khẩu", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!_isEditing && txtMatKhau.Text != txtXacNhanMatKhau.Text)
            {
                MessageBox.Show("Mật khẩu và xác nhận mật khẩu không khớp", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var existingAccount = _taiKhoanDAL.GetByTenDangNhap(txtTenDangNhap.Text.Trim());
            if (existingAccount != null && existingAccount.MaTK != _currentTaiKhoanId)
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            txtTenDangNhap.Enabled = true;
            txtMatKhau.Enabled = true;
            txtXacNhanMatKhau.Enabled = true;
            cboNhanVien.Enabled = true;
            chkQuanTriVien.Enabled = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_currentTaiKhoanId == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để sửa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isEditing = true;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = false;

            txtTenDangNhap.Enabled = true;
            txtMatKhau.Enabled = true;
            txtXacNhanMatKhau.Enabled = true;
            cboNhanVien.Enabled = true;
            chkQuanTriVien.Enabled = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentTaiKhoanId == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để xóa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc muốn xóa tài khoản này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (_taiKhoanDAL.Delete(_currentTaiKhoanId))
                {
                    MessageBox.Show("Xóa tài khoản thành công", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTaiKhoanData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Xóa tài khoản thất bại", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                var selectedNhanVien = (NhanVien)cboNhanVien.SelectedItem;
                var taiKhoan = new TaiKhoan
                {
                    MaNV = selectedNhanVien.MaNV,
                    TenDangNhap = txtTenDangNhap.Text.Trim(),
                    QuanTriVien = chkQuanTriVien.Checked
                };

                if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                {
                    taiKhoan.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text.Trim());
                }

                bool result;
                if (_isEditing)
                {
                    taiKhoan.MaTK = _currentTaiKhoanId;
                    result = _taiKhoanDAL.Update(taiKhoan);
                }
                else
                {
                    result = _taiKhoanDAL.Add(taiKhoan);
                }

                if (result)
                {
                    string message = _isEditing ? "Cập nhật tài khoản thành công" : "Thêm tài khoản thành công";
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTaiKhoanData();
                    ResetForm();
                }
                else
                {
                    string message = _isEditing ? "Cập nhật tài khoản thất bại" : "Thêm tài khoản thất bại";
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


        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || _isEditing) return;

                var row = dgvTaiKhoan.Rows[e.RowIndex];
                _currentTaiKhoanId = int.Parse(row.Cells["MaTK"].Value.ToString());

                var taiKhoan = _taiKhoanDAL.GetById(_currentTaiKhoanId);
                if (taiKhoan != null)
                {
                    txtTenDangNhap.Text = taiKhoan.TenDangNhap;
                    chkQuanTriVien.Checked = taiKhoan.QuanTriVien;

                    foreach (NhanVien nv in cboNhanVien.Items)
                    {
                        if (nv.MaNV == taiKhoan.MaNV)
                        {
                            cboNhanVien.SelectedItem = nv;
                            break;
                        }
                    }
                    txtMatKhau.Clear();
                    txtXacNhanMatKhau.Clear();

                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn tài khoản: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadTaiKhoanData();
            }
            else
            {
                var allTaiKhoans = _taiKhoanDAL.GetAllWithDetails();
                var filteredTaiKhoans = allTaiKhoans.Where(tk =>
                    tk.TenDangNhap.ToLower().Contains(searchText) ||
                    (tk.NhanVien?.HoTen?.ToLower().Contains(searchText) == true))
                    .Select(tk => new
                    {
                        tk.MaTK,
                        tk.TenDangNhap,
                        HoTen = tk.NhanVien?.HoTen ?? "N/A",
                        tk.QuanTriVien
                    }).ToList();

                dgvTaiKhoan.DataSource = filteredTaiKhoans;
            }
        }



        private void UC_QLTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadNhanVienData();
            LoadTaiKhoanData();
        }
    }
}