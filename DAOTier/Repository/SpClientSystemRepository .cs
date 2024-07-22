using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class SpClientSystemRepository
    {
        private localdbContext _ctx;

        public SpClientSystemRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public SpClientSystemListEnvelope GetListEnvelope(SpClientSystemListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpClientSystem> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new SpClientSystemListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpClientSystem> GetQueryCriterion(SpClientSystemListHelper listHelper)
        {
            IQueryable<SpClientSystem> query = this._ctx.SpClientSystems;
            var predicate = PredicateBuilder.True<SpClientSystem>();
            if (!String.IsNullOrEmpty(listHelper.CsSystype))
            {
                predicate = predicate.And(p => p.CsSystype.Equals(listHelper.CsSystype));
            }
            if (listHelper.CsRecno > 0)
            {
                predicate = predicate.And(p => p.CsRecno.Equals(listHelper.CsRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.CsSystype.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "CsRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;          
        }
        public SpClientSystem Get(int CsRecno)
        {
            SpClientSystem spClientSystem = this._ctx.SpClientSystems.FirstOrDefault(x => x.CsRecno == CsRecno);    
            return spClientSystem;
        }
        public SpClientSystem Create(SpClientSystem spClientSystem)
        {
            this._ctx.SpClientSystems.Add(spClientSystem);
            this._ctx.SaveChanges();
            return spClientSystem;
        }
        public void Update(SpClientSystem spClientSystem)
        {
            this._ctx.SpClientSystems.Update(spClientSystem);
            this._ctx.SaveChanges();
        }
        public List<SpClientSystem> GetListBySrNo(int srNo)
        {
            List<SpClientSystem> spClientSystemList = this._ctx.SpClientSystems.Where(x => x.CsRecno == srNo).ToList();
            return spClientSystemList;
        }
    }
}
