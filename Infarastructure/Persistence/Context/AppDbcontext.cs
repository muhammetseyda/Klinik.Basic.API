using Klinik.Basic.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Klinik.Basic.API.Infarastructure.Persistence.Context
{
    public class AppDbcontext:DbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options) : base(options)
        {
        }

        public DbSet<Clinic> Clinics { get; set; }
    }
}
