using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;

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
                var accountName=lists.AccountName.Split("-");
                lists.accountNameWithoutSiteId = accountName[0];
            }
            return new SmsSummaryListEnvelope(totalRecordCount, list);
        }
        public IQueryable<SmsSummary> GetQueryCriterion(SmsSummaryListHelper listHelper)
        {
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
            if (!String.IsNullOrEmpty(listHelper.SiteId))
            {
                predicate = predicate.And(p => p.SiteId.Contains(listHelper.SiteId));
            }
            if (!String.IsNullOrEmpty(listHelper.Account))
            {
                predicate = predicate.And(p => p.Account.Contains(listHelper.Account));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.RecNo.Equals(listHelper.QuickSearch.ToLower()) || p.AccountName.ToLower().StartsWith(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "recNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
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
    }
}
