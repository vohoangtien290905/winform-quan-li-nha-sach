using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Entyties
{
    [Table("PhieuNhap")]
    public class PhieuNhap
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaPN")]
        public int MaPN { get; set; }

        [Column("MaNCC")]
        public int MaNCC { get; set; }

        [Column("MaNV")]
        public int MaNV { get; set; }

        [Column("NgayNhap")]
        public DateTime NgayNhap { get; set; }

        [Column("TongTien")]
        public decimal TongTien { get; set; }

        [ForeignKey("MaNCC")]
        public NhaCungCap NhaCungCap { get; set; }

        [ForeignKey("MaNV")]
        public NhanVien NhanVien { get; set; }

        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
    }
}
