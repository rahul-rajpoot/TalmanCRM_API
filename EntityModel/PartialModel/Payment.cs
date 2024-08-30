using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Payment
    {
        [NotMapped]
        public string? ClientName { get; set; }        
    }
}