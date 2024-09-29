using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using NPOI.XWPF.Usermodel;
using DAOTier.Exceptions;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;

namespace DAOTeir.Repository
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
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<Item> query = this._ctx.Items;
            var predicate = PredicateBuilder.True<Item>();

            if (listHelper.RecNo > 0)
            {
                predicate = predicate.And(p => p.RecNo == listHelper.RecNo);
            }
            if (!String.IsNullOrEmpty(listHelper.Code))
            {
                predicate = predicate.And(p => p.Code.Equals(listHelper.Code));
            }
            if (!String.IsNullOrEmpty(listHelper.Name))
            {
                predicate = predicate.And(p => p.Name.ToLower().Equals(listHelper.Name.ToLower()));
            }
            if (!String.IsNullOrEmpty(listHelper.Description))
            {
                predicate = predicate.And(p => p.Description.Equals(listHelper.Description));
            }
            if (listHelper.Status > 0)
            {
                predicate = predicate.And(p => p.Status == listHelper.Status);
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Code.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.Name.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.Description.ToLower().StartsWith(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        private void SetAdvancedGridFilters(ItemListHelper listHelper)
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
                    case "code":
                        listHelper.Code = filter.value == "null" ? null : filter.value;
                        break;
                    case "name":
                        listHelper.Name = filter.value == "null" ? null : filter.value;
                        break;
                    case "status":
                        if (filter.value == "Available")
                        {
                            listHelper.Status = 1;
                        }
                        if (filter.value == "Unavailable")
                        {
                            listHelper.Status = 2;
                        }
                        break;
                    default:
                        break;
                }
            }
        }
        public Item Get(int RecNo)
        {
            return this._ctx.Items.FirstOrDefault(x => x.RecNo == RecNo);
        }
        public Item GetByCode(string code)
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

        /* public void DeleteItem(int RecNo)
         {
             string query = string.Format("delete from item where RecNo={0}", RecNo);
             this._ctx.Database.ExecuteSqlRaw(query);
             this._ctx.SaveChanges();
         }*/

        public void DeleteItem(int RecNo)
        {
            try
            {
                var item = this._ctx.Items.FirstOrDefault(c => c.RecNo == RecNo);

                if (item != null)
                {
                    this._ctx.Items.Remove(item);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }

        }

        public ItemListEnvelope AllItemList(ItemListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Item> list = query.ToList();
            return new ItemListEnvelope(totalRecordCount, list);
        }
        public void onMarkAvailableItems(int RecNo)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[item] SET status ='{1}' WHERE rec_no = {0}", RecNo, 1);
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
        public void onMarkUnavailableItems(int RecNo)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[item] SET status ='{1}' WHERE rec_no = {0}", RecNo, 2);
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
        public Item GetByCodeFilter(string? Code)
        {
            Item? item = this._ctx.Items.FirstOrDefault(x => x.Code == Code);
            return item;
        }
    }
}
