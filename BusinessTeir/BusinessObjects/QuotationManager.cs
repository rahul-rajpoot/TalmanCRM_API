using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class QuotationManager : RootManager
    {
        public QuotationManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public QuotationListEnvelope GetListEnvelope(QuotationListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new QuotationListHelper();
            }
            return GetQuotationRepository().GetListEnvelope(listHelper);
        }
        //public void Create(SpInvoice spInvoice)
        //{
        //    using (var transaction = this._ctx.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            GetInvoiceRepository().Create(spInvoice);                    
        //            transaction.Commit();
        //        }
        //        catch (Exception e)
        //        {
        //            transaction.Rollback();
        //            throw new Exception("Problem while creating User it's dependents in DB: " + e.StackTrace);
        //        }
        //    }
        //}
        //public void Update(SpInvoice spInvoice)
        //{
        //    using (var transaction = this._ctx.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            GetInvoiceRepository().Update(spInvoice);
        //            transaction.Commit();
        //        }
        //        catch (Exception e)
        //        {
        //            transaction.Rollback();
        //            throw new Exception("Problem while Update User it's dependents in DB: " + e.StackTrace);
        //        }
        //    }
        //}
        //public SpInvoice Get(int InRecno)
        //{
        //    SpInvoice spInvoice = GetInvoiceRepository().Get(InRecno);          
        //    return spInvoice;
        //}
    }
}
