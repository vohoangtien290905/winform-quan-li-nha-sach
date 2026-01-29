using DataBase.Entyties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.DAL
{
    public class TheLoaiDAL
    {
        private readonly QLNhaSachContext _context;

        public TheLoaiDAL()
        {
            _context = new QLNhaSachContext();
        }

        public List<TheLoai> GetAll()
        {
            return _context.TheLoais.ToList();
        }

        public TheLoai GetById(int id)
        {
            return _context.TheLoais.Find(id);
        }

        public bool Add(TheLoai theLoai)
        {
            try
            {
                _context.TheLoais.Add(theLoai);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(TheLoai theLoai)
        {
            try
            {
                var existingTL = _context.TheLoais.Find(theLoai.MaLoai);
                if (existingTL != null)
                {
                    existingTL.TenLoai = theLoai.TenLoai;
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
                var theLoai = _context.TheLoais.Find(id);
                if (theLoai != null)
                {
                    _context.TheLoais.Remove(theLoai);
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
