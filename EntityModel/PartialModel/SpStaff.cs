using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpStaff
    {
        [NotMapped]
        public DateTime? createSfStdate { get; set; }

        [NotMapped]
        public DateTime? createSfEndate { get; set; }

        [NotMapped]
        public DateTime? createSfBrthday { get; set; }

        [NotMapped]
        public DateTime? createSfChgdate { get; set; }
        
        [NotMapped]
        public DateTime? createSfCrdate { get; set; }

        public string? StatusDesc(int status)
        {
            if (status == 1) return "Active";
            if (status == 2) return "Suspended";
            if (status == 3) return "Inactive";
            return null;
        }
    }
}
