
using Microsoft.EntityFrameworkCore;
using PatientHandover.Domain.Entities;

namespace PatientHandover.Infrastructure.Persistence
{
    public class PatientHandoverDbContext : DbContext
    {
        public PatientHandoverDbContext(
            DbContextOptions<PatientHandoverDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
    }
}
