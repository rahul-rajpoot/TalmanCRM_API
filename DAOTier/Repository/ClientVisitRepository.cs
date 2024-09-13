using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.IdentityModel.Tokens;

namespace DAOTeir.Repository
{
    public class ClientVisitRepository
    {
        private localdbContext _ctx;

        public ClientVisitRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ClientVisitListEnvelope GetListEnvelope(ClientVisitListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpClientVisit> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (var item in list)
            {
                SpStaff spStaffTo = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.VsSfrecno));
                if (spStaffTo != null)
                {
                    item.staff = spStaffTo.SfName;
                }
            }
                return new ClientVisitListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpClientVisit> GetQueryCriterion(ClientVisitListHelper listHelper)
        {
            IQueryable<SpClientVisit> query = this._ctx.SpClientVisits;
            var predicate = PredicateBuilder.True<SpClientVisit>();
            if (!String.IsNullOrEmpty(listHelper.VsNotes))
            {
                predicate = predicate.And(p => p.VsRecno.Equals(listHelper.VsNotes));
            }


            if (listHelper.VsCurecno > 0)
            {
                predicate = predicate.And(p => p.VsCurecno.Equals(listHelper.VsCurecno));
            }
            if (listHelper.VsSfrecno > 0)
            {
                predicate = predicate.And(p => p.VsSfrecno.Equals(listHelper.VsSfrecno));
            }

            if (listHelper.VsRecno > 0)
            {
                predicate = predicate.And(p => p.VsRecno.Equals(listHelper.VsRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.VsNotes.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.VsNotes.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.VsNotes.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "VsRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpClientVisit Get(int Id)
        {

            SpClientVisit spClientVisit = this._ctx.SpClientVisits.FirstOrDefault(x => x.VsRecno == Id);

            return spClientVisit;
        }
        public SpClientVisit Create(SpClientVisit spClientVisit)
        {
            this._ctx.SpClientVisits.Add(spClientVisit);
            this._ctx.SaveChanges();
            return spClientVisit;
        }
        public void Update(SpClientVisit spClientVisit)
        {
            this._ctx.SpClientVisits.Update(spClientVisit);
            this._ctx.SaveChanges();
        }
    }
}