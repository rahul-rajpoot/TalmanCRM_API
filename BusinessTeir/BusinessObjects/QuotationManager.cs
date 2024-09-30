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
            SpClient? spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(quotation.CuRecNo));
            if (spClient != null)
            {
                quotation.ClientName = spClient.CuName;
            }
            SpStaff? staff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(quotation.CreatedBy));
            if (staff != null)
            {
                quotation.CreatedByName = staff.SfName;
            }
            SpContact? contact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno.Equals(quotation.CuCtRecno));
            if (contact != null)
            {
                quotation.contactName = contact.CtName;
            }
            SpContact? acceptedBy = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno.Equals(quotation.AcceptedBy));
            if (acceptedBy != null)
            {
                quotation.AccepetdByName = acceptedBy.CtName;
            }
            List<QuoteAuditLog> list = GetQuoteAuditLogRepository().GetListByQuoteRecNo(Recno);
            if (list.Count > 0)
            {
                foreach (QuoteAuditLog item in list)
                {
                    SpStaff? auditStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.ActionBy));
                    if (auditStaff != null)
                    {
                        item.ActionByName = auditStaff.SfName;
                    }
                }
                quotation.quoteAuditLogs = new List<QuoteAuditLog>();
                quotation.quoteAuditLogs.AddRange(list);
            }
            SpSupportRequest? supportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrRecno.Equals(quotation.SrRecno));
            if (supportRequest != null)
            {
                quotation.SRNo = supportRequest.SrNo;
                quotation.SrTitle = supportRequest.SrGendesc;
            }
            SpModification? modification = this._ctx.SpModifications.FirstOrDefault(x => x.MoRecno.Equals(quotation.MoRecno));
            if (modification != null)
            {
                quotation.ModNo = modification.MoNo;
                quotation.ModTitle = modification.MoGendesc;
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
                    if (quotation.Confirm == "confirmed")
                    {
                        GetQuotationRepository().ResetQuotationModByModNo(quotation.MoRecno);
                    }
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
                    if (quotation.Confirm == "confirmed")
                    {
                        GetQuotationRepository().ResetQuotationModByModNo(quotation.MoRecno);
                    }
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

        public void UpdateQuoteWithMod(UpdateQuoteWithModObject obj)
        {
            GetQuotationRepository().UpdateQuoteWithMod(obj);
        }

        public ErrorMessageException PrintQuote(QuotationListHelper listHelper)
        {
            ErrorMessageException response = new ErrorMessageException();

            List<Quotation> quote = GetQuotationRepository().GetQuotationList(listHelper);

            response.body = new QuotePrint(this._btx, this._ctx, this._signedInUserPrivilege).PrintQuote(quote);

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
        public Quotation UpdateMod(Quotation quotation)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var db_quotation = GetQuotationRepository().Get(quotation.RecNo);
                    if (db_quotation != null)
                    {
                        if (quotation.Confirm == "confirmed")
                        {
                            GetQuotationRepository().ResetQuotationModByModNo(quotation.MoRecno);
                        }
                        db_quotation.MoRecno = quotation.MoRecno;
                        GetQuotationRepository().Update(db_quotation);
                    }
                   /* QuoteAuditLog quoteAuditLog = new QuoteAuditLog();
                    quoteAuditLog.QuoteRecNo = quotation.RecNo;
                    quoteAuditLog.Action = quotation.Status;
                    quoteAuditLog.Message = quotation.StatusDesc(quotation.Status) + " By " + _signedInUserPrivilege.name;
                    quoteAuditLog.ActionBy = _signedInUserPrivilege.recno;
                    quoteAuditLog.ActionDateTime = DateTime.Now;
                    GetQuoteAuditLogRepository().CreateQuoteAuditLog(quoteAuditLog);*/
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

        public void ResetQuotationMod(int moRecno)
        {
            GetQuotationRepository().ResetQuotationMod(moRecno);
        }

        public ErrorMessageException GetCheckModification(int moRecno)
        {
            ErrorMessageException response = new ErrorMessageException();
            List<Quotation> quotations = GetQuotationRepository().GetCheckModification(moRecno);
            if (quotations.Count > 0)
            {
                response.success = false;
            }
            else
            {
                response.success = true;
            }
            return response;
        }
    }
}
