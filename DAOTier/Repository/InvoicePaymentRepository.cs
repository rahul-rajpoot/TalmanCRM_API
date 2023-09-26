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
                Payment Payment = this._ctx.Payments.Where(x => x.Recno == invoicePayment.PaymentRecno).FirstOrDefault();
                if (Payment != null)
                {
                    invoicePayment.ViewPaymentmethod = Payment.Paymentmethod;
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
                predicate = predicate.And(p => p.Recno.Equals(listHelper.Recno));
            }
            if (!String.IsNullOrEmpty(listHelper.Invoicenumber))
            {
                predicate = predicate.And(p => p.Invoicenumber.Equals(listHelper.Invoicenumber));
            }
            if (listHelper.PaymentRecno != 0)
            {
                predicate = predicate.And(p => p.PaymentRecno.Equals(listHelper.PaymentRecno));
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
            Invoice? invoice = this._ctx.Invoices.Where(x => x.Invoicenumber == Invoicenumber).FirstOrDefault();
            decimal? diffrance = 0;
            decimal? totalPaymentAmount = 0;
            diffrance = invoice.Outstandingamount - paymentAmount;
            if (invoice != null && invoice.Outstandingamount == paymentAmount)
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
            totalPaymentAmount = invoice.Paidamount + paymentAmount;
            string query = String.Format("UPDATE invoice SET paidamount={1},status={2}, outstandingamount={3} WHERE invoicenumber='{0}'", Invoicenumber, totalPaymentAmount, status, diffrance);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
        public void ChangeSiteDate(decimal? LeftTo, string SiteId, string Invoicenumber, string loginId, decimal? CreditTo)
        {
            Site? site = this._ctx.Sites.Where(x => x.SiteId == SiteId).FirstOrDefault();
            List<Invoiceitem> invoiceitemlist = this._ctx.Invoiceitems.Where(x => x.Invoicenumber == Invoicenumber).ToList();
            if (LeftTo == 0 || LeftTo == null)
            {
                foreach (var item in invoiceitemlist)
                {
                    if (item.Itemcode == "70")
                    {
                        DateTime inputDueDate = (Convert.ToDateTime(site.ClinicalSubscriptionExpiry.ToString()));
                        if (site.ClinicalDayExtend != null && site.ClinicalDayExtend != 0)
                        {
                            inputDueDate = inputDueDate.AddDays(-(double)(site.ClinicalDayExtend));
                            this.UpdateClinicalDayExtend(SiteId, loginId);
                        }
                        site.ClinicalFlag= false;
                        inputDueDate = inputDueDate.AddDays(-1);
                        site.ClinicalSubscriptionExpiry = LocalDateTime.FromDateTime(inputDueDate.AddYears(1));

                        string query = String.Format("UPDATE site SET clinical_subscription_expiry='{1}' WHERE site_id='{0}'", SiteId, site.ClinicalSubscriptionExpiry);
                        this._ctx.Database.ExecuteSqlRaw(query);
                        this._ctx.SaveChanges();
                    }
                    if (item.Itemcode == "64")
                    {
                        DateTime inputDate = Convert.ToDateTime(site.BillingMaintenanceExpiry.ToString());
                        if (site.MediflexDayExtend != null && site.MediflexDayExtend != 0)
                        {
                            inputDate = inputDate.AddDays(-(double)(site.MediflexDayExtend));
                            this.UpdateMediflexDayExtend(SiteId, loginId);
                        }
                        site.MediflexCoreFlag = false;
                        inputDate = inputDate.AddDays(-1);
                        site.BillingMaintenanceExpiry = LocalDateTime.FromDateTime(inputDate.AddYears(1));

                        string query = String.Format("UPDATE site SET billing_maintenance_expiry='{1}' WHERE site_id='{0}'", SiteId, site.BillingMaintenanceExpiry);
                        this._ctx.Database.ExecuteSqlRaw(query);
                        this._ctx.SaveChanges();
                    }
                    
                }
                
            }
            string querys = String.Format("UPDATE site SET left_to={1}, credit_to={2} WHERE site_id='{0}'", SiteId, LeftTo, CreditTo);
            this._ctx.Database.ExecuteSqlRaw(querys);
            this._ctx.SaveChanges();
        }

        private void UpdateMediflexDayExtend(string siteId, string loginId)
        {
            Site siteGrantTemp = this._ctx.Sites.AsNoTracking().FirstOrDefault(x => x.SiteId == siteId);
            if (siteGrantTemp != null)
            {
                Sitechangelog sitechangelog1 = new Sitechangelog();
                sitechangelog1.SiteId = siteId;
                sitechangelog1.ChangeFor = "Mediflex Core";
                sitechangelog1.ChangeType = "Grant Temp Extension";
                sitechangelog1.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                sitechangelog1.Activityperformedby = loginId;
                sitechangelog1.PreviousValue = (siteGrantTemp.MediflexDayExtend).ToString();
                sitechangelog1.NewValue = "0";
                this._ctx.Sitechangelogs.Add(sitechangelog1);
                this._ctx.SaveChanges();
            }
            string query = String.Format("UPDATE site SET mediflex_day_extend={1}, mediflex_day_reason='{2}' WHERE site_id='{0}'", siteId, 0, null);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        private void UpdateClinicalDayExtend(string siteId, string loginId)
        {
            Site siteGrantTemp = this._ctx.Sites.AsNoTracking().FirstOrDefault(x => x.SiteId == siteId);
            if (siteGrantTemp != null)
            {

                Sitechangelog sitechangelog1 = new Sitechangelog();
                sitechangelog1.SiteId = siteId;
                sitechangelog1.ChangeFor = "Clinical";
                sitechangelog1.ChangeType = "Grant Temp Extension";
                sitechangelog1.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                sitechangelog1.Activityperformedby = loginId;
                sitechangelog1.PreviousValue = (siteGrantTemp.ClinicalDayExtend).ToString();
                sitechangelog1.NewValue = "0";
                this._ctx.Sitechangelogs.Add(sitechangelog1);
                this._ctx.SaveChanges();
            }
            string query = String.Format("UPDATE site SET clinical_day_extend={1}, clinical_day_reason='{2}' WHERE site_id='{0}'", siteId, 0, null);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
    }
}
