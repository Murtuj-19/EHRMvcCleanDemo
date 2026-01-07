using EHRMvcCleanDemo.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EHRMvcCleanDemo.Controllers
{
    public class DoctorOverview : Controller
    {
        private readonly EHRDbContext _context;
        public DoctorOverview(EHRDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var today = DateTime.Now;

            var doctors = await _context.Doctors
                .Where(d => (bool)d.IsActive)
                .Select(d => new
                {
                    DoctorName = d.FirstName + " " + d.LastName,
                    d.Specialty,

                   
                    TotalAppointments = d.Appointments.Count(),

                    
                    NextAppointmentDate = d.Appointments
                        .Where(a => a.AppointmentDate >= today)
                        .OrderBy(a => a.AppointmentDate)
                        .Select(a => (DateTime?)a.AppointmentDate)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return View(doctors);
        }
    }

}

