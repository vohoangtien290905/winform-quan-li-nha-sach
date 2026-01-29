using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Entyties
{
    [Table("TheLoai")]
    public class TheLoai
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaLoai")]
        public int MaLoai { get; set; }

        [Column("TenLoai")]
        public string TenLoai { get; set; }
    }
}
