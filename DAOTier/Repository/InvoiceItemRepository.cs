using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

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
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                   this._ctx.Invoiceitems.Add(invoiceitem);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Invoice Item. Error: {0}", ex.Message));
                }
            }
        }

        public void Update(Invoiceitem invoiceitem)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.Invoiceitems.Update(invoiceitem);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing  Invoice Item. Error: {0}", ex.Message));
                }
            }
        }
    }
}
