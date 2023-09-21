using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System.Text.RegularExpressions;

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
            this.SetAdvancedGridFilters(listHelper);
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
            if (listHelper.Paymentdate != null)
            {
                predicate = predicate.And(p => p.Paymentdate >= listHelper.Paymentdate);
            }
            if (!String.IsNullOrEmpty(listHelper.Paymentmethod))
            {
                predicate = predicate.And(p => p.Paymentmethod.Equals(listHelper.Paymentmethod));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.SiteId.ToLower().StartsWith(listHelper.QuickSearch.ToLower())|| p.Paymentmethod.ToLower().StartsWith(listHelper.QuickSearch.ToLower()));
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
                    this.ChangeSiteDateOnDelete(recno);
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
                
                decimal? totalcredit = 0;
                decimal? sitecridit = 0;
                decimal? totalPayment = 0;           
                foreach (var item in invoicePaymentList)
                {
                    int setStatus = 0;
                    decimal? totalOutstandig = 0;
                    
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
                    string query = String.Format("UPDATE invoice SET paidamount={1},status={2}, outstandingamount={3} WHERE invoicenumber='{0}'", item.Invoicenumber, totalPayment, setStatus, totalOutstandig);
                    this._ctx.Database.ExecuteSqlRaw(query);
                    this._ctx.SaveChanges();

                }
               
                if (payment.Total >= payment.Amount)
                {
                    totalcredit = payment.Total - payment.Amount;
                    sitecridit = site.CreditTo + totalcredit;
                }
                if (payment.Total <= payment.Amount)
                {
                    totalcredit = payment.Amount - payment.Total;
                    sitecridit = (site.CreditTo == null ? 0:site.CreditTo) - totalcredit;
                }
                string querys = String.Format("UPDATE site SET credit_to={1} WHERE site_id='{0}'", payment.SiteId, sitecridit);
                this._ctx.Database.ExecuteSqlRaw(querys);
                this._ctx.SaveChanges();
            }
        }
        private void SetAdvancedGridFilters(PaymentListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;

            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");


            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "").Replace("(", "").Replace(")", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "siteId":
                        listHelper.SiteId = filter.value == "null" ? null : filter.value;
                        break;
                    
                    case "paymentDate":
                        if (filter.value == "null")
                        {
                            listHelper.Paymentdate = null;
                        }
                        if (filter.value != "null")
                        {
                            DateTime invIncomingDate = DateTime.Parse(filter.value);
                            //var invParseDate = invIncomingDate.ToString("yyyy-MM-dd");
                            listHelper.Paymentdate = LocalDateTime.FromDateTime(invIncomingDate);
                        }
                        break;
                    case "paymentmethod":
                        if (filter.value == "Electronic Transfer By Customer")
                        {
                            listHelper.Paymentmethod = "1";
                        }
                        if (filter.value == "Cheque")
                        {
                            listHelper.Paymentmethod = "2";
                        }
                        if (filter.value == "Credit Card")
                        {
                            listHelper.Paymentmethod = "3";
                        }
                        if (filter.value == "Direct Debit")
                        {
                            listHelper.Paymentmethod = "4";
                        }
                        break;
                    default:
                        break;
                }
            }
        }
        public void ChangeSiteDateOnDelete(int recNo)
        
        {
            Payment? payment = this._ctx.Payments.Where(x => x.Recno == recNo).FirstOrDefault();
            Site site = this._ctx.Sites.Where(x => x.SiteId == payment.SiteId).FirstOrDefault();
            List<InvoicePayment> invoicePaymentsList = this._ctx.InvoicePayments.Where(x => x.PaymentRecno == payment.Recno).ToList();
            foreach (var item in invoicePaymentsList)
            {
                if (item != null && item.OutstandigAmount == 0)
                {
                    List<Invoiceitem> invoiceitemlist = this._ctx.Invoiceitems.Where(x => x.Invoicenumber == item.Invoicenumber).ToList();
                    foreach (var items in invoiceitemlist)
                    {
                        if (items.Itemcode == "70")
                        {                           
                            DateTime inputDueDate = (Convert.ToDateTime(site.ClinicalSubscriptionExpiry.ToString()));                          
                            site.ClinicalSubscriptionExpiry = LocalDateTime.FromDateTime(inputDueDate.AddYears(-(int)(1)));
                            string query = String.Format("UPDATE site SET clinical_subscription_expiry='{1}' WHERE site_id='{0}'", site.SiteId, site.ClinicalSubscriptionExpiry);
                            this._ctx.Database.ExecuteSqlRaw(query);
                            this._ctx.SaveChanges();
                        }
                        if (items.Itemcode == "64")
                        {                           
                            DateTime inputDate = Convert.ToDateTime(site.BillingMaintenanceExpiry.ToString());                           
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
