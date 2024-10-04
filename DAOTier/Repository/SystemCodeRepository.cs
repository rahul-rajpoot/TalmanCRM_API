using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.CodeAnalysis;

namespace DAOTeir.Repository
{
    public class SystemCodeRepository
    {
        private localdbContext _ctx;

        public SystemCodeRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public SystemCodeListEnvelope GetListEnvelope(SystemCodeListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpClientSystem> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

            foreach (SpClientSystem systemCodes in list)
            {
                SpClient? spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(systemCodes.CsCurecno));
                if (spClient != null)
                {
                    systemCodes.ClientName = spClient.CuName;
                    systemCodes.ClientCode = spClient.CuNo;

                }
            }

            foreach (SpClientSystem systemCodes in list)
            {
                SpApplication? spApplication = this._ctx.SpApplications.FirstOrDefault(x => x.AmRecno.Equals(systemCodes.CsAmrecno));
                if (spApplication != null)
                {
                    systemCodes.ApplicationCode = spApplication.AmCode;
                    systemCodes.ApplicationDesc = spApplication.AmGendesc;
                }
            }
            if (listHelper.orderByParam == "csRecno")
            {
                list = listHelper.isSortOrderDescending == true ? list.OrderByDescending(x => x.ClientName).ToList() : list.OrderBy(x => x.ClientName).ToList();
            }
            //foreach (SpClientSystem systemCodes in list)
            //{
            //    SpUserTable? user = this._ctx.SpUserTables.FirstOrDefault(x => x.UtRecno.Equals(systemCodes.CsRecno));
            //    if (user != null)
            //    {
            //        systemCodes.SystemTypeDesc = user.UtDesc;
            //    }
            //}

            return new SystemCodeListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpClientSystem> GetQueryCriterion(SystemCodeListHelper listHelper)
        {
            IQueryable<SpClientSystem> query = this._ctx.SpClientSystems;
            var predicate = PredicateBuilder.True<SpClientSystem>();
            if (!String.IsNullOrEmpty(listHelper.CsSystem) && listHelper.CsSystem != "undefined")
            {
                predicate = predicate.And(p => p.CsRecno.Equals(listHelper.CsRecno));
            }
            if (listHelper.CsRecno > 0)
            {
                predicate = predicate.And(p => p.CsRecno.Equals(listHelper.CsRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.CsSystype.Contains(listHelper.QuickSearch.ToLower()) || p.CsSystype.Contains(listHelper.QuickSearch) || p.CsDesc.Contains(listHelper.QuickSearch.ToLower()) || p.CsDesc.Contains(listHelper.QuickSearch)
                || p.CsSystem.Contains(listHelper.QuickSearch.ToLower()) || p.CsSystem.Contains(listHelper.QuickSearch));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "CsRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpClientSystem Get(string? Id)
        {

            SpClientSystem spClientSystem = this._ctx.SpClientSystems.FirstOrDefault(x => x.CsSystem == Id);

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

        public SystemCodeListEnvelope GetDropdownList()
        {
            List<SpClientSystem> list = this._ctx.SpClientSystems.ToList();
            return new SystemCodeListEnvelope(list.Count, list);
        }
        public void Delete(int csRecno)
        {
            try
            {
                var systemcode = this._ctx.SpClientSystems.FirstOrDefault(c => c.CsRecno == csRecno);

                if (systemcode != null)
                {
                    this._ctx.SpClientSystems.Remove(systemcode);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting System Code from DB: " + e.Message, e);
            }
        }

        public SpClientSystem Get(int csRecno)
        {
            throw new NotImplementedException();
        }
        public SpClientSystem GetBySysCode(string? Code)
        {
            SpClientSystem? spClientSystem = this._ctx.SpClientSystems.FirstOrDefault(x => x.CsSystem == Code);
            return spClientSystem;
        }
    }
}
