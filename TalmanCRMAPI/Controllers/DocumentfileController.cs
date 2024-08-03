
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Documentfile/")]
    [ApiController]
    public class DocumentfileController : RootApiController
    {                
        [HttpGet("list")]
        public DocumentfileListEnvelope documentfileList([FromQuery] DocumentfileListHelper listHelper)
        {
            DocumentfileListEnvelope envelope = this._btx.GetDocumentfileManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{Recno}")]
        public Documentfile GetDocumentfile(int Recno)
        {
            return this._btx.GetDocumentfileManager().Get(Recno);
        }
        [HttpPost]
        [Route("Create/")]
        public Documentfile Save([FromBody] Documentfile documentfile)
        {
            this._btx.GetDocumentfileManager().Create(documentfile);
            return documentfile;
        }
        [HttpPost] 
        [Route("Update/")]
        public Documentfile Update([FromBody] Documentfile documentfile)
        {
            this._btx.GetDocumentfileManager().Update(documentfile);
            return documentfile;
        }
        [HttpPost]
        [Route("DeleteDocumentfile/{Recno}")]
        public void deleteUser(int Recno)
        {
            this._btx.GetDocumentfileManager().Delete(Recno);
        }
        [HttpGet("DocumentfileListbyRecno/{Recno}")]
        public List<Documentfile> GetDocumentListByRecno(int Recno)
        {
            return this._btx.GetDocumentfileManager().GetDocumentListByRecno(Recno);
        }
        /*[HttpPost]
        [Route("delete/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/
        /* [HttpGet("GetTimesheetListbySrNo/{srNo}")]
         public List<SpTimesheet> GetTimesheetListbySrNo(int srNo)
         {
             return this._btx.GetSpTimesheetManager().GetListBySrNo(srNo);
         }
         [HttpGet("GetTimesheetListbyMoRecno/{MoRecno}")]
         public List<SpTimesheet> GetTimesheetListbyMono(int MoRecno)
         {
             return this._btx.GetSpTimesheetManager().GetListByMono(MoRecno);
         }*/
    }
}

