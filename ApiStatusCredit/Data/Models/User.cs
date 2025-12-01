using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiStatusCredit.Data.Models
{
    [Table("usuarios")]
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Column("usuario")]
        [MaxLength(100)]
        public string usuario { get; set; } = string.Empty;
        [Column("contrasena")]
        public string contrasena { get; set; } = string.Empty;
    }
}
