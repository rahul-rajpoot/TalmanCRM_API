using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.Exceptions;

namespace DAOTeir.Repository
{
    public class InvoiceItemRepository
    {
        private localdbContext _ctx;

        public InvoiceItemRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public InvoiceItemListEnvelope GetListEnvelope(InvoiceItemListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<InvoiceItem> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

            return new InvoiceItemListEnvelope(totalRecordCount, list);
        }
        private IQueryable<InvoiceItem> GetQueryCriterion(InvoiceItemListHelper listHelper)
       {
            IQueryable<InvoiceItem> query = this._ctx.InvoiceItems;
            var predicate = PredicateBuilder.True<InvoiceItem>();
            if (!String.IsNullOrEmpty(listHelper.InvoiceNumber))
            {
                predicate = predicate.And(p => p.InvoiceNumber.Equals(listHelper.InvoiceNumber));
            }
            if (listHelper.RecNo > 0)
            {
                predicate = predicate.And(p => p.RecNo.Equals(listHelper.RecNo));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.InvoiceNumber.Contains(listHelper.QuickSearch) || p.ItemCode.Contains(listHelper.QuickSearch)
                || p.ItemDescription.Contains(listHelper.QuickSearch));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public InvoiceItem Create(InvoiceItem invoiceItem)
        {
            this._ctx.InvoiceItems.Add(invoiceItem);
            this._ctx.SaveChanges();
            return invoiceItem;
        }
        public void Update(InvoiceItem invoiceItem)
        {
            this._ctx.InvoiceItems.Update(invoiceItem);
            this._ctx.SaveChanges();
        }
        public List<InvoiceItem> GetListByInvoiceNumber(string invoiceNumber)
        {
            List<InvoiceItem> invoiceItems=this._ctx.InvoiceItems.Where(x=>x.InvoiceNumber.Equals(invoiceNumber)).ToList();
            return invoiceItems;
        }
        public InvoiceItem Get(string invoiceNumber)
        {
            InvoiceItem invoiceItems = this._ctx.InvoiceItems.Where(x => x.InvoiceNumber.Equals(invoiceNumber)).FirstOrDefault();
            return invoiceItems;
        }
    }
}
