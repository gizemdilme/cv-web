using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CvWeb.Models
{
    [Table("skills")]
    public class Skills
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("yetenek")]
        public string? Yetenek { get; set; }
    }
}

