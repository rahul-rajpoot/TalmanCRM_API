using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;
using DAOTeir.ListHelpers;
using Microsoft.EntityFrameworkCore;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;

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
            this.SetAdvancedGridFilters(listHelper);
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
            if (!String.IsNullOrEmpty(listHelper.MrRelno))
            {
                predicate = predicate.And(p => p.MrRelno.Equals(listHelper.MrRelno));
            }
            if (!String.IsNullOrEmpty(listHelper.MrType))
            {
                predicate = predicate.And(p => p.MrType.Equals(listHelper.MrType));
            }

            if (listHelper.ReleaseDateRangeStart != null && listHelper.ReleaseDateRangeEnd != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.ReleaseDateRangeStart);
                DateTime endDate = DateTime.Parse(listHelper.ReleaseDateRangeEnd);

                predicate = predicate.And(p => p.MrReldate >= fromDate && p.MrReldate <= endDate);
            }

            if (listHelper.ActiveDateRangeStart != null && listHelper.ActiveDateRangeEnd != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.ActiveDateRangeStart);
                DateTime endDate = DateTime.Parse(listHelper.ActiveDateRangeEnd);

                predicate = predicate.And(p => p.MrActdate >= fromDate && p.MrActdate <= endDate);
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
        public SpMajorRelease GetRealNo(string RealNo)
        {
            SpMajorRelease spMajorRelease = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRelno == RealNo);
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

        public bool SaveTinFile(byte[] fileName, int recNo)
        {
            var result = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno == recNo);
            if (result != null)
            {
                result.FinalizeTinFile = fileName;
                result.Status = 3;
                this._ctx.Entry(result).State = EntityState.Modified;
                this._ctx.Entry(result).Property(e => e.MrRecno).IsModified = false;
                this._ctx.SaveChanges();
                return true;
            }
            return false;
        }

        public SpMajorRelease GetTinFile(int recNo)
        {
            if (recNo != 0) 
            {
                var result = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno == recNo);
                if (result != null)
                {
                    return result;
                }   
            }
            return null;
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

        public List<SpMajorRelease> GetList()
        {
            var query = from mr in this._ctx.SpMajorReleases
                        join rs in this._ctx.SpReleaseSoftwares
                            on mr.MrRecno equals rs.RsMrrecno
                        join sm in this._ctx.SpSoftwareMasters
                            on rs.RsSmrecno equals sm.SmRecno
                        select new
                        {
                            //SoftwareMaster = sm,
                            MajorRelease = mr,
                            //ReleaseSoftware = rs
                        };

            var queryResults = query.ToList();
            // Now, if you want to return a list of SpSoftwareMaster objects:
            List<SpMajorRelease> results = queryResults
                                              .Select(result => result.MajorRelease)
                                              .ToList();
            results = results.OrderByDescending(x => x.MrReldate).ToList();
            return results;

        }
        public void changeStatusSheduled(int mrRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[spMajorReleases] SET status = 1 WHERE mr_recno = {0}", mrRecno);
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
        public void changeStatusCancelled(int mrRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[spMajorReleases] SET status = 2 WHERE mr_recno = {0}", mrRecno);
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
        public void changeStatusReleased(int mrRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[spMajorReleases] SET status = 3 WHERE mr_recno = {0}", mrRecno);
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
        public MajorReleaseListEnvelope FullList(MajorReleaseListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpMajorRelease> list = query.ToList();

            return new MajorReleaseListEnvelope(totalRecordCount, list);
        }

        private void SetAdvancedGridFilters(MajorReleaseListHelper listHelper)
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

                    case "mrRelno":
                        listHelper.MrRelno = filter.value == "null" ? null : filter.value;
                        break;
                    case "mrType":
                        listHelper.MrType = filter.value == "null" ? null : filter.value;
                        break;

                    case "ReleaseDate":

                        if (filter.value != null)
                        {
                            string[] dates = filter.value.Split('-');
                            if (dates.Length == 2)
                            {
                                string releaseFromDateRange = dates[0];
                                string releaseToDateRange = dates[1];

                                listHelper.ReleaseDateRangeStart = releaseFromDateRange;
                                listHelper.ReleaseDateRangeEnd = releaseToDateRange;
                            }
                        }
                        break;
                    case "ReleaseActiveDate":

                        if (filter.value != null)
                        {
                            string[] dates = filter.value.Split('-');
                            if (dates.Length == 2)
                            {
                                string activeFromDateRange = dates[0];
                                string activeToDateRange = dates[1];

                                listHelper.ActiveDateRangeStart = activeFromDateRange;
                                listHelper.ActiveDateRangeEnd = activeToDateRange;
                            }
                        }
                        break;

                    default:
                        break;
                }
            }

        }
    }
}