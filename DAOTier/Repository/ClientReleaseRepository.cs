using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;

namespace DAOTeir.Repository
{
    public class ClientReleaseRepository
    {
        private localdbContext _ctx;

        public ClientReleaseRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ClientReleaseListEnvelope GetListEnvelope(ClientReleaseListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpClientRelease> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
/*
            foreach (var contacts in list)
            {
                SpClientSystem? spClientSystem = this._ctx.SpClientSystems.FirstOrDefault(x => x.CsCurecno.Equals(contacts.CtCurecno));
                if (spClientSystem != null)
                {
                   *//* contacts.sysType = spClientSystem.CsSystype;*//*
                }
            }*/
            return new ClientReleaseListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpClientRelease> GetQueryCriterion(ClientReleaseListHelper listHelper)
        {
            IQueryable<SpClientRelease> query = this._ctx.SpClientReleases;
            var predicate = PredicateBuilder.True<SpClientRelease>();
           /* if (!String.IsNullOrEmpty(listHelper.CtName))
            {
                predicate = predicate.And(p => p.CtName.Equals(listHelper.CtName));
            }
            if (listHelper.CtRecno >0)*/
            {
                predicate = predicate.And(p => p.CrRecno.Equals(listHelper.CrRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {/*
                predicate = predicate.And(p => p.CtName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.CtPostn.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.CtEmail.ToLower().Contains(listHelper.QuickSearch.ToLower()));*/
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "CtRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public SpClientRelease Get(int Id)
        {

            SpClientRelease spClientRelease = this._ctx.SpClientReleases.FirstOrDefault(x => x.CrRecno == Id);
            
            return spClientRelease;
        }
       /* public SpContact Create(SpContact spContact)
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
*/
    }
}
