using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Entyties
{
    [Table("KhachHang")]
    public class KhachHang
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaKH")]
        public int MaKH { get; set; }

        [Column("HoTen")]
        public string HoTen { get; set; }

        [Column("Email")]
        public string Email { get; set; }

        [Column("DienThoai")]
        public string DienThoai { get; set; }

        [Column("DiaChi")]
        public string DiaChi { get; set; }
    }
}
