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
    public class StateListHelper : ListHelper
    {
        public int Id { get; set; }
        public string? Suburb { get; set; }
        public string? Postcode { get; set; }
        public string? State1 { get; set; }
        public string? Country { get; set; }
        public string? LocCode { get; set; }
        public string? Depot { get; set; }
    }
}
