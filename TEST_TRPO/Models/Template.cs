using System;
using System.Collections.Generic;

namespace TEST_TRPO.Models;

public partial class Template
{
    public int TemplateId { get; set; }

    public string TemplateName { get; set; } = null!;

    public string? Version { get; set; }

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}
