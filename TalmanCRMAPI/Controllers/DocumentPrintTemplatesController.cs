
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TalmanCRMAPI.Controllers;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/DocumentPrintTemplates/")]
    [ApiController]
    public class DocumentPrintTemplatesController : RootApiController
    {
        [HttpGet("list")]
        public DocumentPrintTemplatesListEnvelope DocumentPrintTemplatesList([FromQuery] DocumentPrintTemplatesListHelper listHelper)
        {
            DocumentPrintTemplatesListEnvelope envelope = this._btx.GetDocumentPrintTemplatesManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("getList")]
        public List<DocumentPrintTemplate> GetList()
        {
            return this._btx.GetDocumentPrintTemplatesManager().GetList();

        }
        [HttpGet("ImportPrintTemplateFileBody")]
        public ErrorMessageException ImportPrintTemplateFileBody([FromQuery] DocumentPrintTemplatesListHelper listHelper)
        {
            return this._btx.GetDocumentPrintTemplatesManager().ImportPrintTemplateFileBody(listHelper);

        }
    }
}

