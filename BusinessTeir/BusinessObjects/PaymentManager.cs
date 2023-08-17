using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            return GetPaymentRepository().Get(recno);
        }
        public void Create(Payment payment)
        {            
            if (payment.invoiceItemList != null)
            {
                foreach (var item in payment.invoiceItemList) 
                {
                    decimal? totalPayAmount = payment.TotalAmountPay;                
                    InvoicePayment invoicePayment = new InvoicePayment();
                    invoicePayment.Recno = 0;
                    invoicePayment.PaymentRecno = payment.Recno;                  
                    invoicePayment.PaymentAmount = item.paymentAmount;
                    invoicePayment.InvoiceDate = item.Invoicedate;
                    invoicePayment.OutstandigAmount = item.Outstandamount;
                    invoicePayment.InvoiceTotal = item.Invoicetotalexgst;
                    GetInvoicePaymentRepository().Create(invoicePayment);
                }
            }
            GetPaymentRepository().Create(payment);
        }

        public void Update(Payment payment)
        {
            GetPaymentRepository().Update(payment);
        }
    }
}
