using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpModSrLink
    { 
        [NotMapped]
        public string? program { get; set; }
        [NotMapped]
        public string? assign { get; set; }

        [NotMapped]
        public string? ModName { get; set; }
        [NotMapped]
        public string? ClientName { get; set; }

        [NotMapped]
        public string? SrDesc { get; set; }
        [NotMapped]
        public int? SrRecno { get; set; }
        [NotMapped]
        public int? MoRecno { get; set; }
    }
}
