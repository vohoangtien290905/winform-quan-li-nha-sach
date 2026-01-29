using DataBase.Entyties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.DAL
{
    public class TaiKhoanDAL
    {
        private readonly QLNhaSachContext _context;

        public TaiKhoanDAL()
        {
            _context = new QLNhaSachContext();
        }

        public TaiKhoan Login(string tenDangNhap, string matKhau)
        {
            try
            {
                    var taiKhoan = _context.TaiKhoans
                        .FirstOrDefault(tk => tk.TenDangNhap == tenDangNhap);

                    if (taiKhoan != null)
                    {
                    // Sử dụng BCrypt để kiểm tra mật khẩu
                        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(matKhau, taiKhoan.MatKhau);

                        if (isPasswordValid)
                        {
                            return taiKhoan;
                        }
                    }

                    return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<TaiKhoan> GetAllWithDetails()
        {
            return _context.TaiKhoans
                .Include("NhanVien")
                .ToList();
        }

        public TaiKhoan GetById(int id)
        {
            return _context.TaiKhoans
                .Include("NhanVien")
                .FirstOrDefault(tk => tk.MaTK == id);
        }


        public TaiKhoan GetByTenDangNhap(string tenDangNhap)
        {
            return _context.TaiKhoans
                .FirstOrDefault(tk => tk.TenDangNhap == tenDangNhap);
        }


        public bool Add(TaiKhoan taiKhoan)
        {
            try
            {
                _context.TaiKhoans.Add(taiKhoan);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(TaiKhoan taiKhoan)
        {
            try
            {
                var existingTK = _context.TaiKhoans.Find(taiKhoan.MaTK);
                if (existingTK != null)
                {
                    existingTK.MaNV = taiKhoan.MaNV;
                    existingTK.TenDangNhap = taiKhoan.TenDangNhap;
                    existingTK.MatKhau = taiKhoan.MatKhau;
                    existingTK.QuanTriVien = taiKhoan.QuanTriVien;

                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                var taiKhoan = _context.TaiKhoans.Find(id);
                if (taiKhoan != null)
                {
                    _context.TaiKhoans.Remove(taiKhoan);
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
