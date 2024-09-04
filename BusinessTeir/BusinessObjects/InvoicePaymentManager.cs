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
    public class InvoicePaymentManager : RootManager
    {
        public InvoicePaymentManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public InvoicePaymentListEnvelope GetListEnvelope(InvoicePaymentListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new InvoicePaymentListHelper();
            }
            return GetInvoicePaymentRepository().GetListEnvelope(listHelper);
        }

        public InvoicePayment Get(int recno)
        {
            return GetInvoicePaymentRepository().Get(recno);
        }
        public void Create(InvoicePayment invoicePayment)
        {
            GetInvoicePaymentRepository().Create(invoicePayment);
        }

        public void Update(InvoicePayment invoicePayment)
        {
            GetInvoicePaymentRepository().Update(invoicePayment);
        }
    }
}
