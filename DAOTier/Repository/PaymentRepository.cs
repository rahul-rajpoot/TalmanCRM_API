using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace DAOTeir.Repository
{
    public class PaymentRepository
    {
        private localdbContext _ctx;

        public PaymentRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public PaymentListEnvelope GetListEnvelope(PaymentListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Payment> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (Payment payment in list)
            {

                if (payment.ClientRecNo != null)
                {

                    SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == payment.ClientRecNo);

                    if (client != null)
                    {
                        payment.ClientName = client.CuName;
                    }
                }
            }

            return new PaymentListEnvelope(totalRecordCount, list);
        }
        private IQueryable<Payment> GetQueryCriterion(PaymentListHelper listHelper)
        {
            IQueryable<Payment> query = this._ctx.Payments;
            var predicate = PredicateBuilder.True<Payment>();
            if (listHelper.ClientRecNo > 0 && listHelper.ClientRecNo != null)
            {
                predicate = predicate.And(p => p.ClientRecNo.Equals(listHelper.ClientRecNo));
            }
            //if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            //{
            //    predicate = predicate.And(p => p.SfName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.SfDept.ToLower().Contains(listHelper.QuickSearch.ToLower())
            //    || p.SfEmail.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            //}
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public Payment Get(int recNo)
        {
            return this._ctx.Payments.FirstOrDefault(x => x.RecNo == recNo);
        }
        public Payment Create(Payment payment)
        {
            this._ctx.Payments.Add(payment);
            this._ctx.SaveChanges();
            return payment;
        }
        public void Update(Payment payment)
        {
            this._ctx.Payments.Update(payment);
            this._ctx.SaveChanges();
        }
        public PaymentListEnvelope GetDropdownList()
        {
            List<Payment> list = this._ctx.Payments.ToList();
            return new PaymentListEnvelope(list.Count, list);
        }
        public void DeletePayment(int recno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this.setCreditOnPaymentDelete(recno);
                    string query = string.Format("UPDATE payment SET status={1} WHERE rec_no={0}", recno, 1);
                    this._ctx.Database.ExecuteSqlRaw(query);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Delete Payment. Error: {0}", ex.Message));
                }
            }
        }
        public void setCreditOnPaymentDelete(int recno)
        {
            Payment? payment = this._ctx.Payments.Where(x => x.RecNo == recno).FirstOrDefault();
            SpClient? client = this._ctx.SpClients.Where(x => x.CuRecno == payment.ClientRecNo).FirstOrDefault();
            List<Invoice> invoicelist = this._ctx.Invoices.ToList();
            List<InvoicePayment> invoicePaymentList = this._ctx.InvoicePayments.Where(x => x.PaymentRecno == recno).ToList();
            if (invoicePaymentList != null)
            {

                decimal? totalcredit = 0;
                decimal? Clientcridit = 0;
                decimal? totalPayment = 0;
                foreach (var item in invoicePaymentList)
                {
                    int? setStatus = 0;
                    decimal? totalOutstandig = 0;

                    Invoice? invoice = invoicelist.Where(x => x.InvoiceNumber == item.InvoiceNumber).FirstOrDefault();
                    if (item.PaymentAmount != null && item.PaymentAmount >= 0)
                    {
                        setStatus = 0;
                    }
                    else
                    {
                        setStatus = invoice.Status;
                    }
                    totalOutstandig = invoice.OutstandingAmount + item.PaymentAmount;
                    totalPayment = invoice.PaidAmount - item.PaymentAmount;
                    string query = String.Format("UPDATE invoice SET paid_amount={1},status={2}, outstanding_amount={3} WHERE invoice_number='{0}'", item.InvoiceNumber, totalPayment, setStatus, totalOutstandig);
                    this._ctx.Database.ExecuteSqlRaw(query);
                    this._ctx.SaveChanges();

                }

                if (payment.TotalAmtAllocated >= payment.Amount)
                {
                    totalcredit = payment.TotalAmtAllocated - payment.Amount;
                    Clientcridit = client.CreditAmount + totalcredit;
                }
                if (payment.TotalAmtAllocated <= payment.Amount)
                {
                    totalcredit = payment.Amount - payment.TotalAmtAllocated;
                    Clientcridit = (client.CreditAmount == null ? 0 : client.CreditAmount) - totalcredit;
                }
                string querys = String.Format("UPDATE spClients SET credit_amount={1} WHERE cu_recno='{0}'", payment.ClientRecNo, Clientcridit);
                this._ctx.Database.ExecuteSqlRaw(querys);
                this._ctx.SaveChanges();
            }
        }
    }
}
