using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;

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
            }
            return new InvoiceListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Invoice> GetQueryCriterion(InvoiceListHelper listHelper)
        {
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

            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Invoicenumber.StartsWith(listHelper.QuickSearch.ToUpper()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Invoicenumber" : listHelper.orderByParam, listHelper.isSortOrderDescending);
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

        public void DeleteSiteInvoice(string invoicenumber)
        {
            string query = string.Format("delete from invoice where invoicenumber='{0}'", invoicenumber);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        public void UpdateInvoiceForPayment(Invoice invoice)
        {
            string query = string.Format("update invoice set paidamount={1}, status = {2} where invoicenumber='{0}'", invoice.Invoicenumber, invoice.Paidamount, invoice.Status);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
    }
}
