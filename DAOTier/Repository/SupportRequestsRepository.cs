using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Contracts;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DAOTeir.Repository
{
    public class SupportRequestsRepository
    {
        private localdbContext _ctx;

        public SupportRequestsRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public SupportRequestsListEnvelope GetListEnvelope(SupportRequestsListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpSupportRequest> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (var item in list)
            {
                SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.SrCurecno));
                if (spClient != null)
                {
                    item.clientCuNo = spClient.CuName;
                    item.clientTelPhone = spClient.CuTelno;
                    SpContract spContract = this._ctx.SpContracts.FirstOrDefault(x => x.CoCurecno.Equals(spClient.CuRecno) && x.CoType == "SLA" && x.CoActflg == true);
                    if (spContract != null)
                    {
                        item.FromSlaDate = spContract.CoStdate;
                        item.ToSlaDate = spContract.CoEndate;
                        item.TotalSlaHr = spContract.CoSupphrs;

                        // Assuming spContract is a variable available in your context
                        string query1 = $@"SELECT * FROM spTimesheet WHERE ts_srrecno IN (SELECT sr_recno FROM spSupportRequests WHERE sr_curecno = {spClient.CuRecno}) AND ts_sttime >= '{spContract.CoStdate:yyyy-MM-dd HH:mm:ss}' AND ts_sttime <= '{spContract.CoEndate:yyyy-MM-dd HH:mm:ss}'";
                        List<SpTimesheet> timeSheetList = _ctx.SpTimesheets.FromSqlRaw(query1).AsNoTracking().ToList();

                        if (timeSheetList != null && timeSheetList.Count > 0)
                        {
                            foreach (var timesheet in timeSheetList)
                            {
                                item.SlaHrUsed = item.SlaHrUsed + timesheet.TsMinutes;
                            }
                        }
                        item.SlaHrUsed /= 60;
                    }
                    item.validSla = "Valid";
                    if (item.TotalSlaHr == 0)
                    {
                        item.validSla = "Invalid";
                    }
                    if (item.TotalSlaHr > 0 && item.TotalSlaHr < item.SlaHrUsed)
                    {
                        item.validSla = "Invalid";
                    }
                    if (DateTime.Now > item.ToSlaDate || DateTime.Now < item.FromSlaDate)
                    {
                        item.validSla = "Invalid";
                    }
                }

                SpClient spClientPhone = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.SrCurecno));
                if (spClientPhone != null)
                {
                    item.teliphone = spClientPhone.CuTelno;
                }
                SpClient spClientAvraite = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.SrCurecno));
                if (spClientAvraite != null)
                {
                    item.abbreviated = spClientAvraite.CuAbvdial;
                }
                SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.SrLogsfrn));
                if (spStaff != null)
                {
                    item.loggedBy = spStaff.SfName;
                }
                SpStaff spStaffTo = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.SrAsgsfrn));
                if (spStaffTo != null)
                {
                    item.assingTo = spStaffTo.SfName;
                }
                SpProject spProject = this._ctx.SpProjects.FirstOrDefault(x => x.PjRecno.Equals(item.SrPjrecno));
                if (spProject != null)
                {
                    item.project = spProject.PjNo;
                }
                if (!String.IsNullOrEmpty(item.SrQuotno))
                {
                    item.SrQuotno = null;
                }
                if (!String.IsNullOrEmpty(item.SrInvno))
                {
                    item.SrInvno = null;
                }
                SpContact contact = this._ctx.SpContacts.FirstOrDefault(x => x.CtName.Equals(item.SrContact));
                if (contact != null)
                {
                    item.ctRecno = contact.CtRecno;
                }
            }
            return new SupportRequestsListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpSupportRequest> GetQueryCriterion(SupportRequestsListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<SpSupportRequest> query = this._ctx.SpSupportRequests;
            var predicate = PredicateBuilder.True<SpSupportRequest>();
            if (!String.IsNullOrEmpty(listHelper.SrContact))
            {
                predicate = predicate.And(p => p.SrContact.Equals(listHelper.SrContact));
            }
            if (!String.IsNullOrEmpty(listHelper.SrNo))
            {
                predicate = predicate.And(p => p.SrNo.Equals(listHelper.SrNo));
            }
            if (!String.IsNullOrEmpty(listHelper.SrNo) && listHelper.SrNo != "undefined")
            {
                predicate = predicate.And(p => p.SrNo.Equals(listHelper.SrNo));
            }
            if (listHelper.SrCurecno > 0 && listHelper.SrCurecno != null)
            {
                predicate = predicate.And(p => p.SrCurecno.Equals(listHelper.SrCurecno));
            }
            if (!String.IsNullOrEmpty(listHelper.SrPrty) && listHelper.SrPrty != "null")
            {
                predicate = predicate.And(p => p.SrPrty.Equals(listHelper.SrPrty));
            }
            if (listHelper.SrPjrecno > 0)
            {
                predicate = predicate.And(p => p.SrPjrecno.Equals(listHelper.SrPjrecno));
            }
            if (!String.IsNullOrEmpty(listHelper.SrCatg) && listHelper.SrCatg != "null")
            {
                predicate = predicate.And(p => p.SrCatg.Equals(listHelper.SrCatg));
            }
            if (!String.IsNullOrEmpty(listHelper.SrStat) && listHelper.SrStat != "null")
            {
                predicate = predicate.And(p => p.SrStat.Trim().Equals(listHelper.SrStat));
            }
            if (!String.IsNullOrEmpty(listHelper.SrDescription) && listHelper.SrDescription != "null")
            {
                predicate = predicate.And(p => p.SrDescription.Contains(listHelper.SrDescription));
            }
            if (!String.IsNullOrEmpty(listHelper.SrGendesc) && listHelper.SrGendesc != "null")
            {
                predicate = predicate.And(p => p.SrGendesc.Contains(listHelper.SrGendesc));
            }
            if (listHelper.SrLogsfrn > 0)
            {
                predicate = predicate.And(p => p.SrLogsfrn.Equals(listHelper.SrLogsfrn));
            }
            if (listHelper.SrAsgsfrn > 0)
            {
                predicate = predicate.And(p => p.SrAsgsfrn.Equals(listHelper.SrAsgsfrn));
            }
            if (listHelper.SrTmF != null)
            {
                predicate = predicate.And(p => p.SrTmF.Equals(listHelper.SrTmF));
            }
            if (listHelper.InputFromDate != null && listHelper.InputEndDate != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.InputFromDate);
                DateTime endDate = DateTime.Parse(listHelper.InputEndDate);

                predicate = predicate.And(p => p.SrIndate >= fromDate && p.SrIndate <= endDate);
            }
            if (listHelper.CompleteFromDate != null && listHelper.CompleteEndDate != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.CompleteFromDate);
                DateTime endDate = DateTime.Parse(listHelper.CompleteEndDate);

                predicate = predicate.And(p => p.SrOutdate >= fromDate && p.SrOutdate <= endDate);
            }
            if (listHelper.LastActionFromDate != null && listHelper.LastActionEndDate != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.LastActionFromDate);
                DateTime endDate = DateTime.Parse(listHelper.LastActionEndDate);

                predicate = predicate.And(p => p.SrUpdate >= fromDate && p.SrUpdate <= endDate);
            }
            if (listHelper.NextActionFromDate != null && listHelper.NextActionEndDate != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.NextActionFromDate);
                DateTime endDate = DateTime.Parse(listHelper.NextActionEndDate);

                predicate = predicate.And(p => p.SrReqdate >= fromDate && p.SrReqdate <= endDate);
            }
            if (!String.IsNullOrEmpty(listHelper.SrBugfix) && listHelper.SrBugfix != "null")
            {
                predicate = predicate.And(p => p.SrBugfix.Equals(listHelper.SrBugfix));
            }

            if (listHelper.QuoteStatus > 0 && listHelper.QuoteStatus != null)
            {
                List<int?> quoteSrRecnoList = this.GetSrRecnoBasisQuoteStatus(listHelper.QuoteStatus);
                predicate = predicate.And(p => quoteSrRecnoList.Contains(p.SrRecno));
            }
            if (listHelper.InvStatus != null)
            {
                List<int?> invSrRecnoList = this.GetSrRecnoBasisInvStatus(listHelper.InvStatus);
                predicate = predicate.And(p => invSrRecnoList.Contains(p.SrRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.InvioceNo))
            {
                List<int?> invSrRecnoList = this.GetSrRecnoBasisInvNo(listHelper.InvioceNo);
                predicate = predicate.And(p => invSrRecnoList.Contains(p.SrRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.SrRecno.ToString().Contains(listHelper.QuickSearch) || p.SrContact.Contains(listHelper.QuickSearch)
                || p.SrDetdesc.Contains(listHelper.QuickSearch) || p.SrGendesc.Contains(listHelper.QuickSearch.ToLower()) || p.SrGendesc.Contains(listHelper.QuickSearch));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "srIndate" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public SpSupportRequest Get(string? Id)
        {
            SpSupportRequest spSupportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrNo == Id);
            return spSupportRequest;
        }
        public SpSupportRequest GetbySrRecno(int? srRecno)
        {
            SpSupportRequest spSupportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrRecno == srRecno);
            return spSupportRequest;
        }

        public List<SpSupportRequest> GetListbySrRecno(int? srRecno)
        {
            return this._ctx.SpSupportRequests.Where(x => x.SrRecno.ToString().Trim() == srRecno.ToString()).ToList();
        }
        public SpSupportRequest Create(SpSupportRequest spSupportRequest)
        {
            this._ctx.SpSupportRequests.Add(spSupportRequest);
            this._ctx.SaveChanges();
            return spSupportRequest;
        }

        public void UpdateModCompleteStatus(string srNo)
        {
            string query = string.Format("Update spSupportRequests set sr_stat=Case when ((Select Isnull(Count(mo_recno),0) from spModifications where mo_no In (Select ms_mono from spModSrLink where ms_srno='{0}') and mo_status!='COMPLETED ')>0) then sr_stat else 'MOD COMP' end where sr_recno='{0}'", srNo);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
        public SpSupportRequest Update(SpSupportRequest spSupportRequest)
        {
            this._ctx.SpSupportRequests.Update(spSupportRequest);
            this._ctx.SaveChanges();
            return spSupportRequest;
        }
        public List<SpSupportRequest> GetAllList()
        {
            List<SpSupportRequest> GetAllList = this._ctx.SpSupportRequests.ToList();
            return GetAllList;
        }
        private void SetAdvancedGridFilters(SupportRequestsListHelper listHelper)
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
                filter.value = filter.value == "null" ? null : filter.value;
                switch (filter.property)
                {
                    case "client":
                        if (filter.value != null)
                        {
                            listHelper.SrCurecno = int.Parse(filter.value);
                        }
                        break;

                    case "srCurecno":
                        if (filter.value != null)
                        {
                            listHelper.SrCurecno = int.Parse(filter.value);
                        }
                        break;
                    case "priority":

                        if (filter.value != null)
                        {
                            listHelper.SrPrty = filter.value;
                        }
                        break;

                    case "srPrty":

                        if (filter.value != null)
                        {
                            listHelper.SrPrty = filter.value;
                        }
                        break;

                    case "project":
                        if (filter.value != null)
                        {
                            listHelper.SrPjrecno = int.Parse(filter.value);
                        }
                        break;

                    case "srNo":
                        if (filter.value != null)
                        {
                            listHelper.SrNo = filter.value == "null" ? null : filter.value;
                        }
                        break;

                    case "srStat":
                        if (filter.value != null)
                        {
                            listHelper.SrStat = filter.value;
                        }
                        break;

                    case "category":
                        if (filter.value != null)
                        {
                            listHelper.SrCatg = filter.value;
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

                                listHelper.InputFromDate = startDate;
                                listHelper.InputEndDate = endDate;
                            }
                        }
                        break;

                    case "description":
                        if (filter.value != null)
                        {
                            listHelper.SrDescription = filter.value;
                        }
                        break;

                    case "general":
                        if (filter.value != null)
                        {
                            listHelper.SrGendesc = filter.value;
                        }
                        break;

                    case "srGendesc":
                        if (filter.value != null)
                        {
                            listHelper.SrGendesc = filter.value;
                        }
                        break;

                    case "loggedby":
                        if (filter.value != null)
                        {
                            listHelper.SrLogsfrn = int.Parse(filter.value);
                        }
                        break;

                    case "assignto":
                        if (filter.value != null)
                        {
                            listHelper.SrAsgsfrn = int.Parse(filter.value);
                        }
                        break;

                    case "chargeable":
                        if (filter.value != null)
                        {
                            listHelper.SrTmF = filter.value == "1" ? true : false;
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
                                listHelper.CompleteFromDate = startDate;
                                listHelper.CompleteEndDate = endDate;
                            }
                        }
                        break;

                    case "nextActionDate":

                        if (filter.value != null)
                        {
                            string[] dates = filter.value.Split('-');
                            if (dates.Length == 2)
                            {
                                string startDate = dates[0];
                                string endDate = dates[1];
                                listHelper.NextActionFromDate = startDate;
                                listHelper.NextActionEndDate = endDate;
                            }
                        }
                        break;
                    case "lastActionDate":

                        if (filter.value != null)
                        {
                            string[] dates = filter.value.Split('-');
                            if (dates.Length == 2)
                            {
                                string startDate = dates[0];
                                string endDate = dates[1];
                                listHelper.LastActionFromDate = startDate;
                                listHelper.LastActionEndDate = endDate;
                            }
                        }
                        break;
                    case "bugfix":
                        if (filter.value != null)
                        {
                            listHelper.SrBugfix = filter.value;
                        }
                        break;
                    case "quoteStatus":
                        if (filter.value != null)
                        {
                            listHelper.QuoteStatus = int.Parse(filter.value);
                        }
                        break;
                    case "invStatus":
                        if (filter.value != null)
                        {
                            listHelper.InvStatus = int.Parse(filter.value);
                        }
                        break;
                    case "invoiceNo":
                        if (filter.value != null)
                        {
                            listHelper.InvioceNo = filter.value;
                        }
                        break;
                    case "status":
                        if (filter.value != null)
                        {
                            listHelper.SrStat = filter.value;
                        }
                        break;
                    default:
                        break;
                }
            }

        }
        public SupportRequestsListEnvelope GetAllList(SupportRequestsListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpSupportRequest> list = query.ToList();
            foreach (var item in list)
            {
                SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.SrCurecno));
                if (spClient != null)
                {
                    item.clientCuNo = spClient.CuName;
                }
                SpClient spClientPhone = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.SrCurecno));
                if (spClientPhone != null)
                {
                    item.teliphone = spClientPhone.CuTelno;
                }
                SpClient spClientAvraite = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.SrCurecno));
                if (spClientAvraite != null)
                {
                    item.abbreviated = spClientAvraite.CuAbvdial;
                }
                SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.SrAsgsfrn));
                if (spStaff != null)
                {
                    item.loggedBy = spStaff.SfName;
                }
                SpStaff spStaffTo = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.SrLogsfrn));
                if (spStaffTo != null)
                {
                    item.assingTo = spStaffTo.SfName;
                }
                SpProject spProject = this._ctx.SpProjects.FirstOrDefault(x => x.PjRecno.Equals(item.SrPjrecno));
                if (spProject != null)
                {
                    item.project = spProject.PjNo;
                }
                if (!String.IsNullOrEmpty(item.SrQuotno))
                {
                    item.SrQuotno = null;
                }
                if (!String.IsNullOrEmpty(item.SrInvno))
                {
                    item.SrInvno = null;
                }
                if (!String.IsNullOrEmpty(item.SrCatg))
                {
                    item.SrCatg = null;
                }
            }
            return new SupportRequestsListEnvelope(totalRecordCount, list);
        }

        public SupportRequestsListEnvelope GetSRListForDashbord(SupportRequestsListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpSupportRequest> list = query.ToList();
            foreach (var item in list)
            {
                if (item.SrNactd != null)
                {
                    if (item.SrNactd == DateTime.Now)
                    {
                        item.ScheduleStatus = "Today";
                    }
                    if (item.SrNactd > DateTime.Now)
                    {
                        item.ScheduleStatus = "Past";
                    }
                }
                item.IsShow = 0;
                item.SRModificationLit = new List<SpModification>();
                List<SpModSrLink> spModSrLinkList = this._ctx.SpModSrLinks.Where(x => x.MsSrno.Trim().Equals(item.SrRecno.ToString().Trim())).ToList();

                foreach (var data in spModSrLinkList)
                {
                    SpModification spModification = this._ctx.SpModifications.FirstOrDefault(x => x.MoNo.Equals(data.MsMono) && x.MoStatus != "COMPLETED ");
                    if (spModification == null) continue;
                    item.SRModificationLit.Add(spModification);
                }
            }
            return new SupportRequestsListEnvelope(totalRecordCount, list);
        }
        public SupportRequestsListEnvelope GetAllDropdownList()
        {
            List<SpSupportRequest> list = this._ctx.SpSupportRequests.ToList();
            return new SupportRequestsListEnvelope(list.Count, list);
        }
        private List<int?> GetSrRecnoBasisQuoteStatus(int? quoteStatus)
        {
            var srRecnoNoList = this._ctx.Quotations.Where(x => x.Status.Equals(quoteStatus)).ToList();
            List<int?> getSrRecno = srRecnoNoList.Select(p => p.SrRecno).ToList();
            return getSrRecno;
        }
        private List<int?> GetSrRecnoBasisInvStatus(int? invStatus)
        {
            var srRecnoNoList = this._ctx.Invoices.Where(x => x.Status.Equals(invStatus)).ToList();
            List<int?> getSrRecno = srRecnoNoList.Select(p => p.SrRecNo).ToList();
            return getSrRecno;
        }
        private List<int?> GetSrRecnoBasisInvNo(string? invNo)
        {
            var srRecnoNoList = this._ctx.Invoices.Where(x => x.InvoiceNumber.Equals(invNo)).ToList();
            List<int?> getSrRecno = srRecnoNoList.Select(p => p.SrRecNo).ToList();
            return getSrRecno;
        }
    }
}
