using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.EntityFrameworkCore;

namespace DAOTeir.Repository
{
    public class SoftwareMasterRepository
    {
        private localdbContext _ctx;

        public SoftwareMasterRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }


        public SoftwareMasterListEnvelope GetListEnvelope(SoftwareMasterListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpSoftwareMaster> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

            foreach (var softwaremasters in list)
            {
                SpApplication? spApplication = this._ctx.SpApplications.FirstOrDefault(x => x.AmRecno.Equals(softwaremasters.SmAmrecno));
                if (spApplication != null)
                {
                    softwaremasters.smCode = spApplication.AmCode;
                    softwaremasters.applicationGenDesc = spApplication.AmGendesc;

                }
                SpStaff? spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(softwaremasters.SmOwnsfrn));
                if (spStaff != null)
                {
                    softwaremasters.tfOwnsfrn = spStaff.SfNo;
                }
                SpUserTable? spUserTable = this._ctx.SpUserTables.FirstOrDefault(x => x.UtCode.Equals(softwaremasters.SmType));
                if (spUserTable != null)
                {
                    softwaremasters.type = spUserTable.UtCode;
                }
                SpStaff? spStaff1 = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(softwaremasters.SmLcksfrn));
                if (spStaff1 != null)
                {
                    softwaremasters.tfLcksfrn = spStaff1.SfNo;
                }
            }
            return new SoftwareMasterListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpSoftwareMaster> GetQueryCriterion(SoftwareMasterListHelper listHelper)
        {
            IQueryable<SpSoftwareMaster> query = this._ctx.SpSoftwareMasters;
            var predicate = PredicateBuilder.True<SpSoftwareMaster>();

            if (!string.IsNullOrEmpty(listHelper.SmGendesc))
            {
                predicate = predicate.And(p => p.SmGendesc.Equals(listHelper.SmGendesc));
            }
            if (listHelper.SmRecno > 0)
            {
                predicate = predicate.And(p => p.SmRecno == listHelper.SmRecno);
            }
            if (!string.IsNullOrEmpty(listHelper.QuickSearch))
            {
                var search = listHelper.QuickSearch.ToLower();              

                predicate = predicate.And(p => p.SmGendesc.Contains(listHelper.QuickSearch.ToLower()) || p.SmGendesc.Contains(listHelper.QuickSearch)
               || p.SmType.Contains(listHelper.QuickSearch.ToLower()) || p.SmType.Contains(listHelper.QuickSearch)
               || p.SmVersno.Contains(listHelper.QuickSearch.ToLower()) || p.SmVersno.Contains(listHelper.QuickSearch)
               || p.SmDetdesc.Contains(listHelper.QuickSearch.ToLower()) || p.SmDetdesc.Contains(listHelper.QuickSearch)
               || p.SmInname.Contains(listHelper.QuickSearch.ToLower()) || p.SmInname.Contains(listHelper.QuickSearch));
            }

            query = OrderByExt.OrderBy(query.Where(predicate), string.IsNullOrEmpty(listHelper.orderByParam) ? "SmRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }

        public List<SpSoftwareMaster> GetSpSoftwareMastersList()
        {
          var list=  this._ctx.SpSoftwareMasters.ToList();

            return list;
        }
        public SpSoftwareMaster Get(int Id)
        {
            SpSoftwareMaster spSoftwareMaster = this._ctx.SpSoftwareMasters.FirstOrDefault(x => x.SmRecno == Id);
            if (spSoftwareMaster != null)
            {
                SpApplication? spApplication = this._ctx.SpApplications.FirstOrDefault(x => x.AmRecno.Equals(spSoftwareMaster.SmAmrecno));
                if (spApplication != null)
                {
                    spSoftwareMaster.smCode = spApplication.AmCode;
                }
                SpStaff? spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spSoftwareMaster.SmOwnsfrn));
                if (spStaff != null)
                {
                    spSoftwareMaster.tfOwnsfrn = spStaff.SfNo;
                }

                SpStaff? spStaff1 = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spSoftwareMaster.SmLcksfrn));
                if (spStaff1 != null)
                {
                    spSoftwareMaster.tfLcksfrn = spStaff1.SfNo;
                }
            }
            return spSoftwareMaster;
        }
        public SpSoftwareMaster Create(SpSoftwareMaster spSoftwareMaster)
        {
            this._ctx.SpSoftwareMasters.Add(spSoftwareMaster);
            this._ctx.SaveChanges();
            return spSoftwareMaster;
        }
        public void Update(SpSoftwareMaster spSoftwareMaster)
        {
            this._ctx.SpSoftwareMasters.Update(spSoftwareMaster);
            this._ctx.SaveChanges();
        }

        public void Delete(int smRenco)
        {
            try
            {
                var softwaremaster = this._ctx.SpSoftwareMasters.FirstOrDefault(c => c.SmRecno == smRenco);

                if (softwaremaster != null)
                {
                    this._ctx.SpSoftwareMasters.Remove(softwaremaster);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }
        }

        public List<SpSoftwareMaster> LinkedSoft1List()
        {
            var query = from sm in this._ctx.SpSoftwareMasters
                        join app in this._ctx.SpApplications
                        on sm.SmAmrecno equals app.AmRecno
                        where sm.SmHoldF == false
                        select new
                        {
                            SoftwareMaster = sm,
                            /*Application = app*/
                        };

            var queryResults = query.ToList();

            // Now, if you want to return a list of SpSoftwareMaster objects:
            List<SpSoftwareMaster> results = queryResults.Select(result => result.SoftwareMaster).Distinct().ToList();
            return results;
        }

        public List<SpSoftwareMaster> MajorRelease1List()
        {
            var query = from sm in this._ctx.SpSoftwareMasters
                        join app in this._ctx.SpApplications
                        on sm.SmAmrecno equals app.AmRecno
                        where sm.SmHoldF == false
                        select new
                        {
                            SoftwareMaster = sm,
                            /*Application = app*/
                        };
            var queryResults = query.ToList();

            // Now, if you want to return a list of SpSoftwareMaster objects:
            List<SpSoftwareMaster> results = queryResults.Select(result => result.SoftwareMaster).Distinct().ToList();
            return results;
        }

        public List<int> getSmRecNoFromReletedModification(int releaseNo)
        {
            var modificationList = this._ctx.SpModifications.Where(x => x.MoMrrecno==releaseNo).ToList();
            List<int> getsmRecNo = modificationList.Select(p=>p.MoSmrecno).ToList();
            return getsmRecNo;
        }

        public SoftwareMasterListEnvelope programList(SoftwareMasterListHelper listHelper)
        {
            var query = string.Format("SELECT * FROM spSoftwareMaster WHERE sm_recno IN (SELECT mo_smrecno FROM spModifications WHERE mo_mrrecno IN (SELECT mr_recno FROM spMajorReleases WHERE mr_recno={0}))", listHelper.ReleaseNo);

            List<SpSoftwareMaster> list= this._ctx.SpSoftwareMasters.FromSqlRaw<SpSoftwareMaster>(query).ToList();
            return new SoftwareMasterListEnvelope(list.Count, list);
        }

        public List<SpSoftwareMaster> GetprogramList(int releaseNo)
        {
            var query = string.Format("SELECT * FROM spSoftwareMaster WHERE sm_recno IN (SELECT mo_smrecno FROM spModifications WHERE mo_mrrecno IN (SELECT mr_recno FROM spMajorReleases WHERE mr_recno={0}))", releaseNo);

            List<SpSoftwareMaster> list = this._ctx.SpSoftwareMasters.FromSqlRaw<SpSoftwareMaster>(query).ToList();
            return list;
        }
        public void onActive(int SmRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[spSoftwareMaster] SET status ='{1}' WHERE sm_recno = {0}", SmRecno, 1);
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
        public void onInactive(int SmRecno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[spSoftwareMaster] SET status ='{1}' WHERE sm_recno = {0}", SmRecno, 2);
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