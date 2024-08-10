using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using NPOI.XWPF.Usermodel;

namespace DAOTeir.Repository
{
    public class ContractRepository
    {
        private localdbContext _ctx;

        public ContractRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ContractListEnvelope GetListEnvelope(ContractListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpContract> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

            //foreach (var contracts in list)
            //{
            //    SpClientSystem? spClientSystem = this._ctx.SpClientSystems.FirstOrDefault(x => x.CsCurecno.Equals(contracts.CtCurecno));
            //    if (spClientSystem != null)
            //    {
            //        contracts.sysType = spClientSystem.CsSystype;
            //    }
            //}
            return new ContractListEnvelope(totalRecordCount, list);
        }        
        private IQueryable<SpContract> GetQueryCriterion(ContractListHelper listHelper)
        {
            IQueryable<SpContract> query = this._ctx.SpContracts;
            var predicate = PredicateBuilder.True<SpContract>();
            if (!String.IsNullOrEmpty(listHelper.CoName))
            {
                predicate = predicate.And(p => p.CoName.Equals(listHelper.CoName));
            }
            if (listHelper.CoCurecno >0)
            {
                predicate = predicate.And(p => p.CoCurecno.Equals(listHelper.CoCurecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.CoName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.CoType.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.CoCurr.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "CoName" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public SpContract Get(int? Id)
        {
            SpContract spContract = this._ctx.SpContracts.FirstOrDefault(x => x.CoRecno == Id);
            return spContract;
        }
        public SpContract Create(SpContract spContract)
        {
            this._ctx.SpContracts.Add(spContract);
            this._ctx.SaveChanges();
            return spContract;
        }
        public void Update(SpContract spContract)
        {
            this._ctx.SpContracts.Update(spContract);
            this._ctx.SaveChanges();
        }

        public List<SpContract> GetDetailByCoCuRecno(int coCurecno)
        {
            List<SpContract> list = this._ctx.SpContracts.Where(x => x.CoCurecno.Equals(coCurecno)).ToList();
            return list;
        }
        //public List<SpContact> GetDropdownList()
        //{
        //    List<SpContact> list = this._ctx.SpContacts.ToList();
        //    return list;
        //}
        //public void Delete(int ctRecno)
        //{
        //    try
        //    {
        //        var contact = this._ctx.SpContacts.FirstOrDefault(c => c.CtRecno == ctRecno);

        //        if (contact != null)
        //        {
        //            this._ctx.SpContacts.Remove(contact);
        //            this._ctx.SaveChanges();
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
        //    }
        //}
        public void changeStatusInActive(int coRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[spContracts] SET co_actflg = '{1}' WHERE co_recno = {0}", coRecno, false);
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
    }
}
