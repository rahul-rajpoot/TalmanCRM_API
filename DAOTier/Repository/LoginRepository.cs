using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.Repository
{
    public class LoginRepository
    {
        private localdbContext _ctx;

        public LoginRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public LoginListEnvelope GetListEnvelope(LoginListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Login> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new LoginListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Login> GetQueryCriterion(LoginListHelper listHelper)
        {
            IQueryable<Login> query = null;
            var predicate = PredicateBuilder.True<Login>();

            if (listHelper.Recno > 0)
            {
                predicate = predicate.And(p => p.RecNo.Equals(listHelper.Recno));
            }
            if (!String.IsNullOrEmpty(listHelper.Name))
            {
                predicate = predicate.And(p => p.Name.Contains(listHelper.Name));
            }

            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.RecNo.Equals(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Login Get(int recNo)
        {
            return this._ctx.Logins.FirstOrDefault(x => x.RecNo == recNo);
        }
        public Login GetByLoginId(string loginId)
        {
            return this._ctx.Logins.FirstOrDefault(x => x.LoginId == loginId);
        }
        public Login GetLogin(string loginId, string password)
        {
            return this._ctx.Logins.FirstOrDefault(x => x.LoginId.Equals(loginId) && x.Password.Equals(password));
        }

        public Login GetByAuthToken(string authToken)
        {
            return this._ctx.Logins.FirstOrDefault(x => x.AuthToken == authToken);
        }
        public List<Login> GetUserList()
        {
            return this._ctx.Logins.OrderBy(x => x.Name).ToList();
        }
        public void UpdateAuthToken(long loginid, string authToken)
        {
            string query = string.Format("UPDATE Login SET auth_token='{0}' WHERE recno='{1}'", authToken, loginid);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
        public Login Create(Login login)

        {
            Login Login_dbInstance = this._ctx.Logins.FirstOrDefault(x => x.RecNo.Equals(login.RecNo));
            if (Login_dbInstance != null)
            {
                throw new Exception("Problem while creating User");
            }
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    if (Login_dbInstance == null)
                    {
                        this._ctx.Logins.Add(login);
                    }
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating User. Error: {0}", ex.Message));
                }
            }
            return login;
        }

        public void Update(Login login)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.Logins.Update(login);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing User. Error: {0}", ex.Message));
                }
            }
        }
        public void Delete(int? recNo)
        {
            try
            {
                Login login = this._ctx.Logins.FirstOrDefault(x => x.RecNo == recNo);
                this._ctx.Logins.Remove(login);
                this._ctx.SaveChanges();

            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting Login from DB: " + e.Message, e);
            }
        }
    }
}
