using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;

namespace DAOTeir.Repository
{
    public class MajorReleaseRepository
    {
        private localdbContext _ctx;

        public MajorReleaseRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public MajorReleaseListEnvelope GetListEnvelope(MajorReleaseListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpMajorRelease> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

            return new MajorReleaseListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpMajorRelease> GetQueryCriterion(MajorReleaseListHelper listHelper)
        {
            IQueryable<SpMajorRelease> query = this._ctx.SpMajorReleases;
            var predicate = PredicateBuilder.True<SpMajorRelease>();
            if (!String.IsNullOrEmpty(listHelper.MrRelno))
            {
                predicate = predicate.And(p => p.MrRelno.Equals(listHelper.MrRelno));
            }
            if (listHelper.MrRecno > 0)
            {
                predicate = predicate.And(p => p.MrRecno.Equals(listHelper.MrRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.MrRelno.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.MrType.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.MrGendesc.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "MrRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpMajorRelease Get(int Id)
        {

            SpMajorRelease spMajorRelease = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno == Id);

            return spMajorRelease;
        }
        public SpMajorRelease Create(SpMajorRelease spMajorRelease)
        {
            this._ctx.SpMajorReleases.Add(spMajorRelease);
            this._ctx.SaveChanges();
            return spMajorRelease;
        }
        public void Update(SpMajorRelease spMajorRelease)
        {
            this._ctx.SpMajorReleases.Update(spMajorRelease);
            this._ctx.SaveChanges();
        }
        public MajorReleaseListEnvelope GetDropdownList()
        {
            List<SpMajorRelease> list = this._ctx.SpMajorReleases.ToList();
            return new MajorReleaseListEnvelope(list.Count, list); ;
        }

        public void Delete(int mrRecno)
        {
            try
            {
                var majorRelease = this._ctx.SpMajorReleases.FirstOrDefault(c => c.MrRecno == mrRecno);

                if (majorRelease != null)
                {
                    this._ctx.SpMajorReleases.Remove(majorRelease);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting Major Release from DB: " + e.Message, e);
            }
        }
        public MajorReleaseListEnvelope GetDropdownListNo()
        {
            List<SpMajorRelease> list = this._ctx.SpMajorReleases.ToList();
            return new MajorReleaseListEnvelope(list.Count, list);
        }
    }
}