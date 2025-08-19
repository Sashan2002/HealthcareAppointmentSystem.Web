// Models/Doctor.cs
using System;
public class Doctor
{
    public int DoctorID { get; set; }
    public int UserID { get; set; }
    public int SpecialtyID { get; set; }
    public string LicenseNumber { get; set; }
    public decimal ConsultationFee { get; set; }
    public string Qualifications { get; set; }
    public int Experience { get; set; }
    public string Location { get; set; }
    public bool IsAvailable { get; set; }

    // Navigation properties
    public User User { get; set; }
    public Specialty Specialty { get; set; }
}