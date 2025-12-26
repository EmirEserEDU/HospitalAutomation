using System;
using System.Collections.Generic;

namespace Entities.Data;

public partial class Referral
{
    public int Id { get; set; }

    public DateTime? ReferralDate { get; set; }

    public int PatientId { get; set; }

    public int? PolyclinicId { get; set; }

    public int? UserId { get; set; }

    public int? ProcedureId { get; set; }

    public string? Hour { get; set; }

    public int? Quantity { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalAmount { get; set; }

    public int? QueueNumber { get; set; }

    public bool? IsDischarged { get; set; }

    public virtual ICollection<Discharge> Discharges { get; set; } = new List<Discharge>();

    public virtual Patient Patient { get; set; } = null!;

    public virtual Polyclinic? Polyclinic { get; set; }

    public virtual Procedure? Procedure { get; set; }

    public virtual User? User { get; set; }
}
