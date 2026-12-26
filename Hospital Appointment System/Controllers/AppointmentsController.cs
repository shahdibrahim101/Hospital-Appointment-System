
using HospitalSystem.Data;
using HospitalSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Appointment_System.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly HospitalContext _context;

        public AppointmentsController(HospitalContext context)
        {
            _context = context;
        }

        // Display booking form
        [HttpGet]
        public async Task<IActionResult> Create(int doctorId)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Id == doctorId);

            if (doctor == null)
            {
                return NotFound();
            }

            ViewBag.Doctor = doctor;

            var appointment = new Appointment
            {
                DoctorId = doctorId,
                Date = DateTime.Today
            };

            return View(appointment);
        }

        // Save appointment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("PatientName,Date,Time,DoctorId")]
            Appointment appointment)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Id == appointment.DoctorId);

            if (doctor == null)
            {
                return NotFound();
            }

            ViewBag.Doctor = doctor;

            // Check patient name
            if (string.IsNullOrWhiteSpace(appointment.PatientName))
            {
                ModelState.AddModelError(
                    "PatientName", "Patient name is required.");
            }

            // Check appointment date
            bool validDate =
                ModelState.GetFieldValidationState("Date")
                    != Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid
                && appointment.Date != default;

            if (!validDate)
            {
                ModelState.AddModelError(
                    "Date", "Please select a valid date.");
            }
            else
            {
                if (appointment.Date.Date < DateTime.Today)
                {
                    ModelState.AddModelError(
                        "Date", "You cannot book an appointment in the past.");
                }

                // Available days: Sunday to Thursday
                if (appointment.Date.DayOfWeek == DayOfWeek.Friday ||
                    appointment.Date.DayOfWeek == DayOfWeek.Saturday)
                {
                    ModelState.AddModelError(
                        "Date", "Appointments are available Sunday to Thursday.");
                }
            }

            // Available time: 9:00 AM to 4:30 PM
            bool validTime =
                ModelState.GetFieldValidationState("Time")
                    != Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid
                && appointment.Time >= new TimeSpan(9, 0, 0)
                && appointment.Time <= new TimeSpan(16, 30, 0)
                && appointment.Time.Ticks %
                    TimeSpan.FromMinutes(30).Ticks == 0;

            if (!validTime)
            {
                ModelState.AddModelError(
                    "Time", "Please select a valid time slot.");
            }

            // Prevent double booking
            if (validDate && validTime &&
                appointment.Date.Date >= DateTime.Today)
            {
                bool alreadyBooked = await _context.Appointments
                    .AnyAsync(a =>
                        a.DoctorId == appointment.DoctorId &&
                        a.Date >= appointment.Date.Date &&
                        a.Date < appointment.Date.Date.AddDays(1) &&
                        a.Time == appointment.Time);

                if (alreadyBooked)
                {
                    ModelState.AddModelError(
                        "Time",
                        "This doctor already has an appointment at this time.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(appointment);
            }

            _context.Appointments.Add(appointment);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Display all appointments
        public async Task<IActionResult> Index()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                .OrderBy(a => a.Date)
                .ThenBy(a => a.Time)
                .ToListAsync();

            return View(appointments);
        }
    }
}