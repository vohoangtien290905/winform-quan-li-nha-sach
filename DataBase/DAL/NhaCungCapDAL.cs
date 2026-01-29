using DataBase.Entyties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.DAL
{
    public class NhaCungCapDAL
    {
        private readonly QLNhaSachContext _context;

        public NhaCungCapDAL()
        {
            _context = new QLNhaSachContext();
        }

        public List<NhaCungCap> GetAll()
        {
            return _context.NhaCungCaps.ToList();
        }

        public NhaCungCap GetById(int id)
        {
            return _context.NhaCungCaps.Find(id);
        }

        public bool Add(NhaCungCap ncc)
        {
            try
            {
                _context.NhaCungCaps.Add(ncc);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(NhaCungCap ncc)
        {
            try
            {
                var existingNCC = _context.NhaCungCaps.Find(ncc.MaNCC);
                if (existingNCC != null)
                {
                    existingNCC.TenNCC = ncc.TenNCC;
                    existingNCC.DiaChi = ncc.DiaChi;
                    existingNCC.DienThoai = ncc.DienThoai;
                    existingNCC.Email = ncc.Email;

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
                var ncc = _context.NhaCungCaps.Find(id);
                if (ncc != null)
                {
                    _context.NhaCungCaps.Remove(ncc);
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
