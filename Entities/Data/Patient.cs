using System;
using System.Collections.Generic;

namespace Entities.Data;

public partial class Patient
{
    public int Id { get; set; }

    public string PatientId { get; set; } = null!;

    public string? NationalId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? BirthPlace { get; set; }

    public DateTime? BirthDate { get; set; }

    public string? FatherName { get; set; }

    public string? MotherName { get; set; }

    public string? Gender { get; set; }

    public string? BloodType { get; set; }

    public string? MaritalStatus { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public string? SocialSecurityNumber { get; set; }

    public string? InsuranceAgency { get; set; }

    public string? EmergencyContactPhone { get; set; }

    public string? EmergencyContactSsn { get; set; }

    public string? EmergencyContactName { get; set; }

    public virtual ICollection<Referral> Referrals { get; set; } = new List<Referral>();
}
