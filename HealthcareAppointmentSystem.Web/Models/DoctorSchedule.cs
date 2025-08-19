// Models/DoctorSchedule.cs
using System;
using System.ComponentModel.DataAnnotations;

public class DoctorSchedule
{
    [Key]
    public int ScheduleID { get; set; }
    public int DoctorID { get; set; }
    public int DayOfWeek { get; set; } // 0=Sunday, 6=Saturday
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsActive { get; set; }

    // Navigation property
    public Doctor Doctor { get; set; }
}