using EntityModel.Models;

namespace SendEmailService
{
    class Program
    {
        static void Main(string[] args)
        {
            var localdb = new localdbContext();

            SendEmail sendEmail = new SendEmail();
            sendEmail.GetEmailList();

            var intervaltime = 150; // time in minutes interval
            var lastruntime = DateTime.UtcNow.AddMinutes(-intervaltime);
        }
    }
}





