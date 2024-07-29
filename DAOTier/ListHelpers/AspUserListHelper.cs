using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace DAOTeir.ListHelpers
{
    public class AspUserListHelper:ListHelper
    {
        public int RecNo { get; set; }

        public int ClientRecNo { get; set; }

        public int ContractRecNo { get; set; }

        public string PersonName { get; set; } = null!;

        public string loginId { get; set; }

        public string Email { get; set; }

        public string Status { get; set; }

        public DateTime DateAdded { get; set; }
        public string AddedBy { get; set; }
        public string InvoiceNumber { get; set; }

        public DateTime DateDeleted { get; set; }

        public string DeletedBy { get; set; }

        public string creditNoteNumber { get; set; }
        public string QuickSearch { get; set; }
    }
}