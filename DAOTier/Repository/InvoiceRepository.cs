using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System.Text.RegularExpressions;

namespace DAOTier.Repository
{
    public class InvoiceRepository
    {
        private localdbContext _ctx;

        public InvoiceRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public InvoiceListEnvelope GetListEnvelope(InvoiceListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Invoice> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            
            foreach (Invoice invoice in list)
            {
                invoice.Outstandamount = invoice.Invoicetotalinclgst - invoice.Paidamount;

                List<Invoiceitem> invoiceitem = this._ctx.Invoiceitems.Where(x => x.Invoicenumber == invoice.Invoicenumber).ToList();
                    invoice.invoiceItemList= invoiceitem;

                Site site = this._ctx.Sites.Where(x => x.SiteId == invoice.SiteId).FirstOrDefault();
                if(site != null)
                {
                    invoice.namewithsite = site.companyWithSiteId;
                }
            }
            return new InvoiceListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Invoice> GetQueryCriterion(InvoiceListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<Invoice> query = this._ctx.Invoices;
            var predicate = PredicateBuilder.True<Invoice>();

            if (!String.IsNullOrEmpty(listHelper.Invoicenumber))
            {
                predicate = predicate.And(p => p.Invoicenumber.Equals(listHelper.Invoicenumber));
            }
            if (!String.IsNullOrEmpty(listHelper.SiteId))
            {
                predicate = predicate.And(p => p.SiteId.Equals(listHelper.SiteId));
            }
            if (listHelper.Status != null)
            {
                predicate = predicate.And(p => p.Status == listHelper.Status);
            }
            if (listHelper.Invoicedate != null)
            {
                predicate = predicate.And(p => p.Invoicedate >= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.Invoicedate)) && p.Invoicedate <= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.Invoicedate).AddDays(1)));
            }
            if (listHelper.Duedate != null)
            {
                predicate = predicate.And(p => p.Duedate >= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.Duedate)) && p.Invoicedate <= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.Duedate).AddDays(1)));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Invoicenumber.StartsWith(listHelper.QuickSearch.ToUpper()) || p.SiteId.StartsWith(listHelper.QuickSearch.ToUpper()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Invoicedate" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Invoice Get(string invoicenumber)
        {
            return this._ctx.Invoices.FirstOrDefault(x => x.Invoicenumber == invoicenumber);
        }

        public void Create(Invoice invoice)
        {
            this._ctx.Invoices.Add(invoice);
            this._ctx.SaveChanges();
        }

        public void Update(Invoice invoice)
        {
            this._ctx.Invoices.Update(invoice);
            this._ctx.SaveChanges();
        }

        public void DeleteSiteInvoice(string invoicenumber, int status)
        {
            string query = string.Format("UPDATE invoice SET status={1} WHERE invoicenumber='{0}'", invoicenumber, status);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        public void UpdateInvoiceForPayment(Invoice invoice)
        {
            string query = string.Format("update invoice set paidamount={1}, status = {2} where invoicenumber='{0}'", invoice.Invoicenumber, invoice.Paidamount, invoice.Status);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        private void SetAdvancedGridFilters(InvoiceListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;

            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");


            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "").Replace("(", "").Replace(")", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "siteId":
                        listHelper.SiteId = filter.value == "null" ? null : filter.value;
                        break;
                    case "invoiceNumber":
                        listHelper.Invoicenumber = filter.value == "null" ? null : filter.value;
                        break;
                    case "status":
                        if(filter.value == "PAID")
                        {
                            listHelper.Status = 1;
                        }
                        if (filter.value == "UNPAID")
                        {
                            listHelper.Status = 0;
                        }
                        if (filter.value == "DELETED")
                        {
                            listHelper.Status = 2;
                        }
                        break;
                    case "invoiceDate":
                        if(filter.value == "null") {
                            listHelper.Invoicedate = null;
                        }
                        if (filter.value != "null")
                        {
                            DateTime invIncomingDate = DateTime.Parse(filter.value);
                            var invParseDate = invIncomingDate.ToString("yyyy-MM-dd");
                            listHelper.Invoicedate = invParseDate;
                        }
                        break;
                    case "dueDate":
                        if (filter.value == "null")
                        {
                            listHelper.Duedate = null;
                        }
                        if (filter.value != "null")
                        {
                            DateTime dueIncomingDate = DateTime.Parse(filter.value);
                            var dueParseDate = dueIncomingDate.ToString("yyyy-MM-dd");
                            listHelper.Duedate = dueParseDate;
                        }
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
