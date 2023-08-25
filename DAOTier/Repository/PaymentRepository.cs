using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;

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
                        
                    }                 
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
                predicate = predicate.And(p => p.SiteId.ToLower().StartsWith(listHelper.QuickSearch.ToLower()));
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
                    this.ChangeSiteDate(recno);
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
                    totalOutstandig = invoice.Outstandingamount + item.PaymentAmount;
                    totalPayment = invoice.Paidamount - item.PaymentAmount;
                    string querys = String.Format("UPDATE invoice SET paidamount={1},status={2}, outstandingamount={3} WHERE invoicenumber='{0}'", item.Invoicenumber, totalPayment, setStatus, totalOutstandig);
                    this._ctx.Database.ExecuteSqlRaw(querys);
                    this._ctx.SaveChanges();

                }
            }
        }
        public void ChangeSiteDate(int recNo)
        {
            Payment? payment = this._ctx.Payments.Where(x => x.Recno == recNo).FirstOrDefault();
            Site site = this._ctx.Sites.Where(x => x.SiteId == payment.SiteId).FirstOrDefault();
            List<InvoicePayment> invoicePaymentsList = this._ctx.InvoicePayments.Where(x => x.PaymentRecno == payment.Recno).ToList();
            foreach (var item in invoicePaymentsList)
            {
                if (item != null && item.OutstandigAmount ==0)
                {
                    List<Invoiceitem> invoiceitemlist = this._ctx.Invoiceitems.Where(x => x.Invoicenumber == item.Invoicenumber).ToList();
                    foreach (var items in invoiceitemlist)
                    {
                        if (items.Itemcode == "70")
                        {
                            List<Sitechangelog> clinicalssitechangelogs = this._ctx.Sitechangelogs.Where(x => x.SiteId == payment.SiteId && x.ChangeType == "Grant Temp Extension" && x.ChangeFor == "Clinical").ToList();
                           var value = clinicalssitechangelogs.LastOrDefault();
                            DateTime inputDueDate = (Convert.ToDateTime(site.ClinicalSubscriptionExpiry.ToString()));
                            if (value != null)
                            {
                                decimal extandDays = int.Parse(value.PreviousValue);
                                inputDueDate = inputDueDate.AddDays(+(double)(extandDays));                          
                            }
                            site.ClinicalSubscriptionExpiry = LocalDateTime.FromDateTime(inputDueDate.AddYears(-(int)(1)));
                            string query = String.Format("UPDATE site SET clinical_subscription_expiry='{1}' WHERE site_id='{0}'", site.SiteId, site.ClinicalSubscriptionExpiry);
                            this._ctx.Database.ExecuteSqlRaw(query);
                            this._ctx.SaveChanges();
                        }
                        if (items.Itemcode == "64")
                        {
                            var data = this._ctx.Sitechangelogs.FromSqlRaw<Sitechangelog>(String.Format("SELECT * FROM sitechangelog WHERE site-id ='{0}' and change-type='{1}' and change-for='{2}' order by rec_no {3}", payment.SiteId, "Grant Temp Extension", "Clinical","rec_no"));
                           List< Sitechangelog> madicalsitechangelogs = this._ctx.Sitechangelogs.Where(x => x.SiteId == payment.SiteId && x.ChangeType == "Grant Temp Extension" && x.ChangeFor == "Mediflex Core").ToList();
                            var value = madicalsitechangelogs.LastOrDefault();
                            DateTime inputDate = Convert.ToDateTime(site.BillingMaintenanceExpiry.ToString());
                            if (value != null)
                            {
                              decimal?  standDays = int.Parse(value.PreviousValue);
                                inputDate = inputDate.AddDays(+(int)(standDays));                               
                            }
                            site.BillingMaintenanceExpiry = LocalDateTime.FromDateTime(inputDate.AddYears(-(int)(1)));
                            string query = String.Format("UPDATE site SET billing_maintenance_expiry='{1}' WHERE site_id='{0}'", site.SiteId, site.BillingMaintenanceExpiry);
                            this._ctx.Database.ExecuteSqlRaw(query);
                            this._ctx.SaveChanges();
                        }
                    }
                }       
            }
        }
    }
}
