using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpClientRelease
    {        
        [NotMapped]
        public string clientReleaseCuNo { get; set; }
        [NotMapped]
        public string clientReleaseCuName { get; set; }
        [NotMapped]
        public string release { get; set; }
        [NotMapped]
        public string staff { get; set; }
        [NotMapped]
        public string date { get; set; }

    }
}