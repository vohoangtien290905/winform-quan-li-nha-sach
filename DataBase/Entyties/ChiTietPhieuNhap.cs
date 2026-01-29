using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Entyties
{
    [Table("ChiTietPhieuNhap")]
    public class ChiTietPhieuNhap
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaCTPN")]
        public int MaCTPN { get; set; }

        [Column("MaPN")]
        public int MaPN { get; set; }

        [Column("MaSach")]
        public int MaSach { get; set; }

        [Column("SoLuong")]
        public int SoLuong { get; set; }

        [Column("DonGiaNhap")]
        public decimal DonGiaNhap { get; set; }

        [ForeignKey("MaPN")]
        public PhieuNhap PhieuNhap { get; set; }

        [ForeignKey("MaSach")]
        public Sach Sach { get; set; }
    }
}
