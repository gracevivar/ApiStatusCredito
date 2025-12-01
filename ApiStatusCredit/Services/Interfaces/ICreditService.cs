using ApiStatusCredit.Dtos;

namespace ApiStatusCredit.Services.Interfaces
{
    public interface ICreditService
    {
        Task ProcesarRespuestaAsync(RespuestaFinancierRequest request);
        Task<RespuestaFinancieraDto> ObtenerRespuestaAsync(string numeroSolicitud);
    }
}
