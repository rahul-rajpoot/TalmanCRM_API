using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;
using static iTextSharp.text.pdf.AcroFields;

namespace EntityModel.Models
{
    public partial class SpSupportRequest
    {

        [NotMapped]
        public string? teliphone { get; set; }
        [NotMapped]
        public string? abbreviated { get; set; }
        [NotMapped]
        public string? clientCuNo { get; set; }
        [NotMapped]
        public string? loggedBy { get; set; }
        [NotMapped]
        public string? assingTo { get; set; }
        [NotMapped]
        public string? project { get; set; }
        [NotMapped]
        public DateTime? createSrIndate { get; set; }
        [NotMapped]
        public DateTime? createSrReqdate { get; set; }
        [NotMapped]
        public DateTime? createSrOutdate { get; set; }
        [NotMapped]
        public DateTime? createSrDateupd { get; set; }
        [NotMapped]
        public DateTime? createSrInvdate { get; set; }
        [NotMapped]
        public DateTime? createSrUpdate { get; set; }
        [NotMapped]
        public DateTime? createSrChgdate { get; set; }
        [NotMapped]
        public DateTime? createSrDepdate { get; set; }
        [NotMapped]
        public DateTime? createSrCrdate { get; set; }
        [NotMapped]
        public DateTime? createSrEdelvd { get; set; }
        [NotMapped]
        public DateTime? createSrNactd { get; set; }
        [NotMapped]
        public bool SrCreateSR { get; set; }
        [NotMapped]
        public int StagingId { get; set; }
        [NotMapped]
        public int? StagingStatus { get; set; }

        [NotMapped]
        public List<SpModification>? SRModificationLit { get; set; }
        [NotMapped]
        public int?IsShow {  get; set; }
        [NotMapped]
        public string? ScheduleStatus { get; set; }
        public string descWithNo
        {
            get { return string.Format("{0} ({1})", this.SrGendesc, this.SrNo); }
        }
        [NotMapped]
        public int? ctRecno { get; set; }
        [NotMapped]
        public string? category { get; set; }
        [NotMapped]
        public string? ChangeStatus { get; set; }

        [NotMapped]
        public string? clientTelPhone { get; set; }

        [NotMapped]
        public decimal? SlaHrUsed { get; set; }
        [NotMapped]
        public decimal? TotalSlaHr { get; set; }
        [NotMapped]
        public DateTime? FromSlaDate { get; set; }
        [NotMapped]
        public DateTime? ToSlaDate { get; set; }

        [NotMapped]
        public string? validSla { get; set; }
    }
}
