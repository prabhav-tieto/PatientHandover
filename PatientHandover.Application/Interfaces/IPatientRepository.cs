using PatientHandover.Domain.Entities;

namespace PatientHandover.Application.Interfaces
{
    public interface IPatientRepository
    {
        Task AddAsync(Patient patient);

        Task<List<Patient>> GetAllAsync();

        Task<Patient?> GetByIdAsync(int id);
    }
}