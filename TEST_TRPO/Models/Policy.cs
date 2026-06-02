using System;
using System.Collections.Generic;

namespace TEST_TRPO.Models;

public partial class Policy
{
    public int PolicyId { get; set; }

    public string PolicyNumber { get; set; } = null!;

    public DateOnly? ConclusionDate { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public decimal InsuranceSum { get; set; }

    public int PolicyTypeId { get; set; }

    public int UserId { get; set; }

    public int ClientId { get; set; }

    public virtual Client? Client { get; set; }

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<InsuranceEvent> InsuranceEvents { get; set; } = new List<InsuranceEvent>();

    public virtual PolicyType? PolicyType { get; set; } = null!;

    public virtual User? User { get; set; }
}
