using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class SrbudgetHourRepository
    {
        private localdbContext _ctx;

        public SrbudgetHourRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public SrbudgetHourListEnvelope GetListEnvelope(SrbudgetHourListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpSrbudgetHour> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new SrbudgetHourListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpSrbudgetHour> GetQueryCriterion(SrbudgetHourListHelper listHelper)
        {
            IQueryable<SpSrbudgetHour> query = this._ctx.SpSrbudgetHours;
            var predicate = PredicateBuilder.True<SpSrbudgetHour>();
            if (!String.IsNullOrEmpty(listHelper.SbType))
            {
                predicate = predicate.And(p => p.SbType.Equals(listHelper.SbType));
            }
            if (listHelper.SbRecno >= 0)
            {
                predicate = predicate.And(p => p.SbRecno.Equals(listHelper.SbRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.SbType.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.SbUplogin.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.SbCrlogin.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "SbRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public SpSrbudgetHour Get(int Id)
        {

            SpSrbudgetHour spSrbudgetHour = this._ctx.SpSrbudgetHours.FirstOrDefault(x => x.SbRecno == Id);
            
            return spSrbudgetHour;
        }
        public SpSrbudgetHour Create(SpSrbudgetHour spSrbudgetHour)
        {
            this._ctx.SpSrbudgetHours.Add(spSrbudgetHour);
            this._ctx.SaveChanges();
            return spSrbudgetHour;
        }
        public void Update(SpSrbudgetHour spSrbudgetHour)
        {
            this._ctx.SpSrbudgetHours.Update(spSrbudgetHour);
            this._ctx.SaveChanges();
        }
        public List<SpSrbudgetHour> GetListBySrNo(int srRecno)
        {
            List<SpSrbudgetHour> spSrbudgetHourList = this._ctx.SpSrbudgetHours.Where(x => x.SbSrrecno == srRecno).ToList();
            return spSrbudgetHourList;
        }
    }
}
