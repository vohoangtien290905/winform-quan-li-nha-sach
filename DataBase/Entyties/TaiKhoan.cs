using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Entyties
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaTK")]
        public int MaTK { get; set; }

        [Column("MaNV")]
        public int MaNV { get; set; }

        [Column("TenDangNhap")]
        public string TenDangNhap { get; set; }

        [Column("MatKhau")]
        public string MatKhau { get; set; }

        [Column("QuanTriVien")]
        public bool QuanTriVien { get; set; }

        [ForeignKey("MaNV")]
        public NhanVien NhanVien { get; set; }
    }
}
