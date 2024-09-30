using Business.Facade;
using BusinessTeir.ExportImport.Export.TimeSheet;
using BusinessTeir.ExportImport.Export.Warehousing;
using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace BusinessTeir.BusinessObjects
{
    public class SpTimesheetManager : RootManager
    {
        protected BusinessContext _btx;
        public SpTimesheetManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
            _btx = new BusinessContext(this._signedInUserPrivilege);
        }
        public SpTimesheetListEnvelope GetListEnvelope(SpTimesheetListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SpTimesheetListHelper();
            }
            return GetSpTimesheetRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpTimesheet spTimesheet)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    if (TimeSpan.TryParse(spTimesheet.StartTime, out TimeSpan stratTime))
                    {
                        // Create a new DateTime by combining date part from TsChgdate and time part from timeToAdd
                        spTimesheet.TsSttime = new DateTime(
                        spTimesheet.TsSttime.Year, spTimesheet.TsSttime.Month, spTimesheet.TsSttime.Day,
                        stratTime.Hours, stratTime.Minutes, stratTime.Seconds);
                    }

                    decimal startTimeInDecimal = GetSpTimesheetRepository().ConvertTimeStringToDecimalMinutes(spTimesheet.StartTime);
                    /*  decimal endTimeInDecimal = GetSpTimesheetRepository().ConvertTimeStringToDecimalMinutes(spTimesheet.EndTime);
                      spTimesheet.TsMinutes = endTimeInDecimal - startTimeInDecimal;*/
                    spTimesheet.TsCrdate = DateTime.Now;
                    spTimesheet.TsCrlogin = this._signedInUserPrivilege.name;

                    spTimesheet.StartTime = DateHelper.RoundUp(spTimesheet.TsSttime).ToString("hh:ss");
                    /*spTimesheet.EndTime = TimeOnly.Parse(spTimesheet.StartTime).AddMinutes((double)spTimesheet.TsMinutes).ToString();
*/
                    if (spTimesheet.TsLinkedSR == true)
                    {

                        string query = string.Format("UPDATE [dbo].[StagingSupportEmail] SET status ={1} , action_at =  SYSDATETIME()  WHERE id = {0}", spTimesheet.StagingId, spTimesheet.StagingStatus);
                        this._ctx.Database.ExecuteSqlRaw(query);

                    }
                    spTimesheet.TsSfrecno = (spTimesheet.TsSfrecno == 0 || spTimesheet.TsSfrecno == null) ? this._signedInUserPrivilege.recno : spTimesheet.TsSfrecno;
                    GetSpTimesheetRepository().Create(spTimesheet);

                    if (spTimesheet.timeShetAttachmentList != null && spTimesheet.timeShetAttachmentList.Count > 0)
                    {
                        foreach (var item in spTimesheet.timeShetAttachmentList)
                        {
                            item.TsRecno = spTimesheet.TsRecno;
                            this.CreateAttachment(item);
                        }
                    }
                    SpSupportRequest spSupportRequest = GetSupportRequestsRepository().GetbySrRecno(spTimesheet.TsSrrecno);
                    if (spSupportRequest != null && spTimesheet.ChangeStatusSrTo!=null)
                    {
                        spSupportRequest.SrStat = spTimesheet.ChangeStatusSrTo;
                        spSupportRequest.SrUpdate = DateTime.Now;
                        spSupportRequest.SrUpsfrn = this._signedInUserPrivilege.recno;
                        spSupportRequest.SrNactd = spTimesheet.nextActionDate == null ? Convert.ToDateTime("1753-1-1 12:00:00.000") : Convert.ToDateTime(spTimesheet.nextActionDate);
                        GetSupportRequestsRepository().Update(spSupportRequest);
                    }
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating TimeSheet it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpTimesheet spTimesheet)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {

                    if (TimeSpan.TryParse(spTimesheet.StartTime, out TimeSpan stratTime))
                    {
                        // Create a new DateTime by combining date part from TsChgdate and time part from timeToAdd
                        spTimesheet.TsSttime = new DateTime(
                        spTimesheet.TsSttime.Year, spTimesheet.TsSttime.Month, spTimesheet.TsSttime.Day,
                        stratTime.Hours, stratTime.Minutes, stratTime.Seconds);
                    }
                    decimal startTimeInDecimal = GetSpTimesheetRepository().ConvertTimeStringToDecimalMinutes(spTimesheet.StartTime);
                    /* decimal endTimeInDecimal = GetSpTimesheetRepository().ConvertTimeStringToDecimalMinutes(spTimesheet.EndTime);
                     spTimesheet.TsMinutes = startTimeInDecimal - (endTimeInDecimal);*/
                    spTimesheet.TsUpdate = DateTime.Now;
                    spTimesheet.TsUplogin = this._signedInUserPrivilege.name;
                    if (spTimesheet.TsCrlogin == null)
                    {
                        spTimesheet.TsCrlogin = this._signedInUserPrivilege.name;
                        spTimesheet.TsCrdate = DateTime.Now;
                    }
                    GetSpTimesheetRepository().Update(spTimesheet);

                    List<SpAttachment> exitingAttachmentsList = this._ctx.SpAttachments.Where(c => c.TsRecno == spTimesheet.TsRecno).ToList();
                    var deletedAttachFile = exitingAttachmentsList.Where(c => !spTimesheet.timeShetAttachmentList.Any(x => x.TsRecno.Equals(c.TsRecno)));
                    foreach (var item in deletedAttachFile)
                    {
                        GetAttachmentRepository().DeleteByTsRecno(item);
                    }
                    if (spTimesheet.timeShetAttachmentList != null)
                    {
                        foreach (var item in spTimesheet.timeShetAttachmentList)
                        {
                            if (item.AtRecno != 0) continue;
                            item.TsRecno = spTimesheet.TsRecno;
                            this.CreateAttachment(item);
                        }
                    }
                    SpSupportRequest spSupportRequest = GetSupportRequestsRepository().GetbySrRecno(spTimesheet.TsSrrecno);
                    if (spSupportRequest != null && spTimesheet.ChangeStatusSrTo!=null)
                    {
                        spSupportRequest.SrStat = spTimesheet.ChangeStatusSrTo;
                        spSupportRequest.SrUpdate = DateTime.Now;
                        spSupportRequest.SrUpsfrn = this._signedInUserPrivilege.recno;
                        spSupportRequest.SrNactd = spTimesheet.nextActionDate == null ? Convert.ToDateTime("1753-1-1 12:00:00.000") : Convert.ToDateTime(spTimesheet.nextActionDate);
                        GetSupportRequestsRepository().Update(spSupportRequest);
                    }
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Time Sheet it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpTimesheet Get(int SfRecno)
        {
            SpTimesheet spTimesheet = GetSpTimesheetRepository().Get(SfRecno);
            return spTimesheet;
        }
        public List<SpTimesheet> GetListBySrNo(int srNo, int IsAsc)
        {
            if (IsAsc == null)
            {
                IsAsc = 1;
            }
            List<SpTimesheet> spTimesheetList = GetSpTimesheetRepository().GetListBySrNo(srNo, IsAsc);
            foreach (SpTimesheet spTimesheet in spTimesheetList)
            {
                spTimesheet.IsShow = 0;
                if (spTimesheet.TsSfrecno != null)
                {
                    SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == spTimesheet.TsSfrecno);
                    if (spStaff != null)
                    {
                        spTimesheet.StaffnameAvtar = GenerateShortName(spStaff.SfName);
                        spTimesheet.StaffName = spStaff.SfName;
                    }
                    else
                    {
                        spTimesheet.StaffnameAvtar = GenerateShortName("Talman");
                        spTimesheet.StaffName = "Talman";
                    }
                    SpContact ClientContact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno == spTimesheet.TsCuCtrecno);
                    if (ClientContact != null)
                    {
                        spTimesheet.ClientNameAvtar = GenerateShortName(ClientContact.CtName);
                        spTimesheet.ClientName = ClientContact.CtName;
                    }
                }
                spTimesheet.StartTime = spTimesheet.TsSttime.TimeOfDay.Hours.ToString("00") + ":" + spTimesheet.TsSttime.TimeOfDay.Minutes.ToString("00");
                decimal totalMinutes = GetSpTimesheetRepository().ConvertTimeStringToDecimalMinutes(spTimesheet.StartTime) + spTimesheet.TsMinutes;
                spTimesheet.EndTime = GetSpTimesheetRepository().DecimalMinutesToTime(totalMinutes);
                spTimesheet.timeShetAttachmentList = GetAttachmentRepository().GetListByTsRecno(spTimesheet.TsRecno);
            }
            return spTimesheetList;
        }

        public List<timeSheetHourForDashboard> GetListForDashboardBySrNo(DateTime date)
        {
            int startHours = 5;
            int endHours = 23;
            int overTimeHours = 18;

            List<timeSheetHourForDashboard> _timeSheetHourForDashboard = new List<timeSheetHourForDashboard>();

            List<SpTimesheet> spTimesheetList = GetSpTimesheetRepository().GetListByDate(date);
            foreach (SpTimesheet spTimesheet in spTimesheetList)
            {
                spTimesheet.IsShow = 0;
                if (spTimesheet.TsSfrecno != null)
                {
                    SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == spTimesheet.TsSfrecno);
                    spTimesheet.StaffnameAvtar = GenerateShortName(spStaff.SfName);
                    spTimesheet.StaffName = spStaff.SfName;
                    SpContact ClientContact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno == spTimesheet.TsCuCtrecno);
                    if (ClientContact != null)
                    {
                        spTimesheet.ClientNameAvtar = GenerateShortName(ClientContact.CtName);
                        spTimesheet.ClientName = ClientContact.CtName;
                    }
                }
                spTimesheet.StartTime = spTimesheet.TsSttime.TimeOfDay.Hours.ToString("00") + ":" + spTimesheet.TsSttime.TimeOfDay.Minutes.ToString("00");
                decimal totalMinutes = GetSpTimesheetRepository().ConvertTimeStringToDecimalMinutes(spTimesheet.StartTime) + spTimesheet.TsMinutes;
                spTimesheet.EndTime = GetSpTimesheetRepository().DecimalMinutesToTime(totalMinutes);
                spTimesheet.timeShetAttachmentList = GetAttachmentRepository().GetListByTsRecno(spTimesheet.TsRecno);
            }

            List<SpTimesheet> _spTimesheetList;
            for (int i = startHours; i <= endHours; i++)
            {
                string hours = i.ToString().PadLeft(2, '0');
                List<timeSheetMinuteForDashboard> minuteList = new List<timeSheetMinuteForDashboard>();

                _spTimesheetList = new List<SpTimesheet>();
                for (int j = 0; j < 60; j += 15)
                {
                    string minute = j.ToString().PadLeft(2, '0');
                    TimeOnly newStartTime = TimeOnly.Parse(string.Format("{0}:{1}", hours, minute));
                    TimeOnly newEndTime;
                    if (j + 15 == 60)
                    {
                        if ((i + 1) != 24)
                        {
                            newEndTime = TimeOnly.Parse(string.Format("{0}:{1}", i + 1, "00"));
                        }
                        else
                        {
                            newEndTime = TimeOnly.Parse(string.Format("{0}:{1}", "00", "00"));
                        }
                    }
                    else
                    {
                        newEndTime = TimeOnly.Parse(string.Format("{0}:{1}", hours, (j + 15).ToString().PadLeft(2, '0')));
                    }
                    _spTimesheetList = spTimesheetList.Where(x => TimeOnly.Parse(x.StartTime) >= newStartTime && TimeOnly.Parse(x.StartTime) < newEndTime).ToList();
                    timeSheetMinuteForDashboard _minute = new timeSheetMinuteForDashboard
                    {
                        Minute = minute,
                        TimeSheetList = _spTimesheetList,
                    };
                    minuteList.Add(_minute);
                }
                timeSheetHourForDashboard _hour = new timeSheetHourForDashboard
                {
                    Hour = hours,
                    SRModType = "SR",
                    IsWorkingHours = i > overTimeHours ? 0 : 1,
                    minuteList = minuteList
                };
                _timeSheetHourForDashboard.Add(_hour);
            }
            return _timeSheetHourForDashboard;
        }

        public static string GenerateShortName(string fullName)
        {
            StringBuilder shortNameBuilder = new StringBuilder();

            // Split the full name into parts (assuming it's in "First Last" format)
            string[] parts = fullName.Split(' ');

            foreach (string part in parts)
            {
                // Append the first character of each part to the short name
                if (!string.IsNullOrWhiteSpace(part))
                {
                    shortNameBuilder.Append(part[0]);
                }
                if (shortNameBuilder.Length >= 2)
                {
                    break;
                }
            }

            return shortNameBuilder.ToString();
        }
        public List<SpTimesheet> GetListByMono(int MoRecno, int IsAsc)
        {
            if (IsAsc == null)
            {
                IsAsc = 1;
            }
            List<SpTimesheet> spTimesheetList = GetSpTimesheetRepository().GetListByMoNo(MoRecno, IsAsc);
            foreach (SpTimesheet spTimesheet in spTimesheetList)
            {
                if (spTimesheet.TsSfrecno != null)
                {
                    SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == spTimesheet.TsSfrecno);
                    spTimesheet.StaffnameAvtar = GenerateShortName(spStaff.SfName);
                    spTimesheet.StaffName = spStaff.SfName;
                }
                spTimesheet.StartTime = spTimesheet.TsSttime.TimeOfDay.Hours.ToString("00") + ":" + spTimesheet.TsSttime.TimeOfDay.Minutes.ToString("00");
                decimal totalMinutes = GetSpTimesheetRepository().ConvertTimeStringToDecimalMinutes(spTimesheet.StartTime) + spTimesheet.TsMinutes;
                spTimesheet.EndTime = GetSpTimesheetRepository().DecimalMinutesToTime(totalMinutes);
                spTimesheet.timeShetAttachmentList = GetAttachmentRepository().GetListByTsRecno(spTimesheet.TsRecno);
            }
            return spTimesheetList;
        }

        public byte[] DownloadTimeSheetCSV(SpTimesheetListHelper listHelper)
        {
            List<SpTimesheet> list = GetSpTimesheetRepository().GetTimeSheetList(listHelper);
            return new TimeSheetCSV(this._ctx, this._btx, this._signedInUserPrivilege).PrintTimeSheetCSV(list);
            //return new StockTransferRequestCSV(this._ctx).PrintCSVData(listHelper);
        }
        public void printlog(PrintingLog printing)
        {
            GetSpTimesheetRepository().printlog(printing);
        }

        public List<SpTimesheet> GetListforDashboardByMono(int MoRecno)
        {
            List<SpTimesheet> spTimesheetList = GetSpTimesheetRepository().GetListByMoNo(MoRecno, 1);
            foreach (SpTimesheet spTimesheet in spTimesheetList)
            {
                if (spTimesheet.TsSfrecno != null)
                {
                    SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == spTimesheet.TsSfrecno);
                    spTimesheet.StaffnameAvtar = GenerateShortName(spStaff.SfName);
                    spTimesheet.StaffName = spStaff.SfName;
                }
                spTimesheet.StartTime = spTimesheet.TsSttime.TimeOfDay.Hours.ToString("00") + ":" + spTimesheet.TsSttime.TimeOfDay.Minutes.ToString("00");
                decimal totalMinutes = GetSpTimesheetRepository().ConvertTimeStringToDecimalMinutes(spTimesheet.StartTime) + spTimesheet.TsMinutes;
                spTimesheet.EndTime = GetSpTimesheetRepository().DecimalMinutesToTime(totalMinutes);
            }
            return spTimesheetList;
        }

        public List<SpTimesheet> GetListForDashBoardBySrNo(int srNo)
        {
            List<SpTimesheet> spTimesheetList = GetSpTimesheetRepository().GetListBySrNo(srNo, 1);
            foreach (SpTimesheet spTimesheet in spTimesheetList)
            {
                spTimesheet.IsShow = 0;
                if (spTimesheet.TsSfrecno != null)
                {
                    SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == spTimesheet.TsSfrecno);
                    spTimesheet.StaffnameAvtar = GenerateShortName(spStaff.SfName);
                    spTimesheet.StaffName = spStaff.SfName;
                    SpContact ClientContact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno == spTimesheet.TsCuCtrecno);
                    if (ClientContact != null)
                    {
                        spTimesheet.ClientNameAvtar = GenerateShortName(ClientContact.CtName);
                        spTimesheet.ClientName = ClientContact.CtName;
                    }
                }
                spTimesheet.StartTime = spTimesheet.TsSttime.TimeOfDay.Hours.ToString("00") + ":" + spTimesheet.TsSttime.TimeOfDay.Minutes.ToString("00");
                decimal totalMinutes = GetSpTimesheetRepository().ConvertTimeStringToDecimalMinutes(spTimesheet.StartTime) + spTimesheet.TsMinutes;
                spTimesheet.EndTime = GetSpTimesheetRepository().DecimalMinutesToTime(totalMinutes);
                spTimesheet.timeShetAttachmentList = GetAttachmentRepository().GetListByTsRecno(spTimesheet.TsRecno);
            }
            return spTimesheetList;
        }
        public ErrorMessageException TimeSheetDetails(SpTimesheetListHelper listHelper)
        {
            ErrorMessageException response = new ErrorMessageException();

            List<SpTimesheet> timeSheet = GetSpTimesheetRepository().GetTimeSheetListPdf(listHelper);
            if (timeSheet != null && timeSheet.Count > 0)
            {
                List<SpStaff> staff = GetStaffRepository().GetList().Where(s => listHelper.StaffData.Contains(s.SfRecno)).ToList();

                response.body = new StaffTimeSheetDetail(this._btx, this._ctx, this._signedInUserPrivilege).PrintStaffTimeSheetDetail(timeSheet, listHelper.StartDate, listHelper.EndDate, staff);

                response.success = true;
            }
            if (timeSheet.Count == 0)
            {
                response.errorMsg = "No Record Found.";
                response.success = false;
            }
            return response;
        }

        public ErrorMessageException TimeSheetSummary(SpTimesheetListHelper listHelper)
        {
            ErrorMessageException response = new ErrorMessageException();

            List<SpTimesheet> timeSheet = GetSpTimesheetRepository().GetTimeSheetListPdf(listHelper);
            if (timeSheet != null && timeSheet.Count > 0)
            {
                List<SpStaff> staff = GetStaffRepository().GetList().Where(s => listHelper.StaffData.Contains(s.SfRecno)).ToList();

                response.body = new StaffTimeSheetSummary(this._btx, this._ctx, this._signedInUserPrivilege).PrintStaffTimeSheetSummary(timeSheet, listHelper.StartDate, listHelper.EndDate, staff, listHelper.SrWithFilter);

                response.success = true;
            }
            if (timeSheet.Count == 0)
            {
                response.errorMsg = "No Record Found.";
                response.success = false;
            }
            return response;
        }
        public void CreateAttachment(SpAttachment spAttachment)
        {

            //string filePath = @"C:\SrAttachment\"; // Replace with your desired file path
            //if (!Directory.Exists(filePath))
            //{
            //    // If it does not exist, create the directory
            //    Directory.CreateDirectory(filePath);
            //}

            string fileName = string.Format("{0}_{1}", spAttachment.AtRecno, spAttachment.AtFname);
            string filePath = UploadFileHelper.SaveFileOnNetwork(fileName, spAttachment.AttachmentContent);

            spAttachment.AtUpdate = DateTime.Now;
            spAttachment.AtCrdate = DateTime.Now;
            spAttachment.AtCrsfrn = this._signedInUserPrivilege.recno;
            spAttachment.AtUpsfrn = this._signedInUserPrivilege.recno;
            GetAttachmentRepository().Create(spAttachment);
            //filePath = filePath + fileName;
            //using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
            //using (BinaryWriter writer = new BinaryWriter(fileStream))
            //{s
            //    writer.Write(spAttachment.AttachmentContent);
            //}
            spAttachment.AtFname = filePath;
            GetAttachmentRepository().Update(spAttachment);
        }
    }
}
