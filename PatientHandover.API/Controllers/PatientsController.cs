using Microsoft.AspNetCore.Mvc;
using PatientHandover.Domain.Entities;
using PatientHandover.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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

        [HttpPost]
        public async Task<IActionResult> CreatePatient(Patient patient)
        {
            _context.Patients.Add(patient);

            await _context.SaveChangesAsync();

            return Ok(patient);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients = await _context.Patients.ToListAsync();

            return Ok(patients);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
            {
                return NotFound("Patient not found.");
            }

            return Ok(patient);
        }
    }
}