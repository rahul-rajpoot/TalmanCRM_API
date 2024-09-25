using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class ReleaseSoftwareRepository
    {
        private localdbContext _ctx;

        public ReleaseSoftwareRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ReleaseSoftwareListEnvelope GetListEnvelope(ReleaseSoftwareListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpReleaseSoftware> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

            foreach (var releasesoftwares in list)
            {
                SpMajorRelease? SpMajorRelease = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno.Equals(releasesoftwares.RsMrrecno));
                if (SpMajorRelease != null)
                {
                    releasesoftwares.MajorReleaseRelno = SpMajorRelease.MrRelno;
                    releasesoftwares.MajorReleaseReldate = SpMajorRelease.MrReldate;
                }
            }
            return new ReleaseSoftwareListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpReleaseSoftware> GetQueryCriterion(ReleaseSoftwareListHelper listHelper)
        {
            IQueryable<SpReleaseSoftware> query = this._ctx.SpReleaseSoftwares;
            var predicate = PredicateBuilder.True<SpReleaseSoftware>();
            if (listHelper.RsSmrecno > 0)
            {
                predicate = predicate.And(p => p.RsSmrecno.Equals(listHelper.RsSmrecno));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "rsRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public SpReleaseSoftware Get(int rsRecno)
        {
            SpReleaseSoftware SpReleaseSoftware = this._ctx.SpReleaseSoftwares.FirstOrDefault(x => x.RsRecno == rsRecno);
            return SpReleaseSoftware;
        }
        public SpReleaseSoftware Create(SpReleaseSoftware spReleaseSoftware)
        {
            this._ctx.SpReleaseSoftwares.Add(spReleaseSoftware);
            this._ctx.SaveChanges();
            return spReleaseSoftware;
        }
        public void Update(SpReleaseSoftware spReleaseSoftware)
        {
            this._ctx.SpReleaseSoftwares.Update(spReleaseSoftware);
            this._ctx.SaveChanges();
        }
    }
}
