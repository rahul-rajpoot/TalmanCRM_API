using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace DAOTier.Repository
{
    public class SupportIssueActivityRepository
    {
        private localdbContext _ctx;

        public SupportIssueActivityRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public SupportIssueActivityListEnvelope GetListEnvelope(SupportIssueActivityListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Supportissueactivity> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new SupportIssueActivityListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Supportissueactivity> GetQueryCriterion(SupportIssueActivityListHelper listHelper)
        {
            IQueryable<Supportissueactivity> query = this._ctx.Supportissueactivities;
            var predicate = PredicateBuilder.True<Supportissueactivity>();

            if (listHelper.Recno > 0)
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.Recno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Supportissueactivity Get(int recNo)
        {
            return this._ctx.Supportissueactivities.FirstOrDefault(x => x.Recno == recNo);
        }

        public void Create(Supportissueactivity supportissueactivity)

        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.Supportissueactivities.Add(supportissueactivity);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Site. Error: {0}", ex.Message));
                }
            }
        }

        public void Update(Supportissueactivity supportissueactivity)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.Supportissueactivities.Update(supportissueactivity);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Site. Error: {0}", ex.Message));
                }
            }
        }
    }
}
