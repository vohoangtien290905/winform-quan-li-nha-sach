using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DataBase.DAL;
using DataBase.Entyties;

namespace QuanLyNhaSach.UC
{
    public partial class UC_QLDanhMuc : UserControl
    {
        private TheLoaiDAL _theLoaiDAL;
        private NhaXuatBanDAL _nhaXuatBanDAL;
        private NhaCungCapDAL _nhaCungCapDAL;

        private bool _isEditingTheLoai = false;
        private bool _isEditingNXB = false;
        private bool _isEditingNCC = false;

        private int _currentTheLoaiId = 0;
        private int _currentNXBId = 0;
        private int _currentNCCId = 0;

        public UC_QLDanhMuc()
        {
            InitializeComponent();

            _theLoaiDAL = new TheLoaiDAL();
            _nhaXuatBanDAL = new NhaXuatBanDAL();
            _nhaCungCapDAL = new NhaCungCapDAL();

            LoadTheLoaiData();
            LoadNhaXuatBanData();
            LoadNhaCungCapData();
            ResetTheLoaiForm();
            ResetNXBForm();
            ResetNCCForm();
        }

        // ============================
        //   THỂ LOẠI
        // ============================

        private void LoadTheLoaiData()
        {
            try
            {
                var theLoais = _theLoaiDAL.GetAll();

                dgvTheLoai.Columns.Clear();
                dgvTheLoai.AutoGenerateColumns = false;

                dgvTheLoai.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "MaLoai",
                    HeaderText = "Mã Loại",
                    DataPropertyName = "MaLoai",
                    Width = 100
                });

