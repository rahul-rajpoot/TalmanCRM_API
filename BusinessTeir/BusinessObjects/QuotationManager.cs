using Business.Facade;
using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using BusinessTeir.ExportImport.Export.Invoicing;
using DAOTier.ListHelpers;
using EntityModel.Models;
using DAOTier.Exceptions;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using System.Transactions;
using System.Collections.Generic;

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
            //if (this._signedInUserPrivilege.userType.ToString() == "C")
            //{
            //    SpClient client = this.GetClientRepository().GetByCuRecno(this._signedInUserPrivilege.recno);
            //    if (client != null)
            //    {
            //        listHelper.CuRecNo = client.CuRecno;
            //    }
            //}
            return GetQuotationRepository().GetListEnvelope(listHelper);
        }
        public Quotation Get(int Recno)
        {
            Quotation quotation = GetQuotationRepository().Get(Recno);
            SpClient? spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(quotation.CuRecNo));
            if (spClient != null)
            {
                quotation.ClientName = spClient.CuName;
            }
            Login? login = this._ctx.Logins.FirstOrDefault(x => x.RecNo.Equals(quotation.CreatedBy));
            if (login != null)
            {
                quotation.CreatedByName = login.Name;
            }
            SpContact? contact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno.Equals(quotation.CuCtRecno));
            if (contact != null)
            {
                quotation.contactName = contact.CtName;
            }
            List<QuoteAuditLog> list = GetQuoteAuditLogRepository().GetListByQuoteRecNo(Recno);
            if (list.Count > 0)
            {
                quotation.quoteAuditLogs = new List<QuoteAuditLog>();
                quotation.quoteAuditLogs.AddRange(list);
            }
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
                    quotation.QuoteNo = "Q" + quotation.RecNo.ToString();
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

            response.body = new QuotePrint(this._btx, this._ctx, this._signedInUserPrivilege).PrintQuote(quote);

            response.success = true;
            return response;
        }

        //PrintQuote New 
        public ErrorMessageException PrintQuote1(QuotationListHelper listHelper)
        {
            ErrorMessageException response = new ErrorMessageException();

            List<Quotation> quote = GetQuotationRepository().GetQuotationList1(listHelper);

            response.body = new QuotePrint1(this._btx, this._ctx, this._signedInUserPrivilege).PrintQuote1(quote);

            response.success = true;
            return response;
        }
        public void printlog(PrintingLog printing)
        {
            GetQuotationRepository().printlog(printing);
        }
        public List<Quotation> GetQuotationListBySrRecno(int srNo)
        {
            List < Quotation > quotationList = new List<Quotation>();
            quotationList= GetQuotationRepository().GetQuotationListBySrRecno(srNo);
            foreach (Quotation quotation in quotationList) 
            {
                SpStaff spStaff = GetStaffRepository().Get(quotation.CreatedBy);
                if (spStaff != null) 
                {
                    quotation.CreatedByName = spStaff.SfName;
                }
                
            }
            return quotationList;
        }

        public Quotation UpdateStatus(Quotation quotation)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var db_quotation = GetQuotationRepository().Get(quotation.RecNo);
                    if (db_quotation != null)
                    {
                        quotation.ResponceRecordedBy = _signedInUserPrivilege.recno;
                        quotation.ResponceRecordedOn = DateTime.Now;
                        if (quotation.Status == 4)
                        {
                            quotation.SendDate = DateTime.Now;
                            quotation.QuotationDate = DateTime.Now;
                        }
                        GetQuotationRepository().Update(quotation);
                    }
                    QuoteAuditLog quoteAuditLog = new QuoteAuditLog();
                    quoteAuditLog.QuoteRecNo = quotation.RecNo;
                    quoteAuditLog.Action = quotation.Status;
                    quoteAuditLog.Message = quotation.StatusDesc(quotation.Status) + " By " + _signedInUserPrivilege.name;
                    quoteAuditLog.ActionBy = _signedInUserPrivilege.recno;
                    quoteAuditLog.ActionDateTime = DateTime.Now;
                    GetQuoteAuditLogRepository().CreateQuoteAuditLog(quoteAuditLog);
                    transaction.Commit();
                    return quotation;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while updating");
                    return null;
                }

            }
        }
        public List<Quotation> getQuotationListbyMoRecno(int moRecno)
        {
            return GetQuotationRepository().getQuotationListbyMoRecno(moRecno);
        }
    }
}
