using DAOTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.Repository
{
    public class StagingSupportEmailAttachmentRepository
    {
        private localdbContext _ctx;
        public StagingSupportEmailAttachmentRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public StagingSupportEmailAttachmentListEnvelope GetListEnvelope(StagingSupportEmailAttachmentListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<StagingSupportEmailAttachment> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new StagingSupportEmailAttachmentListEnvelope(totalRecordCount, list);
        }

        private IQueryable<StagingSupportEmailAttachment> GetQueryCriterion(StagingSupportEmailAttachmentListHelper listHelper)
        {
            IQueryable<StagingSupportEmailAttachment> query = this._ctx.StagingSupportEmailAttachments;
            var predicate = PredicateBuilder.True<StagingSupportEmailAttachment>();
            //if (listHelper.Status >= 0)
            //{
            //    predicate = predicate.And(p => p.Status.Equals(listHelper.Status));
            //}
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "id" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public StagingSupportEmailAttachment Create(StagingSupportEmailAttachment stagingSupportEmailAttachment)
        {
            this._ctx.StagingSupportEmailAttachments.Add(stagingSupportEmailAttachment);
            this._ctx.SaveChanges();
            return stagingSupportEmailAttachment;
        }

        //public void changeStatusDiscardEmail(int id)
        //{
        //    using (var transaction = this._ctx.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            string query = string.Format("UPDATE [dbo].[StagingSupportEmail] SET status ={1}  WHERE id = {0}", id, 1);
        //            string query1 = string.Format("UPDATE [dbo].[StagingSupportEmail] SET status ={2}  WHERE id = {0}", id, 2);
        //            string query2 = string.Format("UPDATE [dbo].[StagingSupportEmail] SET status ={3}  WHERE id = {0}", id, 3);
        //            this._ctx.Database.ExecuteSqlRaw(query,query1,query2);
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
        //public void Delete(int id)
        //{
        //    try
        //    {
        //        var stagingsupportemail = this._ctx.StagingSupportEmails.FirstOrDefault(c => c.Id == id);

        //        if (stagingsupportemail != null)
        //        {
        //            this._ctx.StagingSupportEmails.Remove(stagingsupportemail);
        //            this._ctx.SaveChanges();
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
        //    }
        //}
        public StagingSupportEmailAttachment Get(int Id)
        {

            StagingSupportEmailAttachment StagingSupportEmailAttachment = this._ctx.StagingSupportEmailAttachments.FirstOrDefault(x => x.Id == Id);

            return StagingSupportEmailAttachment;
        }
  


        public List<StagingSupportEmailAttachment> GetListByid(int id)
        {
            List<StagingSupportEmailAttachment> StagingSupportEmailAttachmentList = this._ctx.StagingSupportEmailAttachments.Where(x => x.StagingSupportEmailId == id).ToList();
            return StagingSupportEmailAttachmentList;
        }

    }
}
