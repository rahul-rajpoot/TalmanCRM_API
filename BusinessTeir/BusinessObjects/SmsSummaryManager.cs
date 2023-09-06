using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessTeir.BusinessObjects
{
    public class SmsSummaryManager : RootManager
    {
        public SmsSummaryManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }


        public SmsSummaryListEnvelope GetListEnvelope(SmsSummaryListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SmsSummaryListHelper();
            }
            return GetSmsSummaryRepository().GetListEnvelope(listHelper);
        }

        public SmsSummary Get(int recNo)
        {
            return GetSmsSummaryRepository().Get(recNo);
        }

        public void Create(SmsSummary smsSummary)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSmsSummaryRepository().Create(smsSummary);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Invoice. Error: {0}", ex.Message));
                }
            }
        }

        public void Update(SmsSummary smsSummary)
        {

            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSmsSummaryRepository().Update(smsSummary);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Invoice. Error: {0}", ex.Message));
                }
            }
        }
        public SmsSummary BillingMonthValidate(string BillingMonth)
        {
            return GetSmsSummaryRepository().BillingMonthValidate(BillingMonth);
        }
        public void ImportSMSSummary(SmsSummary smsSummary)
        {
           /* using (var transaction = this._ctx.Database.BeginTransaction())
            {*/
                try
                {
                    string filePath = "C:/inetpub/wwwroot/Mediflex_Template/FileBodyForImport.csv";
                PrintingLog printingLog = new PrintingLog();
                printingLog.Path = filePath;
                printingLog.Message = "path";
                printingLog.Time = LocalDateTime.FromDateTime(DateTime.Now);
                GetSmsSummaryRepository().printlog(printingLog);
                List<Site> siteList = this._ctx.Sites.ToList();
                    string[] lines = File.ReadAllLines(Path.GetFullPath(filePath));
                    var items = GetItemRepository().GetByCode("80");
                    foreach (var line in lines)
                    {
                        string[] tokens = line.Split(',');
                        if (tokens.Length > 3)
                        {
                            tokens[0] = tokens[0].Trim('"', '\'', ' ');
                            tokens[1] = tokens[1].Trim('"', '\'', ' ');
                            tokens[2] = tokens[2].Trim('"', '\'', ' ');
                            tokens[3] = tokens[3].Trim('"', '\'', ' ');
                            tokens[4] = tokens[4].Trim('"', '\'', ' ');
                            if (tokens[2] != "outbound")
                            {
                                string[] Companysite = tokens[0].Split("-"); ;
                                Site site = siteList.Where(x => x.SiteId.Equals(Companysite[1].ToUpper().Replace(" ", ""))).FirstOrDefault();
                                SmsSummary smsSummarys = new SmsSummary()
                                {
                                    RecNo = 0,
                                    AccountName = site == null ? null : site.Company,
                                    Account = tokens[1],
                                    Outbound = Convert.ToInt32(tokens[2]),
                                    Inbound = Convert.ToInt32(tokens[3]),
                                    Units = Convert.ToInt32(tokens[4]),
                                    SiteId = Companysite[1].ToUpper().Replace(" ", ""),
                                    BillingMonth = smsSummary.BillingMonth,
                                    ImportDate = LocalDateTime.FromDateTime(DateTime.Now),
                                    Amount = Math.Round(Convert.ToInt32(tokens[4]) * items.Unitpriceextax,2)
                                };
                                GetSmsSummaryRepository().Create(smsSummarys);
                            }
                        }
                    }
                    /*transaction.Commit();*/
                }
                catch (Exception ex)
                {
                    /*transaction.Rollback();*/
                    PrintingLog printingLog = new PrintingLog();
                   // printingLog.Path = ex.InnerException.ToString();
                    printingLog.Message = ex.Message;
                    printingLog.StackTrace = ex.StackTrace;
                    printingLog.Time = LocalDateTime.FromDateTime(DateTime.Now);
                    GetSmsSummaryRepository().printlog(printingLog);
                    throw new ErrorMessageException(String.Format("Problem while importing sms summary csv file. Error: {0}", ex.Message));
                }
          //  }
        }

        public void printlog(PrintingLog printingLog)
        {
            GetSmsSummaryRepository().printlog(printingLog);
        }
    }
}
