using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CvWeb.Models
{
    [Table("interests")]
    public class Interests
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("aciklama1")]
        public string? Aciklama1 { get; set; }
        
        [Column("acikalama2")]
        public string? Acikalama2 { get; set; }
    }
}

