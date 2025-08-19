// Models/Patient.cs
using System;

public class Patient
{
    public int PatientID { get; set; }
    public int UserID { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; }
    public string EmergencyContact { get; set; }
    public string MedicalHistory { get; set; }

    // Navigation property
    public User User { get; set; }
}