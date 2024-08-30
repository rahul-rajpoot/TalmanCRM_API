using System.Globalization;
using System.Text;
using Business.Facade;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using System.Collections.Generic;
using System.Linq;

namespace BusinessTeir.ExportImport.Export.Warehousing
{
    public class TimeSheetCSV
    {
        private BusinessContext _btx;
        private localdbContext _ctx;
        private SignedInUserPrivilege _signedInUserPrivilege;

        public TimeSheetCSV(localdbContext ctx, BusinessContext btx, SignedInUserPrivilege signedInUserPrivilege)
        {
            _btx = btx;
            _ctx = ctx;
            _signedInUserPrivilege = signedInUserPrivilege;
        }

        public byte[] PrintTimeSheetCSV(List<SpTimesheet> list)
        {
            List<string> headingValue = new List<string>
            {
                "Client",
                "Staff",
                "Date",
                "Start Time",
                "End Time",
                "Description",
                "SR no",
                "Mod No"
            };

            StringBuilder lines = new StringBuilder();
            lines.AppendLine(string.Join(",", headingValue.Select(EscapeCsvField)));

            if (list.Count > 0)
            {
                foreach (SpTimesheet spTimesheet in list)
                {
                    List<string> lineValues = new List<string>();
                    string ClientName = null;
                    string StaffName = null;

                    if (spTimesheet.TsSfrecno != null)
                    {
                        SpSupportRequest spSupportRequest = _btx.GetSupportRequestsManager().GetSupportRequestsRepository().GetbySrRecno(spTimesheet.TsSfrecno);
                        if (spSupportRequest != null)
                        {
                            SpClient spClient = _btx.GetClientManager().GetClientRepository().GetByRecNo(spSupportRequest.SrCurecno);
                            if (spClient != null)
                            {
                                ClientName = spClient.CuName;
                            }

                            SpStaff spStaff = _btx.GetSpStaffManager().GetStaffRepository().Get(spTimesheet.TsSfrecno);
                            if (spStaff != null)
                            {
                                StaffName = spStaff.SfName;
                            }
                        }
                    }

                    spTimesheet.StartTime = spTimesheet.TsSttime.TimeOfDay.Hours.ToString("00") + ":" + spTimesheet.TsSttime.TimeOfDay.Minutes.ToString("00");
                    decimal totalMinutes = _btx.GetSpTimesheetManager().GetSpTimesheetRepository().ConvertTimeStringToDecimalMinutes(spTimesheet.StartTime) + spTimesheet.TsMinutes;
                    spTimesheet.EndTime = _btx.GetSpTimesheetManager().GetSpTimesheetRepository().DecimalMinutesToTime(totalMinutes);

                    lineValues.Add(EscapeCsvField(ClientName));
                    lineValues.Add(EscapeCsvField(StaffName));
                    lineValues.Add(EscapeCsvField(spTimesheet.TsSttime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)));
                    lineValues.Add(EscapeCsvField(spTimesheet.StartTime));
                    lineValues.Add(EscapeCsvField(spTimesheet.EndTime));
                    lineValues.Add(EscapeCsvField(spTimesheet.TsGendesc));
                    lineValues.Add(EscapeCsvField(spTimesheet.TsSrrecno.ToString()));
                    lineValues.Add(EscapeCsvField(spTimesheet.TsMorecno.ToString()));

                    lines.AppendLine(string.Join(",", lineValues));
                }
            }

            return Encoding.UTF8.GetBytes(lines.ToString()); // Changed to UTF-8 for broader character support
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
            {
                return "\"\"";
            }

            // Escape double quotes by doubling them and wrap in double quotes
            string escapedField = field.Replace("\"", "\"\"");
            return $"\"{escapedField}\"";
        }
    }
}
