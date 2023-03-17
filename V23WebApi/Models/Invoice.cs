using System;
using System.Collections.Generic;

namespace MediflexWebApi.Models
{
    public partial class Invoice
    {
        public string Invoicenumber { get; set; } = null!;
        public DateTime Issuedate { get; set; }
        public DateTime Invoicedate { get; set; }
        public DateTime Duedate { get; set; }
        public string SiteId { get; set; } = null!;
        public int Status { get; set; }
        public string Currency { get; set; } = null!;
        public decimal Invoicetotalexgst { get; set; }
        public decimal Invoicegst { get; set; }
        public decimal Invoicetotalinclgst { get; set; }
        public decimal Paidamount { get; set; }
        public decimal Totalcreditamount { get; set; }
        public decimal Outstandingamount { get; set; }
        public string? BillBuildingname { get; set; }
        public string? BillStreetname { get; set; }
        public string? BillCity { get; set; }
        public string? BillState { get; set; }
        public string? BillPostcode { get; set; }
        public string? BillCountry { get; set; }
        public string BillEmail { get; set; } = null!;
        public string? BillPhone { get; set; }
        public string? BillFax { get; set; }
        public int? Thsimportflag { get; set; }
        public string? Thsimportmessage { get; set; }
        public DateTime? Thsimportdate { get; set; }
    }
}
