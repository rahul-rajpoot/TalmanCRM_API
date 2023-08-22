using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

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
    }
}
