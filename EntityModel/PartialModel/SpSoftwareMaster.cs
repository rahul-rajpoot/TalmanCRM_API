using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpSoftwareMaster
    {
            [NotMapped] 
            public string? ff_include { get; set; }
            [NotMapped]
            public string? applicationGenDesc { get; set; }
            [NotMapped]
            public string? type { get; set; }
            [NotMapped] 
            public string? smCode { get; set; }
            [NotMapped]
            public string? tfOwnsfrn { get; set; }
            [NotMapped]
            public string? tfLcksfrn { get; set; }

            [NotMapped]
            public string? tfModsfrn { get; set; }
            [NotMapped]
            public DateTime? createSmDatefil { get; set; }
            [NotMapped]
            public DateTime? createSmChgdate { get; set; }

            [NotMapped]
            public DateTime? createSmDateul { get; set; }

            [NotMapped]
            public DateTime? createSmCrdate { get; set; }

            [NotMapped]
            public DateTime? createSmDatelck { get; set; }

            [NotMapped]
            public DateTime? createSmFiledt { get; set; }
            [NotMapped]
            public DateTime? createSmUpddate { get; set; }
            [NotMapped]

            public DateTime? createSmDateadd { get; set; }
            [NotMapped]

            public DateTime? createSmDatevup { get; set; }

            [NotMapped]
            public List<SpModification> modificationList { get; set; }

            [NotMapped]
            public int? moMrrecno { get; set; }
        [NotMapped]
        public string SmInNameWithDesc
        {
            get { return string.Format("{0} ({1})", this.SmGendesc, this.SmInname); }
        }

    }
}
