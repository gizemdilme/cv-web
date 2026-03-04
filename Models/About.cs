using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CvWeb.Models
{
    [Table("about")]
    public class About
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("ad")]
        public string? Ad { get; set; }
        
        [Column("soyad")]
        public string? Soyad { get; set; }
        
        [Column("adres")]
        public string? Adres { get; set; }
        
        [Column("telefon")]
        public string? Telefon { get; set; }
        
        [Column("mail")]
        public string? Mail { get; set; }
        
        [Column("aciklama")]
        public string Aciklama { get; set; } = string.Empty;
        
        [Column("resim")]
        public string? Resim { get; set; }
    }
}

