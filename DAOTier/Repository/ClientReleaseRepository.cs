using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics.Contracts;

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

            foreach (var item in list)
            {             
                SpClient spClients = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.CrCurecno));
                if (spClients != null)
                {
                    item.cuName = spClients.CuName;
                    item.cuNo = spClients.CuNo;
                    item.releasedInstalledBy = spClients.ReleaseInstallBy;

                }
                SpClient spClients1 = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.LiveBy));
                if (spClients1 != null)
                {                   
                    item.liveByOption = spClients1.CuName;

                }
                SpStaff spstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.CrSfrecno));
                if (spstaff != null)
                {
                    item.sfNo = spstaff.SfNo;
                }
                SpStaff spstaff1 = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.LiveBy));
                if (spstaff1 != null)
                {
                    item.liveByOption = spstaff1.SfName;
                }
                SpContract contract = this._ctx.SpContracts.FirstOrDefault(x => x.CoCurecno.Equals(item.CrCurecno) && x.CoType=="ASP" && x.CoActflg == true);
                if (contract != null)
                {
                    item.contractType = true;
                }

                SpMajorRelease spMajorReleases = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno.Equals(item.CrMrrecno));
                if (spMajorReleases != null)
                {
                    item.MajorReleaseRelno = spMajorReleases.MrRelno;
                }





                //SpStaff spstaffSendBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.SendBy));
                //if (spstaffSendBy != null)
                //{
                //    item.sendBy = spstaffSendBy.SfName;
                //}
            }
            return new ClientReleaseListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpClientRelease> GetQueryCriterion(ClientReleaseListHelper listHelper)
        {
            IQueryable<SpClientRelease> query = this._ctx.SpClientReleases;
            var predicate = PredicateBuilder.True<SpClientRelease>();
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
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "CrCrdate" : listHelper.orderByParam, listHelper.isSortOrderDescending);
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
