using DataBase.Entyties;
using DataBase.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.DAL
{
    public class HoaDonDAL
    {
        private readonly QLNhaSachContext _context;

        public HoaDonDAL()
        {
            _context = new QLNhaSachContext();
        }

        public List<HoaDon> GetAll()
        {
            return _context.HoaDons.ToList();
        }

        public HoaDon GetById(int id)
        {
            return _context.HoaDons
                .Include("KhachHang")
                .Include("NhanVien")
                .Include("ChiTietHoaDons")
                .FirstOrDefault(h => h.MaHD == id);
        }


        public List<ThongKeDoanhThu> ThongKeDoanhThuTheoThang(int thang, int nam)
        {
            try
            {
                var startDate = new DateTime(nam, thang, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                var result = _context.HoaDons
                    .Where(hd => hd.NgayLap >= startDate && hd.NgayLap <= endDate)
                    .AsEnumerable() // Chuyển sang client-side để xử lý Date
                    .GroupBy(hd => hd.NgayLap.Date)
                    .Select(g => new ThongKeDoanhThu
                    {
                        Ngay = g.Key,
                        SoHoaDon = g.Count(),
                        TongTien = g.Sum(x => x.TongTien)
                    })
                    .OrderBy(x => x.Ngay)
                    .ToList();

                return result;
            }
            catch (Exception ex)
            {
                // Ghi log chi tiết lỗi
                Console.WriteLine($"Lỗi thống kê doanh thu: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return new List<ThongKeDoanhThu>();
            }
        }


        public List<SanPhamBanChay> ThongKeSanPhamBanChay(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                return _context.ChiTietHoaDons
                    .Where(ct => ct.HoaDon.NgayLap >= tuNgay && ct.HoaDon.NgayLap <= denNgay)
                    .GroupBy(ct => new
                    {
                        ct.Sach.MaSach,
                        ct.Sach.TenSach,
                        ct.Sach.TheLoai.TenLoai
                    })
                    .Select(g => new SanPhamBanChay
                    {
                        TenSach = g.Key.TenSach,
                        TheLoai = g.Key.TenLoai,
                        SoLuongBan = g.Sum(x => x.SoLuong),
                        DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                    })
                    .OrderByDescending(x => x.SoLuongBan)
                    .ThenByDescending(x => x.DoanhThu)
                    .ToList();
            }
            catch
            {
                return new List<SanPhamBanChay>();
            }
        }


        public List<HoaDon> GetHoaDonByFilter(DateTime tuNgay, DateTime denNgay, int maNV = 0)
        {
            try
            {
                var query = _context.HoaDons
                    .Include("KhachHang")
                    .Include("NhanVien")
                    .Include("ChiTietHoaDons")
                    .Where(hd => hd.NgayLap >= tuNgay && hd.NgayLap <= denNgay);

                if (maNV > 0)
                {
                    query = query.Where(hd => hd.MaNV == maNV);
                }

                return query
                    .OrderByDescending(hd => hd.NgayLap)
                    .ThenByDescending(hd => hd.MaHD)
                    .ToList();
            }
            catch (Exception ex)
            {
                // Ghi log lỗi
                return new List<HoaDon>();
            }
        }

        public bool Add(HoaDon hoaDon)
        {
            try
            {
                _context.HoaDons.Add(hoaDon);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(HoaDon hoaDon)
        {
            try
            {
                var existingHoaDon = _context.HoaDons.Find(hoaDon.MaHD);
                if (existingHoaDon != null)
                {
                    existingHoaDon.MaKH = hoaDon.MaKH;
                    existingHoaDon.MaNV = hoaDon.MaNV;
                    existingHoaDon.NgayLap = hoaDon.NgayLap;
                    existingHoaDon.TongTien = hoaDon.TongTien;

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
                var hoaDon = _context.HoaDons.Find(id);
                if (hoaDon != null)
                {
                    _context.HoaDons.Remove(hoaDon);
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
