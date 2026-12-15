
using Microsoft.EntityFrameworkCore;
using PatientHandover.Application.Interfaces;
using PatientHandover.Domain.Entities;
using PatientHandover.Infrastructure.Persistence;

namespace PatientHandover.Infrastructure.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly PatientHandoverDbContext _context;

        public PatientRepository(PatientHandoverDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Patient patient)
        {
            await _context.Patients.AddAsync(patient);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Patient>> GetAllAsync()
        {
            return await _context.Patients.ToListAsync();
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _context.Patients.FindAsync(id);
        }
    }
}
