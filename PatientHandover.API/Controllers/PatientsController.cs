
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientHandover.Application.DTOs;
using PatientHandover.Domain.Entities;
using PatientHandover.Infrastructure.Persistence;

namespace PatientHandover.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly PatientHandoverDbContext _context;

        public PatientsController(PatientHandoverDbContext context)
        {
            _context = context;
        }

        // Register Patient
        [HttpPost]
        public async Task<IActionResult> CreatePatient(CreatePatientDto dto)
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

            _context.Patients.Add(patient);

            await _context.SaveChangesAsync();

            var response = new PatientResponseDto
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

            return Ok(response);
        }

        // Get All Patients
        [HttpGet]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients = await _context.Patients.ToListAsync();

            var response = patients.Select(patient => new PatientResponseDto
            {
                PatientId = patient.PatientId,
                NationalHealthcareId = patient.NationalHealthcareId,
                FullName = patient.FullName,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                ContactNumber = patient.ContactNumber,
                Address = patient.Address,
                CreatedAt = patient.CreatedAt
            }).ToList();

            return Ok(response);
        }

        // Get Patient By ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
            {
                return NotFound("Patient not found.");
            }

            var response = new PatientResponseDto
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

            return Ok(response);
        }
    }
}
