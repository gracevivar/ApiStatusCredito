using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiStatusCredit.Data.Models
{
    [Table("notificacion")]
    public class Notificacion
    {
        [Key]
        public int Id { get; set; }

        [Column("idSolicitud")]
        public int IdSolicitud { get; set; }

        [Column("Mensaje")]
        public string Mensaje { get; set; } = string.Empty;

        [Column("Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Column("esLeido")]
        public bool EsLeido { get; set; } = false;
        [Column("idAsesor")]
        public int IdAsesor { get; set; }
    }
}
