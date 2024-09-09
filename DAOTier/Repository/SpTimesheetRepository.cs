using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;
using NPOI.SS.Formula.Functions;
using Match = System.Text.RegularExpressions.Match;

namespace DAOTeir.Repository
{
    public class SpTimesheetRepository
    {
        private localdbContext _ctx;

        public SpTimesheetRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public SpTimesheetListEnvelope GetListEnvelope(SpTimesheetListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpTimesheet> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (SpTimesheet spTimesheet in list)
            {
                if(spTimesheet.TsSrrecno != null) 
                {
                    SpSupportRequest supportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrRecno == spTimesheet.TsSrrecno);
                    if (supportRequest != null)
                    {
                        SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(supportRequest.SrCurecno));
                        spTimesheet.ClientNo = client.CuName;
                    }
                }
                if (spTimesheet.TsSfrecno != null)
                {
                    SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == spTimesheet.TsSfrecno);
                    spTimesheet.StaffName = spStaff.SfName;
                    SpContact ClientContact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno == spTimesheet.TsCuCtrecno);
                    if (ClientContact != null)
                    {
                        spTimesheet.ClientName = ClientContact.CtName;
                    }
                }
                spTimesheet.StartTime = spTimesheet.TsSttime.TimeOfDay.Hours.ToString("00") + ":" + spTimesheet.TsSttime.TimeOfDay.Minutes.ToString("00");
                decimal totalMinutes = this.ConvertTimeStringToDecimalMinutes(spTimesheet.StartTime) + spTimesheet.TsMinutes;
                spTimesheet.EndTime =this.DecimalMinutesToTime(totalMinutes);
            }
                return new SpTimesheetListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpTimesheet> GetQueryCriterion(SpTimesheetListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<SpTimesheet> query = this._ctx.SpTimesheets;
            var predicate = PredicateBuilder.True<SpTimesheet>();
            if (!String.IsNullOrEmpty(listHelper.TsNotes))
            {
                predicate = predicate.And(p => p.TsNotes.Equals(listHelper.TsNotes));
            }

            if (listHelper.TsSrrecno > 0)
            {
                predicate = predicate.And(p => p.TsSrrecno.Equals(listHelper.TsSrrecno));
            }

            if (listHelper.TsMorecno > 0)
            {
                predicate = predicate.And(p => p.TsMorecno.Equals(listHelper.TsMorecno));
            }

            if (listHelper.StartDate != null && listHelper.EndDate != null)
            {
                DateTime StartDate = listHelper.StartDate == null ? DateTime.Now : DateTime.Parse(listHelper.StartDate);
                DateTime EndDate = listHelper.EndDate == null ? DateTime.Now : DateTime.Parse(listHelper.EndDate);
                predicate = predicate.And(p => p.TsSttime >= StartDate && p.TsSttime <= EndDate);
            }
            if (listHelper.SrWithFilter != null)
            {
                if (listHelper.SrWithFilter == "chargable")
                {
                    predicate = predicate.And(p => p.TsChgeF.Equals(true));
                }
                if (listHelper.SrWithFilter == "non-Chargable")
                {
                    predicate = predicate.And(p => p.TsChgeF.Equals(false));
                }
            }
            if (listHelper.TsChgeF == true)
            {
                predicate = predicate.And(p => p.TsChgeF.Equals(listHelper.TsChgeF));
            }
            if (listHelper.TsChgeF == false)
            {
                predicate = predicate.And(p => p.TsChgeF.Equals(listHelper.TsChgeF));
            }
            

            DateTime minSqlDate = new DateTime(1753, 1, 1);
            DateTime maxSqlDate = new DateTime(9999, 12, 31);

            if (listHelper.TsSttime != null && listHelper.TsSttime >= minSqlDate && listHelper.TsSttime <= maxSqlDate)
            {
                predicate = predicate.And(p => p.TsSttime >= listHelper.TsSttime);
            }

            if (listHelper.TsSttime != null && listHelper.TsSttime >= minSqlDate && listHelper.TsSttime <= maxSqlDate)
            {
                predicate = predicate.And(p => p.TsSttime <= listHelper.TsSttime);
            }

            if (listHelper.TsRecno > 0)
            {
                predicate = predicate.And(p => p.TsRecno.Equals(listHelper.TsRecno));
            }
            if (listHelper.TsSfrecno>0)
            {
                predicate = predicate.And(p => p.TsSfrecno.Equals(listHelper.TsSfrecno));
            }
            /*if (listHelper.CuRecno > 0)
            {
                List<int> TsSrRecNo = this.GetListClientFromSupport(listHelper.CuRecno);
                predicate = predicate.And(p => TsSrRecNo.Contains(p.TsSrrecno));
            }*/
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.TsNotes.Contains(listHelper.QuickSearch)  || p.TsGendesc.Contains(listHelper.QuickSearch) || p.TsSrrecno.Equals(listHelper.QuickSearch) || p.TsMorecno.Equals(listHelper.QuickSearch));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "tsRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;          
        }

        private List<int> GetListClientFromSupport(int? cuRecno)
        {
            List<int> getListSupportRecno = this._ctx.SpSupportRequests
        .Where(x => x.SrCurecno == cuRecno)
        .Select(p => p.SrRecno)
        .ToList();
            /*List<SpSupportRequest> list = this._ctx.SpSupportRequests.Where(x => x.SrCurecno == cuRecno).ToList();
            List<int> getListSupportRecno = list.Select(p => p.SrRecno).ToList();*/
            return getListSupportRecno;
        }
       /* private List<int> GetListStaff(int? sfRecno)
        {
            List<int> getListStaffRecno= this._ctx.SpStaffs
        .Where(x => x.SfRecno == sfRecno)
        .Select(p => p.SfRecno)
        .ToList();
           
            return getListStaffRecno;
        }*/
        public SpTimesheet Get(int TsRecno)
        {
            SpTimesheet spTimesheet = this._ctx.SpTimesheets.FirstOrDefault(x => x.TsRecno == TsRecno);    
            return spTimesheet;
        }
        public SpTimesheet Create(SpTimesheet spTimesheet)
        {
            this._ctx.SpTimesheets.Add(spTimesheet);
            this._ctx.SaveChanges();
            return spTimesheet;
        }
        public void Update(SpTimesheet spTimesheet)
        {
            this._ctx.SpTimesheets.Update(spTimesheet);
            this._ctx.SaveChanges();
        }
        public List<SpTimesheet> GetListBySrNo(int srNo)
        {
            List<SpTimesheet> spTimesheetList = this._ctx.SpTimesheets.Where(x => x.TsSrrecno == srNo).ToList();
            return spTimesheetList;
        }


        public List<SpTimesheet> GetListByMoNo(int MoRecno)
        {
            List<SpTimesheet> spTimesheetList = this._ctx.SpTimesheets.Where(x => x.TsMorecno == MoRecno).ToList();
            return spTimesheetList;
        }
        public decimal ConvertTimeStringToDecimalMinutes(string timeString)
        {
            try
            {
                string[] timeParts = timeString.Split(':');

                if (timeParts.Length != 2)
                {
                    throw new FormatException("Invalid time format. Expected format is hh:mm.");
                }

                int hours = int.Parse(timeParts[0]);
                int minutes = int.Parse(timeParts[1]);

                if (hours < 0 || hours >= 24 || minutes < 0 || minutes >= 60)
                {
                    throw new ArgumentOutOfRangeException("Hours should be between 0 and 23 and minutes between 0 and 59.");
                }

                decimal totalMinutes = hours * 60 + minutes;
                return totalMinutes;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return -1; // or another value indicating error
            }
        }
        public string DecimalMinutesToTime(decimal decimalMinutes)
        {
            // Extract hours and minutes
            int totalMinutes = (int)Math.Round(decimalMinutes);
            int hours = totalMinutes / 60;
            int minutes = totalMinutes % 60;

            // Format hours and minutes to ensure two digits
            string timeStr = $"{hours:D2}:{minutes:D2}";

            return timeStr;
        }

        private void SetAdvancedGridFilters(SpTimesheetListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;
            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");

            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                    if (tokens.Length < 3) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));

                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "srNo":
                        filter.value = filter.value == "null" ? null : filter.value;
                        if (filter.value != null)
                        {
                            listHelper.TsSrrecno = int.Parse(filter.value);
                        }
                        break;
                    case "modNo":
                        filter.value = filter.value == "null" ? null : filter.value;
                        if (filter.value != null)
                        {
                            listHelper.TsMorecno = int.Parse(filter.value);
                        }
                        break;
                    case "cuRecno":
                        filter.value = filter.value == "null" ? null : filter.value;
                        if (filter.value != null)
                        {
                            SpSupportRequest spSupportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrCurecno == int.Parse(filter.value)); 
                            if (spSupportRequest != null)
                            {
                                listHelper.TsSrrecno= spSupportRequest.SrRecno;
                            }
                                //listHelper.CuRecno = int.Parse(filter.value);
                        }

                        break;

                    case "sfRecno":
                        filter.value = filter.value == "null" ? null : filter.value;
                        if (filter.value != null)
                        {
                            SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == int.Parse(filter.value));
                            if (spStaff != null)
                            {
                                listHelper.TsSfrecno = spStaff.SfRecno;
                            }
                            //listHelper.CuRecno = int.Parse(filter.value);
                        }
                        break;

                    case "tsChgeF":
                        if (filter.value != "true")
                        {
                            listHelper.TsChgeF = false;
                        }
                        else
                        {
                            listHelper.TsChgeF = true;
                        }
                        break;

                    // case "fromDate":
                    //     if (DateTime.TryParse(filter.value, out DateTime fromDate))
                    //         listHelper.PjFrdate = fromDate;
                    //     break;
                    // case "toDate":
                    //     if (DateTime.TryParse(filter.value, out DateTime toDate))
                    //         listHelper.PjTodate = toDate;
                    //     break; ;
                    // case "Desc":
                    //     listHelper.PjDesc = filter.value;
                    //     break;
                    default:
                        break;
                }
            }
        }

        public List<SpTimesheet> GetTimeSheetList(SpTimesheetListHelper listHelper)
        {
            IQueryable<SpTimesheet> query = GetQueryCriterion(listHelper);
            return query.ToList();
        }
        public void printlog(PrintingLog printingLog)
        {
            this._ctx.PrintingLogs.Add(printingLog);
            this._ctx.SaveChanges();
        }
        public List<SpTimesheet> GetTimeSheetListPdf(SpTimesheetListHelper listHelper)
        {
            IQueryable<SpTimesheet> query = GetQueryCriterion(listHelper);
            return query.OrderByDescending(x => x.TsRecno).ToList();
        }
        public List<SpTimesheet> GetTimeSheetListClientPdf(SpTimesheetListHelper listHelper)
        {
            IQueryable<SpTimesheet> query = GetQueryCriterion(listHelper);
            return query.OrderByDescending(x => x.TsRecno).ToList();
        }
    }
}
