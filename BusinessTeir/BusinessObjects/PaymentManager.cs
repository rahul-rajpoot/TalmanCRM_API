using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System.Net.Mail;
using System.Net;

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
        public void Create(Payment payment)
        {
            GetPaymentRepository().Create(payment);            
        }
        public void Update(Payment payment)
        {
            GetPaymentRepository().Update(payment);               
        }
    }
}
