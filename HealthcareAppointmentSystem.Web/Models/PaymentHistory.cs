// Models/PaymentHistory.cs
using System;
using System.ComponentModel.DataAnnotations;

public class PaymentHistory
{
    [Key]
    public int PaymentID { get; set; }
    public int AppointmentID { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; }
    public string PaymentStatus { get; set; }
    public string TransactionID { get; set; }
    public DateTime PaymentDate { get; set; }

    // Navigation property
    public Appointment Appointment { get; set; }
}