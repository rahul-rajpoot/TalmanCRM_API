using BusinessTeir.BusinessObjects;
using DAOTier.Exceptions;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SendEmailService
{
    public class SendEmail:RootManager
    {
        public void GetEmailList()
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SystemSetting setting = this._ctx.SystemSettings.FirstOrDefault();
                    var sendeEmail = GetEmailqueueRepository().GetList();
                    if (sendeEmail.Count > 0)
                    {
                        foreach (var send in sendeEmail)
                        {
                            if (send.Status == 1) { continue; }
                            var attachmentlist = _ctx.EmailqueueAttachments.Where(x => x.EmailqueueId == send.Id).ToList();
                            // Email configuration
                            string smtpServer = "mail.ozdocs.com.au"; // Replace with your SMTP server
                            int smtpPort = 587; // Replace with your SMTP port
                            string senderEmail = "dharmendra.kandu@ozdocs.com.au"; // Replace with your email
                            string senderPassword = "*NKrw+)DgJz@"; // Replace with your email password
                            string recipientEmail = "arti.kumari@ozdocs.com.au";
                            if (setting.IsLiveMode==true)
                            {
                               recipientEmail = send.ToEmail;
                            }
                            // Replace with recipient's email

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
                                send.Status = 1;
                                send.SentTime = DateTime.Now;
                                GetEmailqueueRepository().Update(send);
                                Console.WriteLine("-------Email Sent Successfully-------- ");
                            }
                            catch (Exception ex)
                            {
                                send.SentFailedError = ex.Message;
                                send.SentFailCount = send.SentFailCount + 1;
                                send.LastFailTime = DateTime.Now;
                                GetEmailqueueRepository().Update(send);
                                Console.WriteLine($"An error occurred: {ex.Message}");
                            }
                            finally
                            {
                                // Dispose of resources
                                mail.Dispose();
                                // attachment.Dispose();
                            }
                        }
                        transaction.Commit();
                    }
                    else
                    {
                        Console.WriteLine("-------There are no email-------- ");
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    PrintingLog printingLog = new PrintingLog();
                    printingLog.Message = ex.Message;
                    printingLog.StackTrace = ex.StackTrace;
                    printingLog.Time = DateTime.Now;
                    throw new ErrorMessageException(String.Format("Problem while Creating Invoice. Error: {0}", ex.Message));
                }
            }
        }
    }
}
