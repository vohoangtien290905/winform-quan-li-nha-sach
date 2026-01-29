using DataBase.DAL;
using QuanLyNhaSach.Report;
using QuanLyNhaSach.ReportModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaSach
{
    public partial class FormBaoCaoTonKho : Form
    {
        private SachDAL _sachDAL;
        public FormBaoCaoTonKho()
        {
            InitializeComponent();
            _sachDAL = new SachDAL();
        }

        private void FormBaoCaoTonKho_Load(object sender, EventArgs e)
        {
            var sachs = _sachDAL.GetAllWithDetails();
            var data = sachs.Select(s => new TonKho()
            {
                MaSach = s.MaSach,
                TenSach = s.TenSach,
                TenLoai = s.TheLoai?.TenLoai ?? "N/A",
                TenNXB = s.NhaXuatBan?.TenNXB ?? "N/A",
                SoLuongTon = s.SoLuongTon,
                DonGia = s.DonGia,
                ThanhTien = s.SoLuongTon * s.DonGia
            }).ToList();

            TonKhoReport rpt = new TonKhoReport();
            rpt.SetDataSource(data);
            rpt.SetParameterValue("ngay", DateTime.Now.Day);
            rpt.SetParameterValue("thang", DateTime.Now.Month);
            rpt.SetParameterValue("nam", DateTime.Now.Year);
            rptTonKho.ReportSource = rpt;
        }
    }
}
