using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiStatusCredit.Data.Models
{
    [Table("solicitudCreditos")]
    public class SolicitudCredito
    {
        [Key]
        public int Id { get; set; }
        [Column("descripcion")]
        [MaxLength(200)]
        public string Descripcion { get; set; } = string.Empty;

        [Column("idAsesor")]
        public int IdAsesor { get; set; }

        [Column("idFinanciera")]
        public int IdFinanciera { get; set; }

        [Column("fechaSolicitud")]
        public DateTime FechaSolicitud { get; set; }

        [Column("monto")]
        public decimal? Monto { get; set; }

        [Column("tasa")]
        public decimal? Tasa { get; set; }

        [Column("plazo")]
        public int? Plazo { get; set; }

        [Column("idestado")]
        public int IdEstado { get; set; }
    }
}
