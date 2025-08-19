// Models/Feedback.cs
using System;

public class Feedback
{
    public int FeedbackID { get; set; }
    public int PatientID { get; set; }
    public int DoctorID { get; set; }
    public int AppointmentID { get; set; }
    public int Rating { get; set; }
    public string Comments { get; set; }
    public DateTime CreatedDate { get; set; }

    // Navigation properties
    public Patient Patient { get; set; }
    public Doctor Doctor { get; set; }
    public Appointment Appointment { get; set; }
}