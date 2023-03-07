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
            GetPaymentRepository().Create(payment);
        }

        public void Update(Payment payment)
        {
            GetPaymentRepository().Update(payment);
        }
    }
}
