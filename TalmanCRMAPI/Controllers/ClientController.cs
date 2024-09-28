
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Client/")]
    [ApiController]
    public class ClientController : RootApiController
    {
        [HttpGet("list")]
        public ClientListEnvelope ClientList([FromQuery] ClientListHelper listHelper)
        {
            ClientListEnvelope envelope = this._btx.GetClientManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{CuNo}")]
        public SpClient GetClint(string cuNo)
        {
            return this._btx.GetClientManager().Get(cuNo);
        }
        [HttpGet("RecNo/{CuRecno}")]
        public SpClient GetClintRecNo(int cuRecNo)
        {
            return this._btx.GetClientManager().GetRecNo(cuRecNo);
        }
        [HttpPost]
        [Route("Create/")]
        public SpClient saveCargo([FromBody] SpClient spClient)
        {
            this._btx.GetClientManager().Create(spClient);
            return spClient;
        }
        [HttpPost("UpdateClient")]
        public void CreateOrUpdateCustomer([FromBody] SpClient spClient)
        {
            this._btx.GetClientManager().Update(spClient);
        }

        [HttpPost("UpdateClientForCpi")]
        public void UpdateClientForCpi([FromBody] SpClient spClient)
        {
            this._btx.GetClientManager().UpdateClientForCpi(spClient);
        }

        [HttpPost("UpdateClientForTech")]
        public void UpdateClientForTech([FromBody] SpClient spClient)
        {
            this._btx.GetClientManager().UpdateClientForTech(spClient);
        }

        [HttpGet("GetDetailByCuRecno/{cuRecno}")]
        public List<SpClient> GetDetailByCtCuRecno(int cuRecno)
        {
            return this._btx.GetClientManager().GetDetailByCtCuRecno(cuRecno);
        }

        [HttpGet("GetClientListByLoginRecNo/{loginRecNo}")]
        public List<SpClient> GetClientListByLoginRecNo(int loginRecNo)
        {
            return this._btx.GetClientManager().GetClientListByLoginRecNo(loginRecNo);
        }

        //[HttpPost]
        //[Route("delete/{cuRecno}")]
        //public void delete(int cuRecno)
        //{
        //    this._btx.GetClientManager().Delete(cuRecno);
        //}
        [HttpGet("allList")]
        public  List<SpClient> ClientAllList()
        {
            List<SpClient> allList = this._btx.GetClientManager().getAllClient();
            return allList;
        }
        [HttpGet("fullList")]
        public ClientListEnvelope FullList([FromQuery] ClientListHelper listHelper)
        {
            ClientListEnvelope envelope = this._btx.GetClientManager().FullList(listHelper);
            return envelope;
        }
        [HttpGet("GetClientSyaytemListByCuNo/{CuRecno}")]
        public List<SpClientSystem> GetClientSyaytemListByCuNo(int CuRecno)
        {
            return this._btx.GetClientManager().GetClientSyaytemListByCuNo(CuRecno);
        }
        [HttpGet]
        [Route("SlaTimeSummaryReport/")]
        public ErrorMessageException SlaTimeSummaryReport([FromQuery] SpTimesheetListHelper listHelper)
        {
            try
            {
                return this._btx.GetClientManager().SlaTimeSummaryReport(listHelper);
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
        [HttpGet("All/list")]
        public ClientListEnvelope ClientList()
        {
            ClientListEnvelope envelope = this._btx.GetClientManager().GetDropdownList();
            return envelope;
        }
        [HttpPost]
        [Route("onClientStatusChange/{CuRecno}/{Status}")]
        public void ChangeStatus(int cuRecno, bool status)
        {
            this._btx.GetClientManager().OnClientStatusChange(cuRecno, status);
        }
    }
}

