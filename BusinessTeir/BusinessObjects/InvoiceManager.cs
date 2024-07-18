using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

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
        public void Create(SpInvoice spInvoice)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetInvoiceRepository().Create(spInvoice);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating User it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpInvoice spInvoice)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetInvoiceRepository().Update(spInvoice);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update User it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpInvoice Get(int InRecno)
        {
            SpInvoice spInvoice = GetInvoiceRepository().Get(InRecno);          
            return spInvoice;
        }
    }
}
