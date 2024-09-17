using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.CodeAnalysis;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace DAOTeir.Repository
{
    public class LoginRoleRepository
    {
        private localdbContext _ctx;

        public LoginRoleRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        /* public LoginRoleListEnvelope GetListEnvelope(LoginRoleListHelper listHelper)
         {
             var query = GetQueryCriterion(listHelper);
             int totalRecordCount = query.Count();
             List<LoginRole> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

             return new LoginRoleListEnvelope(totalRecordCount, list);
         }
         private IQueryable<LoginRole> GetQueryCriterion(LoginRoleListHelper listHelper)
         {
             IQueryable<LoginRole> query = this._ctx.LoginRoles;
             var predicate = PredicateBuilder.True<LoginRole>();

             if (listHelper.PjRecno > 0)
             {
                 predicate = predicate.And(p => p.RecNo.Equals(listHelper.PjRecno));
             }
             query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
             return query;

         }*/
        public LoginRole Create(LoginRole loginRole)
        {
            this._ctx.LoginRoles.Add(loginRole);
            this._ctx.SaveChanges();
            return loginRole;
        }

        public LoginRole GetByCtRecno(int recNo)
        {
            return this._ctx.LoginRoles.FirstOrDefault(x => x.EntityRecNo.Equals(recNo));
        }
        public LoginRole GetByLoginid(int? loginId)
        {
            return this._ctx.LoginRoles.FirstOrDefault(x => x.LoginId.Equals(loginId));
        }
        public List<LoginRole> GetListByLoginid(int? loginId)
        {
            return this._ctx.LoginRoles.Where(x => x.LoginId.Equals(loginId)).ToList();
        }
        public void Delete(LoginRole loginRole)
        {
            try
            {
                this._ctx.LoginRoles.Remove(loginRole);
                this._ctx.SaveChanges();

            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting Login Role from DB: " + e.Message, e);
            }
        }
    }
}
