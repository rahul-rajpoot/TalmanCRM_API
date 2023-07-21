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
    public class InvoiceListHelper : ListHelper
    {
        public string Invoicenumber { get; set; }
        public LocalDateTime Issuedate { get; set; }
        public LocalDateTime? Invoicedate { get; set; }
        public LocalDateTime? Duedate { get; set; }
        public string SiteId { get; set; }
        public int? Status { get; set; }
        public string Currency { get; set; }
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
        public string BillEmail { get; set; }
        public string? BillPhone { get; set; }
        public string? BillFax { get; set; }
        public int? Thsimportflag { get; set; }
        public string? Thsimportmessage { get; set; }
        public LocalDateTime? Thsimportdate { get; set; }
        public string? PurchageOrderNo { get; set; }
        public string? QuickSearch { get; set; }
    }
}
