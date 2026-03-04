using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CvWeb.Models
{
    [Table("experience")]
    public class Experience
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("baslik")]
        public string? Baslik { get; set; }
        
        [Column("altbaslik")]
        public string? Altbaslik { get; set; }
        
        [Column("aciklama")]
        public string Aciklama { get; set; } = string.Empty;
        
        [Column("tarih")]
        public string? Tarih { get; set; }
    }
}

