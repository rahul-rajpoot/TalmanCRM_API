using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class CpiIncreementRepository
    {
        private localdbContext _ctx;

        public CpiIncreementRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public CpiIncreementListEnvelope GetListEnvelope(CpiIncreementListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<CpiIncreement> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new CpiIncreementListEnvelope(totalRecordCount, list);
        }
        public CpiIncreementListEnvelope GetAllList(CpiIncreementListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<CpiIncreement> list = query.ToList();

            return new CpiIncreementListEnvelope(totalRecordCount, list);
        }
        private IQueryable<CpiIncreement> GetQueryCriterion(CpiIncreementListHelper listHelper)
        {
            IQueryable<CpiIncreement> query = this._ctx.CpiIncreements;
            var predicate = PredicateBuilder.True<CpiIncreement>();
            if (listHelper.RecNo > 0)
            {
                predicate = predicate.And(p => p.RecNo.Equals(listHelper.RecNo));
            }
          /*  if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.RecNo.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.RecNo.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.RecNo.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }*/
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public CpiIncreement Get(int Id)
        {

            CpiIncreement cpiIncreement = this._ctx.CpiIncreements.FirstOrDefault(x => x.RecNo == Id);

            return cpiIncreement;
        }
        public CpiIncreement Create(CpiIncreement cpiIncreement)
        {
            this._ctx.CpiIncreements.Add(cpiIncreement);
            this._ctx.SaveChanges();
            return cpiIncreement;
        }
        public void Update(CpiIncreement cpiIncreement)
        {
            this._ctx.CpiIncreements.Update(cpiIncreement);
            this._ctx.SaveChanges();
        }
        /*public UserListEnvelope GetDropdownList()
        {
            List<SpUserTable> list = this._ctx.SpUserTables.Where(x => x.UtName == "Table Name").ToList();
            return new UserListEnvelope(list.Count, list);
        }
        public UserListEnvelope GetBudgetTupeList()
        {
            List<SpUserTable> list = this._ctx.SpUserTables.Where(x => x.UtName == "SR BUDHRS").ToList();
            return new UserListEnvelope(list.Count, list);
        }*/
        public void Delete(int RecNo)
        {
            try
            {
                var cpiIncr = this._ctx.CpiIncreements.FirstOrDefault(c => c.RecNo == RecNo);

                if (cpiIncr != null)
                {
                    this._ctx.CpiIncreements.Remove(cpiIncr);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting CpiIncreement from DB: " + e.Message, e);
            }

        }
    }
}
