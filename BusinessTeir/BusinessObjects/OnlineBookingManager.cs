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
    public class OnlineBookingManager : RootManager
    {
        public OnlineBookingManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public OnlineBookingListEnvelope GetListEnvelope(OnlineBookingListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new OnlineBookingListHelper();
            }
            return GetOnlineBookingRepository().GetListEnvelope(listHelper);
        }
        public OnlineBooking Get(int recno)
        {
            return GetOnlineBookingRepository().Get(recno);
        }
        public void Create(OnlineBooking onlineBooking)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    foreach (var item in onlineBooking.onlineBookingList)
                    {
                        item.BillingMonth = onlineBooking.BillingMonth;
                        item.ImportDate = LocalDateTime.FromDateTime(DateTime.Now);
                        item.Status = 0;
                        GetOnlineBookingRepository().Create(item);
                    }
                    transaction.Commit();
                }

                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating OnlineBooking. Error: {0}", ex.Message));
                }
            }

        }
        public void Update(OnlineBooking onlineBooking)
        {
         OnlineBooking db_onlineBooking  = GetOnlineBookingRepository().Get(onlineBooking.RecNo);
            if(db_onlineBooking != null)
            {
                onlineBooking.ImportDate= db_onlineBooking.ImportDate;
                onlineBooking.Status=db_onlineBooking.Status;
            }

            GetOnlineBookingRepository().Update(onlineBooking);
        }

        public void DeleteOnlineBooking(int recno, int status)
        {
            GetOnlineBookingRepository().DeleteOnlineBooking(recno, status);
        }
        public OnlineBooking BillingMonthValidate(string BillingMonth)
        {
            return GetOnlineBookingRepository().BillingMonthValidate(BillingMonth);
        }
        public OnlineBooking ImportOnlineBooking(OnlineBooking onlineBooking)
        {
            string filePath = "temp/FileBodyForImport.csv";
            List<Site> siteList = this._ctx.Sites.ToList();
            string[] lines = File.ReadAllLines(Path.GetFullPath(filePath));
            List<OnlineBooking> newOnlineBooking= new List<OnlineBooking>();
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
                        string[] temSiteId = tokens[0].Split('-');
                        Site site = siteList.Where(x => x.Company.Equals(temSiteId[0])).FirstOrDefault();
                        OnlineBooking dbonlineBooking = new OnlineBooking()
                        {
                            RecNo = 0,
                            SiteId = site == null ? null : site.SiteId,
                            Count = 0,
                           // IsInvoice = true,
                            BillingMonth = onlineBooking.BillingMonth,
                        };

                        newOnlineBooking.Add(dbonlineBooking);
                    }
                }
                
            }
            onlineBooking.onlineBookingList = newOnlineBooking;
            return onlineBooking;
        }
    }
}
