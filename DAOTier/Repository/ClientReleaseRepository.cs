using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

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
            List<SpClientRelease> list = query.ToList();

            foreach (var item in list)
            {
                //SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.CrCurecno));
                //if (spClient != null)
                //{
                //    item.clientReleaseCuNo = spClient.CuNo;
                //}
                SpClient spClients = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.CrCurecno));
                if (spClients != null)
                {
                    item.cuName = spClients.CuName;
                    item.cuNo = spClients.CuNo;
                }
                SpStaff spstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.CrSfrecno));
                if (spstaff != null)
                {
                    item.sfNo = spstaff.SfNo;
                }
                /*item.CrMrrecnoNavigation = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno.Equals(item.CrMrrecno));
                 if (item.CrMrrecnoNavigation != null)
                 {
                     item.mrGendesc = item.CrMrrecnoNavigation.MrGendesc;
                     item.mrRelno = item.CrMrrecnoNavigation.MrRelno;
                 }*/
                //SpMajorRelease spMajorRelease = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno.Equals(item.CrMrrecno));
                //if (spMajorRelease != null)
                //{
                //    item.mrGendesc =spMajorRelease.MrGendesc;
                //    item.mrRelno = spMajorRelease.MrRelno;
                //}
            }
            return new ClientReleaseListEnvelope(0, list);
        }
        private IQueryable<SpClientRelease> GetQueryCriterion(ClientReleaseListHelper listHelper)
        {
            IQueryable<SpClientRelease> query = this._ctx.SpClientReleases;
            var predicate = PredicateBuilder.True<SpClientRelease>();
            /* if (!String.IsNullOrEmpty(listHelper.CtName))
             {
                 predicate = predicate.And(p => p.CtName.Equals(listHelper.CtName));
             }
             if (listHelper.CtRecno >0)
             {
                 predicate = predicate.And(p => p.CrRecno.Equals(listHelper.CrRecno));
             }
             if (!String.IsNullOrEmpty(listHelper.QuickSearch))
             {/*
                 predicate = predicate.And(p => p.CtName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.CtPostn.ToLower().Contains(listHelper.QuickSearch.ToLower())
                 || p.CtEmail.ToLower().Contains(listHelper.QuickSearch.ToLower()));*/
            //}
            if (listHelper.CrRecno > 0)
            {
                predicate = predicate.And(p => p.CrRecno.Equals(listHelper.CrRecno));
            }
            if (listHelper.CrCurecno > 0)
            {
                predicate = predicate.And(p => p.CrCurecno.Equals(listHelper.CrCurecno));
            }
            if (listHelper.CrMrrecno > 0)
            {
                predicate = predicate.And(p => p.CrMrrecno.Equals(listHelper.CrMrrecno));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "CrRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpClientRelease Get(int Id)
        {

            SpClientRelease spClientRelease = this._ctx.SpClientReleases.FirstOrDefault(x => x.CrRecno == Id);

            return spClientRelease;
        }
        public SpClientRelease Create(SpClientRelease spClientRelease)
        {
            this._ctx.SpClientReleases.Add(spClientRelease);
            this._ctx.SaveChanges();
            return spClientRelease;
        }
        public void Update(SpClientRelease spClientRelease)
        {
            this._ctx.SpClientReleases.Update(spClientRelease);
            this._ctx.SaveChanges();
        }
        /*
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

        public void Delete(int crRecno)
        {
            try
            {
                var spClientRelease = this._ctx.SpClientReleases.FirstOrDefault(c => c.CrRecno == crRecno);

                if (spClientRelease != null)
                {
                    this._ctx.SpClientReleases.Remove(spClientRelease);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }

        }
        public void updateSchedule(int crRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[spClientReleases] SET crEldate = 3 WHERE mr_recno = {0}", crRecno);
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
