using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;

namespace DAOTeir.Repository
{
    public class ModStatusHistoryRepository
    {
        private localdbContext _ctx;

        public ModStatusHistoryRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ModStatusHistoryListEnvelope GetListEnvelope(ModStatusHistoryListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpModStatusHistory> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (var item in list)
            {
                SpStaff spStaffTo = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.ShRecno));
                if (spStaffTo != null)
                {
                    //item.staff = spStaffTo.SfName;
                }
            }
            return new ModStatusHistoryListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpModStatusHistory> GetQueryCriterion(ModStatusHistoryListHelper listHelper)
        {
            IQueryable<SpModStatusHistory> query = this._ctx.SpModStatusHistories;
            var predicate = PredicateBuilder.True<SpModStatusHistory>();
            if (!String.IsNullOrEmpty(listHelper.ShNotes))
            {
                predicate = predicate.And(p => p.ShRecno.Equals(listHelper.ShNotes));
            }


            if (listHelper.ShRecno > 0)
            {
                predicate = predicate.And(p => p.ShRecno.Equals(listHelper.ShRecno));
            }

            if (listHelper.ShRecno > 0)
            {
                predicate = predicate.And(p => p.ShRecno.Equals(listHelper.ShRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.ShNotes.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.ShNotes.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.ShNotes.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "ShRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpModStatusHistory Get(int Id)
        {

            SpModStatusHistory spModStatusHistory = this._ctx.SpModStatusHistories.FirstOrDefault(x => x.ShRecno == Id);

            return spModStatusHistory;
        }
        public SpModStatusHistory Create(SpModStatusHistory spModStatusHistory)
        {
            this._ctx.SpModStatusHistories.Add(spModStatusHistory);
            this._ctx.SaveChanges();
            return spModStatusHistory;
        }
        public void Update(SpModStatusHistory spModStatusHistory)
        {
            this._ctx.SpModStatusHistories.Update(spModStatusHistory);
            this._ctx.SaveChanges();
        }
        public List<SpModStatusHistory> getHistoryListbyMoRecno(int moRecno)
        {
            List <SpModStatusHistory> historyList = this._ctx.SpModStatusHistories.Where(x => x.ShMorecno.Equals(moRecno)).OrderByDescending(d=>d.ShCrdate).ToList();
            foreach (SpModStatusHistory history in historyList)
            {
                SpStaff staff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(history.ShAsgsfrn));
                if(staff != null)
                {
                    history.AddBy = staff.SfName;
                }
               
            }
            return historyList;
        }
    }
}