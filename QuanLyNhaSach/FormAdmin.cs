using DataBase.Entyties;
using QuanLyNhaSach.UC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaSach
{
    public partial class FormAdmin : Form
    {
        private bool hide = true;
        private NhanVien _nhanVienHienTai;
        public FormAdmin(NhanVien nhanVien)
        {
            InitializeComponent();
            btnShow.Visible = true;
            _nhanVienHienTai = nhanVien;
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
                }
                else
                {
                    picAnhDaiDien.Image = null; // ảnh mặc định
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load avatar: " + ex.Message);
            }
        }


        private void btnShow_Click(object sender, EventArgs e)
        {
            hide = !hide;
            pnSidebar.Visible = hide;
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            hide = !hide;
            pnSidebar.Visible = hide;
        }





        private void btnQLSach_Click(object sender, EventArgs e)
        {
            pnMain.Controls.Clear();
            UC_QLSach uc = new UC_QLSach();
            pnMain.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            pnMain.Controls.Clear();
            UC_Home uc = new UC_Home();
            pnMain.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void btnQLNhanVien_Click(object sender, EventArgs e)
        {
            pnMain.Controls.Clear();
            UC_QLNhanVien uc = new UC_QLNhanVien();
            pnMain.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void btnQLKho_Click(object sender, EventArgs e)
        {
            pnMain.Controls.Clear();
            UC_QLKho uc = new UC_QLKho(_nhanVienHienTai);
            pnMain.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void btnQLDanhMuc_Click(object sender, EventArgs e)
        {
            pnMain.Controls.Clear();
            UC_QLDanhMuc uc = new UC_QLDanhMuc();
            pnMain.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void btnQLKhachHang_Click(object sender, EventArgs e)
        {
            pnMain.Controls.Clear();
            UC_QLKhachHang uc = new UC_QLKhachHang();
            pnMain.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void btnQLTaiKhoan_Click(object sender, EventArgs e)
        {
            pnMain.Controls.Clear();
            UC_QLTaiKhoan uc = new UC_QLTaiKhoan();
            pnMain.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            pnMain.Controls.Clear();
            UC_ThongKe uc = new UC_ThongKe();
            pnMain.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void btnQLDonHang_Click(object sender, EventArgs e)
        {
            pnMain.Controls.Clear();
            UC_QLDonHang uc = new UC_QLDonHang();
            pnMain.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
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
