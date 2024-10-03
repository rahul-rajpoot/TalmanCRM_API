using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;
using static iTextSharp.text.pdf.AcroFields;

namespace DAOTeir.Repository
{
    public class ClientRepository
    {
        private localdbContext _ctx;

        public ClientRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ClientListEnvelope GetListEnvelope(ClientListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpClient> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (var item in list)
            {
                if (!String.IsNullOrEmpty(item.CuType))
                {
                    item.CuType = item.CuType.Trim();
                }
                if (String.IsNullOrEmpty(item.CuType))
                {
                    item.CuType = null;
                }
                SpContract spContract = this._ctx.SpContracts.FirstOrDefault(x => x.CoCurecno.Equals(item.CuRecno) && x.CoType == "SLA" && x.CoActflg == true);
                if (spContract != null)
                {
                    item.SlaFromDate = spContract.CoStdate;
                    item.SlaToDate = spContract.CoEndate;
                    item.TotalSlaHr = spContract.CoSupphrs;

                    // Assuming spContract is a variable available in your context
                    string query1 = $@"SELECT * FROM spTimesheet WHERE ts_srrecno IN (SELECT sr_recno FROM spSupportRequests WHERE sr_curecno = {item.CuRecno}) AND ts_sttime >= '{spContract.CoStdate:yyyy-MM-dd HH:mm:ss}' AND ts_sttime <= '{spContract.CoEndate:yyyy-MM-dd HH:mm:ss}'";
                    List<SpTimesheet> timeSheetList = _ctx.SpTimesheets.FromSqlRaw(query1).AsNoTracking().ToList();

                    if (timeSheetList == null || timeSheetList.Count <= 0)
                        continue;

                    foreach (var timesheet in timeSheetList)
                    {
                        item.SlaHrUsed += timesheet.TsMinutes;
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
                if (DateTime.Now > item.SlaToDate || DateTime.Now < item.SlaFromDate)
                {
                    item.validSla = "Invalid";
                }
            }
            return new ClientListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpClient> GetQueryCriterion(ClientListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<SpClient> query = this._ctx.SpClients;
            var predicate = PredicateBuilder.True<SpClient>();
            if (!String.IsNullOrEmpty(listHelper.CuName))
            {
                predicate = predicate.And(p => p.CuName.Contains(listHelper.CuName));
            }

            if (!String.IsNullOrEmpty(listHelper.CuCtry))
            {
                predicate = predicate.And(p => p.CuCtry.Contains(listHelper.CuCtry));
            }
            if (!String.IsNullOrEmpty(listHelper.CuAbvdial))
            {
                predicate = predicate.And(p => p.CuAbvdial.Contains(listHelper.CuAbvdial));
            }
            if (!String.IsNullOrEmpty(listHelper.CuRegncde))
            {
                predicate = predicate.And(p => p.CuRegncde.Contains(listHelper.CuRegncde));
            }
            if (!String.IsNullOrEmpty(listHelper.CuIndstry))
            {
                predicate = predicate.And(p => p.CuIndstry.Contains(listHelper.CuIndstry));
            }
            if (!String.IsNullOrEmpty(listHelper.CuType))
            {
                predicate = predicate.And(p => p.CuType.Contains(listHelper.CuType));
            }
            if (!String.IsNullOrEmpty(listHelper.CuTown))
            {
                predicate = predicate.And(p => p.CuTown.Contains(listHelper.CuTown));
            }
            if (listHelper.StartDate != null && listHelper.EndDate != null)
            {
                DateTime StartDate = listHelper.StartDate == null ? DateTime.Now : DateTime.Parse(listHelper.StartDate);
                DateTime EndDate = listHelper.EndDate == null ? DateTime.Now : DateTime.Parse(listHelper.EndDate);
                predicate = predicate.And(p => p.CuCrdate >= StartDate && p.CuCrdate <= EndDate);
            }


            if (!String.IsNullOrEmpty(listHelper.CuNo) && listHelper.CuNo != "undefined")
            {
                predicate = predicate.And(p => p.CuNo.Contains(listHelper.CuNo));
            }
            if (!String.IsNullOrEmpty(listHelper.CuState) && listHelper.CuState != "undefined")
            {
                predicate = predicate.And(p => p.CuState.Contains(listHelper.CuState));
            }
            if (listHelper.CuRecno > 0)
            {
                predicate = predicate.And(p => p.CuRecno.Equals(listHelper.CuRecno));
            }
            if (listHelper.ContactRecno > 0 && listHelper.ContactRecno != null)
            {
                predicate = predicate.And(p => p.CuRecno.Equals(listHelper.ContactRecno));
            }
            if (listHelper.CuObsolF == true)
            {
                predicate = predicate.And(p => p.CuObsolF.Equals(listHelper.CuObsolF));
            }
            if (listHelper.CuObsolF == false)
            {
                predicate = predicate.And(p => p.CuObsolF.Equals(listHelper.CuObsolF));
            }
            if (!String.IsNullOrEmpty(listHelper.SystemCode) && listHelper.SystemCode != "undefined")
            {
                List<int> systemCurecNoList = this.GetCurecnoBasisOnSystem(listHelper.SystemCode);
               predicate = predicate.And(p => systemCurecNoList.Contains(p.CuRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.CuRecno.ToString().Equals(listHelper.QuickSearch.ToString()) || p.CuName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.CuAdd1.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.CuAdd2.Contains(listHelper.QuickSearch) || p.CuTown.Contains(listHelper.QuickSearch) || p.CuNo.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "CuNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public SpClient Get(string? cuNo)
        {
            SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuNo == cuNo);
            return spClient;
        }
        public SpClient GetRecNo(int? cuRecNo)
        {
            SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == cuRecNo);
            return spClient;
        }
        public string commaSeperated(List<string> list)
        {
            return string.Join(", ", list);
        }
        public SpClient Create(SpClient spClient)
        {
            this._ctx.SpClients.Add(spClient);
            this._ctx.SaveChanges();
            return spClient;
        }
        public void Update(SpClient spClient)
        {
            this._ctx.SpClients.Update(spClient);
            this._ctx.SaveChanges();
        }
        public ClientListEnvelope GetDropdownList()
        {
            List<SpClient> list = this._ctx.SpClients.ToList();
            return new ClientListEnvelope(list.Count, list);
        }

        public List<SpClient> GetClientListByLoginRecNo(int loginRecNo)
        {
            var query = string.Format("Select * from spClients client, spContacts c, Login_role r where client.cu_recno=c.ct_curecno and c.ct_recNo=r.entity_rec_no and r.login_id={0}", loginRecNo);
            return this._ctx.SpClients.FromSqlRaw<SpClient>(query).ToList();
        }

        public List<SpClient> GetDetailByCtCuRecno(int cuRecno)
        {
            List<SpClient> list = this._ctx.SpClients.Where(x => x.CuNo.Equals(cuRecno)).ToList();
            return list;
        }
        public void Delete(int cuRecno)
        {
            try
            {
                var client = this._ctx.SpClients.FirstOrDefault(c => c.CuRecno == cuRecno);

                if (client != null)
                {
                    this._ctx.SpClients.Remove(client);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting Client from DB: " + e.Message, e);
            }
        }
        public SpClient GetByCuRecno(int? cuRecno)
        {
            SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == cuRecno);
            return spClient;
        }
        public ClientReleaseListEnvelope ClientListByReleaseNo(ClientReleaseListHelper listHelper)
        {
            List<SpClientRelease> list = this._ctx.SpClientReleases.Where(x => x.CrMrrecno == listHelper.CrMrrecno).ToList();
            return new ClientReleaseListEnvelope(list.Count, list);
        }
        public ClientListEnvelope GetListEnvelopeClient(ClientListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpClient> list = query.ToList();
            return new ClientListEnvelope(totalRecordCount, list);
        }

        public List<SpClient> getAllClient()
        {
            List<SpClient> list = this._ctx.SpClients.ToList();
            return list;
        }
        public ClientListEnvelope FullList(ClientListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpClient> list = query.ToList();

            return new ClientListEnvelope(totalRecordCount, list);
        }

        private void SetAdvancedGridFilters(ClientListHelper listHelper)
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
                    case "cuNo":
                        listHelper.CuNo = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuName":
                        listHelper.CuName = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuTown":
                        listHelper.CuTown = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuRegncde":
                        listHelper.CuRegncde = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuCtry":
                        listHelper.CuCtry = filter.value == "null" ? null : filter.value.Trim();
                        break;
                    case "cuType":
                        listHelper.CuType = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuIndstry":
                        listHelper.CuIndstry = filter.value == "null" ? null : filter.value;
                        break;

                    case "cuSystem":
                        filter.value = filter.value == "null" ? null : filter.value;
                        if (filter.value != null)
                        {
                            listHelper.SystemCode = filter.value;
                        }
                        break;

                    case "cuObsolF":
                        if (filter.value != "true")
                        {
                            listHelper.CuObsolF = false;
                        }
                        else
                        {
                            listHelper.CuObsolF = true;
                        }
                        break;
                    case "ctRecno":
                        filter.value = filter.value == "null" ? null : filter.value;
                        if (filter.value != null)
                        {
                            SpContact spContact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno == int.Parse(filter.value));
                            if (spContact != null)
                            {
                                listHelper.ContactRecno = spContact.CtCurecno;
                            }
                            else
                            {
                                listHelper.ContactRecno = 0;
                            }
                        }
                        break;
                    case "cuAbvdial":
                        listHelper.CuAbvdial = filter.value == "null" ? null : filter.value;
                        break;
                    default:
                        break;
                }
            }
        }
        public SpClient GetByRecNo(int? CuRecno)
        {
            SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == CuRecno);


            return spClient;
        }

        public List<SpClientSystem> GetSystemList(int CuRecno)
        {
            List<SpClientSystem> list = this._ctx.SpClientSystems.Where(x => x.CsCurecno.Equals(CuRecno)).ToList();
            return list;
        }
        public SpClientRelease GetClientRelease(int? cuNo)
        {
            SpClientRelease spClientRelease = this._ctx.SpClientReleases.FirstOrDefault(x => x.CrCurecno == cuNo);
            return spClientRelease;
        }

        public SpClient GetClient(string CuName)
        {
            SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuName == CuName);
            return spClient;

        }
        public List<SpClient> GetClientListOnStartandEndDate(ClientListHelper listHelper)
        {
            IQueryable<SpClient> query = GetQueryCriterion(listHelper);
            return query.OrderByDescending(x => x.CuNo).ToList();
        }
        private List<int> GetCurecnoBasisOnSystem(string SystemCode)
        {
            var cuRecNoList = this._ctx.SpClientSystems.Where(x => x.CsSystype.Equals(SystemCode)).ToList();
            List<int> getCuRecno = cuRecNoList.Select(p => p.CsCurecno).ToList();
            return getCuRecno;
        }
    }
}
