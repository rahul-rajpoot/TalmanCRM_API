using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;

namespace DAOTeir.Repository
{
    public class QuotationRepository
    {
        private localdbContext _ctx;

        public QuotationRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public QuotationListEnvelope GetListEnvelope(QuotationListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Quotation> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (Quotation quatation in list)
            {
                SpClient? spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(quatation.CuRecNo));
                if (spClient != null)
                {
                    quatation.ClientName = spClient.CuName;
                }
                SpStaff? staff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(quatation.CreatedBy));
                if (staff != null)
                {
                    quatation.CreatedByName = staff.SfName;
                }
                SpContact? contact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno.Equals(quatation.CuCtRecno));
                if (contact != null)
                {
                    quatation.contactName = contact.CtName;
                    quatation.ctName = contact.CtName;
                }
                SpSupportRequest? supportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrRecno.Equals(quatation.SrRecno));
                if (supportRequest != null)
                {
                    quatation.SRNo = supportRequest.SrNo;
                    quatation.SrTitle = supportRequest.SrGendesc;
                }
                SpModification? modification = this._ctx.SpModifications.FirstOrDefault(x => x.MoRecno.Equals(quatation.MoRecno));
                if (modification != null)
                {
                    quatation.ModNo = modification.MoNo;
                    quatation.ModTitle = modification.MoGendesc;
                }
            }
            return new QuotationListEnvelope(totalRecordCount, list);
        }
        private IQueryable<Quotation> GetQueryCriterion(QuotationListHelper listHelper)
        {
            IQueryable<Quotation> query = this._ctx.Quotations;
            var predicate = PredicateBuilder.True<Quotation>();
            if (listHelper.RecNo > 0)
            {
                predicate = predicate.And(p => p.RecNo.Equals(listHelper.RecNo));
            }
            if (listHelper.CuRecNo > 0 && listHelper.CuRecNo != null)
            {
                predicate = predicate.And(p => p.CuRecNo.Equals(listHelper.CuRecNo));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.QuoteNo.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.Title.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public Quotation Get(int Id)
        {

            Quotation quotation = this._ctx.Quotations.AsNoTracking().FirstOrDefault(x => x.RecNo == Id);

            return quotation;
        }
        public Quotation Create(Quotation quotation)
        {
            this._ctx.Quotations.Add(quotation);
            this._ctx.SaveChanges();
            return quotation;
        }
        public void Update(Quotation quotation)
        {
            this._ctx.Quotations.Update(quotation);
            this._ctx.SaveChanges();
        }

        public void UpdateQuoteWithMod(UpdateQuoteWithModObject obj)
        {
            string querys = String.Format("Update Quotations set mo_recno={0} where rec_no={1}", obj.modRecNo, obj.quotRecNo);
            this._ctx.Database.ExecuteSqlRaw(querys);
            this._ctx.SaveChanges();
        }

        public void ResetQuotationMod(int? moRecno)
        {
            string querys = String.Format("Update Quotations set mo_recno=null where rec_no={0}", moRecno);
            this._ctx.Database.ExecuteSqlRaw(querys);
            this._ctx.SaveChanges();
        }
        public void ResetQuotationModByModNo(int? moRecno)
        {
            string querys = String.Format("Update Quotations set mo_recno=null where mo_recno={0}", moRecno);
            this._ctx.Database.ExecuteSqlRaw(querys);
            this._ctx.SaveChanges();
        }

        public void CreateQuoteAuditLog(QuoteAuditLog quoteAuditLog)
        {
            this._ctx.QuoteAuditLogs.Add(quoteAuditLog);
            this._ctx.SaveChanges();
        }
        public List<Quotation> GetQuotationList(QuotationListHelper listHelper)
        {
            IQueryable<Quotation> query = GetQueryCriterion(listHelper);
            return query.OrderByDescending(x => x.RecNo).ToList();
        }

        //// PrintQuote new
        //public List<Quotation> GetQuotationList1(QuotationListHelper listHelper)
        //{
        //    IQueryable<Quotation> query = GetQueryCriterion(listHelper);
        //    return query.OrderByDescending(x => x.RecNo).ToList();
        //}

        public void printlog(PrintingLog printingLog)
        {
            this._ctx.PrintingLogs.Add(printingLog);
            this._ctx.SaveChanges();
        }
        //public void changeStatus(int recNo)
        //{
        //    using (var transaction = this._ctx.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            string query = string.Format("UPDATE [dbo].[Selling_Season_Program] SET status = '3' WHERE recNo = {0}", recNo);
        //            this._ctx.Database.ExecuteSqlRaw(query);
        //            this._ctx.SaveChanges();
        //            transaction.Commit();
        //        }
        //        catch (Exception e)
        //        {
        //            transaction.Rollback();
        //            throw new Exception("Problem while updating status in DB: " + e.StackTrace);
        //        }
        //    }
        //}

        public List<Quotation> GetQuotationListBySrRecno(int srRecno)
        {
            return this._ctx.Quotations.Where(x => x.SrRecno.Equals(srRecno)).ToList();
        }
        public List<Quotation> getQuotationListbyMoRecno(int moRecno)
        {
            return this._ctx.Quotations.Where(x => x.MoRecno.ToString().Trim() == moRecno.ToString().Trim()).ToList();
        }
        public List<Quotation> GetCheckModification(int moRecno)
        {
            return this._ctx.Quotations.Where(x => x.MoRecno.ToString().Trim() == moRecno.ToString().Trim()).ToList();
        }
    }
}
