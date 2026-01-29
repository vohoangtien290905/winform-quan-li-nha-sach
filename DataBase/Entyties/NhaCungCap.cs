using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Entyties
{
    [Table("NhaCungCap")]
    public class NhaCungCap
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaNCC")]
        public int MaNCC { get; set; }

        [Column("TenNCC")]
        public string TenNCC { get; set; }

        [Column("DiaChi")]
        public string DiaChi { get; set; }

        [Column("DienThoai")]
        public string DienThoai { get; set; }

        [Column("Email")]
        public string Email { get; set; }
    }
}
