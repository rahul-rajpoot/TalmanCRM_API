using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class ContactRepository
    {
        private localdbContext _ctx;

        public ContactRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ContactListEnvelope GetListEnvelope(ContactListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpContact> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new ContactListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpContact> GetQueryCriterion(ContactListHelper listHelper)
        {
            IQueryable<SpContact> query = this._ctx.SpContacts;
            var predicate = PredicateBuilder.True<SpContact>();
            if (!String.IsNullOrEmpty(listHelper.CtName))
            {
                predicate = predicate.And(p => p.CtName.Equals(listHelper.CtName));
            }
            if (listHelper.CtRecno >=0)
            {
                predicate = predicate.And(p => p.CtRecno.Equals(listHelper.CtRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.CtName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.CtPostn.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.CtEmail.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "SrNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public SpContact Get(int Id)
        {

            SpContact spContact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno == Id);
            
            return spContact;
        }
        public SpContact Create(SpContact spContact)
        {
            this._ctx.SpContacts.Add(spContact);
            this._ctx.SaveChanges();
            return spContact;
        }
        public void Update(SpContact spContact)
        {
            this._ctx.SpContacts.Update(spContact);
            this._ctx.SaveChanges();
        }
    }
}
