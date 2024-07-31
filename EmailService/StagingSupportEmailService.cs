using System.Net.Mail;
using System.Net;
using BusinessTeir.BusinessObjects;
using NodaTime;
using DAOTier.Exceptions;
using Azure.Identity;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using System.Timers;
using Microsoft.Win32;
using EntityModel.Models;


namespace EmailService
{
    public class StagingSupportEmailService
    {

        private readonly localdbContext _dbContext;


        public StagingSupportEmailService(localdbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public void Start(IList<Message> messages)
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    await this.ProcessEmailsAsync(messages);
                    await Task.Delay(TimeSpan.FromMinutes(10));
                }
            });
        }


        //this method is required by Topself. donot remove it
        public void Stop()
        {


        }

        //method to save the messages fetched from outlook to database.
        public async Task ProcessEmailsAsync(IList<Message> messages)
        {
            if (messages == null || !messages.Any()) return;

            foreach (var message in messages)
            {
                //Checking the duplicate messages
                if (!_dbContext.StagingSupportEmails.Any(e => e.OutlookMessageId == message.Id))
                {
                    var email = new StagingSupportEmail
                    {
                        OutlookMessageId = message?.Id,
                        FromEmail = message.From?.EmailAddress?.Address,
                        FromName = message.From?.EmailAddress?.Name,
                        // ToEmail = string.Join(",", message.ToRecipients.Select(r => r.EmailAddress.Address)),
                        // CcEmail = string.Join(",", message.CcRecipients.Select(r => r.EmailAddress.Address)),
                        Subject = message.Subject,
                        Body = message.Body?.Content,
                        StagingTime = message.ReceivedDateTime?.UtcDateTime,
                        // Status = 1,
                        IsHtmlContent = message.Body?.ContentType == BodyType.Html
                    };

                    _dbContext.StagingSupportEmails.Add(email);
                }

            }

            await _dbContext.SaveChangesAsync();


        }

    }
}
