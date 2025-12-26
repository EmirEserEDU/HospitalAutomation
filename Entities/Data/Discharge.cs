using System;
using System.Collections.Generic;

namespace Entities.Data;

public partial class Discharge
{
    public int Id { get; set; }

    public int ReferralId { get; set; }

    public DateTime? DischargeDate { get; set; }

    public string? PaymentMethod { get; set; }

    public decimal? TotalAmount { get; set; }

    public virtual Referral Referral { get; set; } = null!;
}
