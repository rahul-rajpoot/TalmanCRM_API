using System.Net.Mail;
using System.Net;
using BusinessTeir.BusinessObjects;
using NodaTime;
using DAOTier.Exceptions;

namespace EmailService
{
    public class SendEmailService : RootManager
    {
        public void GetEmailList()
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
            
            }
        }
    }
}
