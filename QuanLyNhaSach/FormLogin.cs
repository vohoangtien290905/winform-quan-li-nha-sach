using DataBase;
using DataBase.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace QuanLyNhaSach
{
    public partial class FormLogin : Form
    {
        private QLNhaSachContext _context;
        private TaiKhoanDAL _taiKhoanDAL;
        public FormLogin()
        {
            InitializeComponent();
            _taiKhoanDAL = new TaiKhoanDAL();
            _context = new QLNhaSachContext();
            Console.WriteLine(BCrypt.Net.BCrypt.HashPassword("admin123"));
            Console.WriteLine(BCrypt.Net.BCrypt.HashPassword("nv1123"));
        }

        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if(cbShowPass.Checked)
            {
                txtMatKhau.PasswordChar = '\0';
            }
            else
            {
                txtMatKhau.PasswordChar = '•';
            }    
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult close = MessageBox.Show("Bạn có muốn tắt phần mềm", "Thông báo",
                                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(close == DialogResult.Yes)
            {
                Application.Exit();
            }    
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text.Trim();
            string password = txtMatKhau.Text.Trim();
            
            var acc = _taiKhoanDAL.Login(username, password);

            if (acc != null)
            {
                MessageBox.Show("Đăng nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                var nv = _context.NhanViens.FirstOrDefault(v => v.MaNV == acc.MaNV);
                if(acc.QuanTriVien)
                {
                    this.Hide();
                    FormAdmin formAdmin = new FormAdmin(nv);
                    formAdmin.Show();
                }
                else
                {
                    this.Hide();
                    FormBanHang formAdmin = new FormBanHang(nv);
                    formAdmin.Show();
                }    
            }
            else
            {
                MessageBox.Show("Đăng nhập thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }    
        }

        private void txtTenDangNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;

                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDangNhap.Focus();
                }
                else
                {
                    txtMatKhau.Focus();
                    txtMatKhau.SelectAll();
                }
            }
            else if (e.KeyChar == (char)Keys.Escape)
            {
                e.Handled = true;
                txtTenDangNhap.Clear();
                txtTenDangNhap.Focus();
            }
        }

        private void txtMatKhau_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;

                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDangNhap.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Focus();
                    return;
                }

                btnLogin.PerformClick();
            }
            else if (e.KeyChar == (char)Keys.Escape)
            {
                e.Handled = true;
                txtTenDangNhap.Focus();
                txtTenDangNhap.SelectAll();
            }
        }
    }
}
