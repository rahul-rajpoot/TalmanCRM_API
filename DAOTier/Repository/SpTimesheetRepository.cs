using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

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
            IQueryable<SpTimesheet> query = this._ctx.SpTimesheets;
            var predicate = PredicateBuilder.True<SpTimesheet>();
            if (!String.IsNullOrEmpty(listHelper.TsNotes))
            {
                predicate = predicate.And(p => p.TsNotes.Equals(listHelper.TsNotes));
            }
            if (listHelper.TsRecno > 0)
            {
                predicate = predicate.And(p => p.TsRecno.Equals(listHelper.TsRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.TsNotes.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "TsRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;          
        }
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
    }
}
