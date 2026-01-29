using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Entyties
{
    [Table("HoaDon")]
    public class HoaDon
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaHD")]
        public int MaHD { get; set; }

        [Column("MaKH")]
        public int? MaKH { get; set; }

        [Column("MaNV")]
        public int MaNV { get; set; }

        [Column("NgayLap")]
        public DateTime NgayLap { get; set; }

        [Column("TongTien")]
        public decimal TongTien { get; set; }

        [ForeignKey("MaKH")]
        public KhachHang KhachHang { get; set; }

        [ForeignKey("MaNV")]
        public NhanVien NhanVien { get; set; }

        public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    }
}
