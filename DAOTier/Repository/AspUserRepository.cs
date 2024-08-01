using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using DAOTeir.ListHelpers;

namespace DAOTeir.Repository
{
    public class AspUserRepository
    {
        private localdbContext _ctx;

        public AspUserRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public AspUserListEnvelope GetListEnvelope(AspUserListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<AspUser> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

            return new AspUserListEnvelope(totalRecordCount, list);
        }
        private IQueryable<AspUser> GetQueryCriterion(AspUserListHelper listHelper)
        {
            IQueryable<AspUser> query = this._ctx.AspUsers;
            var predicate = PredicateBuilder.True<AspUser>();
            if (!String.IsNullOrEmpty(listHelper.PersonName))
            {
                predicate = predicate.And(p => p.PersonName.Equals(listHelper.PersonName));
            }
            if (listHelper.RecNo > 0)
            {
                predicate = predicate.And(p => p.RecNo.Equals(listHelper.RecNo));
            }
            if (listHelper.ClientRecNo > 0)
            {
                predicate = predicate.And(p => p.ClientRecNo.Equals(listHelper.ClientRecNo));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.PersonName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.LoginId.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.Status.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }

        public AspUser Get(int RecNo)
        {

            AspUser aspUsers = this._ctx.AspUsers.FirstOrDefault(x => x.RecNo == RecNo);

            return aspUsers;
        }
        public AspUser Create(AspUser aspUsers)
        {
            this._ctx.AspUsers.Add(aspUsers);
            this._ctx.SaveChanges();
            return aspUsers;
        }
        public void Update(AspUser aspUsers)
        {
            this._ctx.AspUsers.Update(aspUsers);
            this._ctx.SaveChanges();
        }
        
        

        
        
    }
}
