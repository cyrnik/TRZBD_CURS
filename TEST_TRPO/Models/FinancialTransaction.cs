using System;
using System.Collections.Generic;

namespace TEST_TRPO.Models;

public partial class FinancialTransaction
{
    public int TransactionId { get; set; }

    public string TransactionType { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateOnly TransactionDate { get; set; }

    public int ContractId { get; set; }

    public virtual Contract? Contract { get; set; }

    public virtual ICollection<InsuranceEvent> Events { get; set; } = new List<InsuranceEvent>();
}
