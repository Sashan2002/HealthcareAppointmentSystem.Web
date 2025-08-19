// ViewModels/ReportViewModel.cs
using System.Collections.Generic;

public class ReportViewModel
{
    public int TotalPatients { get; set; }
    public int TotalDoctors { get; set; }
    public int TotalAppointments { get; set; }
    public int CompletedAppointments { get; set; }
    public int CancelledAppointments { get; set; }
    public int MonthlyAppointments { get; set; }
    public List<MonthlyStatistic> MonthlyStats { get; set; }
    public List<DoctorStatistic> DoctorStats { get; set; }
}

public class MonthlyStatistic
{
    public string Month { get; set; }
    public int AppointmentCount { get; set; }
    public decimal Revenue { get; set; }
}

public class DoctorStatistic
{
    public string DoctorName { get; set; }
    public string Specialty { get; set; }
    public int AppointmentCount { get; set; }
    public decimal Revenue { get; set; }
}