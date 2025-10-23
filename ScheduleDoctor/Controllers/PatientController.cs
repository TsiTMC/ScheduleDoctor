using Microsoft.AspNetCore.Mvc;
using ScheduleDoctor.Core.Dtos;
using ScheduleDoctor.Core.Repos.Abstractions;
using ScheduleDoctor.Domain;

namespace ScheduleDoctor.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IRepo<Patient> _patientRepo;

        public PatientController(IRepo<Patient> patientRepo)
        {
            _patientRepo = patientRepo;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePatient([FromBody] PatientDto patientDto)
        {
            var patient = new Patient
            {
                FirstName = patientDto.FirstName,
                LastName = patientDto.LastName,
                EmailAddress = patientDto.EmailAddress
            };

            await _patientRepo.AddAsync(patient);
            return Ok(patient);
        }
    }
}
