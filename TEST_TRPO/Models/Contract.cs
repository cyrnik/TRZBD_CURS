using System;
using System.Collections.Generic;

namespace TEST_TRPO.Models;

public partial class Contract
{
    public int ContractId { get; set; }

    public string ContractNumber { get; set; } = null!;

    public DateOnly? SigningDate { get; set; }

    public int PolicyId { get; set; }

    public int TemplateId { get; set; }

    public virtual ICollection<FinancialTransaction> FinancialTransactions { get; set; } = new List<FinancialTransaction>();

    public virtual Policy Policy { get; set; } = null!;

    public virtual Template Template { get; set; } = null!;
}
