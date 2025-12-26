using System;
using System.Collections.Generic;

namespace Entities.Data;

public partial class Polyclinic
{
    public int Id { get; set; }

    public string? PolyclinicName { get; set; }

    public bool? IsActive { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Referral> Referrals { get; set; } = new List<Referral>();
}
