using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace DAOTier.Repository
{
    public class SiteChangeLogRepository
    {
        private localdbContext _ctx;

        public SiteChangeLogRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public SiteChangeLogListEnvelope GetListEnvelope(SiteChangeLogListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Sitechangelog> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new SiteChangeLogListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Sitechangelog> GetQueryCriterion(SiteChangeLogListHelper listHelper)
        {
            IQueryable<Sitechangelog> query = this._ctx.Sitechangelogs;
            var predicate = PredicateBuilder.True<Sitechangelog>();

            if (listHelper.Recno > 0)
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.Recno));
            }
            if (!String.IsNullOrEmpty(listHelper.SiteId))
            {
                predicate = predicate.And(p => p.SiteId.Contains(listHelper.SiteId));
            }

            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Sitechangelog Get(int recNo)
        {
            return this._ctx.Sitechangelogs.FirstOrDefault(x => x.Recno == recNo);
        }

        public Sitechangelog GetSiteId(string siteId)
        {
            return this._ctx.Sitechangelogs.FirstOrDefault(x => x.SiteId == siteId);
        }

        public void Create(Sitechangelog sitechangelog)
        {
            this._ctx.Sitechangelogs.Add(sitechangelog);
            this._ctx.SaveChanges();
        }

        public void Update(Sitechangelog sitechangelog)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.Sitechangelogs.Update(sitechangelog);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Site change log. Error: {0}", ex.Message));
                }
            }
        }
    }
}
