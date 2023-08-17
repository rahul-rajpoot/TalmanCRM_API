using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Sitechangelog
    {
        public int Recno { get; set; }
        public string SiteId { get; set; } = null!;
        public string ChangeType { get; set; } = null!;
        public string ChangeFor { get; set; } = null!;
        public LocalDateTime ActionDate { get; set; }
        public string Activityperformedby { get; set; } = null!;
        public string PreviousValue { get; set; } = null!;
        public string NewValue { get; set; } = null!;
    }
}
