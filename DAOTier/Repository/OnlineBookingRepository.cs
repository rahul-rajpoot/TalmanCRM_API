using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;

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
            return new OnlineBookingListEnvelope(totalRecordCount, list);
        }
        public IQueryable<OnlineBooking> GetQueryCriterion(OnlineBookingListHelper listHelper)
        {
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

            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.BillingMonth.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.SiteId.ToLower().StartsWith(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public OnlineBooking Get(int recNo)
        {
            return this._ctx.OnlineBookings.FirstOrDefault(x => x.RecNo == recNo);
        }
        public void Create(OnlineBooking onlineBooking)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.OnlineBookings.Add(onlineBooking);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating OnlineBooking. Error: {0}", ex.Message));
                }
            }
        }

        public void Update(OnlineBooking onlineBooking)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.OnlineBookings.Update(onlineBooking);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing OnlineBooking. Error: {0}", ex.Message));
                }
            }
        }
        public OnlineBooking BillingMonthValidate(string BillingMonth)
        {
            OnlineBooking onlineBooking = this._ctx.OnlineBookings.FirstOrDefault(x => x.BillingMonth.Equals(BillingMonth));
            if (onlineBooking == null)
            {
                onlineBooking =new OnlineBooking();
                onlineBooking.isBillingMonthAvial = "No";
            }
            else
            {
                onlineBooking.isBillingMonthAvial = "Yes";
            }
            return onlineBooking;
        }
        public void DeleteOnlineBooking(int recno)
        {
            string query = string.Format("delete from online_booking where rec_no={0}", recno);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
    }
}
