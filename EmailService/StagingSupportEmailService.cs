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

        private localdbContext _dbContext = new localdbContext();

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
            int srRecno = 0;
            int tsRecno = 0;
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
                    if (isEmailDuplicate(msgID)) continue;

                    var email = new StagingSupportEmail
                    {
                        OutlookMessageId = message?.Id,
                        FromEmail = message.From?.EmailAddress?.Address,
                        FromName = message.From?.EmailAddress?.Name,
                        ToEmail = string.Join(",", message.ToRecipients.Select(r => r.EmailAddress.Address)),
                        CcEmail = string.Join(",", message.CcRecipients.Select(r => r.EmailAddress.Address)),
                        Subject = message.Subject,
                        Body = ExtractBodyContent(message.Body?.Content),
                        StagingTime = message.ReceivedDateTime?.UtcDateTime,
                        IsHtmlContent = message.Body?.ContentType == BodyType.Html,
                    };

                    _dbContext.StagingSupportEmails.Add(email);
                    await _dbContext.SaveChangesAsync();

                    if (!ContainsSRWithNumber(message?.Subject))
                    {
                        //Logic when SR is not present in incomming message subject line; checking email from client
                        //check from email present in client table. If no SR in subject line and is from client create SR
                        var fromEmail = message.From?.EmailAddress?.Address;
                        List<SpContact> contactList = this._dbContext.SpContacts.Where(e => e.CtEmail.Contains(fromEmail)).ToList();

                        if (contactList != null && contactList.Count == 1)
                        {
                            var contact = contactList[0];

                            //create a new sr record and save in database.                 
                            SpSupportRequest supportRequest = new SpSupportRequest()
                            {
                                SrRecno = 0,
                                SrCrdate = DateTime.Now,
                                SrChgdate = DateTime.Now,
                                SrContact = contact.CtName,
                                SrGendesc = message?.Subject,
                                SrDescription = message?.Body?.Content,
                                SrStat = "New",
                                SrIndate = Convert.ToDateTime("1899-12-30 00:00:00.000"),
                                SrDateupd = Convert.ToDateTime("1899-12-30 00:00:00.000"),
                                SrDepdate = Convert.ToDateTime("1899-12-30 00:00:00.000"),
                                SrInvdate = Convert.ToDateTime("1899-12-30 00:00:00.000"),
                                SrOutdate = Convert.ToDateTime("1899-12-30 00:00:00.000"),
                                SrReqdate = DateTime.Now,
                                SrEdelvd = DateTime.Now,
                                SrLogsfrn = ' ',
                                SrNactd = Convert.ToDateTime("1899-12-30 00:00:00.000"),
                                SrInvno = "        ",
                                SrNo = " ",
                            };

                            _dbContext.SpSupportRequests.Add(supportRequest);
                            await _dbContext.SaveChangesAsync();
                            Emailqueue emailqueue = new Emailqueue()
                            {
                                FromEmail = "tcc@talman.com.au",
                                ToEmail = contact.CtEmail,
                                CcEmail = null,
                                BccEmail = null,
                                Subject = supportRequest.SrGendesc,
                                /*Body = need add body contatent*/
                                LastUpdated = DateTime.Now,
                            };
                            _dbContext.Emailqueues.Add(emailqueue);
                            await _dbContext.SaveChangesAsync();
                            supportRequest.SrNo = supportRequest.SrRecno.ToString();
                            srRecno = supportRequest.SrRecno;
                        }
                        continue;
                    }
                    if (SRPresentInDatabase(message?.Subject))
                    {
                        string SRFromMessage = GetSRNumberFromSubjectLine(message?.Subject);
                        SpSupportRequest supportRequest = this._dbContext.SpSupportRequests.FirstOrDefault(e => e.SrNo == SRFromMessage);
                        status = 3;
                        var emails = message.From?.EmailAddress?.Address;
                        SpContact contact = this._dbContext.SpContacts.FirstOrDefault(e => e.CtEmail.Contains(emails));
                        if (contact == null)
                        {
                            contact = this._dbContext.SpContacts.FirstOrDefault(e => e.CtName.Contains(supportRequest.SrContact));
                        }
                        SpTimesheet spTimesheet = new SpTimesheet()
                        {
                            TsRecno = 0,
                            TsSrrecno = supportRequest.SrRecno,
                            TsMorecno = 0,
                            TsSttime = DateTime.Now,
                            TsMinutes = 0,
                            TsCrdate = DateTime.Now,
                            TsChgdate = DateTime.Now,
                            TsNotes = message?.Subject,
                            TsGendesc = ExtractBodyContent(message.Body?.Content),
                            CommDirection = "ClientComm",
                            TsCuCtrecno = contact.CtRecno,
                        };
                        _dbContext.SpTimesheets.Add(spTimesheet);
                        await _dbContext.SaveChangesAsync();
                        Emailqueue emailqueue = new Emailqueue()
                        {
                            FromEmail = "tcc@talman.com.au",
                            ToEmail = contact.CtEmail,
                            CcEmail = null,
                            BccEmail = null,
                            Subject = supportRequest.SrGendesc,
                            /*Body = need add body contatent*/
                            LastUpdated = DateTime.Now,
                        };
                        _dbContext.Emailqueues.Add(emailqueue);
                        await _dbContext.SaveChangesAsync();
                        tsRecno = spTimesheet.TsRecno;
                    }
                    //checking SR in subject line of the messages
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

                                if (srRecno != 0 || tsRecno != 0)
                                {
                                    try
                                    {
                                        SpAttachment spAttachment = new SpAttachment();
                                        string srAttchfilePath = @"C:\SrAttachment\"; // Replace with your desired file path
                                        if (!Directory.Exists(filePath))
                                        {
                                            // If it does not exist, create the directory
                                            Directory.CreateDirectory(filePath);
                                        }
                                        if (srRecno != 0)
                                        {
                                            spAttachment.TsRecno = tsRecno;
                                        }
                                        else
                                        {
                                            spAttachment.AtSrrecno = srRecno;
                                        }
                                        _dbContext.SpAttachments.Add(spAttachment);
                                        await _dbContext.SaveChangesAsync();
                                        srAttchfilePath = srAttchfilePath + spAttachment.AtRecno + "_" + emailAttachment.AttachmentName;
                                        using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                                        using (BinaryWriter writer = new BinaryWriter(fileStream))
                                        {
                                            writer.Write(spAttachment.AttachmentContent);
                                        }
                                        spAttachment.AtFname = filePath;
                                        spAttachment.AtUpdate = DateTime.Now;
                                        spAttachment.AtCrdate = DateTime.Now;
                                        _dbContext.SpAttachments.Update(spAttachment);
                                        await _dbContext.SaveChangesAsync();
                                    }
                                    catch (Exception e)
                                    {
                                        throw new Exception("Problem while creating Attachment it's dependents in DB: " + e.StackTrace);
                                    }
                                }
                            }
                        }
                    }
                    email.Status = status;
                    _dbContext.StagingSupportEmails.Update(email);
                    await _dbContext.SaveChangesAsync();
                }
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
            SpContact contact = this._dbContext.SpContacts.FirstOrDefault(e => e.CtEmail.Contains(fromEmail));
            if (contact == null) return false;
            if (contact != null)
            {
                return true;
            }
            return false;
        }
        private bool isEmailDuplicate(string messageId)
        {
            StagingSupportEmail stagingSupportEmail = this._dbContext.StagingSupportEmails.FirstOrDefault(e => e.OutlookMessageId.Contains(messageId));

            if (stagingSupportEmail != null)
            {
                return true;
            }
            return false;
        }
    }
}
