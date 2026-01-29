using DataBase.Entyties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.DAL
{
    public class ChiTietPhieuNhapDAL
    {
        private readonly QLNhaSachContext _context;

        public ChiTietPhieuNhapDAL()
        {
            _context = new QLNhaSachContext();
        }

        public bool Add(ChiTietPhieuNhap chiTiet)
        {
            try
            {
                _context.ChiTietPhieuNhaps.Add(chiTiet);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(ChiTietPhieuNhap chiTiet)
        {
            try
            {
                var existingCT = _context.ChiTietPhieuNhaps.Find(chiTiet.MaCTPN);
                if (existingCT != null)
                {
                    existingCT.MaPN = chiTiet.MaPN;
                    existingCT.MaSach = chiTiet.MaSach;
                    existingCT.SoLuong = chiTiet.SoLuong;
                    existingCT.DonGiaNhap = chiTiet.DonGiaNhap;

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
                var chiTiet = _context.ChiTietPhieuNhaps.Find(id);
                if (chiTiet != null)
                {
                    _context.ChiTietPhieuNhaps.Remove(chiTiet);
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

        public List<ChiTietPhieuNhap> GetByPhieuNhapId(int maPN)
        {
            return _context.ChiTietPhieuNhaps
                .Where(ct => ct.MaPN == maPN)
                .ToList();
        }
    }
}
