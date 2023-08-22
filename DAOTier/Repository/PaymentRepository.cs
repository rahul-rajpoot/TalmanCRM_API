using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;

namespace DAOTier.Repository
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
            List<InvoicePayment> invoicePaymentlist = this._ctx.InvoicePayments.ToList();
            List<Site> sitelists = this._ctx.Sites.ToList();
            foreach (var item in list)
            {
               if (item != null)
               {
                   Site site = sitelists.Where(x => x.SiteId == item.SiteId).FirstOrDefault();
                    if (site != null) {
                        item.companyWithSiteId = site.companyWithSiteId;
                        item.CreditTo = site.CreditTo;
                        item.LeftTo = site.LeftTo;
                    }
                    List<InvoicePayment> invoicePayments = invoicePaymentlist.Where(x=> x.PaymentRecno==item.Recno).ToList();
                    item.invoicePaymentList = invoicePayments;
               }
            }           
            return new PaymentListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Payment> GetQueryCriterion(PaymentListHelper listHelper)
        {
            IQueryable<Payment> query = this._ctx.Payments;
            var predicate = PredicateBuilder.True<Payment>();

            if (listHelper.Recno > 0)
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.Recno));
            }
            if (!String.IsNullOrEmpty(listHelper.SiteId))
            {
                predicate = predicate.And(p => p.SiteId.Equals(listHelper.SiteId));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.QuickSearch.ToLower()) || p.SiteId.Equals(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Payment Get(int recNo)
        {
            return this._ctx.Payments.FirstOrDefault(x => x.Recno == recNo);
        }
        public void Create(Payment payment)
        {
            this._ctx.Payments.Add(payment);
            this._ctx.SaveChanges();
        }

        public void Update(Payment payment)
        {
            this._ctx.Payments.Update(payment);
            this._ctx.SaveChanges();
        }
        public void DeletePayment(int recno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this.setCreditOnPaymentDelete(recno);
                    string query = string.Format("UPDATE payment SET status={1} WHERE recno={0}", recno, 1);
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
            Payment? payment = this._ctx.Payments.Where(x => x.Recno == recno).FirstOrDefault();
            Site? site = this._ctx.Sites.Where(x => x.SiteId == payment.SiteId).FirstOrDefault();
            List<Invoice> invoicelist = this._ctx.Invoices.ToList();
            List<InvoicePayment> invoicePaymentList = this._ctx.InvoicePayments.Where(x => x.PaymentRecno==recno).ToList();
            decimal? totalCredit = 0;
            totalCredit = payment.Total;
            if (site.CreditTo != null)
            {
                totalCredit = site.CreditTo + payment.Total;
            }
           
            if (payment != null)
            {
            string querys = String.Format("UPDATE site SET credit_to={1} WHERE site_id='{0}'", payment.SiteId, totalCredit);
            this._ctx.Database.ExecuteSqlRaw(querys);
            this._ctx.SaveChanges();
            }
            if (invoicePaymentList != null)
            {
                foreach (var item in invoicePaymentList)
                {
                    int setStatus = 0;
                    decimal? totalOutstandig = 0;
                    decimal? totalPayment = 0;
                    Invoice? invoice = invoicelist.Where(x => x.Invoicenumber == item.Invoicenumber).FirstOrDefault();
                    if (item.PaymentAmount != null && item.PaymentAmount >= 0)
                    {
                        setStatus = 0;
                    }
                    else
                    {
                        setStatus = invoice.Status;
                    }
                    totalOutstandig = invoice.Outstandamount + item.PaymentAmount;
                    totalPayment = invoice.Paidamount - item.PaymentAmount;
                    string querys = String.Format("UPDATE invoice SET paidamount={1},status={2}, outstandingamount={3} WHERE invoicenumber='{0}'", item.Invoicenumber, totalPayment, setStatus, totalOutstandig);
                    this._ctx.Database.ExecuteSqlRaw(querys);
                    this._ctx.SaveChanges();

                }
            }
        }
    }
}
