using Business.Facade;
using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using BusinessTeir.ExportImport.Export.Invoicing;
using DAOTier.ListHelpers;
using EntityModel.Models;
using DAOTier.Exceptions;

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
                    quotation.CreatedBy = this._signedInUserPrivilege.recno;
                    quotation.Status = 1;
                    GetQuotationRepository().Create(quotation);
                    quotation.QuoteNo = "Q"+quotation.RecNo.ToString();
                    GetQuotationRepository().Update(quotation);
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
        public ErrorMessageException PrintQuote(QuotationListHelper listHelper)
        {
            ErrorMessageException response = new ErrorMessageException();

            List<Quotation> quote = GetQuotationRepository().GetQuotationList(listHelper);

            response.body= new QuotePrint(this._btx, this._ctx, this._signedInUserPrivilege).PrintQuote(quote);

            response.success = true;
            return response;
        }
        public void printlog(PrintingLog printing)
        {
            GetQuotationRepository().printlog(printing);
        }
        //public void changeStatus(int recNo)
        //{
        //    GetQuotationRepository().changeStatus(recNo);
        //}
        public List<Quotation> GetQuotationListBySrRecno(int srNo)
        {
            return GetQuotationRepository().GetQuotationListBySrRecno(srNo); 
        }
    }
}
