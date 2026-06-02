using System;
using System.Collections.Generic;

namespace TEST_TRPO.Models;

public partial class PolicyType
{
    public int PolicyTypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public string? Category { get; set; }

    public decimal? BaseRate { get; set; }

    public virtual ICollection<Policy> Policies { get; set; } = new List<Policy>();
}