                dgvTheLoai.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TenLoai",
                    HeaderText = "Tên Thể Loại",
                    DataPropertyName = "TenLoai",
                    Width = 300
                });

                dgvTheLoai.DataSource = theLoais.ToList();
                dgvTheLoai.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu thể loại: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetTheLoaiForm()
        {
            txtTenTheLoai.Clear();
            _isEditingTheLoai = false;
            _currentTheLoaiId = 0;

            btnAddTheLoai.Enabled = true;
            btnUpdateTheLoai.Enabled = false;
            btnDeleteTheLoai.Enabled = false;
            btnSaveTheLoai.Enabled = false;
            btnCancelTheLoai.Enabled = false;

            txtTenTheLoai.Enabled = false;
        }

        private bool ValidateTheLoai()
        {
            if (string.IsNullOrWhiteSpace(txtTenTheLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên thể loại", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnAddTheLoai_Click(object sender, EventArgs e)
        {
            ResetTheLoaiForm();
            _isEditingTheLoai = false;
            btnSaveTheLoai.Enabled = true;
            btnCancelTheLoai.Enabled = true;
            btnAddTheLoai.Enabled = false;
            txtTenTheLoai.Enabled = true;
        }

        private void btnUpdateTheLoai_Click(object sender, EventArgs e)
        {
            if (_currentTheLoaiId == 0)
            {
                MessageBox.Show("Vui lòng chọn thể loại để sửa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isEditingTheLoai = true;
            btnSaveTheLoai.Enabled = true;
            btnCancelTheLoai.Enabled = true;
            btnUpdateTheLoai.Enabled = false;
            btnDeleteTheLoai.Enabled = false;
            btnAddTheLoai.Enabled = false;
            txtTenTheLoai.Enabled = true;
        }

        private void btnDeleteTheLoai_Click(object sender, EventArgs e)
        {
            if (_currentTheLoaiId == 0)
            {
                MessageBox.Show("Vui lòng chọn thể loại để xóa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc muốn xóa thể loại này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (_theLoaiDAL.Delete(_currentTheLoaiId))
                {
                    MessageBox.Show("Xóa thể loại thành công", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTheLoaiData();
                    ResetTheLoaiForm();
                }
                else
                {
                    MessageBox.Show("Xóa thể loại thất bại", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSaveTheLoai_Click(object sender, EventArgs e)
        {
            if (!ValidateTheLoai()) return;

            try
            {
                var theLoai = new TheLoai
                {
                    TenLoai = txtTenTheLoai.Text.Trim()
                };

                bool result;
                if (_isEditingTheLoai)
                {
                    theLoai.MaLoai = _currentTheLoaiId;
                    result = _theLoaiDAL.Update(theLoai);
                }
                else
                {
                    result = _theLoaiDAL.Add(theLoai);
                }

                if (result)
                {
                    string message = _isEditingTheLoai ? "Cập nhật thể loại thành công" : "Thêm thể loại thành công";
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTheLoaiData();
                    ResetTheLoaiForm();
                }
                else
                {
                    string message = _isEditingTheLoai ? "Cập nhật thể loại thất bại" : "Thêm thể loại thất bại";
                    MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelTheLoai_Click(object sender, EventArgs e)
        {
            ResetTheLoaiForm();
        }

        private void dgvTheLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || _isEditingTheLoai) return;

                var row = dgvTheLoai.Rows[e.RowIndex];
                _currentTheLoaiId = int.Parse(row.Cells["MaLoai"].Value.ToString());

                var theLoai = _theLoaiDAL.GetById(_currentTheLoaiId);
                if (theLoai != null)
                {
                    txtTenTheLoai.Text = theLoai.TenLoai;

                    btnUpdateTheLoai.Enabled = true;
                    btnDeleteTheLoai.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn thể loại: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchTheLoai_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearchTheLoai.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadTheLoaiData();
            }
            else
            {
                var allTheLoais = _theLoaiDAL.GetAll();
                var filteredTheLoais = allTheLoais.Where(tl =>
                    tl.TenLoai.ToLower().Contains(searchText))
                    .ToList();

                dgvTheLoai.DataSource = filteredTheLoais;
            }
        }

        // ============================
        //   NHÀ XUẤT BẢN
        // ============================

        private void LoadNhaXuatBanData()
        {
            try
            {
                var nhaXuatBans = _nhaXuatBanDAL.GetAll();

                dgvNhaXuatBan.Columns.Clear();
                dgvNhaXuatBan.AutoGenerateColumns = false;

                dgvNhaXuatBan.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "MaNXB",
                    HeaderText = "Mã NXB",
                    DataPropertyName = "MaNXB",
                    Width = 80
                });

                dgvNhaXuatBan.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TenNXB",
                    HeaderText = "Tên NXB",
                    DataPropertyName = "TenNXB",
                    Width = 200
                });

                dgvNhaXuatBan.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "DiaChi",
                    HeaderText = "Địa Chỉ",
                    DataPropertyName = "DiaChi",
                    Width = 250
                });

                dgvNhaXuatBan.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "DienThoai",
                    HeaderText = "Điện Thoại",
                    DataPropertyName = "DienThoai",
                    Width = 120
                });

                dgvNhaXuatBan.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Email",
                    HeaderText = "Email",
                    DataPropertyName = "Email",
                    Width = 200
                });

                dgvNhaXuatBan.DataSource = nhaXuatBans.ToList();
                dgvNhaXuatBan.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu nhà xuất bản: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetNXBForm()
        {
            txtTenNXB.Clear();
            txtDiaChiNXB.Clear();
            txtDienThoaiNXB.Clear();
            txtEmailNXB.Clear();

            _isEditingNXB = false;
            _currentNXBId = 0;

            btnAddNXB.Enabled = true;
            btnUpdateNXB.Enabled = false;
            btnDeleteNXB.Enabled = false;
            btnSaveNXB.Enabled = false;
            btnCancelNXB.Enabled = false;

            txtTenNXB.Enabled = false;
            txtDiaChiNXB.Enabled = false;
            txtDienThoaiNXB.Enabled = false;
            txtEmailNXB.Enabled = false;
        }

        private bool ValidateNXB()
        {
            if (string.IsNullOrWhiteSpace(txtTenNXB.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà xuất bản", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiaChiNXB.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnAddNXB_Click(object sender, EventArgs e)
        {
            ResetNXBForm();
            _isEditingNXB = false;
            btnSaveNXB.Enabled = true;
            btnCancelNXB.Enabled = true;
            btnAddNXB.Enabled = false;

            txtTenNXB.Enabled = true;
            txtDiaChiNXB.Enabled = true;
            txtDienThoaiNXB.Enabled = true;
            txtEmailNXB.Enabled = true;
        }

        private void btnUpdateNXB_Click(object sender, EventArgs e)
        {
            if (_currentNXBId == 0)
            {
                MessageBox.Show("Vui lòng chọn nhà xuất bản để sửa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isEditingNXB = true;
            btnSaveNXB.Enabled = true;
            btnCancelNXB.Enabled = true;
            btnUpdateNXB.Enabled = false;
            btnDeleteNXB.Enabled = false;
            btnAddNXB.Enabled = false;

            txtTenNXB.Enabled = true;
            txtDiaChiNXB.Enabled = true;
            txtDienThoaiNXB.Enabled = true;
            txtEmailNXB.Enabled = true;
        }

        private void btnDeleteNXB_Click(object sender, EventArgs e)
        {
            if (_currentNXBId == 0)
            {
                MessageBox.Show("Vui lòng chọn nhà xuất bản để xóa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc muốn xóa nhà xuất bản này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (_nhaXuatBanDAL.Delete(_currentNXBId))
                {
                    MessageBox.Show("Xóa nhà xuất bản thành công", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhaXuatBanData();
                    ResetNXBForm();
                }
                else
                {
                    MessageBox.Show("Xóa nhà xuất bản thất bại", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSaveNXB_Click(object sender, EventArgs e)
        {
            if (!ValidateNXB()) return;

            try
            {
                var nxb = new NhaXuatBan
                {
                    TenNXB = txtTenNXB.Text.Trim(),
                    DiaChi = txtDiaChiNXB.Text.Trim(),
                    DienThoai = txtDienThoaiNXB.Text.Trim(),
                    Email = txtEmailNXB.Text.Trim()
                };

                bool result;
                if (_isEditingNXB)
                {
                    nxb.MaNXB = _currentNXBId;
                    result = _nhaXuatBanDAL.Update(nxb);
                }
                else
                {
                    result = _nhaXuatBanDAL.Add(nxb);
                }

                if (result)
                {
                    string message = _isEditingNXB ? "Cập nhật nhà xuất bản thành công" : "Thêm nhà xuất bản thành công";
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhaXuatBanData();
                    ResetNXBForm();
                }
                else
                {
                    string message = _isEditingNXB ? "Cập nhật nhà xuất bản thất bại" : "Thêm nhà xuất bản thất bại";
                    MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelNXB_Click(object sender, EventArgs e)
        {
            ResetNXBForm();
        }

        private void dgvNhaXuatBan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || _isEditingNXB) return;

                var row = dgvNhaXuatBan.Rows[e.RowIndex];
                _currentNXBId = int.Parse(row.Cells["MaNXB"].Value.ToString());

                var nxb = _nhaXuatBanDAL.GetById(_currentNXBId);
                if (nxb != null)
                {
                    txtTenNXB.Text = nxb.TenNXB;
                    txtDiaChiNXB.Text = nxb.DiaChi;
                    txtDienThoaiNXB.Text = nxb.DienThoai;
                    txtEmailNXB.Text = nxb.Email;

                    btnUpdateNXB.Enabled = true;
                    btnDeleteNXB.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn nhà xuất bản: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchNhaXuatBan_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearchNhaXuatBan.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadNhaXuatBanData();
            }
            else
            {
                var allNXBs = _nhaXuatBanDAL.GetAll();
                var filteredNXBs = allNXBs.Where(nxb =>
                    nxb.TenNXB.ToLower().Contains(searchText))
                    .ToList();

                dgvNhaXuatBan.DataSource = filteredNXBs;
            }
        }

        // ============================
        //   NHÀ CUNG CẤP
        // ============================

        private void LoadNhaCungCapData()
        {
            try
            {
                var nhaCungCaps = _nhaCungCapDAL.GetAll();

                dgvNhaCungCap.Columns.Clear();
                dgvNhaCungCap.AutoGenerateColumns = false;

                dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "MaNCC",
                    HeaderText = "Mã NCC",
                    DataPropertyName = "MaNCC",
                    Width = 80
                });

                dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "TenNCC",
                    HeaderText = "Tên NCC",
                    DataPropertyName = "TenNCC",
                    Width = 200
                });

                dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "DiaChi",
                    HeaderText = "Địa Chỉ",
                    DataPropertyName = "DiaChi",
                    Width = 250
                });

                dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "DienThoai",
                    HeaderText = "Điện Thoại",
                    DataPropertyName = "DienThoai",
                    Width = 120
                });

                dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "Email",
                    HeaderText = "Email",
                    DataPropertyName = "Email",
                    Width = 200
                });

                dgvNhaCungCap.DataSource = nhaCungCaps.ToList();
                dgvNhaCungCap.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu nhà cung cấp: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetNCCForm()
        {
            txtTenNCC.Clear();
            txtDiaChiNCC.Clear();
            txtDienThoaiNCC.Clear();
            txtEmailNCC.Clear();

            _isEditingNCC = false;
            _currentNCCId = 0;

            btnAddNCC.Enabled = true;
            btnUpdateNCC.Enabled = false;
            btnDeleteNCC.Enabled = false;
            btnSaveNCC.Enabled = false;
            btnCancelNCC.Enabled = false;

            txtTenNCC.Enabled = false;
            txtDiaChiNCC.Enabled = false;
            txtDienThoaiNCC.Enabled = false;
            txtEmailNCC.Enabled = false;
        }

        private bool ValidateNCC()
        {
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiaChiNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnAddNCC_Click(object sender, EventArgs e)
        {
            ResetNCCForm();
            _isEditingNCC = false;
            btnSaveNCC.Enabled = true;
            btnCancelNCC.Enabled = true;
            btnAddNCC.Enabled = false;

            txtTenNCC.Enabled = true;
            txtDiaChiNCC.Enabled = true;
            txtDienThoaiNCC.Enabled = true;
            txtEmailNCC.Enabled = true;
        }

        private void btnUpdateNCC_Click(object sender, EventArgs e)
        {
            if (_currentNCCId == 0)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp để sửa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isEditingNCC = true;
            btnSaveNCC.Enabled = true;
            btnCancelNCC.Enabled = true;
            btnUpdateNCC.Enabled = false;
            btnDeleteNCC.Enabled = false;
            btnAddNCC.Enabled = false;

            txtTenNCC.Enabled = true;
            txtDiaChiNCC.Enabled = true;
            txtDienThoaiNCC.Enabled = true;
            txtEmailNCC.Enabled = true;
        }

        private void btnDeleteNCC_Click(object sender, EventArgs e)
        {
            if (_currentNCCId == 0)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp để xóa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc muốn xóa nhà cung cấp này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (_nhaCungCapDAL.Delete(_currentNCCId))
                {
                    MessageBox.Show("Xóa nhà cung cấp thành công", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhaCungCapData();
                    ResetNCCForm();
                }
                else
                {
                    MessageBox.Show("Xóa nhà cung cấp thất bại", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSaveNCC_Click(object sender, EventArgs e)
        {
            if (!ValidateNCC()) return;

            try
            {
                var ncc = new NhaCungCap
                {
                    TenNCC = txtTenNCC.Text.Trim(),
                    DiaChi = txtDiaChiNCC.Text.Trim(),
                    DienThoai = txtDienThoaiNCC.Text.Trim(),
                    Email = txtEmailNCC.Text.Trim()
                };

                bool result;
                if (_isEditingNCC)
                {
                    ncc.MaNCC = _currentNCCId;
                    result = _nhaCungCapDAL.Update(ncc);
                }
                else
                {
                    result = _nhaCungCapDAL.Add(ncc);
                }

                if (result)
                {
                    string message = _isEditingNCC ? "Cập nhật nhà cung cấp thành công" : "Thêm nhà cung cấp thành công";
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhaCungCapData();
                    ResetNCCForm();
                }
                else
                {
                    string message = _isEditingNCC ? "Cập nhật nhà cung cấp thất bại" : "Thêm nhà cung cấp thất bại";
                    MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelNCC_Click(object sender, EventArgs e)
        {
            ResetNCCForm();
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || _isEditingNCC) return;

                var row = dgvNhaCungCap.Rows[e.RowIndex];
                _currentNCCId = int.Parse(row.Cells["MaNCC"].Value.ToString());

                var ncc = _nhaCungCapDAL.GetById(_currentNCCId);
                if (ncc != null)
                {
                    txtTenNCC.Text = ncc.TenNCC;
                    txtDiaChiNCC.Text = ncc.DiaChi;
                    txtDienThoaiNCC.Text = ncc.DienThoai;
                    txtEmailNCC.Text = ncc.Email;

                    btnUpdateNCC.Enabled = true;
                    btnDeleteNCC.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn nhà cung cấp: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchNhaCungCap_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearchNhaCungCap.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadNhaCungCapData();
            }
            else
            {
                var allNCCs = _nhaCungCapDAL.GetAll();
                var filteredNCCs = allNCCs.Where(ncc =>
                    ncc.TenNCC.ToLower().Contains(searchText))
                    .ToList();

                dgvNhaCungCap.DataSource = filteredNCCs;
            }
        }

        // ============================
        //   SỰ KIỆN LOAD FORM
        // ============================

        private void UC_QLDanhMuc_Load(object sender, EventArgs e)
        {
            LoadTheLoaiData();
            LoadNhaXuatBanData();
            LoadNhaCungCapData();
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabTheLoai)
            {
                LoadTheLoaiData();
            }
            else if (tabControl.SelectedTab == tabNhaXuatBan)
            {
                LoadNhaXuatBanData();
            }
            else if (tabControl.SelectedTab == tabNhaCungCap)
            {
                LoadNhaCungCapData();
            }
        }
    }
}