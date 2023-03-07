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
    public class SupportIssueActivityListHelper : ListHelper
    {
        public int Recno { get; set; }
        public long Supportissuerecno { get; set; }
        public int Totalsupporttime { get; set; }
        public int Billablesupporttime { get; set; }
        public LocalDateTime Activitydate { get; set; }
        public string Description { get; set; }
        public long Activityperformedby { get; set; }
        public int Activityperformertype { get; set; }
        public BitArray Isbilled { get; set; }
        public string? Billinginvoicenumber { get; set; }
        public string? QuickSearch { get; set; }
    }
}
