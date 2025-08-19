// Controllers/DoctorController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class DoctorController : Controller
{
    private readonly ApplicationDbContext _context;

    public DoctorController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Dashboard()
    {
        var userID = int.Parse(HttpContext.Session.GetString("UserID"));
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserID == userID);

        var todayAppointments = await _context.Appointments
            .Include(a => a.Patient)
            .ThenInclude(p => p.User)
            .Where(a => a.DoctorID == doctor.DoctorID && a.AppointmentDate.Date == DateTime.Today)
            .OrderBy(a => a.AppointmentTime)
            .ToListAsync();

        return View(todayAppointments);
    }

    public async Task<IActionResult> ViewAppointments()
    {
        var userID = int.Parse(HttpContext.Session.GetString("UserID"));
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserID == userID);

        var appointments = await _context.Appointments
            .Include(a => a.Patient)
            .ThenInclude(p => p.User)
            .Where(a => a.DoctorID == doctor.DoctorID)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.AppointmentTime)
            .ToListAsync();

        return View(appointments);
    }

    //[HttpPost]
    //public async Task<IActionResult> UpdateAppointmentStatus(int appointmentId, string status, string notes = "")
    //{
    //    var appointment = await _context.Appointments.FindAsync(appointmentId);
    //    if (appointment != null)
    //    {
    //        appointment.Status = status;
    //        if (!string.IsNullOrEmpty(notes))
    //            appointment.ConsultationNotes = notes;
    //        appointment.UpdatedDate = DateTime.Now;

    //        await _context.SaveChangesAsync();
    //    }

    //    return RedirectToAction("ViewAppointments");

    // Additional methods for DoctorController.cs
    [HttpPost]
    public async Task<IActionResult> UpdateAppointmentStatus(int appointmentId, string status, string notes = "", string prescription = "")
    {
        var appointment = await _context.Appointments.FindAsync(appointmentId);
        if (appointment != null)
        {
            appointment.Status = status;
            if (!string.IsNullOrEmpty(notes))
                appointment.ConsultationNotes = notes;
            if (!string.IsNullOrEmpty(prescription))
                appointment.Prescription = prescription;
            appointment.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        return RedirectToAction("ViewAppointments");
    }

    public async Task<IActionResult> UpdateProfile()
    {
        var userID = int.Parse(HttpContext.Session.GetString("UserID"));
        var doctor = await _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Specialty)
            .FirstOrDefaultAsync(d => d.UserID == userID);

        ViewBag.Specialties = await _context.Specialties.ToListAsync();
        return View(doctor);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProfile(Doctor doctor, User user)
    {
        var userID = int.Parse(HttpContext.Session.GetString("UserID"));
        var existingDoctor = await _context.Doctors
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.UserID == userID);

        if (existingDoctor != null)
        {
            // Update user information
            existingDoctor.User.FirstName = user.FirstName;
            existingDoctor.User.LastName = user.LastName;
            existingDoctor.User.Phone = user.Phone;
            existingDoctor.User.Address = user.Address;

            // Update doctor information
            existingDoctor.ConsultationFee = doctor.ConsultationFee;
            existingDoctor.Qualifications = doctor.Qualifications;
            existingDoctor.Experience = doctor.Experience;
            existingDoctor.Location = doctor.Location;
            existingDoctor.IsAvailable = doctor.IsAvailable;

            await _context.SaveChangesAsync();

            // Update session
            HttpContext.Session.SetString("FullName", $"{user.FirstName} {user.LastName}");

            TempData["Success"] = "Profile updated successfully!";
        }

        return RedirectToAction("Dashboard");
    }
}