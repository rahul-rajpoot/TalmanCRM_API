using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System.Net.Mail;
using System.Net;
using DAOTier.Exceptions;
using NodaTime;
using System.Linq;
using Microsoft.EntityFrameworkCore;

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
            SpClient client = GetClientRepository().GetByRecNo(payment.ClientRecNo);
            if (client != null)
            {
                payment.ClientName = client.CuName;
            }
            SpStaff staff = GetStaffRepository().Get(payment.PaidStatusRecordedBy);
            if (staff != null)
            {
                payment.PaymentRecordedBy = staff.SfName;
            }
            return payment;
        }
        public void Create(Payment payment)
        {
           using (var transaction = this._ctx.Database.BeginTransaction())
           {
              try
              {
                    payment.LastAllocatedDate= DateTime.Now;
                    payment.PaidStatusRecordedOn = DateTime.Now;
                    payment.Status = 0;
                    payment.PaidStatusRecordedBy=this._signedInUserPrivilege.recno;
                    GetPaymentRepository().Create(payment);
                    SpClient clent = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == payment.ClientRecNo);

                    if (payment.invoiceItemList != null)
                    {
                        foreach (var item in payment.invoiceItemList)
                        {
                            Invoice invoice = this._ctx.Invoices.Where(x => x.InvoiceNumber == item.InvoiceNumber).FirstOrDefault();
                            if (item.paymentAmount != null && item.paymentAmount != 0)
                            {
                                decimal? totalPayAmount = payment.TotalAmtAllocated;
                                InvoicePayment invoicePayment = new InvoicePayment();
                                invoicePayment.RecNo = 0;
                                invoicePayment.PaymentRecno = payment.RecNo;
                                invoicePayment.PaymentAmount = item.paymentAmount;
                                invoicePayment.InvoiceDate = invoice.InvoiceDate;
                                invoicePayment.OutstandingAmount = invoice.OutstandingAmount - item.paymentAmount;
                                invoicePayment.InvoiceTotal = invoice.InvoiceTotalInclGst;
                                invoicePayment.InvoiceNumber = item.InvoiceNumber;
                                invoicePayment.DateApplied = DateTime.Now;
                                invoicePayment.Paymentdate = payment.PaymentDate;
                                invoicePayment.Appliedby = this._signedInUserPrivilege.recno;
                                GetInvoicePaymentRepository().Create(invoicePayment);
                                GetInvoicePaymentRepository().SaveIvoicePayment(item.paymentAmount, item.InvoiceNumber, invoice.OutstandingAmount);
                                this.ChangeClientDetails(payment.LeftTo, payment.ClientRecNo,payment.Credit);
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
            GetPaymentRepository().Update(payment);               
        }
        public void ChangeClientDetails(decimal? LeftTo, int cuRecno, decimal? CreditTo)
        {
            string querys = String.Format("UPDATE spClients SET total_due_amount={1}, credit_amount={2} WHERE cu_recno='{0}'", cuRecno, LeftTo, CreditTo);
            this._ctx.Database.ExecuteSqlRaw(querys);
            this._ctx.SaveChanges();
        }
    }
}
