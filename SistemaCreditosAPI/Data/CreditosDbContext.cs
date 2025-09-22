using Microsoft.EntityFrameworkCore;
using SistemaCreditosAPI.Models;

namespace SistemaCreditosAPI.Data
{
    public class CreditosDbContext : DbContext
    {
        public CreditosDbContext(DbContextOptions<CreditosDbContext> options) : base(options){ }

        public DbSet<TipoCredito> TipoCredito { get; set; }
        public DbSet<Operacion> Operaciones { get; set; }
    }
}
