using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CvWeb.Models
{
    [Table("login")]
    public class Login
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("kullaniciadi")]
        public string? Kullaniciadi { get; set; }
        
        [Column("sifre")]
        public string? Sifre { get; set; }
    }
}

