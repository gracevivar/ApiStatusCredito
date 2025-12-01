using ApiStatusCredit.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiStatusCredit.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<SolicitudCredito> SolicitudCreditos => Set<SolicitudCredito>();
        public DbSet<RespuestaCreditoFinanciera> RespuestaCreditoFinancieras => Set<RespuestaCreditoFinanciera>();
        public DbSet<Financieras> Financieras => Set<Financieras>();
        public DbSet<Estado> Estados => Set<Estado>();
        public DbSet<Notificacion> Notificaciones => Set<Notificacion>();
        public DbSet<Asesor> Asesores => Set<Asesor>();
        public DbSet<User> Usuarios => Set<User>();
    }
}
