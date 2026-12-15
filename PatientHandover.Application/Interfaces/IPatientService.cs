using PatientHandover.Application.DTOs;

namespace PatientHandover.Application.Interfaces
{
    public interface IPatientService
    {
        Task<PatientResponseDto> CreatePatientAsync(CreatePatientDto dto);

        Task<List<PatientResponseDto>> GetAllPatientsAsync();

        Task<PatientResponseDto?> GetPatientByIdAsync(int id);
    }
}