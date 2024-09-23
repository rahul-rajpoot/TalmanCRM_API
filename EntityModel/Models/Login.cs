using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Login
{
    public long RecNo { get; set; }

    public string LoginId { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int Status { get; set; }

    public string Name { get; set; } = null!;

    public string AuthToken { get; set; } = null!;

    public string? UserType { get; set; }

    public byte[]? UserImage { get; set; }
}
