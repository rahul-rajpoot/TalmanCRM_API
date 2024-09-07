using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;
using DAOTier.Exceptions;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;

namespace DAOTeir.Repository
{
    public class EmailqueueRepository
    {
        private localdbContext _ctx;

        public EmailqueueRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        /*public ItemListEnvelope GetListEnvelope(ItemListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Item> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new ItemListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Emailqueue> GetQueryCriterion(ItemListHelper listHelper)
        {
            IQueryable<Emailqueue> query = this._ctx.Emailqueues;
            var predicate = PredicateBuilder.True<Emailqueue>();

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
        }*/
        public List<Emailqueue> GetList()
        {
            return this._ctx.Emailqueues.Where(x => x.Status == 1).ToList();
        }
        public Emailqueue Get(int id)
        {
            return this._ctx.Emailqueues.FirstOrDefault(x => x.Id == id);
        }

        public void Update(Emailqueue emailqueue)
        {
           this._ctx.Emailqueues.Update(emailqueue);
           this._ctx.SaveChanges();
        }

        public Emailqueue Create(Emailqueue emailqueue)
        {
            this._ctx.Emailqueues.Add(emailqueue);
            this._ctx.SaveChanges();
            return emailqueue;
        }
    }
}
