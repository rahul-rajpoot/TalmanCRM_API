using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpClient
    {
        [NotMapped]
        public string clientNameWithNo
        {
            get { return string.Format("{0} ({1})", this.CuName, this.CuNo); }
        }
        [NotMapped]
        public string system { get; set; }

        [NotMapped]
        public bool? obslute { get; set; }

        [NotMapped]
        public bool? Selected { get; set; }
        [NotMapped]
        public bool? ChackboxReadonly { get; set; }
        [NotMapped]
        public DateTime? createcuUpdate { get; set; }
        [NotMapped]
        public DateTime? createcuCrdate { get; set; }
        [NotMapped]
        public DateTime? createcuBckupdt { get; set; }
        [NotMapped]
        public DateTime? createcuFmsdate { get; set; }
        [NotMapped]
        public DateTime? createcuRptdate { get; set; }
        [NotMapped]
        public DateTime? createcuLupdate { get; set; }
        [NotMapped]
        public DateTime? createcuSftdate { get; set; }
        [NotMapped]
        public DateTime? createcuCnfrmdt { get; set; }
        [NotMapped]
        public DateTime? createcuChgdate { get; set; }
        [NotMapped]
        public bool? ChackboxAll { get; set; }

        [NotMapped]
        public List<SpClientSystem> systemList { get; set; }
        
        [NotMapped]
        public string? MajorReleaseRelno { get; set; }
        [NotMapped]
        public string? validSla { get; set; }


    }
}