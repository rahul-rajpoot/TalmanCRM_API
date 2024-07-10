using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;

namespace DAOTeir.Repository
{
    public class SoftwareMasterRepository
    {
        private localdbContext _ctx;

        public SoftwareMasterRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }


        public SoftwareMasterListEnvelope GetListEnvelope(SoftwareMasterListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpSoftwareMaster> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

            foreach (var softwaremasters in list)
            {
                SpApplication? spApplication = this._ctx.SpApplications.FirstOrDefault(x => x.AmRecno.Equals(softwaremasters.SmAmrecno));
                if (spApplication != null)
                {
                    softwaremasters.smcode = spApplication.AmCode;
                }
            }

            foreach (var softwaremasters in list)
            {
                SpStaff? spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(softwaremasters.SmOwnsfrn));
                if (spStaff != null)
                {
                    softwaremasters.tfownsfrn = spStaff.SfNo;
                }

                SpStaff? spStaff1 = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(softwaremasters.SmLcksfrn));
                if (spStaff1 != null)
                {
                    softwaremasters.tflcksfrn = spStaff1.SfNo;
                }
            }

            return new SoftwareMasterListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpSoftwareMaster> GetQueryCriterion(SoftwareMasterListHelper listHelper)
        {
            IQueryable<SpSoftwareMaster> query = this._ctx.SpSoftwareMasters;
            var predicate = PredicateBuilder.True<SpSoftwareMaster>();
            if (!String.IsNullOrEmpty(listHelper.SmInext))
            {
                predicate = predicate.And(p => p.SmInext.Equals(listHelper.SmInext));
            }
            if (listHelper.SmRecno >0)
            {
                predicate = predicate.And(p => p.SmRecno.Equals(listHelper.SmRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.SmInext.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.SmGendesc.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.SmInext.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "SmRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpSoftwareMaster Get(int Id)
        {

            SpSoftwareMaster spSoftwareMaster = this._ctx.SpSoftwareMasters.FirstOrDefault(x => x.SmRecno == Id);

            return spSoftwareMaster;
        }
        public SpSoftwareMaster Create(SpSoftwareMaster spSoftwareMaster)
        {
            this._ctx.SpSoftwareMasters.Add(spSoftwareMaster);
            this._ctx.SaveChanges();
            return spSoftwareMaster;
        }
        public void Update(SpSoftwareMaster spSoftwareMaster)
        {
            this._ctx.SpSoftwareMasters.Update(spSoftwareMaster);
            this._ctx.SaveChanges();
        }
    }
}