using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Entyties
{
    [Table("NhaXuatBan")]
    public class NhaXuatBan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaNXB")]
        public int MaNXB { get; set; }

        [Column("TenNXB")]
        public string TenNXB { get; set; }

        [Column("DiaChi")]
        public string DiaChi { get; set; }

        [Column("DienThoai")]
        public string DienThoai { get; set; }

        [Column("Email")]
        public string Email { get; set; }
    }
}
