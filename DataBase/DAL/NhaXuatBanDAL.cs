using DataBase.Entyties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.DAL
{
    public class NhaXuatBanDAL
    {
        private readonly QLNhaSachContext _context;

        public NhaXuatBanDAL()
        {
            _context = new QLNhaSachContext();
        }

        public List<NhaXuatBan> GetAll()
        {
            return _context.NhaXuatBans.ToList();
        }

        public NhaXuatBan GetById(int id)
        {
            return _context.NhaXuatBans.Find(id);
        }

        public bool Add(NhaXuatBan nxb)
        {
            try
            {
                _context.NhaXuatBans.Add(nxb);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(NhaXuatBan nxb)
        {
            try
            {
                var existingNXB = _context.NhaXuatBans.Find(nxb.MaNXB);
                if (existingNXB != null)
                {
                    existingNXB.TenNXB = nxb.TenNXB;
                    existingNXB.DiaChi = nxb.DiaChi;
                    existingNXB.DienThoai = nxb.DienThoai;
                    existingNXB.Email = nxb.Email;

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
                var nxb = _context.NhaXuatBans.Find(id);
                if (nxb != null)
                {
                    _context.NhaXuatBans.Remove(nxb);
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
