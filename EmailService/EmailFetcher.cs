using Azure.Identity;
using Dapper;
using EntityModel.Models;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EmailService
{
    public class EmailFetcher
    {

        private readonly string _clientId = "434ddee1-332a-4a10-ae8f-89c0140b8a2a";
        private readonly string _tenantId = "3df55aae-ec29-4e2c-82d9-d8117ccec38d";
        private readonly string _certificatePath = "c:\\script\\pnp.pfx";
        private readonly string _user = "tcc@talman.com.au";
   

        public async Task<IList<Message>> FetchEmailsAsync(DateTime lastRuntime)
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
                    requestConfiguration.QueryParameters.Select = new string[] { "From", "isRead", "receivedDateTime", "Subject", "Body", "Id" };
                    requestConfiguration.QueryParameters.Filter = $"receivedDateTime ge {lastRuntime.ToString("yyyy-MM-ddTHH:mm:ssZ")}";
                    requestConfiguration.QueryParameters.Orderby = new string[] { "receivedDateTime DESC" };
                });

                Console.WriteLine("fetching emails completed");

                return result?.Value;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching emails: {ex.Message}");
                throw new Exception("Error while fetching" + ex.StackTrace);
            }
        }

    
    }

   
}
