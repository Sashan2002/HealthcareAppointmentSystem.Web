// Controllers/HomeController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var specialties = _context.Specialties.ToList();
        return View(specialties);
    }

    public IActionResult Login(string userType)
    {
        ViewBag.UserType = userType;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password, string userType)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username && u.Password == password && u.UserType == userType);

        if (user != null)
        {
            HttpContext.Session.SetString("UserID", user.UserID.ToString());
            HttpContext.Session.SetString("UserType", user.UserType);
            HttpContext.Session.SetString("FullName", $"{user.FirstName} {user.LastName}");

            switch (userType)
            {
                case "Admin":
                    return RedirectToAction("Dashboard", "Admin");
                case "Doctor":
                    return RedirectToAction("Dashboard", "Doctor");
                case "Patient":
                    return RedirectToAction("Dashboard", "Patient");
            }
        }

        ViewBag.Error = "Invalid credentials";
        ViewBag.UserType = userType;
        return View();
    }

    // Additional methods for HomeController.cs
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(User user, Patient patient)
    {
        // Check if username or email already exists
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == user.Username || u.Email == user.Email);

        if (existingUser != null)
        {
            ViewBag.Error = "Username or email already exists";
            return View();
        }

        // Create user account
        user.UserType = "Patient";
        user.CreatedDate = DateTime.Now;
        user.IsActive = true;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Create patient profile
        patient.UserID = user.UserID;
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Registration successful! You can now login.";
        return RedirectToAction("Login", new { userType = "Patient" });
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }

    // Additional methods for AdminController.cs
    public async Task<IActionResult> ManagePatients()
    {
        var patients = await _context.Patients
            .Include(p => p.User)
            .Where(p => p.User.IsActive)
            .ToListAsync();
        return View(patients);
    }

    public async Task<IActionResult> ViewAppointments()
    {
        var appointments = await _context.Appointments
            .Include(a => a.Patient)
            .ThenInclude(p => p.User)
            .Include(a => a.Doctor)
            .ThenInclude(d => d.User)
            .Include(a => a.Doctor.Specialty)
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.AppointmentTime)
            .ToListAsync();

        return View(appointments);
    }

    public async Task<IActionResult> GenerateReports()
    {
        var reportData = new ReportViewModel
        {
            TotalPatients = await _context.Patients.CountAsync(),
            TotalDoctors = await _context.Doctors.CountAsync(),
            TotalAppointments = await _context.Appointments.CountAsync(),
            CompletedAppointments = await _context.Appointments.CountAsync(a => a.Status == "Completed"),
            CancelledAppointments = await _context.Appointments.CountAsync(a => a.Status == "Cancelled"),
            MonthlyAppointments = await _context.Appointments
                .Where(a => a.CreatedDate.Month == DateTime.Now.Month && a.CreatedDate.Year == DateTime.Now.Year)
                .CountAsync()
        };

        return View(reportData);
    }

    [HttpGet]
    public async Task<IActionResult> EditDoctor(int id)
    {
        var doctor = await _context.Doctors
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.DoctorID == id);

        if (doctor == null) return NotFound();

        ViewBag.Specialties = await _context.Specialties.ToListAsync();
        return View(doctor);
    }

    [HttpPost]
    public async Task<IActionResult> EditDoctor(Doctor doctor, User user)
    {
        var existingDoctor = await _context.Doctors
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.DoctorID == doctor.DoctorID);

        if (existingDoctor != null)
        {
            // Update user information
            existingDoctor.User.FirstName = user.FirstName;
            existingDoctor.User.LastName = user.LastName;
            existingDoctor.User.Email = user.Email;
            existingDoctor.User.Phone = user.Phone;
            existingDoctor.User.Address = user.Address;

            // Update doctor information
            existingDoctor.SpecialtyID = doctor.SpecialtyID;
            existingDoctor.ConsultationFee = doctor.ConsultationFee;
            existingDoctor.Qualifications = doctor.Qualifications;
            existingDoctor.Experience = doctor.Experience;
            existingDoctor.Location = doctor.Location;
            existingDoctor.IsAvailable = doctor.IsAvailable;

            await _context.SaveChangesAsync();
        }

        return RedirectToAction("ManageDoctors");
    }
}