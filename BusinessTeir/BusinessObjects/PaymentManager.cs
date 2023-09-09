using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace BusinessTeir.BusinessObjects
{
    public class PaymentManager : RootManager
    {
        public PaymentManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public PaymentListEnvelope GetListEnvelope(PaymentListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new PaymentListHelper();
            }
            return GetPaymentRepository().GetListEnvelope(listHelper);
        }

        public Payment Get(int recno)
        {
            Payment payment = GetPaymentRepository().Get(recno);
            Site site = GetSiteRepository().Get(payment.SiteId);
            if(site != null)
            {
                payment.companyWithSiteId = site.companyWithSiteId;
            }
            return payment;
        }
        public void Create(Payment payment)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {             
                   // payment.Paymentdate = LocalDateTime.FromDateTime(DateTime.Now);
                    if (payment.FormattedPaymentDate != null)
                    {
                        payment.Paymentdate = LocalDateTime.FromDateTime(payment.FormattedPaymentDate);
                    }
                    GetPaymentRepository().Create(payment);
                    Site site = this._ctx.Sites.Where(x => x.SiteId == payment.SiteId).FirstOrDefault();                  
                    if (payment.invoiceItemList != null)
                    {
                        foreach (var item in payment.invoiceItemList)
                        {
                            Invoice invoice = this._ctx.Invoices.Where(x => x.Invoicenumber == item.Invoicenumber).FirstOrDefault();
                            if(item.paymentAmount != null && item.paymentAmount != 0)
                            {
                                decimal? totalPayAmount = payment.TotalAmountPay;
                                InvoicePayment invoicePayment = new InvoicePayment();
                                invoicePayment.Recno = 0;
                                invoicePayment.PaymentRecno = payment.Recno;
                                invoicePayment.PaymentAmount = item.paymentAmount;
                                invoicePayment.InvoiceDate = invoice.Invoicedate;
                                invoicePayment.OutstandigAmount = invoice.Outstandingamount - item.paymentAmount;
                                invoicePayment.InvoiceTotal = invoice.Invoicetotalinclgst;
                                invoicePayment.Invoicenumber = item.Invoicenumber;
                                invoicePayment.DateApplied = LocalDateTime.FromDateTime(DateTime.Now);
                                invoicePayment.Paymentdate = payment.Paymentdate;
                                invoicePayment.Appliedby = this._signedInUserPrivilege.loginId;
                                GetInvoicePaymentRepository().Create(invoicePayment);
                                GetInvoicePaymentRepository().SaveIvoicePayment(item.paymentAmount, item.Invoicenumber, invoice.Outstandingamount);
                                GetInvoicePaymentRepository().ChangeSiteDate(payment.LeftTo, payment.SiteId, item.Invoicenumber, this._signedInUserPrivilege.loginId, payment.Credit);
                            }
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Create Payment. Error: {0}", ex.Message));
                }
            }

        }
        public void Update(Payment payment)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    payment.Paymentdate = LocalDateTime.FromDateTime(DateTime.Now);
                    GetPaymentRepository().Update(payment);
                    Site site = this._ctx.Sites.Where(x => x.SiteId == payment.SiteId).FirstOrDefault();
                    if (payment.invoicePaymentList != null)
                    {
                        foreach (var item in payment.invoicePaymentList)
                        {
                            Invoice invoice = this._ctx.Invoices.Where(x => x.Invoicenumber == item.Invoicenumber).FirstOrDefault();

                            decimal? totalPayAmount = payment.TotalAmountPay;
                            InvoicePayment invoicePayment = new InvoicePayment();
                            invoicePayment.Recno = item.Recno;
                            invoicePayment.PaymentRecno = payment.Recno;
                            invoicePayment.PaymentAmount = item.PaymentAmount;
                            invoicePayment.InvoiceDate = invoice.Invoicedate;
                            invoicePayment.OutstandigAmount = invoice.Outstandingamount;
                            invoicePayment.InvoiceTotal = invoice.Invoicetotalinclgst;
                            invoicePayment.Invoicenumber = item.Invoicenumber;
                            invoicePayment.DateApplied = LocalDateTime.FromDateTime(DateTime.Now);
                            invoicePayment.Paymentdate = LocalDateTime.FromDateTime(DateTime.Now);
                            invoicePayment.Appliedby = this._signedInUserPrivilege.loginId;
                            GetInvoicePaymentRepository().Update(invoicePayment);
                            GetInvoicePaymentRepository().SaveIvoicePayment(item.PaymentAmount, item.Invoicenumber, invoice.Outstandingamount);
                            GetInvoicePaymentRepository().ChangeSiteDate(site.LeftTo, payment.SiteId, item.Invoicenumber, this._signedInUserPrivilege.loginId,site.CreditTo);
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Update Payment. Error: {0}", ex.Message));
                }
            }
        }
        public void DeletePayment(int recno)
        {
            GetPaymentRepository().DeletePayment(recno);
        }
    }
}
