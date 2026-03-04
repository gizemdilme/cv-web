using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CvWeb.Models
{
    [Table("education")]
    public class Education
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("baslik")]
        public string? Baslik { get; set; }
        
        [Column("altbaslik1")]
        public string? Altbaslik1 { get; set; }
        
        [Column("altbaslik2")]
        public string? Altbaslik2 { get; set; }
        
        [Column("gno")]
        public string? Gno { get; set; }
        
        [Column("tarih")]
        public string? Tarih { get; set; }
    }
}

