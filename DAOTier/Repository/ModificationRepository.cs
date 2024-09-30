using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.IdentityModel.Tokens;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;
using static iTextSharp.text.pdf.AcroFields;
using DAOTeir.ListHelpers;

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
                    SpApplication spApplication = this._ctx.SpApplications.FirstOrDefault(x => x.AmRecno.Equals(softwareMaster.SmAmrecno));
                    if (spApplication != null)
                    {
                        record.app = spApplication.AmGendesc;
                        SpProject spProject = this._ctx.SpProjects.FirstOrDefault(x => x.PjRecno.Equals(spApplication.AmPjrecno));
                        if (spProject != null)
                        {
                            record.pjno = spProject.PjNo;

                        }
                    }
                }
                SpStaff assignstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoAsgsfrn));
                if (assignstaff != null)
                {
                    record.assign = assignstaff.SfNo;
                }
                SpStaff Loggedstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoLogsfrn));
                if (Loggedstaff != null)
                {
                    record.logged = Loggedstaff.SfNo;
                }
                SpStaff Approvedstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoAppsfrn));
                if (Approvedstaff != null)
                {
                    record.ApprovedBy = Approvedstaff.SfNo;
                }
                SpStaff StaffInDevelopmentBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoAsgsfrn));
                if (StaffInDevelopmentBy != null)
                {
                    record.InDevelopmentBy = StaffInDevelopmentBy.SfNo;
                }
                SpStaff StaffScheduleBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoSchsfrn));
                if (StaffScheduleBy != null)
                {
                    record.ScheduleBy = StaffScheduleBy.SfNo;
                }
                SpStaff StaffvelidationReadyBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.ValidationReadyBy));
                if (StaffvelidationReadyBy != null)
                {
                    record.ValidReadyBy = StaffvelidationReadyBy.SfNo;
                }
                SpStaff StaffTestedOkBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoTstsfrn));
                if (StaffTestedOkBy != null)
                {
                    record.TestOkBy = StaffTestedOkBy.SfNo;
                }
                SpStaff StaffAssignForQaBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.AssignForQaBy));
                if (StaffAssignForQaBy != null)
                {
                    record.AssiForQaBy = StaffAssignForQaBy.SfNo;
                }
                SpStaff StaffInQaBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.InQaBy));
                if (StaffInQaBy != null)
                {
                    record.InQaStaffBy = StaffInQaBy.SfNo;
                }
                SpStaff StaffQaDoneBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoQasfrn));
                if (StaffQaDoneBy != null)
                {
                    record.QaDoneBy = StaffQaDoneBy.SfNo;
                }
                SpStaff StaffCustTestBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(record.MoQasfrn));
                if (StaffQaDoneBy != null)
                {
                    record.QaDoneBy = StaffQaDoneBy.SfNo;
                }
                SpMajorRelease majorRelease = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno.Equals(record.MoMrrecno));
                if (majorRelease != null)
                {
                    record.relNo = majorRelease.MrRelno;
                }
                if (!String.IsNullOrEmpty(record.MoVerscom))
                {
                    record.MoVerscom = record.MoVerscom.Trim();
                }
                if (String.IsNullOrEmpty(record.MoVerscom))
                {
                    record.MoVerscom = null;
                }
                if (!String.IsNullOrEmpty(record.MoVerstst))
                {
                    record.MoVerstst = record.MoVerstst.Trim();
                }
                if (String.IsNullOrEmpty(record.MoVerstst))
                {
                    record.MoVerstst = null;
                }
                if (String.IsNullOrEmpty(record.MoVerstst))
                {
                    record.MoVerstst = null;
                }
                /*record.MoCutst*/
                SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == record.MoCutst);
                if (client != null) 
                {
                    record.DeleverToCust= client.CuNo;
                }
                 
            }
            return new ModificationListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpModification> GetQueryCriterion(ModificationListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<SpModification> query = this._ctx.SpModifications;
            var predicate = PredicateBuilder.True<SpModification>();
            if (!String.IsNullOrEmpty(listHelper.MoNoFrom) && listHelper.MoNoFrom != "null")
            {
                predicate = predicate.And(x => string.Compare(x.MoNo.Trim(), listHelper.MoNoFrom) >= 0 &&
                string.Compare(x.MoNo.Trim(), listHelper.MoNoTo) <= 0);
            }

            if (!String.IsNullOrEmpty(listHelper.MoVerscomFrom) && listHelper.MoVerscomFrom != "null")
            {
                predicate = predicate.And(x => string.Compare(x.MoVerscom.Trim(), listHelper.MoVerscomFrom) >= 0 &&
                string.Compare(x.MoVerscom.Trim(), listHelper.MoVerscomTo) <= 0);
            }
            if (listHelper.MoRecno > 0)
            {
                predicate = predicate.And(p => p.MoRecno.Equals(listHelper.MoRecno));
            }
            if (listHelper.MoMrrecno > 0)
            {
                predicate = predicate.And(p => p.MoMrrecno.Equals(listHelper.MoMrrecno));
            }
            if (listHelper.MoSmrecno > 0)
            {
                predicate = predicate.And(p => p.MoSmrecno.Equals(listHelper.MoSmrecno));
            }
            if (!String.IsNullOrEmpty(listHelper.MoCategry) && listHelper.MoCategry != "null")
            {
                predicate = predicate.And(p => p.MoCategry.Contains(listHelper.MoCategry));
            }
            if (!String.IsNullOrEmpty(listHelper.MoDegdiff) && listHelper.MoDegdiff != "null")
            {
                predicate = predicate.And(p => p.MoDegdiff.Contains(listHelper.MoDegdiff));
            }
            if (!String.IsNullOrEmpty(listHelper.MoPriorty) && listHelper.MoPriorty != "null")
            {
                predicate = predicate.And(p => p.MoPriorty.Contains(listHelper.MoPriorty));
            }
            if (!String.IsNullOrEmpty(listHelper.MoStatus) && listHelper.MoStatus != "null")
            {
                predicate = predicate.And(p => p.MoStatus.Contains(listHelper.MoStatus));
            }
            if (!String.IsNullOrEmpty(listHelper.MoGendesc) && listHelper.MoGendesc != "null")
            {
                predicate = predicate.And(p => p.MoGendesc.Contains(listHelper.MoGendesc));
            }
            if (!String.IsNullOrEmpty(listHelper.MoDetdesc) && listHelper.MoDetdesc != "null")
            {
                predicate = predicate.And(p => p.MoDetdesc.Contains(listHelper.MoDetdesc));
            }
            if (listHelper.startMoDatein != null && listHelper.endMoDatein != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.startMoDatein);
                DateTime endDate = DateTime.Parse(listHelper.endMoDatein);

                predicate = predicate.And(p => p.MoDatein >= fromDate && p.MoDatein <= endDate);
            }
            if (listHelper.startMoDatecom != null && listHelper.endMoDatecom != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.startMoDatecom);
                DateTime endDate = DateTime.Parse(listHelper.endMoDatecom);

                predicate = predicate.And(p => p.MoDatecom >= fromDate && p.MoDatecom <= endDate);
            }
            if (listHelper.startMoDatereq != null && listHelper.endMoDatereq != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.startMoDatereq);
                DateTime endDate = DateTime.Parse(listHelper.endMoDatereq);

                predicate = predicate.And(p => p.MoDatereq >= fromDate && p.MoDatereq <= endDate);
            }

            if (!String.IsNullOrEmpty(listHelper.startMoDatereq) && listHelper.startMoDatereq != "null")
            {
                predicate = predicate.And(p => p.MoDatereq >= DateTime.Parse(listHelper.startMoDatereq));

            }
            if (!String.IsNullOrEmpty(listHelper.endMoDatereq) && listHelper.endMoDatereq != "null")
            {
                predicate = predicate.And(p => p.MoDatereq <= DateTime.Parse(listHelper.endMoDatereq));

            }
            if (!String.IsNullOrEmpty(listHelper.MoStatus) && listHelper.MoStatus != "null")
            {
                predicate = predicate.And(p => p.MoStatus.Contains(listHelper.MoStatus));
            }

            if (listHelper.MoLogsfrn > 0)
            {
                predicate = predicate.And(p => p.MoLogsfrn.Equals(listHelper.MoLogsfrn));
            }
            if (listHelper.MoAsgsfrn > 0)
            {
                predicate = predicate.And(p => p.MoAsgsfrn.Equals(listHelper.MoAsgsfrn));
            }
            if (!String.IsNullOrEmpty(listHelper.MoVerscomFrom) && listHelper.MoVerscomFrom != "null")
            {
                predicate = predicate.And(x => string.Compare(x.MoVerscom.Trim(), listHelper.MoVerscomFrom) >= 0 &&
                string.Compare(x.MoVerscom.Trim(), listHelper.MoVerscomTo) <= 0);
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.MoRecno.ToString().Contains(listHelper.QuickSearch) || p.MoNo.Contains(listHelper.QuickSearch) || p.MoNo.Contains(listHelper.QuickSearch.ToLower()) || p.MoGendesc.Contains(listHelper.QuickSearch) || p.MoGendesc.Contains(listHelper.QuickSearch.ToLower()));
            }

            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "MoUpdate" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpModification Get(int Id)
        {
            SpModification spModification = this._ctx.SpModifications.FirstOrDefault(x => x.MoRecno == Id);
            SpModSrLink spModSrLink = this._ctx.SpModSrLinks.FirstOrDefault(x => x.MsMono.Equals(spModification.MoNo));
            if (spModSrLink != null)
            {
                SpSupportRequest supportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrNo.Equals(spModSrLink.MsSrno));
                if (supportRequest != null)
                {
                    spModification.srNo = supportRequest.SrNo;
                    spModification.srStatus = supportRequest.SrStat;
                    SpClient clients = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(supportRequest.SrCurecno));
                    if (clients != null)
                    {
                        spModification.Client = clients.CuNo;
                    }

                }

            }
            SpSoftwareMaster softwareMaster = this._ctx.SpSoftwareMasters.FirstOrDefault(x => x.SmRecno.Equals(spModification.MoSmrecno));
            if (softwareMaster != null)
            {
                spModification.program = softwareMaster.SmInname;
            }
            SpStaff assignstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spModification.MoAsgsfrn));
            if (assignstaff != null)
            {
                spModification.assign = assignstaff.SfNo;
            }
            SpStaff Loggedstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spModification.MoLogsfrn));
            if (Loggedstaff != null)
            {
                spModification.logged = Loggedstaff.SfNo;
            }
            SpStaff Approvedstaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spModification.MoAppsfrn));
            if (Approvedstaff != null)
            {
                spModification.ApprovedBy = Approvedstaff.SfNo;
            }
            SpStaff StaffInDevelopmentBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spModification.MoAsgsfrn));
            if (StaffInDevelopmentBy != null)
            {
                spModification.InDevelopmentBy = StaffInDevelopmentBy.SfNo;
            }
            SpStaff StaffScheduleBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spModification.MoSchsfrn));
            if (StaffScheduleBy != null)
            {
                spModification.ScheduleBy = StaffScheduleBy.SfNo;
            }
            SpStaff StaffvelidationReadyBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spModification.ValidationReadyBy));
            if (StaffvelidationReadyBy != null)
            {
                spModification.ValidReadyBy = StaffvelidationReadyBy.SfNo;
            }
            SpStaff StaffTestedOkBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spModification.MoTstsfrn));
            if (StaffTestedOkBy != null)
            {
                spModification.TestOkBy = StaffTestedOkBy.SfNo;
            }
            SpStaff StaffAssignForQaBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spModification.AssignForQaBy));
            if (StaffAssignForQaBy != null)
            {
                spModification.AssiForQaBy = StaffAssignForQaBy.SfNo;
            }
            SpStaff StaffInQaBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spModification.InQaBy));
            if (StaffInQaBy != null)
            {
                spModification.InQaStaffBy = StaffInQaBy.SfNo;
            }
            SpStaff StaffQaDoneBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spModification.MoQasfrn));
            if (StaffQaDoneBy != null)
            {
                spModification.QaDoneBy = StaffQaDoneBy.SfNo;
            }
            SpStaff StaffCustTestBy = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spModification.MoQasfrn));
            if (StaffQaDoneBy != null)
            {
                spModification.QaDoneBy = StaffQaDoneBy.SfNo;
            }
            SpMajorRelease majorRelease = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno.Equals(spModification.MoMrrecno));
            if (majorRelease != null)
            {
                spModification.relNo = majorRelease.MrRelno;
            }
            if (!String.IsNullOrEmpty(spModification.MoVerscom))
            {
                spModification.MoVerscom = spModification.MoVerscom.Trim();
            }
            if (String.IsNullOrEmpty(spModification.MoVerscom))
            {
                spModification.MoVerscom = null;
            }
            if (!String.IsNullOrEmpty(spModification.MoVerstst))
            {
                spModification.MoVerstst = spModification.MoVerstst.Trim();
            }
            if (String.IsNullOrEmpty(spModification.MoVerstst))
            {
                spModification.MoVerstst = null;
            }
            if (String.IsNullOrEmpty(spModification.MoVerstst))
            {
                spModification.MoVerstst = null;
            }
            /*record.MoCutst*/
            SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == spModification.MoCutst);
            if (client != null)
            {
                spModification.DeleverToCust = client.CuNo;
            }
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

        public List<SpSoftwareMaster> GetSPSoftwareMasterByRecNo(int smRecNo)
        {
            return this._ctx.SpSoftwareMasters.Where(x => Convert.ToInt16(x.SmRecno.ToString().Trim()) == smRecNo).ToList();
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
                        record.TargetType = softwareMaster.SmOutmext;
                        record.RelNoteName = softwareMaster.SmGendesc;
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
        private void SetAdvancedGridFilters(ModificationListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;

            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");

            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "modNo":
                        listHelper.MoNo = filter.value;
                        break;
                    case "modNoFrom":
                        /*  this._ctx.SpModifications.Add();*/
                        listHelper.MoNoFrom = filter.value;
                        /*listHelper.MoNoFrom = int.Parse(filter.value);*/
                        break;
                    case "modNoTo":
                        listHelper.MoNoTo = filter.value;
                        break;
                    case "modVersion":
                        listHelper.MoVerscom = filter.value;
                        break;
                    case "modVersionFrom":
                        listHelper.MoVerscomFrom = filter.value;
                        break;
                    case "modVersionTo":
                        listHelper.MoVerscomTo = filter.value;
                        break;
                    case "modGendesc":
                        listHelper.MoGendesc = filter.value;
                        break;
                    case "modDetdesc":
                        listHelper.MoDetdesc = filter.value;
                        break;
                    case "modCategry":
                        listHelper.MoCategry = filter.value;
                        break;
                    case "modDegdiff":
                        listHelper.MoDegdiff = filter.value;
                        break;
                    case "modPriorty":
                        listHelper.MoPriorty = filter.value;
                        break;
                    case "moStatus":
                        listHelper.MoStatus = filter.value;
                        break;

                    case "loggedby":
                        if (!string.IsNullOrEmpty(filter.value) && filter.value != "null")
                        {
                            listHelper.MoLogsfrn = int.Parse(filter.value);
                        }
                        break;

                    case "assignto":
                        if (!string.IsNullOrEmpty(filter.value) && filter.value != "null")
                        {
                            listHelper.MoAsgsfrn = int.Parse(filter.value);
                        }
                        break;

                    case "modRelno":
                        if (filter.value != null && filter.value != "null")
                        {
                            listHelper.MoMrrecno = int.Parse(filter.value);
                        }
                        break;
                    case "modSource":
                        if (filter.value != null && filter.value != "null")
                        {
                            listHelper.MoSmrecno = int.Parse(filter.value);
                        }
                        break;
                    case "inputDate":

                        if (filter.value != null)
                        {
                            string[] dates = filter.value.Split('-');
                            if (dates.Length == 2)
                            {
                                string startDate = dates[0];
                                string endDate = dates[1];
                                listHelper.startMoDatein = startDate;
                                listHelper.endMoDatein = endDate;
                            }
                        }
                        break;
                    case "completeDate":

                        if (filter.value != null)
                        {
                            string[] dates = filter.value.Split('-');
                            if (dates.Length == 2)
                            {
                                string startDate = dates[0];
                                string endDate = dates[1];
                                listHelper.startMoDatecom = startDate;
                                listHelper.endMoDatecom = endDate;
                            }
                        }
                        break;
                    case "requireDate":

                        if (filter.value != null)
                        {
                            string[] dates = filter.value.Split('-');
                            if (dates.Length == 2)
                            {
                                string startDate = dates[0];
                                string endDate = dates[1];
                                listHelper.startMoDatereq = startDate;
                                listHelper.endMoDatereq = endDate;
                            }
                        }
                        break;

                    default:
                        break;
                }
            }
        }
        public List<SpModification> GetModificationList(ModificationListHelper listHelper)
        {
            IQueryable<SpModification> query = GetQueryCriterion(listHelper);
            return query.OrderByDescending(x => x.MoNo).ToList();
        }
        public ModificationListEnvelope GetAllDropdownList()
        {
            List<SpModification> list = this._ctx.SpModifications.ToList();
            return new ModificationListEnvelope(list.Count, list);
        }
    }
}
