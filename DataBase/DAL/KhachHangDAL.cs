using DataBase.Entyties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.DAL
{
    public class KhachHangDAL
    {
        private readonly QLNhaSachContext _context;

        public KhachHangDAL()
        {
            _context = new QLNhaSachContext();
        }

        public List<KhachHang> GetAll()
        {
            return _context.KhachHangs.ToList();
        }

        public KhachHang GetById(int id)
        {
            return _context.KhachHangs.Find(id);
        }

        public bool Add(KhachHang khachHang)
        {
            try
            {
                _context.KhachHangs.Add(khachHang);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(KhachHang khachHang)
        {
            try
            {
                var existingKH = _context.KhachHangs.Find(khachHang.MaKH);
                if (existingKH != null)
                {
                    existingKH.HoTen = khachHang.HoTen;
                    existingKH.Email = khachHang.Email;
                    existingKH.DienThoai = khachHang.DienThoai;
                    existingKH.DiaChi = khachHang.DiaChi;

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
                var khachHang = _context.KhachHangs.Find(id);
                if (khachHang != null)
                {
                    _context.KhachHangs.Remove(khachHang);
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
