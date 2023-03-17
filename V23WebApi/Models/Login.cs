using System;
using System.Collections.Generic;

namespace MediflexWebApi.Models
{
    public partial class Login
    {
        public int Recno { get; set; }
        public string Loginid { get; set; } = null!;
        public string? Password { get; set; }
        public int Securityrole { get; set; }
        public int Status { get; set; }
        public string Name { get; set; } = null!;
        public string? AuthToken { get; set; }
    }
}
