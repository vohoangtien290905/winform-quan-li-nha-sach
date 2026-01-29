using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhaSach.ReportModel
{
    public class TonKho
    {
        public int MaSach { get; set; }

        public string TenSach { get; set; }

        public string TenLoai { get; set; }

        public string TenNXB { get; set; }

        public int SoLuongTon { get; set; }

        public decimal DonGia { get; set; }

        public decimal ThanhTien { get; set; }
    }
}
