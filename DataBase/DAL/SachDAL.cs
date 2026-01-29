using DataBase.Entyties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.DAL
{
    public class SachDAL
    {
        private readonly QLNhaSachContext _context;

        public SachDAL()
        {
            _context = new QLNhaSachContext();
        }

        public List<Sach> GetAll()
        {
            return _context.Sachs.Include("TheLoai").Include("NhaXuatBan").ToList();
        }

        public List<Sach> GetAllWithDetails()
        {
            try
            {
                return _context.Sachs
                        .Include("TheLoai")
                        .Include("NhaXuatBan")
                        .ToList();

            }
            catch (Exception ex)
            {
                // Ghi log lỗi nếu cần
                return new List<Sach>();
            }
        }

        public Sach GetById(int id)
        {
            return _context.Sachs.Find(id);
        }

        public bool Add(Sach sach)
        {
            try
            {
                _context.Sachs.Add(sach);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(Sach sach)
        {
            try
            {
                var existingSach = _context.Sachs.Find(sach.MaSach);
                if (existingSach != null)
                {
                    existingSach.TenSach = sach.TenSach;
                    existingSach.MaLoai = sach.MaLoai;
                    existingSach.MaNXB = sach.MaNXB;
                    existingSach.TacGia = sach.TacGia;
                    existingSach.DonGia = sach.DonGia;
                    existingSach.SoLuongTon = sach.SoLuongTon;
                    existingSach.Anh = sach.Anh;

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
                var sach = _context.Sachs.Find(id);
                if (sach != null)
                {
                    _context.Sachs.Remove(sach);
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
