using System;
using System.Collections.Generic;

namespace TEST_TRPO.Models;

public partial class InsuranceEvent
{
    public int EventId { get; set; }

    public int PolicyId { get; set; }

    public DateOnly EventDate { get; set; }

    public string? Description { get; set; }

    public virtual Policy Policy { get; set; } = null!;

    public virtual ICollection<FinancialTransaction> Transactions { get; set; } = new List<FinancialTransaction>();
}
