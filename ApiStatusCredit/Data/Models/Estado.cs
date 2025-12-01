using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiStatusCredit.Data.Models
{
    [Table("estado")]
    public class Estado
    {
        [Key]
        public int Id { get; set; }

        [Column("nombre")]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;
        

    }
}
