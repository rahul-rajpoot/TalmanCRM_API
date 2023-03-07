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
    public class SettingListHelper : ListHelper
    {
        public string NextSiteId { get; set; }
        public string NextInvoicenumber { get; set; }
        public string? InvoicenumberPrefix { get; set; }
        public string? QuickSearch { get; set; }
    }
}
