using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System.Linq;
using System.Text.RegularExpressions;

namespace DAOTier.Repository
{
    public class SmsSummaryRepository
    {
        private localdbContext _ctx;

        public SmsSummaryRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public SmsSummaryListEnvelope GetListEnvelope(SmsSummaryListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SmsSummary> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (SmsSummary lists in list)
            {
                List<Invoice> item = this._ctx.Invoices.Where(x => x.Invoicenumber.Equals(lists.InvoiceNumber)).ToList();
                foreach (var items in item)
                {
                    lists.InvoiceDate = items.Invoicedate;
                }
                lists.accountNameWithoutSiteId = lists.AccountName == null ? null: lists.AccountName;
            }
            return new SmsSummaryListEnvelope(totalRecordCount, list);
        }
        public IQueryable<SmsSummary> GetQueryCriterion(SmsSummaryListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<SmsSummary> query = this._ctx.SmsSummaries;
            var predicate = PredicateBuilder.True<SmsSummary>();

            if (listHelper.RecNo > 0)
            {
                    predicate = predicate.And(p => p.RecNo == listHelper.RecNo);                      
            }
            if (!String.IsNullOrEmpty(listHelper.AccountName))
            {
                predicate = predicate.And(p => p.AccountName.Contains(listHelper.AccountName));
            }
            if (!String.IsNullOrEmpty(listHelper.InvoiceNumber))
            {
                   predicate = predicate.And(p => p.InvoiceNumber.Contains(listHelper.InvoiceNumber));
            }
            if (!String.IsNullOrEmpty(listHelper.SiteId))
            {
                predicate = predicate.And(p => p.SiteId.Contains(listHelper.SiteId));
            }
            if (!String.IsNullOrEmpty(listHelper.Account))
            {
                predicate = predicate.And(p => p.Account.Contains(listHelper.Account));
            }
            if (!String.IsNullOrEmpty(listHelper.BillingMonth))
            {
                predicate = predicate.And(p => p.BillingMonth.Contains(listHelper.BillingMonth));
            }
            if (listHelper.ImportDate!=null)
            {
                predicate = predicate.And(p => p.ImportDate >= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.ImportDate)) && p.ImportDate <= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.ImportDate).AddDays(1)));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.RecNo.Equals(listHelper.QuickSearch.ToLower()) || p.AccountName.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.InvoiceNumber.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.SiteId.ToLower().StartsWith(listHelper.QuickSearch.ToLower())|| p.BillingMonth.ToLower().StartsWith(listHelper.QuickSearch.ToLower()));
            }

            if (listHelper.invStatus >= 0)
            {
                if ((listHelper.isOnlyInvoiced == false || listHelper.isOnlyInvoiced == null) && (listHelper.isOnlyUninvoiced == false || listHelper.isOnlyUninvoiced == null))
                {
                    predicate = predicate.And(p => p.RecNo == listHelper.RecNo);
                }

                else if ((listHelper.isOnlyInvoiced == false || listHelper.isOnlyInvoiced != null) && (listHelper.isOnlyUninvoiced == true))
                {
                    predicate = predicate.And(p => !p.InvoiceNumber.Contains(listHelper.InvoiceNumber));
                }

                else if((listHelper.isOnlyInvoiced == true || listHelper.isOnlyInvoiced != null) && (listHelper.isOnlyUninvoiced == false || listHelper.isOnlyUninvoiced == null))
                {
                    predicate = predicate.And(p => p.InvoiceNumber.Contains(listHelper.InvoiceNumber));
                }

            }

            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "importDate" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        private void SetAdvancedGridFilters(SmsSummaryListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;

            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");


            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "").Replace("(", "").Replace(")", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "siteId":
                        listHelper.SiteId = filter.value=="null"?null: filter.value;
                        break;
                    case "billingMonth":
                        listHelper.BillingMonth = filter.value == "null" ? null : filter.value;
                        break;
                    case "importDate":
                        if (filter.value == "null")
                        {
                            listHelper.ImportDate = null;
                        }
                        if (filter.value != "null")
                        {
                            DateTime currentDate = DateTime.Parse(filter.value);
                            var impDate = currentDate.ToString("yyyy-MM-dd");
                            listHelper.ImportDate = impDate;
                        }
                        break;
                    case "invoiceNumber":
                        listHelper.InvoiceNumber = filter.value == "null" ? null : filter.value;
                        break;
                    case "invoiceStatus":
                        if (filter.value == "All")
                        {
                            listHelper.invStatus = 2;
                        }
                        if (filter.value == "onlyInvoiced")
                        {
                            listHelper.invStatus = 1;
                            listHelper.isOnlyInvoiced = true;
                        }
                        if (filter.value == "onlyUninvoiced")
                        {
                            listHelper.invStatus = 0;
                            listHelper.isOnlyUninvoiced = true;
                        }
                        break;
                    default:
                        break;
                }
            }
        }
        public SmsSummary Get(int recNo)
        {
            return this._ctx.SmsSummaries.FirstOrDefault(x => x.RecNo == recNo);
        }

        public void Create(SmsSummary smsSummary)
        {
            this._ctx.SmsSummaries.Add(smsSummary);
            this._ctx.SaveChanges();
        }

        public void Update(SmsSummary smsSummary)
        {
            this._ctx.SmsSummaries.Update(smsSummary);
            this._ctx.SaveChanges();
        }
        public SmsSummary BillingMonthValidate(string BillingMonth)
        {
            SmsSummary smsSummary= this._ctx.SmsSummaries.FirstOrDefault(x => x.BillingMonth.Equals(BillingMonth));
            if (smsSummary == null)
            {
                smsSummary= new SmsSummary();
                smsSummary.isBillingMonthAvial = "No";
            }
            else
            {
                smsSummary.isBillingMonthAvial = "Yes";
            }
            return smsSummary;
        }

        public void printlog(PrintingLog printingLog)
        {
            this._ctx.PrintingLogs.Add(printingLog);
            this._ctx.SaveChanges();
        }
    }
}
