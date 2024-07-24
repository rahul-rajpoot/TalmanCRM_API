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


namespace EmailService
{
    public class StagingSupportEmailService : RootManager
    {

        private readonly System.Timers.Timer _timer;
        private bool _isFetchingEmails;


        public StagingSupportEmailService()
        {
            _timer = new System.Timers.Timer(1000) { AutoReset = true };
            _timer.Elapsed += async (sender, e) => await TimerElapsed(sender, e);
            _isFetchingEmails = false;
        }

        private async Task TimerElapsed(object sender, ElapsedEventArgs e)
        {
            await TestMethod();


            //handling fetching email first to avoid overlaping of async and timerelapsed period
            //if (_isFetchingEmails)
            //{
            //    return;
            //}

            //_isFetchingEmails= true;

            //try
            //{
            //    await GetEmailFromMailBox();
            //}
            //catch (Exception ex) { 
            
            //    Console.WriteLine(ex.Message);

            //}
            //finally
            //{
            //    _isFetchingEmails = false;
            //}


        }


        public void Start()
        {
            _timer.Start();
        }

        public void Stop()
        {

            _timer.Stop();
        }


        public static async Task TestMethod()
        {
     
            String[] lines = new string[] { DateTime.Now.ToString() };
            File.AppendAllLines(@"C:\emailServiceDemo\EmailServiceOutput.txt", lines);
            //Console.WriteLine("TestMethod started.");

            //await Task.Delay(2000); // Delay for 2000 milliseconds (2 seconds)

            //Console.WriteLine("TestMethod completed.");
        }

        public async Task GetEmailFromMailBox()
        {
                var scopes = new[] { "https://graph.microsoft.com/.default" };

                // Values from app registration
                var clientId = "2c0635c3-f79f-4935-8c9b-9adbc0b722e"; // YOUR_CLIENT_ID
                var tenantId = "0abc52f0-1146-4b5b-adde-800b7e35b1a4"; // YOUR_TENANT_ID
                var user = "admin@M365CP83120220.onmicrosoft.com"; // your mailbox to be monitored
                var certificatepath = "c:\\script\\pnp.pfx";
                var clientCertificate = new X509Certificate2(certificatepath);
                var intervaltime = 150; // time in minutes interval when
                var lastruntime = DateTime.UtcNow.AddMinutes(-intervaltime);

                //using Azure.Identity
                var options = new ClientCertificateCredentialOptions
                {
                    AuthorityHost = AzureAuthorityHosts.AzurePublicCloud,
                };

                var clientCertCredential = new ClientCertificateCredential(
                    tenantId, clientId, clientCertificate, options);

                var graphClient = new GraphServiceClient(clientCertCredential, scopes);

                var result = await graphClient.Users[user].Messages.GetAsync((requestConfiguration) =>
                {
                    requestConfiguration.QueryParameters.Select = new string[] { "From", "isRead", "receivedDateTime", "Subject", "Body" };
                    requestConfiguration.QueryParameters.Filter = $"receivedDateTime ge {lastruntime.ToString("yyyy-MM-ddTHH:mm:ssZ")}";
                    requestConfiguration.QueryParameters.Orderby = new[] { "receivedDateTime DESC" };
                });

                if (result != null)
                {
                    var messages = result.Value;

                    foreach (var message in messages)
                    {
                        if (message.ReceivedDateTime >= lastruntime)
                        {
                            Console.WriteLine($"{message.ReceivedDateTime?.ToString("yyyy-MM-dd HH:mm:ss")}");
                            Console.WriteLine($"{message.From?.EmailAddress?.Address}");
                            Console.WriteLine($"{message.Subject}");
                            Console.WriteLine($"{message.Body?.Content}");
                            Console.WriteLine();
                        }
                    }
                }

                // Commit the transaction if needed
                // transaction.Commit();

            
        }
    }
}
