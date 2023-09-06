using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using NodaTime;
using System.Text;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/smssummary/")]
    [ApiController]
    public class SmsSummaryController : RootApiController
    {
        [HttpGet("list")]
        public SmsSummaryListEnvelope SmsSummaryList([FromQuery] SmsSummaryListHelper listHelper)  // paging needed
        {
            SmsSummaryListEnvelope envelope = this._btx.GetSmsSummaryManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{recNo}")]
        public SmsSummary GetSmsSummaryByRecno(int recNo)
        {
            return this._btx.GetSmsSummaryManager().Get(recNo);
        }
        [HttpPost("CreateSmsSummary")]
        public void CreateSmsSummary([FromBody] SmsSummary smsSummary)
        {
            this._btx.GetSmsSummaryManager().Create(smsSummary);
        }

        [HttpPost("UpdateSmsSummary")]
        public void UpdateSmsSummary([FromBody] SmsSummary smsSummary)
        {
            this._btx.GetSmsSummaryManager().Update(smsSummary);
        }
        [HttpGet("BillingMonthValidate/{billingMonth}")]
        public SmsSummary BillingMonthValidate(string BillingMonth)
        {
            return this._btx.GetSmsSummaryManager().BillingMonthValidate(BillingMonth);
        }
        [HttpPost]
        [Route("importSMSSummary")]
        public void ImportSMSSummary([FromBody] SmsSummary smsSummary)
        {
            
            try
            {
                if (smsSummary.FileContent != null)
                {
                    byte[] bytes = Encoding.ASCII.GetBytes(smsSummary.FileContent.ToString());
                    string filePath = "C:/inetpub/wwwroot/Mediflex_Template/FileBodyForImport.csv";
                    PrintingLog printingLog = new PrintingLog();
                    printingLog.Path = filePath;
                    printingLog.Message = "path";
                    printingLog.Time = LocalDateTime.FromDateTime(DateTime.Now);
                    this._btx.GetSmsSummaryManager().printlog(printingLog);
                    System.IO.File.WriteAllBytes(Path.GetFullPath(filePath), bytes);
                    this._btx.GetSmsSummaryManager().ImportSMSSummary(smsSummary);
                }
            }
            catch (Exception ex)
            {
                PrintingLog printingLog = new PrintingLog();
               // printingLog.Path = ex.InnerException.ToString();
                printingLog.Message = ex.Message;
                printingLog.StackTrace = ex.StackTrace;
                printingLog.Time = LocalDateTime.FromDateTime(DateTime.Now);
                this._btx.GetSmsSummaryManager().printlog(printingLog);
            }
        }
    }
}
