using Azure.Identity;
using Dapper;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EmailService
{
    public class StagingSupportEmailService
    {

        private readonly string _clientId = "434ddee1-332a-4a10-ae8f-89c0140b8a2a";
        private readonly string _tenantId = "3df55aae-ec29-4e2c-82d9-d8117ccec38d";
        private readonly string _certificatePath = "c:\\script\\pnp.pfx";
        private readonly string _user = "tcc@talman.com.au";

        private  localdbContext _dbContext=new localdbContext();

        public void Start(DateTime lastRuntime)
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    await this.FetchAndProcessEmailsAsync(lastRuntime);
                    await Task.Delay(TimeSpan.FromMinutes(10));
                }
            });
        }
        //this method is required by Topself. donot remove it
        public void Stop()
        {
        }

        public async Task FetchAndProcessEmailsAsync(DateTime lastRuntime)
        {
            var status = 0;
            var clientCertificate = new X509Certificate2(_certificatePath);
            var options = new ClientCertificateCredentialOptions
            {
                AuthorityHost = AzureAuthorityHosts.AzurePublicCloud,
            };
            var clientCertCredential = new ClientCertificateCredential(_tenantId, _clientId, clientCertificate, options);
            var graphClient = new GraphServiceClient(clientCertCredential, new[] { "https://graph.microsoft.com/.default" });
            try
            {
                Console.WriteLine("fetching emails");
                var result = await graphClient.Users[_user].Messages.GetAsync((requestConfiguration) =>
                {
                    requestConfiguration.QueryParameters.Select = new string[] { "From", "ToRecipients", "HasAttachments", "CcRecipients", "isRead", "receivedDateTime", "Subject", "Body", "Id" };
                    requestConfiguration.QueryParameters.Filter = $"receivedDateTime ge {lastRuntime.ToString("yyyy-MM-ddTHH:mm:ssZ")}";
                    requestConfiguration.QueryParameters.Orderby = new string[] { "receivedDateTime DESC" };
                });
                Console.WriteLine("fetching emails completed");
                var messages = result?.Value;
                if (messages == null || !messages.Any()) return;

                string basePath = @"C:\EmailAttachments"; // Base directory for attachments

                foreach (var message in messages)
                {
                    string msgID = message?.Id;
                    // Checking for duplicate messages
                    if (!isEmailDuplicate(msgID))
                    {
                        //checking SR in subject line of the messages
                        if (ContainsSRWithNumber(message?.Subject))
                        {
                            //if SR is not present in database
                            if (!SRPresentInDatabase(message?.Subject))
                            {
                                //If SR is in the subject line but not in database, SR may not have been created.
                                Console.WriteLine($"SR Number {GetSRNumberFromSubjectLine(message?.Subject)}");                                                    
                            }
                            else
                            {
                                //logic to add the email to timesheet.When SR is already created in database new emails to be added in timesheet
                               string   SRFromMessage=GetSRNumberFromSubjectLine(message?.Subject);
                                status = 3;
                                var emails = message.From?.EmailAddress?.Address;
                                SpContact contacts = this._dbContext.SpContacts.FirstOrDefault(e => e.CtEmail.Contains(emails));
                                if (contacts!=null)
                                {
                                    SpSupportRequest srNumber = this._dbContext.SpSupportRequests.FirstOrDefault(e => e.SrNo == SRFromMessage);
                                    SpTimesheet spTimesheet = new SpTimesheet()
                                    {
                                        TsRecno = 0,
                                        TsSrrecno = srNumber.SrRecno,
                                        TsMorecno = 0,
                                        TsSttime = DateTime.Now,
                                        TsMinutes = 0,
                                        TsCrdate = DateTime.Now,
                                        TsChgdate = DateTime.Now,
                                        TsNotes = message?.Subject,
                                        TsGendesc = ExtractBodyContent(message.Body?.Content),
                                        CommDirection = "ClientComm",
                                        TsCuCtrecno = srNumber.ctRecno,
                                    };
                                }                       
                            }                          
                        }
                        else
                        {                           
                            //Logic when SR is not present in incomming message subject line; checking email from client
                            //check from email present in client table. If no SR in subject line and is from client create SR
                            var fromEmail = message.From?.EmailAddress?.Address;
                            SpContact contact = this._dbContext.SpContacts.FirstOrDefault(e => e.CtEmail.Contains(fromEmail));
                            if (isEmailFromOurClient(fromEmail))
                            {
                                //create a new sr record and save in database.                 
                                SpSupportRequest supportRequest = new SpSupportRequest()
                                {
                                    SrRecno = 0,
                                    SrCrdate = DateTime.Now,
                                    SrChgdate = DateTime.Now,
                                    SrContact  = contact.CtName,
                                    SrGendesc = message?.Subject,
                                    SrDescription = message?.Body?.Content,

                                };
                            }
                        }


                        var email = new StagingSupportEmail
                        {
                            OutlookMessageId = message?.Id,
                            FromEmail = message.From?.EmailAddress?.Address,
                            FromName = message.From?.EmailAddress?.Name,
                            ToEmail = string.Join(",", message.ToRecipients.Select(r => r.EmailAddress.Address)),
                            CcEmail = string.Join(",", message.CcRecipients.Select(r => r.EmailAddress.Address)),
                            Subject = message.Subject,
                            Body = ExtractBodyContent( message.Body?.Content),
                            StagingTime = message.ReceivedDateTime?.UtcDateTime,
                            IsHtmlContent = message.Body?.ContentType == BodyType.Html,
                            Status = status,
                        };
                  
                        _dbContext.StagingSupportEmails.Add(email);
                        await _dbContext.SaveChangesAsync();

                        // fetching attachments for the each message
                        if (message.HasAttachments == true)
                        {
                            var attachments = await graphClient.Users[_user]
                                                   .Messages[message.Id]
                                                   .Attachments
                                                   .GetAsync();
                            var outlookMsgId = message?.Id;

                            foreach (var attachment in attachments?.Value)
                            {
                                if (attachment is FileAttachment fileAttachment)
                                {

                                    // Create a unique directory for each email based on OutlookMessageId
                                    string emailDirectory = Path.Combine(basePath, message.Id);
                                    Directory.CreateDirectory(emailDirectory);

                                    // Create a full file path
                                    string filePath = Path.Combine(emailDirectory, fileAttachment.Name);

                                    // Save the file to the directory
                                    await File.WriteAllBytesAsync(filePath, fileAttachment.ContentBytes);

                                    var emailAttachment = new StagingSupportEmailAttachment
                                    {
                                        AttachmentName = fileAttachment.Name,
                                        AttachmentContent = fileAttachment.ContentBytes,
                                        AttachmentPath = filePath,
                                        OutlookMessageId = outlookMsgId,
                                        StagingSupportEmailId = email.Id
                                    };
                                    _dbContext.StagingSupportEmailAttachments.Add(emailAttachment);
                                    await _dbContext.SaveChangesAsync();
                                }
                            }                
                        }  
                    }
                }
                //await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching emails: {ex.Message}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                throw new Exception("Error while fetching" + ex.StackTrace);
            }
        }
        private string ExtractBodyContent(string bodyContent)
        {
            if (string.IsNullOrEmpty(bodyContent)) return bodyContent;

            // Regex to extract the content between <body> and </body> tags
            var match = Regex.Match(bodyContent, @"<body[^>]*>(.*?)<\/body>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            return match.Success ? match.Value : bodyContent;
        }
        // function to check whether the body contains the keyword SR followed by number
        public bool ContainsSRWithNumber(string subjectContent)
        {
            string pattern = @"SR\s*\d+";
            return Regex.IsMatch(subjectContent, pattern);
        }
        //Function to extract SR number from the subject line
        public String GetSRNumberFromSubjectLine(string SubjectContent)
        {
            string pattern = @"SR\s*(\d+)";

            Regex regex = new Regex(pattern);

            Match match = regex.Match(SubjectContent);

            if (match.Success)
            {
                return match.Groups[1].Value;
            }
            return string.Empty;
        }
        private bool SRPresentInDatabase(string subjectContent)
        {
            string srNumber = GetSRNumberFromSubjectLine(subjectContent);
            return this._dbContext.SpSupportRequests.Any(e => e.SrNo.Equals(srNumber));
        }
        private bool isEmailFromOurClient(string fromEmail)
        {
            SpContact contact= this._dbContext.SpContacts.FirstOrDefault(e=>e.CtEmail.Contains(fromEmail));
            if (contact == null) return false;
            if (contact != null) {
                return true;
            }
            return false;
        }
        private bool isEmailDuplicate(string messageId)
        {
            StagingSupportEmail stagingSupportEmail=this._dbContext.StagingSupportEmails.FirstOrDefault(e=>e.OutlookMessageId.Contains(messageId));

            if (stagingSupportEmail != null) {
                return true;
            }
            return false;
        }
    }
}
