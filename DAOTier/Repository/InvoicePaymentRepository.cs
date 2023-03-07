using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace DAOTier.Repository
{
    public class InvoicePaymentRepository
    {
        private localdbContext _ctx;

        public InvoicePaymentRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public InvoicePaymentListEnvelope GetListEnvelope(InvoicePaymentListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<InvoicePayment> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new InvoicePaymentListEnvelope(totalRecordCount, list);
        }
        public IQueryable<InvoicePayment> GetQueryCriterion(InvoicePaymentListHelper listHelper)
        {
            IQueryable<InvoicePayment> query = this._ctx.InvoicePayments;
            var predicate = PredicateBuilder.True<InvoicePayment>();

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
        public InvoicePayment Get(int recNo)
        {
            return this._ctx.InvoicePayments.FirstOrDefault(x => x.Recno == recNo);
        }
        public void Create(InvoicePayment invoicePayment)

        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.InvoicePayments.Add(invoicePayment);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Invoice Payment. Error: {0}", ex.Message));
                }
            }
        }

        public void Update(InvoicePayment invoicePayment)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.InvoicePayments.Update(invoicePayment);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Invoice Payment. Error: {0}", ex.Message));
                }
            }
        }
    }
}
