using DataBase.Entyties;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataBase.DAL
{
    public class NhanVienDAL
    {
        private readonly QLNhaSachContext _context;

        public NhanVienDAL()
        {
            _context = new QLNhaSachContext();
        }

        public List<NhanVien> GetAll()
        {
            return _context.NhanViens.ToList();
        }

        public NhanVien GetById(int id)
        {
            return _context.NhanViens.Find(id);
        }

        public bool Add(NhanVien nhanVien)
        {
            try
            {
                _context.NhanViens.Add(nhanVien);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                // Có thể log lỗi ở đây
                return false;
            }
        }

        public bool Update(NhanVien nhanVien)
        {
            try
            {
                var existingNV = _context.NhanViens.Find(nhanVien.MaNV);
                if (existingNV != null)
                {
                    existingNV.HoTen = nhanVien.HoTen;
                    existingNV.Email = nhanVien.Email;
                    existingNV.DienThoai = nhanVien.DienThoai;
                    existingNV.Luong = nhanVien.Luong;
                    existingNV.Anh = nhanVien.Anh;

                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                // Có thể log lỗi ở đây
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                var nhanVien = _context.NhanViens.Find(id);
                if (nhanVien != null)
                {
                    _context.NhanViens.Remove(nhanVien);
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                // Có thể log lỗi ở đây
                return false;
            }
        }

        public List<NhanVien> Search(string keyword)
        {
            try
            {
                return _context.NhanViens
                    .Where(nv => nv.HoTen.Contains(keyword) ||
                                 nv.Email.Contains(keyword) ||
                                 nv.DienThoai.Contains(keyword))
                    .ToList();
            }
            catch (Exception ex)
            {
                // Có thể log lỗi ở đây
                return new List<NhanVien>();
            }
        }
    }
}