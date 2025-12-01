using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiStatusCredit.Data.Models
{
    [Table("asesor")]
    public class Asesor
    {
        [Key]
        public int Id { get; set; }
        [Column("nombre")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Column("apellido")]
        [MaxLength(100)]
        public string Apellido { get; set; } = string.Empty;
    }
}
