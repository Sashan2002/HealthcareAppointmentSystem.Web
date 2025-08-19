// Controllers/AdminController.cs
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }
    public IActionResult Dashboard()
    {
        var totalPatients = _context.Patients.Count();
        var totalDoctors = _context.Doctors.Count();
        var totalAppointments = _context.Appointments.Count();

        ViewBag.TotalPatients = totalPatients;
        ViewBag.TotalDoctors = totalDoctors;
        ViewBag.TotalAppointments = totalAppointments;

        return View();
    }
    public async Task<IActionResult> ManageDoctors()
    {
        var doctors = await _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Specialty)
            .ToListAsync();
        return View(doctors);
    }

    [HttpGet]
    public IActionResult AddDoctor()
    {
        ViewBag.Specialties = _context.Specialties.ToList();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddDoctor(User user, Doctor doctor)
    {
        user.UserType = "Doctor";
        user.CreatedDate = DateTime.Now;
        user.IsActive = true;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        doctor.UserID = user.UserID;
        doctor.IsAvailable = true;

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();

        return RedirectToAction("ManageDoctors");
    }
}