using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.EntityFrameworkCore;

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
                    application.pjName = spProject.PjName;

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
                predicate = predicate.And(p => p.AmCode.Contains(listHelper.QuickSearch.ToLower()) || p.AmCode.Contains(listHelper.QuickSearch)
                || p.AmGendesc.Contains(listHelper.QuickSearch.ToLower()) || p.AmGendesc.Contains(listHelper.QuickSearch)
                || p.AmDetdesc.Contains(listHelper.QuickSearch.ToLower()) || p.AmDetdesc.Contains(listHelper.QuickSearch));


                //predicate = predicate.And(p => p.CsSystype.Contains(listHelper.QuickSearch.ToLower()) || p.CsSystype.Contains(listHelper.QuickSearch) || p.CsDesc.Contains(listHelper.QuickSearch.ToLower()) || p.CsDesc.Contains(listHelper.QuickSearch));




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
        public void onActiveApplication(int AmRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[spApplications] SET status ='{1}' WHERE am_recno = {0}", AmRecno, 1);
                    this._ctx.Database.ExecuteSqlRaw(query);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while updating status in DB: " + e.StackTrace);
                }
            }
        }
        public void onInactiveApplication(int AmRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[spApplications] SET status ='{1}' WHERE am_recno = {0}", AmRecno, 2);
                    this._ctx.Database.ExecuteSqlRaw(query);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while updating status in DB: " + e.StackTrace);
                }
            }
        }
        public SpApplication GetByCode(string? Code)
        {
            SpApplication? application = this._ctx.SpApplications.FirstOrDefault(x => x.AmCode == Code);
            return application;
        }
    }
}
