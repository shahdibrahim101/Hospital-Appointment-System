
using HospitalSystem.Data;
using HospitalSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Appointment_System.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly HospitalContext _context;

        public DoctorsController(HospitalContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string searchName,
            string specialization,
            int page = 1)
        {
            int pageSize = 6;

            var doctors = _context.Doctors.AsQueryable();

            // Search by doctor name
            if (!string.IsNullOrEmpty(searchName))
            {
                doctors = doctors.Where(d =>
                    d.Name.Contains(searchName));
            }

            // Filter by specialization
            if (!string.IsNullOrEmpty(specialization))
            {
                doctors = doctors.Where(d =>
                    d.Specialization == specialization);
            }

            // Get all specializations
            ViewBag.Specializations = await _context.Doctors
                .Select(d => d.Specialization)
                .Distinct()
                .ToListAsync();

            // Total doctors count
            int totalDoctors = await doctors.CountAsync();

            // Pagination
            var doctorList = await doctors
                .OrderBy(d => d.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages =
                (int)Math.Ceiling(totalDoctors / (double)pageSize);

            ViewBag.SearchName = searchName;
            ViewBag.SelectedSpecialization = specialization;

            return View(doctorList);
        }
    }
}
