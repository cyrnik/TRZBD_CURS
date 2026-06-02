using System;
using System.Collections.Generic;

namespace TEST_TRPO.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string? Position { get; set; }

    public string? Email { get; set; }

    public int RoleId { get; set; }

    public virtual ICollection<Policy> Policies { get; set; } = new List<Policy>();

    public virtual Role Role { get; set; } = null!;
}
