using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Entyties
{
    [Table("ChiTietHoaDon")]
    public class ChiTietHoaDon
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaCTHD")]
        public int MaCTHD { get; set; }

        [Column("MaHD")]
        public int MaHD { get; set; }

        [Column("MaSach")]
        public int MaSach { get; set; }

        [Column("SoLuong")]
        public int SoLuong { get; set; }

        [Column("DonGia")]
        public decimal DonGia { get; set; }

        [ForeignKey("MaHD")]
        public HoaDon HoaDon { get; set; }

        [ForeignKey("MaSach")]
        public Sach Sach { get; set; }
    }
}
