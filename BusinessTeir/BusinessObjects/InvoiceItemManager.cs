using Business.Facade;
using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using BusinessTeir.ExportImport.Export.Invoicing;
using DAOTier.ListHelpers;
using EntityModel.Models;
using DAOTier.Exceptions;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System.Text.RegularExpressions;

namespace BusinessTeir.BusinessObjects
{
    public class InvoiceItemManager : RootManager
    {
        protected BusinessContext _btx;
        public InvoiceItemManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
            _btx = new BusinessContext(this._signedInUserPrivilege);

        }
        public InvoiceItemListEnvelope GetListEnvelope(InvoiceItemListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new InvoiceItemListHelper();
            }
            InvoiceItemListEnvelope InvoiceItemListEnvelope= GetInvoiceItemRepository().GetListEnvelope(listHelper);
            
            return InvoiceItemListEnvelope;
        }
        public void Create(InvoiceItem invoiceItem)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetInvoiceItemRepository().Create(invoiceItem);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating User it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(InvoiceItem invoiceItem)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetInvoiceItemRepository().Update(invoiceItem);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update User it's dependents in DB: " + e.StackTrace);
                }
            }
        }

        public void Delete(int recNo)
        {
            try
            {
                var invoiceItem = this._ctx.InvoiceItems.FirstOrDefault(c => c.RecNo == recNo);

                if (invoiceItem != null)
                {
                    this._ctx.InvoiceItems.Remove(invoiceItem);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }

        }
        public InvoiceItem Get(string InvoiceItemNumber)
        {
            InvoiceItem invoiceItem = GetInvoiceItemRepository().Get(InvoiceItemNumber);
            return invoiceItem;
        }
    }
}
