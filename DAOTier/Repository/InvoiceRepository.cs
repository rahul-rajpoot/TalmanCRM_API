using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTeir.ListHelpers;
using Microsoft.EntityFrameworkCore;

namespace DAOTeir.Repository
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

            return new InvoiceListEnvelope(totalRecordCount, list);
        }
        private IQueryable<Invoice> GetQueryCriterion(InvoiceListHelper listHelper)
        {
            IQueryable<Invoice> query = this._ctx.Invoices;
            var predicate = PredicateBuilder.True<Invoice>();
            if (!String.IsNullOrEmpty(listHelper.InvoiceNumber))
            {
                predicate = predicate.And(p => p.InvoiceNumber.Equals(listHelper.InvoiceNumber));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.InvoiceNumber.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "InvoiceNumber" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public Invoice Get(string InvoiceNumber)
        {

            Invoice invoice = this._ctx.Invoices.FirstOrDefault(x => x.InvoiceNumber == InvoiceNumber);

            return invoice;
        }
        public Invoice Create(Invoice invoice)
        {
            this._ctx.Invoices.Add(invoice);
            this._ctx.SaveChanges();
            return invoice;
        }
        public void Update(Invoice invoice)
        {
            this._ctx.Invoices.Update(invoice);
            this._ctx.SaveChanges();
        }
        public List<Invoice> GetInvoiceList(InvoiceListHelper listHelper)
        {
            IQueryable<Invoice> query = GetQueryCriterion(listHelper);
            return query.OrderByDescending(x => x.InvoiceNumber).ToList();
        }
        public List<Invoice> GetInvoiceListByMorecno(int Morecno)
        {
            var query = string.Format("select * from invoice where sr_rec_no in (select sr_recno from spSupportRequests where sr_no in(SELECT ms_srno FROM spModSrLink WHERE ms_mono in(SELECT mo_no FROM spModifications WHERE mo_no like '%{0}')));", Morecno);
            List<Invoice> list = this._ctx.Invoices.FromSqlRaw<Invoice>(query).ToList();
            return list;
        }
    }
}
