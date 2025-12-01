using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiStatusCredit.Data.Models
{
    [Table("financiera")]
    public class Financieras
    {
        [Key]
        public int Id { get; set; }

        [Column("nombreFinanciera")]
        [MaxLength(150)]
        public string NombreFinanciera { get; set; } = string.Empty;

        [Column("direccionFinanciera")]
        public string? DireccionFinanciera { get; set; }
        [Column("tiempoReintentoMinutos")]
        public int? TiempoReintentoMinutos { get; set; }
    }
}
