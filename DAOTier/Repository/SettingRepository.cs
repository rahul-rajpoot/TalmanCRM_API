using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace DAOTier.Repository
{
    public class SettingRepository
    {
        private localdbContext _ctx;

        public SettingRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public SettingListEnvelope GetListEnvelope(SettingListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Setting> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new SettingListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Setting> GetQueryCriterion(SettingListHelper listHelper)
        {
            IQueryable<Setting> query = this._ctx.Settings;
            var predicate = PredicateBuilder.True<Setting>();

            
            if (!String.IsNullOrEmpty(listHelper.NextSiteId))
            {
                predicate = predicate.And(p => p.NextSiteId.Contains(listHelper.NextSiteId));
            }

            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Setting Get(int recNo)
        {
            return this._ctx.Settings.FirstOrDefault(x => x.Recno == recNo);
        }
        public void Create(Setting setting)
        {
            this._ctx.Settings.Add(setting);
            this._ctx.SaveChanges();
        }

        public void Update(Setting setting)
        {
            this._ctx.Settings.Update(setting);
            this._ctx.SaveChanges();
        }
    }
}
