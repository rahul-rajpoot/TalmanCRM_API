
using Topshelf;

namespace EmailService
{
    class Program
    {
        static void Main(string[] args)
        {
            //SendEmailService sendEmailService = new SendEmailService();
            // sendEmailService.GetEmailList().GetAwaiter().GetResult();

            var exitCode = HostFactory.Run(x =>
            {
                x.Service<StagingSupportEmailService>(s => {
                
                    s.ConstructUsing(emailService=>new StagingSupportEmailService());
                    s.WhenStarted(emailService=> emailService.Start());
                    s.WhenStopped(emailService => emailService.Stop());
                });

                x.RunAsLocalSystem();

                x.SetServiceName("EmailService");
                x.SetDisplayName("Email Service");
                x.SetDescription("This is the Email service which runs to fetch emails from the mail box and stores into the database");


            });

            int exitCodeValue = (int)Convert.ChangeType(exitCode, exitCode.GetTypeCode());
            Environment.ExitCode= exitCodeValue;
        }
    }
}





