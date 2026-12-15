using PatientHandover.Application.DTOs;
using PatientHandover.Application.Interfaces;
using PatientHandover.Domain.Entities;

namespace PatientHandover.Application.Features.Patients
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _repository;

        public PatientService(IPatientRepository repository)
        {
            _repository = repository;
        }

        public async Task<PatientResponseDto> CreatePatientAsync(CreatePatientDto dto)
        {
            var patient = new Patient
            {
                NationalHealthcareId = dto.NationalHealthcareId,
                FullName = dto.FullName,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                ContactNumber = dto.ContactNumber,
                Address = dto.Address
            };

            await _repository.AddAsync(patient);

            return MapToResponse(patient);
        }

        public async Task<List<PatientResponseDto>> GetAllPatientsAsync()
        {
            var patients = await _repository.GetAllAsync();

            return patients.Select(MapToResponse).ToList();
        }

        public async Task<PatientResponseDto?> GetPatientByIdAsync(int id)
        {
            var patient = await _repository.GetByIdAsync(id);

            if (patient == null)
                return null;

            return MapToResponse(patient);
        }

        private static PatientResponseDto MapToResponse(Patient patient)
        {
            return new PatientResponseDto
            {
                PatientId = patient.PatientId,
                NationalHealthcareId = patient.NationalHealthcareId,
                FullName = patient.FullName,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                ContactNumber = patient.ContactNumber,
                Address = patient.Address,
                CreatedAt = patient.CreatedAt
            };
        }
    }
}