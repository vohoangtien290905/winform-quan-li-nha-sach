using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Entyties
{
    [Table("Sach")]
    public class Sach
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaSach")]
        public int MaSach { get; set; }

        [Column("TenSach")]
        public string TenSach { get; set; }

        [Column("MaLoai")]
        public int MaLoai { get; set; }

        [Column("MaNXB")]
        public int MaNXB { get; set; }

        [Column("TacGia")]
        public string TacGia { get; set; }

        [Column("DonGia")]
        public decimal DonGia { get; set; }

        [Column("SoLuongTon")]
        public int SoLuongTon { get; set; }

        [Column("Anh")]
        public string Anh { get; set; }

        [ForeignKey("MaLoai")]
        public TheLoai TheLoai { get; set; }

        [ForeignKey("MaNXB")]
        public NhaXuatBan NhaXuatBan { get; set; }
    }
}
