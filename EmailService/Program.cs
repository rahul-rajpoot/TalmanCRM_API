
using EntityModel.Models;
using Topshelf;

namespace EmailService
{
    class Program
    {
        static void Main(string[] args)
        {

            var localdb = new localdbContext();

            var emailFetcher = new EmailFetcher();

            var stagingSupportEmailService = new StagingSupportEmailService(localdb);


            var intervaltime = 150; // time in minutes interval
            var lastruntime = DateTime.UtcNow.AddMinutes(-intervaltime);


            var messages = emailFetcher.FetchEmailsAsync(lastruntime).GetAwaiter().GetResult();


            //for testing the start method
            // stagingSupportEmailService.Start(messages);


            var exitCode = HostFactory.Run(x =>
            {

                x.Service<StagingSupportEmailService>(s =>
                {

                    s.ConstructUsing(emailService => new StagingSupportEmailService(localdb));
                    s.WhenStarted(emailService => emailService.Start(messages));
                    s.WhenStopped(emailService => emailService.Stop());
                });



                x.RunAsLocalSystem();

                x.SetServiceName("EmailService");
                x.SetDisplayName("Email Service");
                x.SetDescription("This is the Email service which runs to fetch emails from the mail box and stores into the database");


            });

            int exitCodeValue = (int)Convert.ChangeType(exitCode, exitCode.GetTypeCode());
            Environment.ExitCode = exitCodeValue;
        }
    }
}





