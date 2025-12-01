namespace ApiStatusCredit.Dtos
{
    public class RespuestaFinancieraDto
    {
        public string NumeroSolicitud { get; set; } = string.Empty;
        public int IdSolicitud { get; set; }
        public string Estado { get; set; } = string.Empty;
        public decimal? MontoAprobado { get; set; }
        public decimal? Tasa { get; set; }
        public string? Observaciones { get; set; }
        public DateTime FechaRespuesta { get; set; }
        public string JsonCompleto { get; set; } = string.Empty;
        public List<string> Notificaciones { get; set; } = new();
    }
}
