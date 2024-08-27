
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using NodaTime;
using NPOI.SS.Formula.Functions;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Timesheet/")]
    [ApiController]
    public class SpTimesheetController : RootApiController
    {                
        [HttpGet("list")]
        public SpTimesheetListEnvelope timesheetList([FromQuery] SpTimesheetListHelper listHelper)
        {
            SpTimesheetListEnvelope envelope = this._btx.GetSpTimesheetManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{TsRecno}")]
        public SpTimesheet GetSpTimesheet(int TsRecno)
        {
            return this._btx.GetSpTimesheetManager().Get(TsRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpTimesheet Save([FromBody] SpTimesheet spTimesheet)
        {
            this._btx.GetSpTimesheetManager().Create(spTimesheet);
            return spTimesheet;
        }
        [HttpPost]
        [Route("Update/")]
        public SpTimesheet Update([FromBody] SpTimesheet spTimesheet)
        {
            this._btx.GetSpTimesheetManager().Update(spTimesheet);
            return spTimesheet;
        }
        /*[HttpPost]
        [Route("delete/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/
        [HttpGet("GetTimesheetListbySrNo/{srNo}")]
        public List<SpTimesheet> GetTimesheetListbySrNo(int srNo)
        {
            return this._btx.GetSpTimesheetManager().GetListBySrNo(srNo);
        }
        [HttpGet("GetTimesheetListbyMoRecno/{MoRecno}")]
        public List<SpTimesheet> GetTimesheetListbyMono(int MoRecno)
        {
            return this._btx.GetSpTimesheetManager().GetListByMono(MoRecno);
        }


        [HttpGet]
        [Route("DownloadCSVFile")]
        public byte[] DownloadTimeSheetCSV([FromQuery] SpTimesheetListHelper listHelper)
        {
            try
            {
                return this._btx.GetSpTimesheetManager().DownloadTimeSheetCSV(listHelper);
            }
            catch (Exception ex)
            {
                PrintingLog printingLog = new PrintingLog();
                printingLog.Path = ex.InnerException.ToString();
                printingLog.Message = ex.Message;
                printingLog.StackTrace = ex.StackTrace;
                /*printingLog.Time = LocalDateTime.FromDateTime(DateTime.Now);*/
                this._btx.GetSpTimesheetManager().printlog(printingLog);
                return null;
            }

        }
        [HttpGet]
        [Route("TimeSheetDetails/")]
        public ErrorMessageException TimeSheetDetails([FromQuery] SpTimesheetListHelper listHelper)
        {
            try
            {
                return this._btx.GetSpTimesheetManager().TimeSheetDetails(listHelper);
            }
            catch (Exception ex)
            {
                ErrorMessageException response = new ErrorMessageException();
                PrintingLog printingLog = new PrintingLog();
                printingLog.Path = ex.InnerException.ToString();
                printingLog.Message = ex.Message;
                printingLog.StackTrace = ex.StackTrace;
                printingLog.Time = DateTime.Now;
                this._btx.GetQuotationManager().printlog(printingLog);
                response.errorMsg = ex.InnerException.ToString();
                return response;
            }
        }

        [HttpGet]
        [Route("TimeSheetSummary/")]
        public ErrorMessageException TimeSheetSummary([FromQuery] SpTimesheetListHelper listHelper)
        {
            try
            {
                return this._btx.GetSpTimesheetManager().TimeSheetSummary(listHelper);
            }
            catch (Exception ex)
            {
                ErrorMessageException response = new ErrorMessageException();
                PrintingLog printingLog = new PrintingLog();
                printingLog.Path = ex.InnerException.ToString();
                printingLog.Message = ex.Message;
                printingLog.StackTrace = ex.StackTrace;
                printingLog.Time = DateTime.Now;
                this._btx.GetQuotationManager().printlog(printingLog);
                response.errorMsg = ex.InnerException.ToString();
                return response;
            }
        }

    }
}

