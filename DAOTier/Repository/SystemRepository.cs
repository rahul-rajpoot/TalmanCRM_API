using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class SystemRepository
    {
        private localdbContext _ctx;

        public SystemRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public SystemListEnvelope GetListEnvelope(SystemListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpSystemTable> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new SystemListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpSystemTable> GetQueryCriterion(SystemListHelper listHelper)
        {
            IQueryable<SpSystemTable> query = this._ctx.SpSystemTables;
            var predicate = PredicateBuilder.True<SpSystemTable>();
            if (!String.IsNullOrEmpty(listHelper.SyName))
            {
                predicate = predicate.And(p => p.SyName.Equals(listHelper.SyName));
            }
            if (listHelper.SyRecno >= 0)
            {
                predicate = predicate.And(p => p.SyRecno.Equals(listHelper.SyRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.SyName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.SyCode.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.SyDesc.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "SbRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public SpSystemTable Get(int Id)
        {

            SpSystemTable spSystemTable = this._ctx.SpSystemTables.FirstOrDefault(x => x.SyRecno == Id);
            
            return spSystemTable;
        }
        public SpSystemTable Create(SpSystemTable spSystemTable)
        {
            this._ctx.SpSystemTables.Add(spSystemTable);
            this._ctx.SaveChanges();
            return spSystemTable;
        }
        public void Update(SpSystemTable spSystemTable)
        {
            this._ctx.SpSystemTables.Update(spSystemTable);
            this._ctx.SaveChanges();
        }
    }
}
