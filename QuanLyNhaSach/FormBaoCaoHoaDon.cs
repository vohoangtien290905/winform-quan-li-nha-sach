using DataBase;
using QuanLyNhaSach.Report;
using QuanLyNhaSach.ReportModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaSach
{
    public partial class FormBaoCaoHoaDon : Form
    {
        private readonly QLNhaSachContext _context;
        private int _maHD;
        private int _maNV;
        public FormBaoCaoHoaDon(int MaHD, int MaNV)
        {
            InitializeComponent();
            _maHD = MaHD;
            _maNV = MaNV;
            _context = new QLNhaSachContext();
        }

        private void FormBaoCaoHoaDon_Load(object sender, EventArgs e)
        {
            var hoaDon = _context.HoaDons.FirstOrDefault(hd => hd.MaHD == _maHD);
            var nhanVien = _context.NhanViens.FirstOrDefault(nv => nv.MaNV == _maNV);
            var list = _context.ChiTietHoaDons
            .Where(ct => ct.MaHD == _maHD)
            .Include(ct => ct.Sach)
            .Select(ct => new ChiTiet
            {
                TenSach = ct.Sach.TenSach,
                SoLuong = ct.SoLuong,
                DonGia = ct.DonGia
            }).ToList();

            HoaDonReport rpt = new HoaDonReport();
            rpt.SetDataSource(list);
            rpt.SetParameterValue("mahd", _maHD);
            rpt.SetParameterValue("ngay", hoaDon.NgayLap.Day);
            rpt.SetParameterValue("thang", hoaDon.NgayLap.Month);
            rpt.SetParameterValue("nam", hoaDon.NgayLap.Year);
            rpt.SetParameterValue("tennv", nhanVien.HoTen);
            rpt.SetParameterValue("tongtien", list.Sum(ct => ct.SoLuong * ct.DonGia));
            rptHoaDon.ReportSource = rpt;
        }
    }
}
