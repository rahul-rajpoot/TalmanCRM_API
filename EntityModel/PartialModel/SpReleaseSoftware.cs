using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpReleaseSoftware
    {
        [NotMapped]
        public string? MajorReleaseRelno { get; set; }
        [NotMapped]
        public DateTime? MajorReleaseReldate { get; set; }


 

    }
}
