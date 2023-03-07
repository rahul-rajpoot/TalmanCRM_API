using System;
using System.Collections.Generic;
using System.Collections;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Supportissueactivity
    {
        public int Recno { get; set; }
        public long Supportissuerecno { get; set; }
        public int Totalsupporttime { get; set; }
        public int Billablesupporttime { get; set; }
        public LocalDateTime Activitydate { get; set; }
        public string Description { get; set; } = null!;
        public long Activityperformedby { get; set; }
        public int Activityperformertype { get; set; }
        public BitArray Isbilled { get; set; } = null!;
        public string? Billinginvoicenumber { get; set; }
    }
}
