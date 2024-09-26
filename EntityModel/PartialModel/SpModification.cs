using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpModification
    {
        
        [NotMapped]
        public string? pjno { get; set; }

        [NotMapped]
        public string? app { get; set; }
        [NotMapped]
        public string? program { get; set; }
        [NotMapped]
        public string? assign { get; set; }
        [NotMapped]
        public string? logged { get; set; }
        [NotMapped]
        public string? srNo { get; set; }
        [NotMapped]
        public int? SrRecno { get; set; }
        [NotMapped]
        public string? srStatus { get; set; }
        [NotMapped]
        public string? Client { get; set; }
        [NotMapped]
        public int? ClientRecno { get; set; }
        [NotMapped]
        public string? relNo { get; set; }
        [NotMapped]
        public string? isField { get; set; }
        [NotMapped]
        public DateTime? createmoDatein { get; set; }
        [NotMapped]
        public DateTime? createmoDatecom { get; set; }
        [NotMapped]
        public DateTime? createmoSchdt { get; set; }
        [NotMapped]
        public DateTime? createmoAppdt { get; set; }
        [NotMapped]
        public DateTime? createmoAssdt { get; set; }
        [NotMapped]
        public DateTime? createmoTstdt { get; set; }
        [NotMapped]
        public DateTime? createmoQadt { get; set; }
        [NotMapped]
        public DateTime? createmoCutstdt { get; set; }
        [NotMapped]
        public DateTime? createmoAvadate { get; set; }
        [NotMapped]
        public DateTime? createmoTstokdt { get; set; }
        [NotMapped]
        public DateTime? createmoCrdate { get; set; }
        [NotMapped]
        public DateTime? Inputstartdt { get; set; }
        [NotMapped]
        public DateTime? Inputenddt { get; set; }

        [NotMapped]
        public string? ApprovedBy { get; set; }
        [NotMapped]
        public string? TargetType { get; set; }
        [NotMapped]
        public string? RelNoteName { get; set; }
        [NotMapped]
        public string? InDevelopmentBy { get; set; }
        [NotMapped]
        public string? ScheduleBy { get; set; }
        [NotMapped]
        public string? ValidReadyBy { get; set; }
        [NotMapped]
        public string? TestOkBy { get; set; }
        [NotMapped]
        public string? AssiForQaBy { get; set; }
        [NotMapped]
        public string? InQaStaffBy { get; set; }
        [NotMapped]
        public string? QaDoneBy { get; set; }
        [NotMapped]
        public string? ChangeStatus { get; set; }
        [NotMapped]
        public bool? applyIsAssign { get; set; }
        [NotMapped]
        public string modDescWithNo
        {
            get { return string.Format("{0} ({1})", this.MoGendesc, this.MoNo); }
        }

        [NotMapped]
        public string? DeleverToCust { get; set; }
    }
    //public class EditAndUpdateDataObject
    //{
    //    public IEnumerable<SpMajorRelease> spMajorReleaseList { get; set; }
    //    public List<SpSoftwareMaster> spSoftwareMasterList { get; set; }
    //    public List<SpSupportRequest> spSupportRequestList { get; set; }
    //}
}
