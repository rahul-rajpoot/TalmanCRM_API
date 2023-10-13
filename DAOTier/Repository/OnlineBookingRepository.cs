using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System.Text.RegularExpressions;

namespace DAOTier.Repository
{
    public class OnlineBookingRepository
    {
        private localdbContext _ctx;

        public OnlineBookingRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public OnlineBookingListEnvelope GetListEnvelope(OnlineBookingListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<OnlineBooking> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (OnlineBooking lists in list)
            {
                List<Invoice> item = this._ctx.Invoices.Where(x => x.Invoicenumber.Equals(lists.Invoice)).ToList();
                foreach (var items in item)
                {
                    lists.InvoiceDate = items.Invoicedate;
                }
            }
            return new OnlineBookingListEnvelope(totalRecordCount, list);
        }
        public IQueryable<OnlineBooking> GetQueryCriterion(OnlineBookingListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<OnlineBooking> query = this._ctx.OnlineBookings;
            var predicate = PredicateBuilder.True<OnlineBooking>();

            if (listHelper.RecNo > 0)
            {
                predicate = predicate.And(p => p.RecNo == listHelper.RecNo);
            }
            if (!String.IsNullOrEmpty(listHelper.SiteId))
            {
                predicate = predicate.And(p => p.SiteId.Equals(listHelper.SiteId));
            }
            if (!String.IsNullOrEmpty(listHelper.BillingMonth))
            {
                predicate = predicate.And(p => p.BillingMonth.Equals(listHelper.BillingMonth));
            }
            if (!String.IsNullOrEmpty(listHelper.InvoiceNumber))
            {
                predicate = predicate.And(p => p.Invoice.Equals(listHelper.InvoiceNumber));
            }
            if (listHelper.ImportDate != null)
            {
                predicate = predicate.And(p => p.ImportDate >= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.ImportDate)) && p.ImportDate <= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.ImportDate).AddDays(1)));
            }

            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.BillingMonth.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.SiteId.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.Invoice.ToLower().StartsWith(listHelper.QuickSearch.ToLower()));
            }

            if (listHelper.invStatus >= 0)
            {
                if ((listHelper.isOnlyInvoiced == false || listHelper.isOnlyInvoiced == null) && (listHelper.isOnlyUninvoiced == false || listHelper.isOnlyUninvoiced == null))
                {
                    //predicate = predicate.And(p => p.RecNo >= 0);
                }

                else if ((listHelper.isOnlyInvoiced == true || listHelper.isOnlyInvoiced != null) && (listHelper.isOnlyUninvoiced == false || listHelper.isOnlyUninvoiced == null))
                {
                    predicate = predicate.And(p => !string.IsNullOrEmpty(p.Invoice));
                }

                else if ((listHelper.isOnlyInvoiced == false || listHelper.isOnlyInvoiced != null) && (listHelper.isOnlyUninvoiced == true))
                {
                    predicate = predicate.And(p => string.IsNullOrEmpty(p.Invoice));
                }
            }

            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        private void SetAdvancedGridFilters(OnlineBookingListHelper listHelper)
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
                        listHelper.SiteId = filter.value == "null" ? null : filter.value;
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
        public OnlineBooking Get(int recNo)
        {
            return this._ctx.OnlineBookings.AsNoTracking().FirstOrDefault(x => x.RecNo == recNo);
        }
        public void Create(OnlineBooking onlineBooking)
        {
            this._ctx.OnlineBookings.Add(onlineBooking);
            this._ctx.SaveChanges();
        }

        public void Update(OnlineBooking onlineBooking)
        {
            this._ctx.OnlineBookings.Update(onlineBooking);
            this._ctx.SaveChanges();
        }
        public OnlineBooking BillingMonthValidate(string BillingMonth)
        {
            OnlineBooking onlineBooking = this._ctx.OnlineBookings.FirstOrDefault(x => x.BillingMonth.Equals(BillingMonth));
            if (onlineBooking == null)
            {
                onlineBooking = new OnlineBooking();
                onlineBooking.isBillingMonthAvial = "No";
            }
            else
            {
                onlineBooking.isBillingMonthAvial = "Yes";
            }
            return onlineBooking;
        }
        public void DeleteOnlineBooking(int recno, int status)
        {
            string query = string.Format("UPDATE online_booking SET status={1} WHERE rec_no='{0}'", recno, status);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
    }
}
