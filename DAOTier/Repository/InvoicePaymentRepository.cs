using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;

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
            foreach (InvoicePayment invoicePayment in list)
            {
                Payment Payment = this._ctx.Payments.Where(x => x.RecNo == invoicePayment.PaymentRecno).FirstOrDefault();
                if (Payment != null)
                {
                    invoicePayment.ViewPaymentmethod = Payment.PaymentMethod;
                }
            }
            return new InvoicePaymentListEnvelope(totalRecordCount, list);
        }
        public IQueryable<InvoicePayment> GetQueryCriterion(InvoicePaymentListHelper listHelper)
        {
            IQueryable<InvoicePayment> query = this._ctx.InvoicePayments;
            var predicate = PredicateBuilder.True<InvoicePayment>();

            if (listHelper.Recno > 0)
            {
                predicate = predicate.And(p => p.RecNo.Equals(listHelper.Recno));
            }
            if (!String.IsNullOrEmpty(listHelper.Invoicenumber))
            {
                predicate = predicate.And(p => p.InvoiceNumber.Equals(listHelper.Invoicenumber));
            }
            if (listHelper.PaymentRecno != 0)
            {
                predicate = predicate.And(p => p.PaymentRecno.Equals(listHelper.PaymentRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.RecNo.Equals(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public InvoicePayment Get(int recNo)
        {
            return this._ctx.InvoicePayments.FirstOrDefault(x => x.RecNo == recNo);
        }
        public void Create(InvoicePayment invoicePayment)
        {
            this._ctx.InvoicePayments.Add(invoicePayment);
            this._ctx.SaveChanges();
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
        public void SaveIvoicePayment(decimal? paymentAmount, string Invoicenumber, decimal? Outstandamount)
        {
            int status = 0;
            Invoice? invoice = this._ctx.Invoices.Where(x => x.InvoiceNumber == Invoicenumber).FirstOrDefault();
            decimal? diffrance = 0;
            decimal? totalPaymentAmount = 0;
            diffrance = invoice.OutstandingAmount - paymentAmount;
            if (invoice != null && invoice.OutstandingAmount == paymentAmount)
            {
                status = 1;
            }
            else
            {
                status = 0;
            }
            if (diffrance >= 0)
            {
                Outstandamount = diffrance;
            }
            else
            {
                Outstandamount = diffrance;
            }
            totalPaymentAmount = invoice.PaidAmount + paymentAmount;
            string query = String.Format("UPDATE invoice SET paid_amount={1},status={2}, outstanding_amount={3} WHERE invoice_number='{0}'", Invoicenumber, totalPaymentAmount, status, diffrance);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
    }
}
