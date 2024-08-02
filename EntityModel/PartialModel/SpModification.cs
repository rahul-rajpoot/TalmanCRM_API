using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpModification
    { 
        [NotMapped]
        public string? program { get; set; }
        [NotMapped]
        public string? assign { get; set; }
        [NotMapped]
        public string? logged { get; set; }
        [NotMapped]
        public string? srNo { get; set; }
        [NotMapped]
        public string? srStatus { get; set; }
        [NotMapped]
        public string? client { get; set; }
        [NotMapped]
        public string? relNo { get; set; }
        [NotMapped]
        public string? isField { get; set; }
        
    }
}
