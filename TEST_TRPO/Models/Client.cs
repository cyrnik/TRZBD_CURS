using System;
using System.Collections.Generic;

namespace TEST_TRPO.Models;

public partial class Client
{
    public int ClientId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Phone { get; set; }

    public string Pasport { get; set; } = null!;

    public virtual ICollection<Policy> Policies { get; set; } = new List<Policy>();
}
