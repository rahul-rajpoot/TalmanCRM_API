using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;

namespace DAOTeir.Repository
{
    public class ApplicationRepository
    {
        private localdbContext _ctx;

        public ApplicationRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ApplicationListEnvelope GetListEnvelope(ApplicationListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpApplication> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

            foreach (SpApplication application in list)
            {
                SpProject spProject = this._ctx.SpProjects.FirstOrDefault(x => x.PjRecno.Equals(application.AmPjrecno));
                if (spProject != null)
                {
                    application.pjno = spProject.PjNo;

                }

            }

            return new ApplicationListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpApplication> GetQueryCriterion(ApplicationListHelper listHelper)
        {
            IQueryable<SpApplication> query = this._ctx.SpApplications;
            var predicate = PredicateBuilder.True<SpApplication>();
            if (!String.IsNullOrEmpty(listHelper.AmCode))
            {
                predicate = predicate.And(p => p.AmCode.Equals(listHelper.AmCode));
            }
            if (listHelper.AmRecno > 0)
            {
                predicate = predicate.And(p => p.AmRecno.Equals(listHelper.AmRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.AmCode.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.AmGendesc.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.AmLangtyp.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "AmRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpApplication Get(int Id)
        {

            SpApplication spApplication = this._ctx.SpApplications.FirstOrDefault(x => x.AmRecno == Id);

            return spApplication;
        }
        public SpApplication Create(SpApplication spApplication)
        {
            this._ctx.SpApplications.Add(spApplication);
            this._ctx.SaveChanges();
            return spApplication;
        }
        public void Update(SpApplication spApplication)
        {
            this._ctx.SpApplications.Update(spApplication);
            this._ctx.SaveChanges();
        }
        public void Delete(int AmRecno)
        {
            try
            {
                var application = this._ctx.SpApplications.FirstOrDefault(c => c.AmRecno == AmRecno);

                if (application != null)
                {
                    this._ctx.SpApplications.Remove(application);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }
        }
        public ApplicationListEnvelope GetDropdownList()
        {
            List<SpApplication> list = this._ctx.SpApplications.ToList();
            return new ApplicationListEnvelope(list.Count, list);
        }
        public ApplicationListEnvelope GetDropdownAppList()
        {
            List<SpApplication> list = this._ctx.SpApplications.ToList();
            return new ApplicationListEnvelope(list.Count, list);
        }
    }
}
