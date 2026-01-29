using DataBase.Entyties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.DAL
{
    public class ChiTietHoaDonDAL
    {
        private readonly QLNhaSachContext _context;

        public ChiTietHoaDonDAL()
        {
            _context = new QLNhaSachContext();
        }

        public bool Add(ChiTietHoaDon chiTiet)
        {
            try
            {
                _context.ChiTietHoaDons.Add(chiTiet);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(ChiTietHoaDon chiTiet)
        {
            try
            {
                var existingCT = _context.ChiTietHoaDons.Find(chiTiet.MaCTHD);
                if (existingCT != null)
                {
                    existingCT.MaHD = chiTiet.MaHD;
                    existingCT.MaSach = chiTiet.MaSach;
                    existingCT.SoLuong = chiTiet.SoLuong;
                    existingCT.DonGia = chiTiet.DonGia;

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
                var chiTiet = _context.ChiTietHoaDons.Find(id);
                if (chiTiet != null)
                {
                    _context.ChiTietHoaDons.Remove(chiTiet);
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

        public List<ChiTietHoaDon> GetByHoaDonId(int maHD)
        {
            return _context.ChiTietHoaDons
                .Where(ct => ct.MaHD == maHD)
                .ToList();
        }
    }
}
