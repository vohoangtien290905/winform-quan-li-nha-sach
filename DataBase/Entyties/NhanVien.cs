using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Entyties
{
    [Table("NhanVien")]
    public class NhanVien
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaNV")]
        public int MaNV { get; set; }

        [Column("HoTen")]
        public string HoTen { get; set; }

        [Column("Email")]
        public string Email { get; set; }

        [Column("DienThoai")]
        public string DienThoai { get; set; }

        [Column("Luong")]
        public decimal Luong { get; set; }

        [Column("Anh")]
        public string Anh { get; set; }
    }
}
