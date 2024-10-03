using DAOTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DAOTier.Repository
{
    public class StagingSupportEmailRepository
    {
        private localdbContext _ctx;
        public StagingSupportEmailRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public StagingSupportEmailListEnvelope GetListEnvelope(StagingSupportEmailListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<StagingSupportEmail> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new StagingSupportEmailListEnvelope(totalRecordCount, list);
        }

        private IQueryable<StagingSupportEmail> GetQueryCriterion(StagingSupportEmailListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<StagingSupportEmail> query = this._ctx.StagingSupportEmails;
            var predicate = PredicateBuilder.True<StagingSupportEmail>();
            if (!String.IsNullOrEmpty(listHelper.Subject))
            {
                predicate = predicate.And(p => p.Subject.Contains(listHelper.Subject));
            }
            if (!String.IsNullOrEmpty(listHelper.FromEmail))
            {
                predicate = predicate.And(p => p.FromEmail.Contains(listHelper.FromEmail) || p.FromName.Contains(listHelper.FromEmail));
            }
            if (!String.IsNullOrEmpty(listHelper.ToEmail))
            {
                predicate = predicate.And(p => p.ToEmail.Contains(listHelper.ToEmail));
            }
            if (!String.IsNullOrEmpty(listHelper.CcEmail))
            {
                predicate = predicate.And(p => p.CcEmail.Contains(listHelper.CcEmail));
            }
            if (listHelper.Status >= 0)
            {
                predicate = predicate.And(p => p.Status.Equals(listHelper.Status));
            }
            if (listHelper.StagingTimeFromDate != null && listHelper.StagingTimeEndDate != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.StagingTimeFromDate);
                DateTime endDate = DateTime.Parse(listHelper.StagingTimeEndDate);

                predicate = predicate.And(p => p.StagingTime >= fromDate && p.StagingTime <= endDate);
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.FromEmail.Contains(listHelper.QuickSearch.ToLower()) || p.FromEmail.Contains(listHelper.QuickSearch) || p.ToEmail.Contains(listHelper.QuickSearch.ToLower()) || p.ToEmail.Contains(listHelper.QuickSearch)
                || p.CcEmail.Contains(listHelper.QuickSearch.ToLower()) || p.CcEmail.Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Id" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        private void SetAdvancedGridFilters(StagingSupportEmailListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;

            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");


            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }
            foreach (GridFilter filter in filters)
            {
                filter.value = filter.value == "null" ? null : filter.value;
                switch (filter.property)
                {
                    case "fromEmail":
                        if (filter.value != null)
                        {
                            listHelper.FromEmail = filter.value;
                            listHelper.FromName = filter.value;
                        }
                        break;
                    case "subject":
                        if (filter.value != null)
                        {
                            listHelper.Subject = filter.value;
                        }
                        break;

                    case "toEmail":
                        if (filter.value != null)
                        {
                            listHelper.ToEmail = filter.value;
                        }
                        break;
                    case "ccEmail":
                        if (filter.value != null)
                        {
                            listHelper.CcEmail = filter.value;
                        }
                        break;
                    case "status":
                        if (filter.value != null)
                        {
                            listHelper.Status = int.Parse(filter.value);
                        }
                        break;
                    case "stagingTime":

                        if (filter.value != null)
                        {
                            string[] dates = filter.value.Split('-');
                            if (dates.Length == 2)
                            {
                                string startDate = dates[0];
                                string endDate = dates[1];

                                listHelper.StagingTimeFromDate = startDate;
                                listHelper.StagingTimeEndDate = endDate;
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
        }
        public StagingSupportEmail Create(StagingSupportEmail stagingSupportEmail)
        {
            this._ctx.StagingSupportEmails.Add(stagingSupportEmail);
            this._ctx.SaveChanges();
            return stagingSupportEmail;
        }

        public void changeStatusDiscardEmail(int id, int status)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[StagingSupportEmail] SET status ={1} , action_at =  SYSDATETIME()  WHERE id = {0}", id, status);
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
        public void Delete(int id)
        {
            try
            {
                var stagingsupportemail = this._ctx.StagingSupportEmails.FirstOrDefault(c => c.Id == id);

                if (stagingsupportemail != null)
                {
                    this._ctx.StagingSupportEmails.Remove(stagingsupportemail);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }
        }
    }
}
