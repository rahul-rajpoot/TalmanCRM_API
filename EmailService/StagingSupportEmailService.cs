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

                    // Checking for duplicate messages
                    if (!_dbContext.StagingSupportEmails.Any(e => e.OutlookMessageId == message.Id))
                    {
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

                    Console.WriteLine("fetching emails completed");

            
                }

                await _dbContext.SaveChangesAsync();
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

    }

   
}
