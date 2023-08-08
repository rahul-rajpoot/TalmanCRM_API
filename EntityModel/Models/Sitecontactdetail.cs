using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Sitecontactdetail
    {
        public int Recno { get; set; }
        public string? SiteId { get; set; }
        public string? Title { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int? Status { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Postcode { get; set; }
        public string? Country { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? MobilePhone { get; set; }
        public string? Note { get; set; }
        public string? Position { get; set; }
        public LocalDateTime? WithBuisnessSince { get; set; }
        public string? Gender { get; set; }
        public bool Isprimarycontact { get; set; }
        public string? Location { get; set; }
        public int? Type { get; set; }
    }
}
