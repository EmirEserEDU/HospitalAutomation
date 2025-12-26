using System;
using System.Collections.Generic;

namespace Entities.Data;

public partial class User
{
    public int Id { get; set; }

    public string UserCode { get; set; } = null!;

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Password { get; set; }

    public string? Role { get; set; }

    public string? HomePhone { get; set; }

    public string? MobilePhone { get; set; }

    public string? Address { get; set; }

    public string? Title { get; set; }

    public DateTime? HireDate { get; set; }

    public decimal? Salary { get; set; }

    public string? BirthPlace { get; set; }

    public string? MotherName { get; set; }

    public string? FatherName { get; set; }

    public string? Gender { get; set; }

    public string? BloodType { get; set; }

    public string? MaritalStatus { get; set; }

    public DateTime? BirthDate { get; set; }

    public string? NationalId { get; set; }

    public string? Username { get; set; }

    public virtual ICollection<Referral> Referrals { get; set; } = new List<Referral>();
}
