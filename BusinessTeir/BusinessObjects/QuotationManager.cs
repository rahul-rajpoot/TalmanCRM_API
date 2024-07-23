using Business.Facade;
using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using BusinessTeir.ExportImport.Export.Quotations;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class QuotationManager : RootManager
    {
        protected BusinessContext _btx;
        public QuotationManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
            _btx = new BusinessContext(this._signedInUserPrivilege);
        }
        public QuotationListEnvelope GetListEnvelope(QuotationListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new QuotationListHelper();
            }
            return GetQuotationRepository().GetListEnvelope(listHelper);
        }
        public Quotation Get(int Recno)
        {
            Quotation quotation = GetQuotationRepository().Get(Recno);
            return quotation;
        }
        public void Create(Quotation quotation)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    quotation.QuotationDate = DateTime.Now;
                    GetQuotationRepository().Create(quotation);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Quotation it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(Quotation quotation)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetQuotationRepository().Update(quotation);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Quotation it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public byte[] PrintQuote(QuotationListHelper listHelper)
        {
            List<Quotation> quote = GetQuotationRepository().GetQuotationList(listHelper);

            return new QuotePrint(this._btx, this._ctx, this._signedInUserPrivilege).PrintQuote(quote);
        }
        public void printlog(PrintingLog printing)
        {
            GetQuotationRepository().printlog(printing);
        }

    }
}
