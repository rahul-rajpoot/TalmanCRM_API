using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;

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
        private void SetAdvancedGridFilters(ClientListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;

            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");


            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "staffCode":
                        listHelper.CuNo = filter.value;
                        break;
                    case "staffName":
                        listHelper.CuName = filter.value;
                        break;
                    default:
                        break;
                }
            }
        }
        public void Delete(int Recno)
        {
            try
            {
                var ClientSystem = this._ctx.SpClientSystems.FirstOrDefault(c => c.CsRecno == Recno);
                if (ClientSystem != null)
                {
                    this._ctx.SpClientSystems.Remove(ClientSystem);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting Client System from DB: " + e.Message, e);
            }
        }
    }
}
