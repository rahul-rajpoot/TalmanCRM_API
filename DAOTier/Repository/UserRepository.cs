using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;

namespace DAOTeir.Repository
{
    public class UserRepository
    {
        private localdbContext _ctx;

        public UserRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public UserListEnvelope GetListEnvelope(UserListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpUserTable> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new UserListEnvelope(totalRecordCount, list);
        }
        public UserListEnvelope GetAllList(UserListHelper listHelper)
        {
            List<SpUserTable> list = this._ctx.SpUserTables.ToList();
            return new UserListEnvelope(list.Count, list);
        }
        private IQueryable<SpUserTable> GetQueryCriterion(UserListHelper listHelper)
        {
            IQueryable<SpUserTable> query = this._ctx.SpUserTables;
            var predicate = PredicateBuilder.True<SpUserTable>();
            if (!String.IsNullOrEmpty(listHelper.UtName))
            {
                predicate = predicate.And(p => p.UtName.Equals(listHelper.UtName));
            }
            if (!String.IsNullOrEmpty(listHelper.UtDesc))
            {
                predicate = predicate.And(p => p.UtDesc.Equals(listHelper.UtDesc));
            }
            if (!String.IsNullOrEmpty(listHelper.UtCode))
            {
                predicate = predicate.And(p => p.UtCode.Equals(listHelper.UtCode));
            }
            if (!String.IsNullOrEmpty(listHelper.UtStatus))
            {
                predicate = predicate.And(p => p.UtStatus.Equals(listHelper.UtStatus));
            }
            if (listHelper.UtRecno > 0)
            {
                predicate = predicate.And(p => p.UtRecno.Equals(listHelper.UtRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.UtDesc.Contains(listHelper.QuickSearch.ToLower()) || p.UtDesc.Contains(listHelper.QuickSearch)
                || p.UtCode.Contains(listHelper.QuickSearch.ToLower()) || p.UtCode.Contains(listHelper.QuickSearch));

            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "UtRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;           
        }

        public void onInactiveUserTable(int UtRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[SpUserTable] SET ut_status ='{1}' WHERE ut_recno = {0}", UtRecno, "Inactive");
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
        public void onActiveUserTable(int UtRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[SpUserTable] SET ut_status ='{1}' WHERE ut_recno = {0}", UtRecno, "Active");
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
        public SpUserTable Get(int Id)
        {
            SpUserTable spUserTable = this._ctx.SpUserTables.FirstOrDefault(x => x.UtRecno == Id);
            return spUserTable;
        }
        public SpUserTable Create(SpUserTable spUserTable)
        {
            this._ctx.SpUserTables.Add(spUserTable);
            this._ctx.SaveChanges();
            return spUserTable;
        }
        public void Update(SpUserTable spUserTable)
        {
            this._ctx.SpUserTables.Update(spUserTable);
            this._ctx.SaveChanges();
        }
        public UserListEnvelope GetDropdownList()
        {
           List<SpUserTable> list = this._ctx.SpUserTables.Where(x=>x.UtName=="Table Name"). ToList();
            return new UserListEnvelope(list.Count, list);
        }
        public UserListEnvelope GetBudgetTupeList()
        {
            List<SpUserTable> list = this._ctx.SpUserTables.Where(x=>x.UtName== "SR BUDHRS").ToList();
            return new UserListEnvelope(list.Count, list);
        }
        public void Delete(int utRecno)
        {
            try
            {
                var user = this._ctx.SpUserTables.FirstOrDefault(c => c.UtRecno == utRecno);
                if (user != null)
                {
                    this._ctx.SpUserTables.Remove(user);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }
        }
        public UserListEnvelope GetDropdownTypeList()
        {
            List<SpUserTable> list = this._ctx.SpUserTables.ToList();
            return new UserListEnvelope(list.Count, list);
        }
    }
}
