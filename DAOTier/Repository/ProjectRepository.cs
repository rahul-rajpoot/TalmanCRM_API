using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.CodeAnalysis;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;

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
            if (!String.IsNullOrEmpty(listHelper.PjNo) && listHelper.PjNo!= "undefined")
            {
                predicate = predicate.And(p => p.PjNo.Equals(listHelper.PjNo));
            }
            if (!String.IsNullOrEmpty(listHelper.PjName) && listHelper.PjName != "undefined")
            {
                predicate = predicate.And(p => p.PjName.Equals(listHelper.PjName));
            }
            if (!String.IsNullOrEmpty(listHelper.PjDesc) && listHelper.PjDesc != "undefined")
            {
                predicate = predicate.And(p => p.PjDesc.Equals(listHelper.PjDesc));
            }
            DateTime minSqlDate = new DateTime(1753, 1, 1);
            DateTime maxSqlDate = new DateTime(9999, 12, 31);

            if (listHelper.PjFrdate != null && listHelper.PjFrdate >= minSqlDate && listHelper.PjFrdate <= maxSqlDate)
            {
                predicate = predicate.And(p => p.PjFrdate >= listHelper.PjFrdate);
            }

            if (listHelper.PjTodate != null && listHelper.PjTodate >= minSqlDate && listHelper.PjTodate <= maxSqlDate)
            {
                predicate = predicate.And(p => p.PjTodate <= listHelper.PjTodate);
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
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                    if (tokens.Length < 3) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));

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
                    case "fromDate":
                        if (DateTime.TryParse(filter.value, out DateTime fromDate))
                            listHelper.PjFrdate = fromDate;
                        break;
                    case "toDate":
                        if (DateTime.TryParse(filter.value, out DateTime toDate))
                            listHelper.PjTodate = toDate;
                        break; ;
                    case "Desc":
                        listHelper.PjDesc = filter.value;
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
