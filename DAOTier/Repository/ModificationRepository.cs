using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.IdentityModel.Tokens;

namespace DAOTeir.Repository
{
    public class ModificationRepository
    {
        private localdbContext _ctx;

        public ModificationRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ModificationListEnvelope GetListEnvelope(ModificationListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpModification> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (SpModification record in list)
            {
                if (record != null)
                {
                    SpModSrLink spModSrLink = this._ctx.SpModSrLinks.FirstOrDefault(x => x.MsMono.Equals(record.MoNo));
                    if (spModSrLink != null)
                    {
                        SpSupportRequest supportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrNo.Equals(spModSrLink.MsSrno));
                        if (supportRequest != null)
                        {
                            record.srNo = supportRequest.SrNo;
                            record.SrRecno = supportRequest.SrRecno;
                            record.srStatus=supportRequest.SrStat;
                            SpClient clients = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(supportRequest.SrCurecno));
                            if (clients != null)
                            {
                                record.Client = clients.CuNo;
                                record.ClientRecno = clients.CuRecno;
                            }

                        }
                        
                    }
                    SpSoftwareMaster softwareMaster = this._ctx.SpSoftwareMasters.FirstOrDefault(x=>x.SmRecno.Equals(record.MoSmrecno));
                    if (softwareMaster != null)
                    {
                        record.program = softwareMaster.SmInname;
                    }
                    SpStaff assignstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoAsgsfrn));
                    if (assignstaff != null)
                    {
                        record.assign = assignstaff.SfName;
                    }
                    SpStaff Loggedstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoAsgsfrn));
                    if (Loggedstaff != null)
                    {
                        record.logged = Loggedstaff.SfName;
                    }
                    SpClient clent = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(record.MoAsgsfrn));
                    if (Loggedstaff != null)
                    {
                        record.logged = Loggedstaff.SfName;
                    }
                    SpMajorRelease majorRelease = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno.Equals(record.MoMrrecno));
                    if (majorRelease != null)
                    {
                        record.relNo = majorRelease.MrRelno;
                    }
                }
            }
            return new ModificationListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpModification> GetQueryCriterion(ModificationListHelper listHelper)
        {
            IQueryable<SpModification> query = this._ctx.SpModifications;
            var predicate = PredicateBuilder.True<SpModification>();
            if (!String.IsNullOrEmpty(listHelper.MoNo))
            {
                predicate = predicate.And(p => p.MoNo.Equals(listHelper.MoNo));
            }
            if (listHelper.MoRecno > 0)
            {
                predicate = predicate.And(p => p.MoRecno.Equals(listHelper.MoRecno));
            }
            if (listHelper.MoMrrecno > 0)
            {
                predicate = predicate.And(p => p.MoMrrecno.Equals(listHelper.MoMrrecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.MoNo.Contains(listHelper.QuickSearch)
                || p.MoGendesc.Contains(listHelper.QuickSearch));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "MoUpdate" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpModification Get(int Id)
        {
            SpModification spModification = this._ctx.SpModifications.FirstOrDefault(x => x.MoRecno == Id);
            return spModification;
        }
        public SpModification GetByMoNo(string MoNo)
        {
            SpModification spModification = this._ctx.SpModifications.FirstOrDefault(x => x.MoNo == MoNo);
            return spModification;
        }
        public SpModification Create(SpModification spModification)
        {
            this._ctx.SpModifications.Add(spModification);
            this._ctx.SaveChanges();
            return spModification;
        }
        public void Update(SpModification spModification)
        {
            this._ctx.SpModifications.Update(spModification);
            this._ctx.SaveChanges();
        }
        public List<SpModification> GetDropdownList()
        {
            List<SpModification> list = this._ctx.SpModifications.ToList();
            return list;
        }
        public void Delete(int MoRecno)
        {
            try
            {
                var modification = this._ctx.SpModifications.FirstOrDefault(c => c.MoRecno == MoRecno);

                if (modification != null)
                {
                    this._ctx.SpModifications.Remove(modification);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting modification from DB: " + e.Message, e);
            }
        }
        public List<SpSoftwareMaster> LinkedModList()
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
            List<SpSoftwareMaster> results = queryResults
                                              .Select(result => result.SoftwareMaster)
                                              .ToList();
            return results;

        }
        public ModificationListEnvelope ModificationListByReleaseNo(ModificationListHelper listHelper)
        {
            List<SpModification> list = this._ctx.SpModifications.Where(x => x.MoMrrecno == listHelper.MoMrrecno).ToList();
            foreach (SpModification record in list)
            {
                if (record != null)
                {
                    SpModSrLink spModSrLink = this._ctx.SpModSrLinks.FirstOrDefault(x => x.MsMono.Equals(record.MoNo));
                    if (spModSrLink != null)
                    {
                        SpSupportRequest supportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrNo.Equals(spModSrLink.MsSrno));
                        if (supportRequest != null)
                        {
                            record.srNo = supportRequest.SrNo;
                            record.srStatus = supportRequest.SrStat;
                            SpClient clients = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(supportRequest.SrCurecno));
                            if (clients != null)
                            {
                                record.Client = clients.CuNo;
                            }

                        }

                    }
                    SpSoftwareMaster softwareMaster = this._ctx.SpSoftwareMasters.FirstOrDefault(x => x.SmRecno.Equals(record.MoSmrecno));
                    if (softwareMaster != null)
                    {
                        record.program = softwareMaster.SmInname;
                    }
                    SpStaff assignstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoAsgsfrn));
                    if (assignstaff != null)
                    {
                        record.assign = assignstaff.SfName;
                    }
                    SpStaff Loggedstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoAsgsfrn));
                    if (Loggedstaff != null)
                    {
                        record.logged = Loggedstaff.SfName;
                    }
                    SpClient clent = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(record.MoAsgsfrn));
                    if (Loggedstaff != null)
                    {
                        record.logged = Loggedstaff.SfName;
                    }
                    SpMajorRelease majorRelease = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno.Equals(record.MoMrrecno));
                    if (majorRelease != null)
                    {
                        record.relNo = majorRelease.MrRelno;
                    }
                }
            }

            return new ModificationListEnvelope(0, list);
        }
        public ModificationListEnvelope ModificationListByProgram(ModificationListHelper listHelper)
        {
            List<SpModification> list = this._ctx.SpModifications.Where(x => x.MoMrrecno == listHelper.MoMrrecno && x.MoSmrecno.Equals(listHelper.MoSmrecno)).ToList();

            foreach (SpModification record in list)
            {
                if (record != null)
                {
                    SpModSrLink spModSrLink = this._ctx.SpModSrLinks.FirstOrDefault(x => x.MsMono.Equals(record.MoNo));
                    if (spModSrLink != null)
                    {
                        SpSupportRequest supportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrNo.Equals(spModSrLink.MsSrno));
                        if (supportRequest != null)
                        {
                            record.srNo = supportRequest.SrNo;

                        }
                    }
                    SpSoftwareMaster softwareMaster = this._ctx.SpSoftwareMasters.FirstOrDefault(x => x.SmRecno.Equals(record.MoSmrecno));
                    if (softwareMaster != null)
                    {
                        record.program = softwareMaster.SmInname;
                    }
                }
            }

            return new ModificationListEnvelope(0, list);
        }
        public SpModification GetbyMoRecno(int? moRecno)
        {
            SpModification spModification = this._ctx.SpModifications.FirstOrDefault(x => x.MoRecno == moRecno);
            return spModification;
        }
    }
}
