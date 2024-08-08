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
    public class StagingSupportEmailRepository
    {
        private localdbContext _ctx;
        public StagingSupportEmailRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public StagingSupportEmailListEnvelope GetListEnvelope(StagingSupportEmailListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<StagingSupportEmail> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new StagingSupportEmailListEnvelope(totalRecordCount, list);
        }

        private IQueryable<StagingSupportEmail> GetQueryCriterion(StagingSupportEmailListHelper listHelper)
        {
            IQueryable<StagingSupportEmail> query = this._ctx.StagingSupportEmails;
            var predicate = PredicateBuilder.True<StagingSupportEmail>();
            if (listHelper.Status >= 0)
            {
                predicate = predicate.And(p => p.Status.Equals(listHelper.Status));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Id" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public StagingSupportEmail Create(StagingSupportEmail stagingSupportEmail)
        {
            this._ctx.StagingSupportEmails.Add(stagingSupportEmail);
            this._ctx.SaveChanges();
            return stagingSupportEmail;
        }

        public void changeStatusDiscardEmail(int id)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[StagingSupportEmail] SET status ={1}  WHERE id = {0}", id, 1);
                    string query1 = string.Format("UPDATE [dbo].[StagingSupportEmail] SET status ={2}  WHERE id = {0}", id, 2);
                    string query2 = string.Format("UPDATE [dbo].[StagingSupportEmail] SET status ={3}  WHERE id = {0}", id, 3);
                    this._ctx.Database.ExecuteSqlRaw(query,query1,query2);
                    this._ctx.SaveChanges();
                    transaction.Commit();

                }


                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while updating status in DB: " + e.StackTrace);
                }
            }
        }
        public void Delete(int id)
        {
            try
            {
                var stagingsupportemail = this._ctx.StagingSupportEmails.FirstOrDefault(c => c.Id == id);

                if (stagingsupportemail != null)
                {
                    this._ctx.StagingSupportEmails.Remove(stagingsupportemail);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }
        }
    }
}
