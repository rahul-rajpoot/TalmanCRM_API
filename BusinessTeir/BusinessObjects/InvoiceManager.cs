using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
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
    public class InvoiceManager : RootManager
    {
        public InvoiceManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }


        public InvoiceListEnvelope GetListEnvelope(InvoiceListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new InvoiceListHelper();
            }
            return GetInvoiceRepository().GetListEnvelope(listHelper);
        }

        public Invoice Get(string invoicenumber)
        {
            return GetInvoiceRepository().Get(invoicenumber);
        }

        public void Create(Invoice invoice)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetInvoiceRepository().Create(invoice);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Invoice. Error: {0}", ex.Message));
                }
            }
        }

        public void Update(Invoice invoice)
        {

            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetInvoiceRepository().Update(invoice);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Invoice. Error: {0}", ex.Message));
                }
            }
        }
    }
}
