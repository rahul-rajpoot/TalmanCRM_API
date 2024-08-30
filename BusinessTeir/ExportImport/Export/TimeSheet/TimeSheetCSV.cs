using System.Globalization;
using System.Text;
using Business.Facade;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;

namespace BusinessTeir.ExportImport.Export.Warehousing
{
    public class TimeSheetCSV
    {
        private BusinessContext _btx;
        private localdbContext _ctx;
        private SignedInUserPrivilege _signedInUserPrivilege;

        public TimeSheetCSV(localdbContext ctx, BusinessContext btx, SignedInUserPrivilege signedInUserPrivilege)
        {
            this._btx = btx;
            this._ctx = ctx;
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public byte[] PrintTimeSheetCSV(List<SpTimesheet> list)
        {
            //list = list.OrderByDescending(x => x.TsRecno).ToList();



            List<string> lineValues = new List<string>();
            List<string> headingValue = new List<string>();
            StringBuilder lines = new StringBuilder();
           
            headingValue.Add("Client");
            headingValue.Add("Staff");           
            headingValue.Add("Date");
            headingValue.Add("Start Time");
            headingValue.Add("End Time");
            headingValue.Add("Description");
            headingValue.Add("SR no");
            headingValue.Add("Mod No");
            /* headingValue.Add("Time");
             headingValue.Add("Charge");
             headingValue.Add("Is Invoiced");
             headingValue.Add("Description");*/


            lines.AppendLine(string.Join(",", headingValue));
            if (list.Count > 0)
            {
                foreach (SpTimesheet spTimesheet in list)
                {

                    lineValues = new List<string>();
                    string ClientName= null;
                    string StaffName = null;
                    if (spTimesheet.TsSfrecno != null)
                    {
                        SpSupportRequest spSupportRequest = this._btx.GetSupportRequestsManager().GetSupportRequestsRepository().GetbySrRecno(spTimesheet.TsSfrecno);
                        if (spSupportRequest != null)
                        {
                            SpClient spClient = this._btx.GetClientManager().GetClientRepository().GetByRecNo(spSupportRequest.SrCurecno);
                            if (spClient != null)
                            {
                                ClientName = spClient.CuName;
                            }

                            SpStaff spStaff = this._btx.GetSpStaffManager().GetStaffRepository().Get(spTimesheet.TsSfrecno);
                            if (spStaff != null)
                            {
                                StaffName = spStaff.SfName;
                            }

                        }
                    }
                    spTimesheet.StartTime = spTimesheet.TsSttime.TimeOfDay.Hours.ToString("00") + ":" + spTimesheet.TsSttime.TimeOfDay.Minutes.ToString("00");
                    decimal totalMinutes = this._btx.GetSpTimesheetManager().GetSpTimesheetRepository().ConvertTimeStringToDecimalMinutes(spTimesheet.StartTime) + spTimesheet.TsMinutes;
                    spTimesheet.EndTime = this._btx.GetSpTimesheetManager().GetSpTimesheetRepository().DecimalMinutesToTime(totalMinutes);

                    lineValues.Add(ClientName ?? "");
                    lineValues.Add(StaffName ?? "");
                    
                    lineValues.Add(spTimesheet.TsSttime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "");
                    lineValues.Add(spTimesheet.StartTime ?? "");
                    lineValues.Add(spTimesheet.EndTime ?? "");
                    string description = spTimesheet.TsGendesc?.Replace(",", "") ?? "";
                    lineValues.Add(spTimesheet.TsGendesc ?? "");
                    lineValues.Add(spTimesheet.TsSrrecno.ToString() ?? "0");
                    lineValues.Add(spTimesheet.TsMorecno.ToString() ?? "0");
                    



                    lines.AppendLine(string.Join(",", lineValues));
                }

            }
            byte[] fileBytes = Encoding.ASCII.GetBytes(lines.ToString());
            return fileBytes;
        }
    }
}
