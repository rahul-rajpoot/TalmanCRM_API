using System.Net.Mail;
using System.Net;
using BusinessTeir.BusinessObjects;
using NodaTime;

namespace EmailService
{
    public class SendEmailService : RootManager
    {
        public void GetEmailList()
        {
            /*log4net.Config.XmlConfigurator.Configure();
            var logger = LoggerUtils.GetLogger(typeof(SendEmailService));
            logger.Info("-------GOING TO START SERVICES-------- ");*/
            var sendeEmail = GetEmailtemplateRepository().GetEmailList();
            if(sendeEmail.Count > 0)
            {
                foreach (var send in sendeEmail)
                {
                    var attachmentlist = _ctx.EmailqueueAttachments.Where(x => x.EmailqueueId == send.Id).ToList();
                    // Email configuration
                    string smtpServer = "mail.ozdocs.com.au"; // Replace with your SMTP server
                    int smtpPort = 587; // Replace with your SMTP port
                    string senderEmail = "dharmendra.kandu@ozdocs.com.au"; // Replace with your email
                    string senderPassword = "*NKrw+)DgJz@"; // Replace with your email password
                    string recipientEmail = send.ToEmail; // Replace with recipient's email

                    // Create a new email
                    MailMessage mail = new MailMessage(senderEmail, recipientEmail);
                    mail.Subject = send.Subject;
                    mail.Body = send.Body;
                    if (!string.IsNullOrEmpty(send.CcEmail))
                    {
                        mail.CC.Add(send.CcEmail);
                    }
                    if (!string.IsNullOrEmpty(send.BccEmail))
                    {
                        mail.Bcc.Add(send.BccEmail);
                    }
                    mail.IsBodyHtml = true;
                    if (attachmentlist.Count > 0)
                    {
                        foreach (var attach in attachmentlist)
                        {
                            Attachment att = new Attachment(new MemoryStream(attach.AttachmentContent), attach.AttachmentName);
                            mail.Attachments.Add(att);
                        }
                    }

                    // Configure SMTP client
                    SmtpClient smtpClient = new SmtpClient(smtpServer);
                    smtpClient.Port = smtpPort;
                    smtpClient.Credentials = new NetworkCredential(senderEmail, senderPassword);
                    smtpClient.EnableSsl = true; // Use SSL if your server supports it

                    try
                    {
                        // Send the email
                        smtpClient.Send(mail);
                        send.Status = 2;
                        send.SentTime = LocalDateTime.FromDateTime(DateTime.Now);
                        GetEmailtemplateRepository().UpdateEmailQueue(send);
                        Console.WriteLine("-------Email Sent Successfully-------- ");
                    }
                    catch (Exception ex)
                    {
                        send.SentFailedError = ex.Message;
                        send.SentFailCount = send.SentFailCount + 1;
                        send.LastFailTime = LocalDateTime.FromDateTime(DateTime.Now);
                        GetEmailtemplateRepository().UpdateEmailQueue(send);
                        Console.WriteLine($"An error occurred: {ex.Message}");
                    }
                    finally
                    {
                        // Dispose of resources
                        mail.Dispose();
                        // attachment.Dispose();
                    }
                }
            }
            else
            {
                Console.WriteLine("-------There are no email-------- ");
            }
        }
    }
}
