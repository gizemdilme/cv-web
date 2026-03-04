using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CvWeb.Models
{
    [Table("awards")]
    public class Awards
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("acikalama")]
        public string? Acikalama { get; set; }
    }
}

