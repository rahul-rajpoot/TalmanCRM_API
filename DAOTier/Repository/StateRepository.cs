using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;

namespace DAOTier.Repository
{
    public class StateRepository
    {
        private localdbContext _ctx;

        public StateRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public StateListEnvelope GetListEnvelope(StateListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<State> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new StateListEnvelope(totalRecordCount, list);
        }
        public IQueryable<State> GetQueryCriterion(StateListHelper listHelper)
        {
            IQueryable<State> query = this._ctx.States;
            var predicate = PredicateBuilder.True<State>();

            if (listHelper.Id > 0)
            {
                predicate = predicate.And(p => p.Id.Equals(listHelper.Id));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Id" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public State Get(int id)
        {
            return this._ctx.States.FirstOrDefault(x => x.Id == id);
        }
        public void Create(State state)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.States.Add(state);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating State. Error: {0}", ex.Message));
                }
            }
        }

        public void Update(State state)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.States.Update(state);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Item. Error: {0}", ex.Message));
                }
            }
        }
        public StateListEnvelope GetDropdownList()
        {
            string query = string.Format("SELECT state, id, suburb, postcode, country, loc_code, depot FROM state WHERE state IS NOT NULL");
            List<State> list = this._ctx.States.FromSqlRaw<State>(query).ToList();
            list = list.DistinctBy(m => m.State1).ToList();
            return new StateListEnvelope(list.Count, list);
        }
    }
}
