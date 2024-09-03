using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System.Net.Mail;
using System.Net;
using Business.Facade;
using DAOTier.Exceptions;

namespace BusinessTeir.BusinessObjects
{
    public class DocumentPrintTemplatesManager : RootManager
    {
        protected BusinessContext _btx;
        public DocumentPrintTemplatesManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
            _btx = new BusinessContext(this._signedInUserPrivilege);
        }
        public DocumentPrintTemplatesListEnvelope GetListEnvelope(DocumentPrintTemplatesListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new DocumentPrintTemplatesListHelper();
            }
            return GetDocumentPrintTemplatesRepository().GetListEnvelope(listHelper);
        }

        public IList<DocumentPrintTemplate> GetList(DocumentPrintTemplatesListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new DocumentPrintTemplatesListHelper();
            }
            return GetDocumentPrintTemplatesRepository().GetList(listHelper);
        }

        public DocumentPrintTemplate Get(int RecNo)
        {
            return GetDocumentPrintTemplatesRepository().Get(RecNo);
        }

        public void Create(DocumentPrintTemplate documentPrintTemplate)
        {
            GetDocumentPrintTemplatesRepository().Create(documentPrintTemplate);
        }

        public void Update(DocumentPrintTemplate documentPrintTemplate)
        {
            GetDocumentPrintTemplatesRepository().Update(documentPrintTemplate);
        }

        public List<DocumentPrintTemplate> GetList()
        {
            List<DocumentPrintTemplate> list = GetDocumentPrintTemplatesRepository().GetList();
            return list;

        }

        public ErrorMessageException ImportPrintTemplateFileBody(DocumentPrintTemplatesListHelper listHelper)
        {
            ErrorMessageException errorMessageException = new ErrorMessageException();
            var documentPrintTemplate = GetDocumentPrintTemplatesRepository().Get(listHelper.RecNo);
            if (documentPrintTemplate == null)
            {
                errorMessageException.errors = true;
                errorMessageException.success = false;
                errorMessageException.errorMsg = "No record  exist for Id : " + listHelper.RecNo.ToString();
                return errorMessageException;
            }
            else
            {
                try
                {
                    //documentPrintTemplate.TemplateFileBody = ReadFile("C:\\inetpub\\wwwroot\\Angular_Projects_Templates\\Omnix_Crm_Template\\default_connote.pdf");
                    documentPrintTemplate.TemplateFileBody = ReadFile(listHelper.filepath);
                    GetDocumentPrintTemplatesRepository().Update(documentPrintTemplate);
                }
                catch (Exception ex)
                {
                    errorMessageException.errors = true;
                    errorMessageException.success = false;
                    errorMessageException.errorMsg = ex.Message;
                    return errorMessageException;
                }
                errorMessageException.errors = false;
                errorMessageException.success = true;
                errorMessageException.setMessage = "Import Successfull";
                return errorMessageException;
            }
        }
        public static byte[] ReadFile(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path))
                    return null;
                FileInfo fileInfo = new FileInfo(path);
                if (!fileInfo.Exists)
                {
                    // Assuming you want to return null if file not found
                    return null;
                }

                byte[] content = File.ReadAllBytes(path);
                return content;


            }
            catch (Exception ex)
            {
                // Handle exceptions, e.g., log or throw
                Console.WriteLine($"An error occurred: {ex.Message}");
                return null;
            }
        }
    }
}