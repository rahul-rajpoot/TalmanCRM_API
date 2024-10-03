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
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "id" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public StagingSupportEmailAttachment Create(StagingSupportEmailAttachment stagingSupportEmailAttachment)
        {
            this._ctx.StagingSupportEmailAttachments.Add(stagingSupportEmailAttachment);
            this._ctx.SaveChanges();
            return stagingSupportEmailAttachment;
        }       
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
