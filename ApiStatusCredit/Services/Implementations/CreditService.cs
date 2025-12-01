using ApiStatusCredit.Data;
using ApiStatusCredit.Data.Models;
using ApiStatusCredit.Dtos;
using ApiStatusCredit.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ApiStatusCredit.Services.Implementations
{
    public class CreditService : ICreditService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CreditService> _logger;
        public CreditService(AppDbContext context, ILogger<CreditService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task ProcesarRespuestaAsync(RespuestaFinancierRequest request)
        {
            var solicitud = await _context.SolicitudCreditos.FirstOrDefaultAsync(s => s.Descripcion == request.NumeroSolicitud);

            if (solicitud == null)
                throw new KeyNotFoundException("La solicitud no existente");

            var estado = await _context.Estados.FirstOrDefaultAsync(e => e.Nombre == request.Estado.Trim());

            if (estado == null)
                throw new ArgumentException("Estado no permitido.");

            solicitud.IdEstado = estado.Id;

            string nombreEstado = estado.Nombre.Trim().ToUpperInvariant();

            if (nombreEstado == "APROBADO")
            {
                if (request.MontoAprobado is null || request.MontoAprobado <= 0 || request.Plazo is null || request.Plazo <= 0)
                {
                    throw new ArgumentException("Para estado APROBADO debe ingresar un monto aprobado y un plazo mayor a 0.");
                }
            }                

            if(nombreEstado == "APROBADO")
            {
                solicitud.Monto = request.MontoAprobado;
                solicitud.Plazo = request.Plazo;
            }

            if ((nombreEstado == "NEGADO" || nombreEstado == "CONDICIONADO")
                && string.IsNullOrWhiteSpace(request.Observacion))
                throw new ArgumentException("Para estado es obligatorio el ingreso del motivo");

            if (nombreEstado == "EN_PROCESO")
            {
                var financiera = await _context.Financieras
                    .FirstOrDefaultAsync(f => f.Id == solicitud.IdFinanciera);

                if (financiera == null)
                    throw new ArgumentException("No se encontró la financiera asociada a la solicitud.");

                if (financiera.TiempoReintentoMinutos is null || financiera.TiempoReintentoMinutos <= 0)
                    throw new ArgumentException("No se encuentra parametrizado el tiempo de reintento para la financiera.");

                var minutosReintento = financiera.TiempoReintentoMinutos.Value;

                var fechaProximaConsulta = request.FechaRespuesta.AddMinutes(minutosReintento);
                var mensajeReintento =
                    $"La solicitud {request.NumeroSolicitud} está EN_PROCESO. " +
                    $"Volver a consultar la respuesta a partir de las {fechaProximaConsulta:dd/MM/yyyy HH:mm}.";

                _context.Notificaciones.Add(new Notificacion
                {
                    IdSolicitud = solicitud.Id,
                    IdAsesor = solicitud.IdAsesor,
                    Mensaje = mensajeReintento,
                    Fecha = DateTime.Now,
                    EsLeido = false
                });
                _logger.LogInformation("Notificación: {mensajeReintento}", mensajeReintento);
            }


            var jsonCompleto = JsonSerializer.Serialize(request);

            var respuestaSolicitud = await _context.RespuestaCreditoFinancieras.FirstOrDefaultAsync(r => r.IdSolicitud == solicitud.Id);

            if (respuestaSolicitud is null)
            {
                respuestaSolicitud = new RespuestaCreditoFinanciera { IdSolicitud = solicitud.Id };
                _context.RespuestaCreditoFinancieras.Add(respuestaSolicitud);
            }

            respuestaSolicitud.Estado = nombreEstado;
            respuestaSolicitud.Monto = request.MontoAprobado;
            respuestaSolicitud.FechaRespuesta = request.FechaRespuesta;
            respuestaSolicitud.Observaciones = request.Observacion;
            respuestaSolicitud.JsonCompleto = jsonCompleto;

            var mensaje = $"La financiera respondió {nombreEstado} para la solicitud {request.NumeroSolicitud}.";
            _context.Notificaciones.Add(new Notificacion
            {
                IdSolicitud = solicitud.Id,
                IdAsesor = solicitud.IdAsesor,
                Mensaje = mensaje,
                Fecha = DateTime.Now,
                EsLeido = false
            });
            _logger.LogInformation("Notificación: {mensaje}", mensaje);

            await _context.SaveChangesAsync();           
        }

        public async Task<RespuestaFinancieraDto> ObtenerRespuestaAsync(string numeroSolicitud)
        {
            var solicitud = await _context.SolicitudCreditos
                .FirstOrDefaultAsync(s => s.Descripcion == numeroSolicitud);

            if (solicitud == null)
                throw new KeyNotFoundException("La solicitud indicada no existe.");


            var estado = await _context.Estados
      .FirstOrDefaultAsync(e => e.Id == solicitud.IdEstado);

            if (estado == null)
                throw new ArgumentException("El estado asociado a la solicitud no existe.");

            var nombreEstado = estado.Nombre.ToUpperInvariant();

            if (nombreEstado == "EN_PROCESO")
            {
                var financiera = await _context.Financieras
                    .FirstOrDefaultAsync(f => f.Id == solicitud.IdFinanciera);

                if (financiera == null)
                    throw new ArgumentException("No se encontró la financiera asociada a la solicitud.");

                if (financiera.TiempoReintentoMinutos is null || financiera.TiempoReintentoMinutos <= 0)
                    throw new ArgumentException("No se encuentra parametrizado el tiempo de reintento para la financiera.");

                var minutosReintento = financiera.TiempoReintentoMinutos.Value;

                var respuestaTmp = await _context.RespuestaCreditoFinancieras
                    .FirstOrDefaultAsync(r => r.IdSolicitud == solicitud.Id);

                var fechaBase = respuestaTmp != null
                    ? respuestaTmp.FechaRespuesta
                    : solicitud.FechaSolicitud;

                var fechaProximaConsulta = fechaBase.AddMinutes(minutosReintento);

                if (DateTime.Now < fechaProximaConsulta)
                {
                    throw new ArgumentException(
                        $"La solicitud está EN_PROCESO. Vuelva a consultar a partir de las {fechaProximaConsulta:dd/MM/yyyy HH:mm}.");
                }
            }

            var respuesta = await _context.RespuestaCreditoFinancieras
                .FirstOrDefaultAsync(r => r.IdSolicitud == solicitud.Id);

            if (respuesta == null)
                throw new KeyNotFoundException("No existe respuesta procesada para la solicitud indicada.");

            var notifs = await _context.Notificaciones
                .Where(n => n.IdSolicitud == solicitud.Id)
                .OrderBy(n => n.Fecha)
                .Select(n => $"{n.Fecha:yyyy-MM-dd HH:mm} - {n.Mensaje}")
                .ToListAsync();

            return new RespuestaFinancieraDto
            {
                NumeroSolicitud = numeroSolicitud,
                IdSolicitud = solicitud.Id,
                Estado = respuesta.Estado,
                MontoAprobado = respuesta.Monto,
                Tasa = solicitud.Tasa,
                Observaciones = respuesta.Observaciones,
                FechaRespuesta = respuesta.FechaRespuesta,
                JsonCompleto = respuesta.JsonCompleto,
                Notificaciones = notifs
            };
        }
    }
}
