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
            foreach (var item in list) 
            {
                SpStaff AddedByStaff = this._ctx.SpStaffs.FirstOrDefault(x=>x.SfRecno.Equals(item.AddedBy));
                if (AddedByStaff != null) { item.AddedByName = AddedByStaff.SfName; };
                SpStaff DeletedByStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.DeletedBy));
                if (DeletedByStaff != null) { item.DeletedByName = DeletedByStaff.SfName; };

            }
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
            if (listHelper.ContractRecNo > 0)
            {
                predicate = predicate.And(p => p.ContractRecNo.Equals(listHelper.ContractRecNo));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.PersonName.Contains(listHelper.QuickSearch.ToLower()) 
                || p.Email.Contains(listHelper.QuickSearch.ToLower()));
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


        public void changeStatusInSetup(int recNo)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[AspUser] SET status ='{1}'  WHERE recNo = {0}", recNo, "In Setup");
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
        public void changeStatusActive(int recNo)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var user = this.Get(recNo);
                    if (user != null)
                    {
                        user.Status = "Active";
                        user.DateDeleted = null;
                        this.Update(user);
                    }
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
        public void changeStatusDeleted(int recNo,int userRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var user = this.Get(recNo);
                    if (user != null)
                    {
                        user.Status = "Deleted";
                        user.DateDeleted = DateTime.Now;
                        user.DeletedBy = userRecno;
                        this.Update(user);
                    }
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


    }
}
