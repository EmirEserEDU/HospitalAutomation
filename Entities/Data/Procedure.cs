using System;
using System.Collections.Generic;

namespace Entities.Data;

public partial class Procedure
{
    public int Id { get; set; }

    public string? ProcedureName { get; set; }

    public decimal? UnitPrice { get; set; }

    public virtual ICollection<Referral> Referrals { get; set; } = new List<Referral>();
}
