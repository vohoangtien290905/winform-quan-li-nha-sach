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
    public partial class FormBaoCaoPhieuNhap : Form
    {
        private QLNhaSachContext _context;
        private int _maPN;
        private int _maNV;
        public FormBaoCaoPhieuNhap(int MaPN, int MaNV)
        {
            InitializeComponent();
            _maPN = MaPN;
            _maNV = MaNV;
            _context = new QLNhaSachContext();
        }

        private void FormBaoCaoPhieuNhap_Load(object sender, EventArgs e)
        {
            var phieuNhap = _context.PhieuNhaps.FirstOrDefault(pn => pn.MaPN == _maPN);
            var nhanVien = _context.NhanViens.FirstOrDefault(nv => nv.MaNV == _maNV);
            var ncc = _context.NhaCungCaps.FirstOrDefault(n => n.MaNCC == phieuNhap.MaNCC);
            var list = _context.ChiTietPhieuNhaps
            .Where(ct => ct.MaPN == _maPN)
            .Include(ct => ct.Sach)
            .Select(ct => new ChiTiet
            {
                TenSach = ct.Sach.TenSach,
                SoLuong = ct.SoLuong,
                DonGia = ct.DonGiaNhap
            }).ToList();

            PhieuNhapReport rpt = new PhieuNhapReport();
            rpt.SetDataSource(list);
            rpt.SetParameterValue("mapn", _maPN);
            rpt.SetParameterValue("ngay", phieuNhap.NgayNhap.Day);
            rpt.SetParameterValue("thang", phieuNhap.NgayNhap.Month);
            rpt.SetParameterValue("nam", phieuNhap.NgayNhap.Year);
            rpt.SetParameterValue("tennv", nhanVien.HoTen);
            rpt.SetParameterValue("tenncc", ncc.TenNCC);
            rpt.SetParameterValue("tongtien", list.Sum(ct => ct.SoLuong * ct.DonGia));
            rptPhieuNhap.ReportSource = rpt;
        }
    }
}
