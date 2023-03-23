using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;

namespace DAOTier.Repository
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
            List<Invoiceitem> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            /*foreach (Invoiceitem lists in list)
            {
                List<Item> item = this._ctx.Items.Where(x => x.Code.Equals(lists.Itemcode)).ToList();
                foreach (var items in item)
                {
                    lists.ItemName = items.Name;
                }
            }*/
            return new InvoiceItemListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Invoiceitem> GetQueryCriterion(InvoiceItemListHelper listHelper)
        {
            IQueryable<Invoiceitem> query = this._ctx.Invoiceitems;
            var predicate = PredicateBuilder.True<Invoiceitem>();

            if (listHelper.Recno > 0)
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.Recno));
            }
            if (!String.IsNullOrEmpty(listHelper.Invoicenumber))
            {
                predicate = predicate.And(p => p.Invoicenumber.Contains(listHelper.Invoicenumber));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Invoiceitem Get(int recNo)
        {
            return this._ctx.Invoiceitems.FirstOrDefault(x => x.Recno == recNo);
        }

        public void Create(Invoiceitem invoiceitem)
        {
           this._ctx.Invoiceitems.Add(invoiceitem);
           this._ctx.SaveChanges();
        }

        public void Update(Invoiceitem invoiceitem)
        {
            this._ctx.Invoiceitems.Update(invoiceitem);
            this._ctx.SaveChanges();
        }

        public InvoiceItemListEnvelope GetInvoiceItemList()
        {
            throw new NotImplementedException();
        }
    }
}
