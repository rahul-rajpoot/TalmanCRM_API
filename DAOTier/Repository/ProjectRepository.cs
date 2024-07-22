using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.CodeAnalysis;

namespace DAOTeir.Repository
{
    public class ProjectRepository
    {
        private localdbContext _ctx;

        public ProjectRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ProjectListEnvelope GetListEnvelope(ProjectListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpProject> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new ProjectListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpProject> GetQueryCriterion(ProjectListHelper listHelper)
        {
            IQueryable<SpProject> query = this._ctx.SpProjects;
            var predicate = PredicateBuilder.True<SpProject>();
            if (!String.IsNullOrEmpty(listHelper.PjNo) && listHelper.PjNo!= "undefined")
            {
                predicate = predicate.And(p => p.PjNo.Equals(listHelper.PjNo));
            }
            if (listHelper.PjRecno > 0)
            {
                predicate = predicate.And(p => p.PjRecno.Equals(listHelper.PjRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.PjNo.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.PjName.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "PjRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpProject Get(string? Id)
        {

            SpProject spProject = this._ctx.SpProjects.FirstOrDefault(x => x.PjNo == Id);
            
            return spProject;
        }
        public SpProject Create(SpProject spProject)
        {
            this._ctx.SpProjects.Add(spProject);
            this._ctx.SaveChanges();
            return spProject;
        }
        public void Update(SpProject spProject)
        {
            this._ctx.SpProjects.Update(spProject);
            this._ctx.SaveChanges();
        }

        public ProjectListEnvelope GetDropdownList()
        {
            List<SpProject> list = this._ctx.SpProjects.ToList();
            return new ProjectListEnvelope(list.Count, list);
        }
        public void Delete(int pjRecno)
        {
            try
            {
                var project = this._ctx.SpProjects.FirstOrDefault(c => c.PjRecno == pjRecno);

                if (project != null)
                {
                    this._ctx.SpProjects.Remove(project);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting project from DB: " + e.Message, e);
            }
        }

        public SpProject Get(int PjRecno)
        {
            throw new NotImplementedException();
        }
    }
}
