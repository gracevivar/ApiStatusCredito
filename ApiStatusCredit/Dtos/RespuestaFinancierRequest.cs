namespace ApiStatusCredit.Dtos
{
    public class RespuestaFinancierRequest
    {
        public string NumeroSolicitud { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public decimal? MontoAprobado { get; set; }
        public int? Plazo { get; set; }
        public string? Observacion { get; set; }
        public DateTime FechaRespuesta { get; set; }
    }
}
