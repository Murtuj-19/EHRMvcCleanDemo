

 using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EHRMvcCleanDemo.Data;
using EHRMvcCleanDemo.Models;

namespace EHRMvcCleanDemo.Controllers
{
    // Handles appointment creation
    public class AppointmentController : Controller
    {
        private readonly EHRDbContext _context;

        public AppointmentController(EHRDbContext context)
        {
            _context = context;
        }

        // GET: Appointment/Create
        public IActionResult Create()
        {
            ViewBag.Doctors = new SelectList(_context.Doctors, "DoctorId", "FullName");
            ViewBag.Patients = new SelectList(_context.Patients, "PatientId", "FullName");
            return View();
        }

        // POST: Appointment/Create
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            // Business rule: no past appointments
            if (appointment.AppointmentDate < DateTime.Now)
            {
                ModelState.AddModelError(
                "AppointmentDate",
                "Appointment date cannot be in the past."
                );
            }

            // If validation fails, reload dropdowns & return view
            if (!ModelState.IsValid)
            {
                ViewBag.Doctors = new SelectList(_context.Doctors, "DoctorId", "FullName");
                ViewBag.Patients = new SelectList(_context.Patients, "PatientId", "FullName");
                return View(appointment);
            }

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            // Enhanced audit logging
            _context.AuditLogs.Add(new AuditLog
            {
                UserId = "DemoUser",
                Action = "Create",
                TableName = "Appointments",
                RecordId = appointment.AppointmentId,
                PatientId = appointment.PatientId,
                AccessDate = DateTime.UtcNow,
                Details = $"Created appointment | DoctorId: {appointment.DoctorId} | Date: {appointment.AppointmentDate}"
            });

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Doctor");
        }

    }
}
