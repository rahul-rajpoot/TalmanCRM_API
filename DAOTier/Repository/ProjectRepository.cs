using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.CodeAnalysis;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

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
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<SpProject> query = this._ctx.SpProjects;
            var predicate = PredicateBuilder.True<SpProject>();
            if (!String.IsNullOrEmpty(listHelper.PjNo) && listHelper.PjNo!= "undefined" && listHelper.PjNo != "null")
            {
                predicate = predicate.And(p => p.PjNo.Equals(listHelper.PjNo));
            }
            if (!String.IsNullOrEmpty(listHelper.PjName) && listHelper.PjName != "undefined" && listHelper.PjName != "null")
            {
                predicate = predicate.And(p => p.PjName.Equals(listHelper.PjName));
            }
            if (!String.IsNullOrEmpty(listHelper.PjStatus) && listHelper.PjStatus != "undefined" && listHelper.PjStatus != "null")
            {
                predicate = predicate.And(p => p.PjStatus.Equals(listHelper.PjStatus));
            }
            if (listHelper.startInDate != null && listHelper.endInDate != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.startInDate);
                DateTime endDate = DateTime.Parse(listHelper.endInDate);

                // Apply the predicate to filter projects within the specified date range
                predicate = predicate.And(p => p.PjFrdate >= fromDate && p.PjFrdate <= endDate);
                predicate = predicate.And(p => p.PjTodate >= fromDate && p.PjTodate <= endDate);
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
        public void onInactiveProject(int PjRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[SpProjects] SET pj_status ='{1}' WHERE pj_recno = {0}", PjRecno,"Inactive");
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
        public void onDefaultProject(int PjRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[SpProjects] SET pj_default ='{0}'",false);
                    this._ctx.Database.ExecuteSqlRaw(query);
                    this._ctx.SaveChanges();
                    string querys = string.Format("UPDATE [dbo].[SpProjects] SET pj_default ='{1}' WHERE pj_recno = {0}", PjRecno, true);
                    this._ctx.Database.ExecuteSqlRaw(querys);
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

        // Advance Search
        private void SetAdvancedGridFilters(ProjectListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;

            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");

            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                string param = match.Value.Trim('{', '}');
                string[] tokens = param.Split(',');

                if (tokens.Length >= 2)
                {
                    string property = tokens[0].Split(':')[1].Trim('"');
                    string value = tokens[1].Split(':')[1].Trim('"');
                    filters.Add(new GridFilter(property, "eq", value));
                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "projectNo":
                        listHelper.PjNo = filter.value;
                        break;
                    case "projectName":
                        listHelper.PjName = filter.value;
                        break;

                    case "inputDate":

                        if (filter.value != null)
                        {
                            string[] dates = filter.value.Split('-');
                            if (dates.Length == 2)
                            {
                                string startDate = dates[0];
                                string endDate = dates[1];
                                listHelper.startInDate = startDate;
                                listHelper.endInDate = endDate;
                            }
                        }
                        break;
                }
            }
        }
        public void onActiveProject(int PjRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[SpProjects] SET pj_status ='{1}' WHERE pj_recno = {0}", PjRecno, "Active");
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
        public SpProject GetByPjNo(string? pjNo)
        {
            SpProject? spProject = this._ctx.SpProjects.FirstOrDefault(x => x.PjNo == pjNo);
            return spProject;
        }
    }
}
