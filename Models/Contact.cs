using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CvWeb.Models
{
    [Table("contact")]
    public class Contact
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("adsoyad")]
        public string? Adsoyad { get; set; }
        
        [Column("mail")]
        public string? Mail { get; set; }
        
        [Column("mesaj")]
        public string? Mesaj { get; set; }
        
        [Column("tarih")]
        public DateTime? Tarih { get; set; }
    }
}

