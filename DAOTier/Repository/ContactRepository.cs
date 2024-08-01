using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;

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

            foreach (var contacts in list)
            {
                SpClientSystem? spClientSystem = this._ctx.SpClientSystems.FirstOrDefault(x => x.CsCurecno.Equals(contacts.CtCurecno));
                if (spClientSystem != null)
                {
                    contacts.sysType = spClientSystem.CsSystype;
                }
                SpClient? client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(contacts.CtCurecno));
                if (client != null)
                {
                    contacts.clientName = client.CuName;
                    contacts.ClientNo = client.CuNo;
                }
            }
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
            /*if (listHelper.CtRecno >0)
            {
                predicate = predicate.And(p => p.CtRecno.Equals(listHelper.CtRecno));
            }*/
            if (listHelper.CtCurecno > 0)
            {
                predicate = predicate.And(p => p.CtCurecno.Equals(listHelper.CtCurecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.CtName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.CtPostn.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.CtEmail.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "CtRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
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

        public List<SpContact> GetDetailByCtCuRecno(int ctCurecno)
        {
            List<SpContact> list = this._ctx.SpContacts.Where(x => x.CtCurecno.Equals(ctCurecno)).ToList();
            return list;
        }
        public List<SpContact> GetDropdownList()
        {
            List<SpContact> list = this._ctx.SpContacts.ToList();
            return list;
        }
        public void Delete(int ctRecno)
        {
            try
            {
                var contact = this._ctx.SpContacts.FirstOrDefault(c => c.CtRecno == ctRecno);

                if (contact != null)
                {
                    this._ctx.SpContacts.Remove(contact);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }
        }

    }
}
