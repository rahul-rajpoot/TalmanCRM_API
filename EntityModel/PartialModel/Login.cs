using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Login
    {
        [NotMapped]
        public int role { get; set; }
        public string? StatusDesc(int status)
        {
            if (status == 0) return "Inactive";
            if (status == 1) return "Active";
            if (status == 2) return "Suspended";
            if (status == 3) return "Gone";
            return null;
        }
    }
}