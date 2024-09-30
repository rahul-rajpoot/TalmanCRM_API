using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class AspUser
    {
        [NotMapped]
        public string? AddedByName { get; set; }
        [NotMapped]
        public string? DeletedByName { get; set; }
    }
}
