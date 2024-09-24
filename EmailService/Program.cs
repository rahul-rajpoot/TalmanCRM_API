
using Dapper;
using EntityModel.Models;
using Topshelf;

namespace EmailService
{
    class Program
    {
        static void Main(string[] args)
        {

            var localdb = new localdbContext();

            var stagingEmailService = new StagingSupportEmailService();

           /* SendEmailService sendEmailService = new SendEmailService();
            sendEmailService.GetEmailList();*/

            //var testString = "NORMAL priority mod #32643 (WP2CLASS) status was changed from SCHEDULED to ASSIGNED by SI (SR 109428)";

            //Console.WriteLine($"result:{stagingEmailService.GetSRNumberFromSubjectLine(testString)}");
            //; 

            var intervaltime = 150; // time in minutes interval
            var lastruntime = DateTime.UtcNow.AddMinutes(-intervaltime);


            //for testing , comment out the hostfactory function and uncomment this to run 
            // stagingEmailService.FetchAndProcessEmailsAsync(lastruntime).GetAwaiter().GetResult();


            var exitCode = HostFactory.Run(x =>
            {

                x.Service<StagingSupportEmailService>(s =>
                {

                    s.ConstructUsing(emailService => new StagingSupportEmailService());
                    s.WhenStarted(emailService => emailService.Start(lastruntime));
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





