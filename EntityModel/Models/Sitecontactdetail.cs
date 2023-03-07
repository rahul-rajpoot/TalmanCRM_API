using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Sitecontactdetail
    {
        public int Recno { get; set; }
        public string SiteId { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int Status { get; set; }
        public string AddressLine1 { get; set; } = null!;
        public string AddressLine2 { get; set; } = null!;
        public string City { get; set; } = null!;
        public string State { get; set; } = null!;
        public string Postcode { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string MobilePhone { get; set; } = null!;
        public string Note { get; set; } = null!;
        public string Position { get; set; } = null!;
        public LocalDateTime WithBuisnessSince { get; set; }
        public string Gender { get; set; } = null!;
        public bool Isprimarycontact { get; set; }
        public string? Location { get; set; }
        public int? Type { get; set; }
    }
}
