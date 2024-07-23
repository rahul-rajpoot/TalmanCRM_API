using Business.Facade;
using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using BusinessTeir.ExportImport.Export.Invoicing;
using DAOTier.ListHelpers;
using EntityModel.Models;
using DAOTier.Exceptions;

namespace BusinessTeir.BusinessObjects
{
    public class InvoiceManager : RootManager
    {
        protected BusinessContext _btx;
        public InvoiceManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
            _btx = new BusinessContext(this._signedInUserPrivilege);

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
        public ErrorMessageException PrintInvoice(InvoiceListHelper listHelper)
        {
            ErrorMessageException response = new ErrorMessageException();

            List<SpInvoice> invoices = GetInvoiceRepository().GetInvoiceList(listHelper);

            response.body = new InvoicePrint(this._btx, this._ctx, this._signedInUserPrivilege).PrintInvoice(invoices);

            response.success = true;
            return response;
        }
    }
}
