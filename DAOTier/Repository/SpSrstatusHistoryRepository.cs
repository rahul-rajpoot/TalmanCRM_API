using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;

namespace DAOTeir.Repository
{
    public class SpSrstatusHistoryRepository
    {
        private localdbContext _ctx;

        public SpSrstatusHistoryRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public SpSrstatusHistoryListEnvelope GetListEnvelope(SpSrstatusHistoryListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpSrstatusHistory> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new SpSrstatusHistoryListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpSrstatusHistory> GetQueryCriterion(SpSrstatusHistoryListHelper listHelper)
        {
            IQueryable<SpSrstatusHistory> query = this._ctx.SpSrstatusHistories;
            var predicate = PredicateBuilder.True<SpSrstatusHistory>();
            
            if (listHelper.SsRecno > 0)
            {
                predicate = predicate.And(p => p.SsRecno.Equals(listHelper.SsRecno));
            }

            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "SsRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpSrstatusHistory Get(int SsRecno)
        {

            SpSrstatusHistory SpSrstatusHistory = this._ctx.SpSrstatusHistories.FirstOrDefault(x => x.SsRecno == SsRecno);

            return SpSrstatusHistory;
        }
        public SpSrstatusHistory Create(SpSrstatusHistory SpSrstatusHistory)
        {
            this._ctx.SpSrstatusHistories.Add(SpSrstatusHistory);
            this._ctx.SaveChanges();
            return SpSrstatusHistory;
        }
        public void Update(SpSrstatusHistory SpSrstatusHistory)
        {
            this._ctx.SpSrstatusHistories.Update(SpSrstatusHistory);
            this._ctx.SaveChanges();
        }
        public List<SpSrstatusHistory> getHistoryListbySRRecno(int srRecno)
        {
            List <SpSrstatusHistory> historyList = this._ctx.SpSrstatusHistories.Where(x => x.SsSrrecno.Equals(srRecno)).OrderByDescending(d=>d.SsCrdate).ToList();
            foreach (SpSrstatusHistory history in historyList)
            {
                SpStaff staff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(history.SsUplogin));
                if(staff != null)
                {
                    history.AddBy = staff.SfName;
                }
               
            }
            return historyList;
        }
    }
}