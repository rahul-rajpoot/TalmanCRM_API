using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class OnlineBooking
    {
        [NotMapped]
        public string? fileContent { get; set; }
        [NotMapped]
        public string? isBillingMonthAvial { get; set; }
        [NotMapped]
        public List<OnlineBooking> onlineBookingList { get; set; }
        [NotMapped]
        public LocalDateTime InvoiceDate { get; set; }
    }
}
