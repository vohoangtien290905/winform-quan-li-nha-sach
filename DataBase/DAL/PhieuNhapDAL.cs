using DataBase.Entyties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.DAL
{
    public class PhieuNhapDAL
    {
        private readonly QLNhaSachContext _context;

        public PhieuNhapDAL()
        {
            _context = new QLNhaSachContext();
        }

        public List<PhieuNhap> GetAll()
        {
            return _context.PhieuNhaps.ToList();
        }

        public PhieuNhap GetById(int id)
        {
            return _context.PhieuNhaps.Find(id);
        }

        public bool Add(PhieuNhap phieuNhap)
        {
            try
            {
                _context.PhieuNhaps.Add(phieuNhap);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(PhieuNhap phieuNhap)
        {
            try
            {
                var existingPN = _context.PhieuNhaps.Find(phieuNhap.MaPN);
                if (existingPN != null)
                {
                    existingPN.MaNCC = phieuNhap.MaNCC;
                    existingPN.MaNV = phieuNhap.MaNV;
                    existingPN.NgayNhap = phieuNhap.NgayNhap;
                    existingPN.TongTien = phieuNhap.TongTien;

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
                var phieuNhap = _context.PhieuNhaps.Find(id);
                if (phieuNhap != null)
                {
                    _context.PhieuNhaps.Remove(phieuNhap);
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
