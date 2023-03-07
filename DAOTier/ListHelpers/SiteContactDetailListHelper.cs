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
    public class SiteContactDetailListHelper : ListHelper
    {
        public int Recno { get; set; }
        public string SiteId { get; set; } 
        public string Title { get; set; } 
        public string FirstName { get; set; } 
        public string LastName { get; set; } 
        public int Status { get; set; }
        public string AddressLine1 { get; set; } 
        public string AddressLine2 { get; set; } 
        public string City { get; set; } 
        public string State { get; set; } 
        public string Postcode { get; set; } 
        public string Country { get; set; } 
        public string Email { get; set; } 
        public string Phone { get; set; } 
        public string? QuickSearch { get; set; }
    }
}
