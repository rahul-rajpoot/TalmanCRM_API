using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;

namespace DAOTier.Repository
{
    public class ItemRepository
    {
        private localdbContext _ctx;

        public ItemRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public ItemListEnvelope GetListEnvelope(ItemListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Item> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new ItemListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Item> GetQueryCriterion(ItemListHelper listHelper)
        {
            IQueryable<Item> query = this._ctx.Items;
            var predicate = PredicateBuilder.True<Item>();

            if (listHelper.Recno > 0)
            {
                predicate = predicate.And(p => p.Recno==listHelper.Recno);
            }
            if (!String.IsNullOrEmpty(listHelper.Code))
            {
                predicate = predicate.And(p => p.Code.Equals(listHelper.Code));
            }
            if (!String.IsNullOrEmpty(listHelper.Name))
            {
                predicate = predicate.And(p => p.Name.Equals(listHelper.Name));
            }
            if (listHelper.Status > 0)
            {
                predicate = predicate.And(p => p.Status==listHelper.Status);
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Code.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.Name.ToLower().StartsWith(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Item Get(int recNo)
        {
            return this._ctx.Items.FirstOrDefault(x => x.Recno == recNo);
        }
        public Item GetByCode(string  code)
        {
            return this._ctx.Items.FirstOrDefault(x => x.Code.Equals(code));
        }
        public void Create(Item item)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.Items.Add(item);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Item. Error: {0}", ex.Message));
                }
            }
        }

        public void Update(Item item)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.Items.Update(item);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Item. Error: {0}", ex.Message));
                }
            }
        }

        public void DeleteItem(int recno)
        {
            string query = string.Format("delete from item where recno={0}", recno);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
    }
}
