using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpClientVisit
    {
        [NotMapped]
        public string? staff { get; set; }
        [NotMapped]
        public DateTime? createvsChgdate { get; set; }
        [NotMapped]
        public DateTime? createvsCrdate { get; set; }
        [NotMapped]
        public DateTime? createVsUpdate { get; set; }
      

    }

    
}
