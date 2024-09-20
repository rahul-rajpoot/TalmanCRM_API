using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpTimesheet
    {
        [NotMapped]
        public string? StaffnameAvtar { get; set; }
        [NotMapped]
        public string? StaffName { get; set; }
        [NotMapped]

        public string? StartTime { get; set; }
        [NotMapped]
        public string? EndTime { get; set; }
        [NotMapped]
        public string? ClientNameAvtar { get; set; }
        [NotMapped]
        public string? ClientName { get; set; }
        [NotMapped]
        public string? ClientNo { get; set; }
        [NotMapped]
        public bool TsLinkedSR { get; set; }
        [NotMapped]
        public int StagingId { get; set; }
        [NotMapped]
        public int? StagingStatus { get; set; }
        [NotMapped]
        public int IsShow { get; set; }
        [NotMapped]
        public List<SpAttachment>? timeShetAttachmentList { get; set; }
        [NotMapped]
        public int? count { get; set; }
        [NotMapped]
        public DateTime? nextActionDate { get; set; }
        
    }

    public class timeSheetHourForDashboard
    {
        [NotMapped]
        public string? Hour { get; set; }

        [NotMapped]
        public int? IsWorkingHours { get; set; }        

        [NotMapped]
        public string SRModType { get; set; }

        [NotMapped]
        public List<timeSheetMinuteForDashboard>? minuteList { get; set; }
    }

    public class timeSheetMinuteForDashboard
    {
        [NotMapped]
        public string? Minute { get; set; }

        [NotMapped]
        public List<SpTimesheet>? TimeSheetList { get; set; }
    }
}
