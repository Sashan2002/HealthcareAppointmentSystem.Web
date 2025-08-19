// Controllers/PatientController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

public class PatientController : Controller
{
    private readonly ApplicationDbContext _context;

    public PatientController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Dashboard()
    {
        var userID = int.Parse(HttpContext.Session.GetString("UserID"));
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserID == userID);

        var upcomingAppointments = await _context.Appointments
            .Include(a => a.Doctor)
            .ThenInclude(d => d.User)
            .Include(a => a.Doctor.Specialty)
            .Where(a => a.PatientID == patient.PatientID && a.AppointmentDate >= DateTime.Today)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.AppointmentTime)
            .ToListAsync();

        return View(upcomingAppointments);
    }

    public async Task<IActionResult> SearchDoctors(string specialty = "", string location = "")
    {
        var query = _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Specialty)
            .Where(d => d.IsAvailable);

        if (!string.IsNullOrEmpty(specialty))
            query = query.Where(d => d.Specialty.SpecialtyName.Contains(specialty));

        if (!string.IsNullOrEmpty(location))
            query = query.Where(d => d.Location.Contains(location));

        var doctors = await query.ToListAsync();
        ViewBag.Specialties = await _context.Specialties.ToListAsync();

        return View(doctors);
    }

    [HttpGet]
    public async Task<IActionResult> BookAppointment(int doctorId)
    {
        var doctor = await _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Specialty)
            .FirstOrDefaultAsync(d => d.DoctorID == doctorId);

        return View(doctor);
    }

    [HttpPost]
    public async Task<IActionResult> BookAppointment(int doctorId, DateTime appointmentDate, TimeSpan appointmentTime, string reason)
    {
        var userID = int.Parse(HttpContext.Session.GetString("UserID"));
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserID == userID);

        var appointment = new Appointment
        {
            PatientID = patient.PatientID,
            DoctorID = doctorId,
            AppointmentDate = appointmentDate,
            AppointmentTime = appointmentTime,
            Reason = reason,
            Status = "Scheduled",
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        return RedirectToAction("Dashboard");
    }

    // Additional methods for PatientController.cs
    public async Task<IActionResult> AppointmentHistory()
    {
        var userID = int.Parse(HttpContext.Session.GetString("UserID"));
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserID == userID);

        var appointments = await _context.Appointments
            .Include(a => a.Doctor)
            .ThenInclude(d => d.User)
            .Include(a => a.Doctor.Specialty)
            .Where(a => a.PatientID == patient.PatientID)
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.AppointmentTime)
            .ToListAsync();

        return View(appointments);
    }

    [HttpPost]
    public async Task<IActionResult> CancelAppointment(int appointmentId)
    {
        var appointment = await _context.Appointments.FindAsync(appointmentId);
        if (appointment != null && appointment.Status != "Completed")
        {
            appointment.Status = "Cancelled";
            appointment.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("AppointmentHistory");
    }

    public async Task<IActionResult> UpdateProfile()
    {
        var userID = int.Parse(HttpContext.Session.GetString("UserID"));
        var patient = await _context.Patients
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserID == userID);

        return View(patient);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProfile(Patient patient, User user)
    {
        var userID = int.Parse(HttpContext.Session.GetString("UserID"));
        var existingPatient = await _context.Patients
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserID == userID);

        if (existingPatient != null)
        {
            // Update user information
            existingPatient.User.FirstName = user.FirstName;
            existingPatient.User.LastName = user.LastName;
            existingPatient.User.Phone = user.Phone;
            existingPatient.User.Address = user.Address;

            // Update patient information
            existingPatient.DateOfBirth = patient.DateOfBirth;
            existingPatient.Gender = patient.Gender;
            existingPatient.EmergencyContact = patient.EmergencyContact;
            existingPatient.MedicalHistory = patient.MedicalHistory;

            await _context.SaveChangesAsync();

            // Update session
            HttpContext.Session.SetString("FullName", $"{user.FirstName} {user.LastName}");

            TempData["Success"] = "Profile updated successfully!";
        }

        return RedirectToAction("Dashboard");
    }
}