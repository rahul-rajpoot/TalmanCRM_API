using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpMajorRelease
    {
        [NotMapped]
        public DateTime? createMrCrdate { get; set; }
        [NotMapped]
        public string? RsVersno { get; set; }
        [NotMapped]
        public string? MajorReleaseRelno { get; set; }
    }
}