using Microsoft.AspNetCore.Mvc;
using ScheduleDoctor.Core.Dtos;
using ScheduleDoctor.Core.Services;

namespace ScheduleDoctor.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly AppointmentManager _appointmentManager;

        public AppointmentController(AppointmentManager appointmentManager)
        {
            _appointmentManager = appointmentManager;
        }

        [HttpPost]
        public async Task<IActionResult> ScheduleAppointment([FromBody] AppointmentScheduleDto appointmentSchedule)
        {
            var appointment = await _appointmentManager.ScheduleAppointmentAsync(appointmentSchedule);
            return Ok(appointment);
        }
    }
}
