using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Quotation/")]
    [ApiController]
    public class QuotationController: RootApiController
    {
        [HttpGet("list")]
        public QuotationListEnvelope LocationsList([FromQuery] QuotationListHelper listHelper)
        {
            QuotationListEnvelope envelope = this._btx.GetQuotationManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{RecNo}")]
        public Quotation GetQuotation(int RecNo)
        {
            return this._btx.GetQuotationManager().Get(RecNo);
        }
        [HttpPost]
        [Route("Create/")]
        public Quotation SaveQuotation([FromBody] Quotation quotation)
        {
            this._btx.GetQuotationManager().Create(quotation);
            return quotation;
        }
        [HttpPost]
        [Route("Update/")]
        public Quotation UpdateQuotation([FromBody] Quotation quotation)
        {
            this._btx.GetQuotationManager().Update(quotation);
            return quotation;
        }
        [HttpGet]
        [Route("PrintQuote/{recNo}")]
        public ErrorMessageException PrintQuote(int recNo, [FromQuery] QuotationListHelper listHelper)
        {
            try
            {
                listHelper.RecNo = recNo;
                return this._btx.GetQuotationManager().PrintQuote(listHelper);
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
        [HttpGet("getQuotationListbySrNo/{srRecno}")]
        public List<Quotation> GetQuotationListBySrRecno(int srRecno)
        {
            return this._btx.GetQuotationManager().GetQuotationListBySrRecno(srRecno);
        }
        [HttpPost]
        [Route("UpdateStatus/")]
        public Quotation UpdateStatus([FromBody] Quotation quotation)
        {
            return this._btx.GetQuotationManager().UpdateStatus(quotation);
        }
        [HttpPost]
        [Route("UpdateMod/")]
        public Quotation UpdateMod([FromBody] Quotation quotation)
        {
            return this._btx.GetQuotationManager().UpdateMod(quotation);
        }

        [HttpGet("getQuotationsListByMoRecno/{moRecno}")]
        public List<Quotation> getQuotationListbyMoRecno(int moRecno)
        {
            return this._btx.GetQuotationManager().getQuotationListbyMoRecno(moRecno);
        }

        [HttpPost]
        [Route("UpdateQuoteWithMod/")]
        public void UpdateQuoteWithMod([FromBody] UpdateQuoteWithModObject obj)
        {
            this._btx.GetQuotationManager().UpdateQuoteWithMod(obj);
        }

        [HttpGet("ResetQuotationMod/{moRecno}")]
        public void ResetQuotationMod(int moRecno)
        {
            this._btx.GetQuotationManager().ResetQuotationMod(moRecno);
        }
        [HttpGet("CheckModification/{MoRecno}")]
        public ErrorMessageException GetCheckModification(int MoRecno)
        {
            return this._btx.GetQuotationManager().GetCheckModification(MoRecno);
        }
    }
}
