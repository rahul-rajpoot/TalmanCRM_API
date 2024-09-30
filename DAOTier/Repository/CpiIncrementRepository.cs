using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;

namespace DAOTeir.Repository
{
    public class CpiIncreementRepository
    {
        private localdbContext _ctx;

        public CpiIncreementRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public CpiIncrementListEnvelope GetListEnvelope(CpiIncrementListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<CpiIncrement> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (var item in list)
            {
                SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.ClientRecNo));
                if (spClient != null)
                {
                    item.name = spClient.CuName;
                }
            }
            if (listHelper.orderByParam == "clientRecNo")
            {
                list = listHelper.isSortOrderDescending == true ? list.OrderByDescending(x => x.name).ToList() : list.OrderBy(x => x.name).ToList();
            }
            return new CpiIncrementListEnvelope(totalRecordCount, list);
        }
        public CpiIncrementListEnvelope GetAllList(CpiIncrementListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<CpiIncrement> list = query.ToList();

            return new CpiIncrementListEnvelope(totalRecordCount, list);
        }
        private IQueryable<CpiIncrement> GetQueryCriterion(CpiIncrementListHelper listHelper)
        {
            IQueryable<CpiIncrement> query = this._ctx.CpiIncrements;
            var predicate = PredicateBuilder.True<CpiIncrement>();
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
        public CpiIncrement Get(int Id)
        {
            CpiIncrement? cpiIncreement = this._ctx.CpiIncrements.Where(x => x.RecNo == Id).AsNoTracking().FirstOrDefault();
            return cpiIncreement;
        }
        public CpiIncrement GetByYear(int? Year)
        {
            CpiIncrement? cpiIncreement = this._ctx.CpiIncrements.FirstOrDefault(x => x.Years == Year && (x.ClientRecNo == 0 || x.ClientRecNo == null));
            return cpiIncreement;
        }
        public CpiIncrement GetByYearAndClientRecno(int? Year, int? clientRecno)
        {
            CpiIncrement? cpiIncreement = this._ctx.CpiIncrements.FirstOrDefault(x => x.Years == Year && x.ClientRecNo == clientRecno);
            return cpiIncreement;
        }
        public CpiIncrement Create(CpiIncrement cpiIncreement)
        {
            this._ctx.CpiIncrements.Add(cpiIncreement);
            this._ctx.SaveChanges();
            return cpiIncreement;
        }
        public void Update(CpiIncrement cpiIncreement)
        {
            this._ctx.CpiIncrements.Update(cpiIncreement);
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
                var cpiIncr = this._ctx.CpiIncrements.FirstOrDefault(c => c.RecNo == RecNo);

                if (cpiIncr != null)
                {
                    this._ctx.CpiIncrements.Remove(cpiIncr);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting CpiIncrement from DB: " + e.Message, e);
            }

        }
    }
}
