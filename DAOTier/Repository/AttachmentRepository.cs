using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;

namespace DAOTeir.Repository
{
    public class AttachmentRepository
    {
        private localdbContext _ctx;

        public AttachmentRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public AttachmentListEnvelope GetListEnvelope(AttachmentListHelper listHelper)
        {

            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpAttachment> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new AttachmentListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpAttachment> GetQueryCriterion(AttachmentListHelper listHelper)
        {
            IQueryable<SpAttachment> query = this._ctx.SpAttachments;
            var predicate = PredicateBuilder.True<SpAttachment>();
            if (!String.IsNullOrEmpty(listHelper.AtDesc))
            {
                predicate = predicate.And(p => p.AtDesc.Equals(listHelper.AtDesc));
            }
            if (listHelper.AtRecno > 0)
            {
                predicate = predicate.And(p => p.AtRecno.Equals(listHelper.AtRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.AtDesc.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.AtDesc.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.AtDesc.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "AtRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpAttachment Get(int Id)
        {

            SpAttachment spAttachment = this._ctx.SpAttachments.FirstOrDefault(x => x.AtRecno == Id);

            return spAttachment;
        }
        public SpAttachment Create(SpAttachment spAttachment)
        {
            this._ctx.SpAttachments.Add(spAttachment);
            this._ctx.SaveChanges();
            return spAttachment;
        }
        public void Update(SpAttachment spAttachment)
        {
            this._ctx.SpAttachments.Update(spAttachment);
            this._ctx.SaveChanges();
        }


        public FilterAttachmentListEnvelope GetFilteredListEnvelope(AttachmentListHelper listHelper)
        {
            /*var query = "SELECT at_date as AtDate,at_desc as AtDesc,ms_srno AS mssrno,ms_mono AS msmono,at_fname as fName FROM spModSrLink LEFT JOIN spModifications ON ms_mono = mo_no LEFT JOIN spSupportRequests ON sr_no = ms_srno RIGHT JOIN spAttachments ON at_morecno = mo_recno WHERE at_recno = at_recno order by at_recno desc";
            List<FilterAttachment> filterAttachments = this._ctx.FilterAttachments.FromSqlRaw<FilterAttachment>(query).ToList();
            int totalRecordCount = filterAttachments.Count();*/
            return null; /*new FilterAttachmentListEnvelope(totalRecordCount, filterAttachments);*/
        }

        public List<SpAttachment> GetListBySrNo(int srNo)
        {
            List<SpAttachment> SpAttachmentList = this._ctx.SpAttachments.Where(x => x.AtSrrecno == srNo).OrderByDescending(x=>x.AtRecno).ToList();
            foreach (SpAttachment spAttachment in SpAttachmentList)
            {
                string[] parts = spAttachment.AtFname.Split(new[] { "\\" }, StringSplitOptions.None);
                if (parts.Length > 0)
                {
                    int lastIndex = parts.Length - 1;
                    spAttachment.FileName = parts[lastIndex];
                }
            }
            return SpAttachmentList;
        }
        public List<SpAttachment> GetListByTsRecno(int tsRecno)
        {
            List<SpAttachment> SpAttachmentList = this._ctx.SpAttachments.Where(x => x.TsRecno == tsRecno).OrderByDescending(x => x.AtRecno).ToList();
            foreach (SpAttachment spAttachment in SpAttachmentList)
            {
                string[] parts = spAttachment.AtFname.Split(new[] { "\\" }, StringSplitOptions.None);
                if (parts.Length > 0)
                {
                    int lastIndex = parts.Length - 1;
                    spAttachment.FileName = parts[lastIndex];
                }
            }
            return SpAttachmentList;
        }
        public void Delete(int atRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var attachment = this._ctx.SpAttachments.FirstOrDefault(c => c.AtRecno == atRecno);
                    if (attachment != null)
                    {
                        if (File.Exists(attachment.AtFname))
                        {
                            // Delete the file
                            File.Delete(attachment.AtFname);
                            this._ctx.SpAttachments.Remove(attachment);
                            this._ctx.SaveChanges();
                            transaction.Commit();
                        }
                        else
                        {
                            this._ctx.SpAttachments.Remove(attachment);
                            this._ctx.SaveChanges();
                            transaction.Commit();
                        }

                    }
                }
                catch (Exception e)
                {
                    throw new Exception("Problem while deleting Attachment from DB: " + e.Message, e);
                }
            }
        }
        public List<SpAttachment> GetListByModRecno(int MoRecno)
        {
            List<SpAttachment> SpAttachmentList = this._ctx.SpAttachments.Where(x => x.AtMorecno == MoRecno).OrderByDescending(x => x.AtRecno).ToList();
            foreach (SpAttachment spAttachment in SpAttachmentList)
            {
                string[] parts = spAttachment.AtFname.Split(new[] { "\\" }, StringSplitOptions.None);
                if (parts.Length > 0)
                {
                    int lastIndex = parts.Length - 1;
                    spAttachment.FileName = parts[lastIndex];
                }
            }
            return SpAttachmentList;
        }
        public void DeleteByTsRecno(SpAttachment spAttachment)
        {
            try
            {
                if (File.Exists(spAttachment.AtFname))
                {
                    // Delete the file
                    File.Delete(spAttachment.AtFname);
                    this._ctx.SpAttachments.Remove(spAttachment);
                    this._ctx.SaveChanges();
                }
                else
                {
                    this._ctx.SpAttachments.Remove(spAttachment);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting Attachment from DB: " + e.Message, e);
            }
        }
    }
}
