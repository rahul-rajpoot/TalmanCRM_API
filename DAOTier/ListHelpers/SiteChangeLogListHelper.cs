using DAOTeir.ListHelpers;
using NodaTime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListHelpers
{
    public class SiteChangeLogListHelper : ListHelper
    {
        public int Recno { get; set; }
        public string SiteId { get; set; }
        public string ChangeType { get; set; }
        public string ChangeFor { get; set; }
        public LocalDateTime ActionDate { get; set; }
        public long Activityperformedby { get; set; }
        public string PreviousValue { get; set; }
        public string NewValue { get; set; }
        public string? QuickSearch { get; set; }
    }
}
