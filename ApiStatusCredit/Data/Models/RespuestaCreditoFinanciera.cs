using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiStatusCredit.Data.Models
{
    [Table("respuestaCreditoFinanciera")]
    public class RespuestaCreditoFinanciera
    {
        [Key]
        public int Id { get; set; }

        [Column("idSolicitud")]
        public int IdSolicitud { get; set; }

        [Column("estado")]
        [MaxLength(50)]
        public string Estado { get; set; } = string.Empty;

        [Column("monto")]
        public decimal? Monto { get; set; }

        [Column("fechaRespuesta")]
        public DateTime FechaRespuesta { get; set; }

        [Column("observaciones")]
        public string? Observaciones { get; set; }

        [Column("jsonCompleto")]
        public string JsonCompleto { get; set; } = string.Empty;
    }
}
