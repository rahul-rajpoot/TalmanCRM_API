using DAOTeir.Framework.Utils;
using DAOTeir.ListHelpers;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using NodaTime.Text;
using System.Text.RegularExpressions;

namespace DAOTier.Repository
{
    public class SiteRepository
    {
        private localdbContext _ctx;

        public SiteRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public SiteListEnvelope GetListEnvelope(SiteListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Site> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new SiteListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Site> GetQueryCriterion(SiteListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<Site> query = this._ctx.Sites;
            var predicate = PredicateBuilder.True<Site>();

            if (!String.IsNullOrEmpty(listHelper.SiteId))
            {
                predicate = predicate.And(p => p.SiteId.ToLower().Equals(listHelper.SiteId.ToLower()));
            }
            if (!String.IsNullOrEmpty(listHelper.Company))
            {
                predicate = predicate.And(p => p.Company.Contains(listHelper.Company));
            }
            if (!String.IsNullOrEmpty(listHelper.PracticeName))
            {
                predicate = predicate.And(p => p.PracticeName.Contains(listHelper.PracticeName));
            }
            if (listHelper.Status >= 0)
            {
                if (listHelper.Status == 0 && (listHelper.IsOnlyInActive == false || listHelper.IsOnlyInActive == null) && (listHelper.IsOnlyActive == false || listHelper.IsOnlyActive == null)
                    && (listHelper.IncludeInactive == false || listHelper.IncludeInactive == null))
                {
                    predicate = predicate.And(p => p.Status == listHelper.Status || p.Status == 1 || p.Status == 3 || p.Status == 4);
                }
                if (listHelper.Status == 1 && (listHelper.IsOnlyInActive == false || listHelper.IsOnlyInActive == null) && (listHelper.IsOnlyActive == false || listHelper.IsOnlyActive == null)
                    && (listHelper.IncludeInactive == false || listHelper.IncludeInactive == null))
                {
                    predicate = predicate.And(p => p.Status == listHelper.Status || p.Status == 0);
                }
                if (listHelper.Status == 3 && (listHelper.IsOnlyInActive == false || listHelper.IsOnlyInActive == null) && (listHelper.IsOnlyActive == false || listHelper.IsOnlyActive == null)
                    && (listHelper.IncludeInactive == false || listHelper.IncludeInactive == null))
                {
                    predicate = predicate.And(p => p.Status == listHelper.Status || p.Status == 4);
                }
                if (listHelper.IsOnlyInActive==true && listHelper.Status==3)
                {
                    predicate = predicate.And(p => p.Status == listHelper.Status || p.Status == 4);
                }
                if (listHelper.IsOnlyActive == true && listHelper.Status == 1)
                {
                    predicate = predicate.And(p => p.Status == listHelper.Status || p.Status == 0);
                }
                if (listHelper.IncludeInactive == true && listHelper.Status == 3)
                {
                    predicate = predicate.And(p => p.Status == listHelper.Status || p.Status == 4 || p.Status == 1 || p.Status == 0);
                }
            }

            if (!String.IsNullOrEmpty(listHelper.City))
            {
                predicate = predicate.And(p => p.City.Equals(listHelper.City));
            }
            if (listHelper.MediflexSetupDate != null)
            {
                predicate = predicate.And(p => p.MediflexSetupDate >= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.MediflexSetupDate)) && p.MediflexSetupDate <= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.MediflexSetupDate).AddDays(1)));
            }
            if (listHelper.BillingMaintenanceExpiry != null)
            {
                predicate = predicate.And(p => p.BillingMaintenanceExpiry >= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.BillingMaintenanceExpiry)) && p.BillingMaintenanceExpiry <= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.BillingMaintenanceExpiry).AddDays(1)));
            }
            if (listHelper.ClinicalSubscriptionStartDate != null)
            {
                predicate = predicate.And(p => p.ClinicalSubscriptionStartDate >= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.ClinicalSubscriptionStartDate)) && p.ClinicalSubscriptionStartDate <= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.ClinicalSubscriptionStartDate).AddDays(1)));
            }
            if (listHelper.ClinicalSubscriptionExpiry != null)
            {
                predicate = predicate.And(p => p.ClinicalSubscriptionExpiry >= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.ClinicalSubscriptionExpiry)) && p.ClinicalSubscriptionExpiry <= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.ClinicalSubscriptionExpiry).AddDays(1)));
            }
            

            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.SiteId.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.Company.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.PracticeName.ToLower().StartsWith(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Company" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        private void SetAdvancedGridFilters(SiteListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;

            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");


            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "").Replace("(", "").Replace(")", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "siteId":
                        listHelper.SiteId = filter.value == "null" ? null : filter.value.ToLower();
                        break;
                    case "company":
                        listHelper.Company = filter.value == "null" ? null : filter.value;
                        break;
                    case "status":
                        if (filter.value == "All")
                        {
                            listHelper.Status = 0;
                        }
                        if (filter.value == "Active")
                        {
                            listHelper.Status = 1;
                            listHelper.IsOnlyActive = true;
                        }
                        if (filter.value == "Inactive")
                        {
                            listHelper.Status = 3;
                            listHelper.IsOnlyInActive = true;
                        }
                        break;

                    case "city":
                        listHelper.City = filter.value == "null" ? null : filter.value.ToUpper();
                        break;

                    case "practiceManager":
                        listHelper.PracticeName = filter.value == "null" ? null : filter.value.ToUpper().Trim();
                        if (listHelper.PracticeName != null)
                        {
                            List<Sitecontactdetail> practiceMangerList = this._ctx.Sitecontactdetails.Where(x => x.FirstName.Trim().ToUpper() == listHelper.PracticeName || x.LastName.Trim().ToUpper() == listHelper.PracticeName).ToList();
                            foreach (var practiceManager in practiceMangerList)
                            {
                                Site site = this._ctx.Sites.Where(x => x.SiteId == practiceManager.SiteId).FirstOrDefault();
                                listHelper.SiteId = site.SiteId;
                                listHelper.PracticeName = null;
                            }
                        }
                        break;

                    case "practicePhone":
                        listHelper.Phone = filter.value == "null" ? null : filter.value;
                        if (listHelper.Phone != null)
                        {
                            List<Sitecontactdetail> practicePhoneList = this._ctx.Sitecontactdetails.Where(x => x.Phone.Replace("(", "").Replace(")", "").Contains(listHelper.Phone)).ToList();
                            foreach (var practicePhone in practicePhoneList)
                            {
                                Site site = this._ctx.Sites.Where(x => x.SiteId == practicePhone.SiteId).FirstOrDefault();
                                listHelper.SiteId = site.SiteId;
                                listHelper.Phone = null;
                            }
                        }
                        break;

                    case "billingSignupDate":
                        if (filter.value == "null")
                        {
                            listHelper.MediflexSetupDate = null;
                        }
                        else
                        {
                            var date = filter.value;
                            DateTime dueIncomingDate = DateTime.Parse(date);
                            var dueParseDate = dueIncomingDate.ToString("yyyy-MM-dd");
                            listHelper.MediflexSetupDate = dueParseDate;

                            //DateTime billSignupDate = DateTime.Parse(filter.value);
                            //var changedBillSignupDate = billSignupDate.ToString("yyyy-MM-dd");
                            //listHelper.MediflexSetupDate = changedBillSignupDate;
                        }
                        break;
                    case "billingExpiry":
                        if (filter.value == "null")
                        {
                            listHelper.BillingMaintenanceExpiry = null;
                        }
                        else
                        {
                            DateTime billingExpiryDate = DateTime.Parse(filter.value);
                            var changedBillExpiryDate = billingExpiryDate.ToString("yyyy-MM-dd");
                            listHelper.BillingMaintenanceExpiry = changedBillExpiryDate;
                        }
                        break;
                    case "clinicalSignup":
                        if (filter.value == "null")
                        {
                            listHelper.ClinicalSubscriptionStartDate = null;
                        }
                        else
                        {
                            DateTime clinicalSignupDate = DateTime.Parse(filter.value);
                            var changedClinicalSignup = clinicalSignupDate.ToString("yyyy-MM-dd");
                            listHelper.ClinicalSubscriptionStartDate = changedClinicalSignup;
                        }
                        break;
                    case "clinicalExpiry":
                        if (filter.value == "null")
                        {
                            listHelper.ClinicalSubscriptionExpiry = null;
                        }
                        else
                        {
                            DateTime clinicalExpiryDate = DateTime.Parse(filter.value);
                            var changedClinicalExpiry = clinicalExpiryDate.ToString("yyyy-MM-dd");
                            listHelper.ClinicalSubscriptionExpiry = changedClinicalExpiry;
                        }
                        break;

                    default:
                        break;
                }
            }
        }

        public Site Get(string siteId)
        {
            return this._ctx.Sites.AsNoTracking().FirstOrDefault(x => x.SiteId == siteId);
        }
        public void Create(Site site)
        {
            this._ctx.Sites.Add(site);
            this._ctx.SaveChanges();
        }

        public void Update(Site site)
        {
            this._ctx.Sites.Update(site);
            this._ctx.SaveChanges();
        }

        public void ChangeStatus(string siteId, int status)
        {
            string query = String.Format("UPDATE site SET status={1} WHERE site_id='{0}'", siteId, status);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
        public void RevokeMediflexCore(string siteId)
        {
            string query = String.Format("UPDATE site SET mediflex_day_reason='{1}', mediflex_day_extend={2} WHERE site_id='{0}'", siteId, null, 0);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
        public void RevokeClinicalExtation(string siteId)
        {
            string query = String.Format("UPDATE site SET clinical_day_reason='{1}', clinical_day_extend={2} WHERE site_id='{0}'", siteId, null, 0);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        public void ChangeInActive(Site site)
        {
            string query = String.Format("UPDATE site SET status={1} , deactivation_reason='{2}', deactivation_date='{3}' WHERE site_id='{0}'", site.SiteId, site.Status, site.DeactivationReason, DateTime.Now);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
        public void CancelSubscription(Site site)
        {
            string query = String.Format("UPDATE site SET status={1},subcription_cancelled_reason='{2}',subcription_cancelled_date='{3}' WHERE site_id='{0}'", site.SiteId, 4, site.SubcriptionCancelledReason, DateTime.Now);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
        public void onSaveMediflexExtend(Site site)
        {
            string query = String.Format("UPDATE site SET mediflex_day_extend={1}, mediflex_day_reason='{2}', lastupdatedate='{3}', extension_date_mediflex_core='{4}' WHERE site_id='{0}'", site.SiteId, site.MediflexDayExtend, site.MediflexDayReason, DateTime.Now, DateTime.Now);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
        public void onSaveClinicalExtend(Site site)
        {
            string query = String.Format("UPDATE site SET clinical_day_extend={1}, clinical_day_reason='{2}', lastupdatedate='{3}', extension_date_clinical='{4}' WHERE site_id='{0}'", site.SiteId, site.ClinicalDayExtend, site.ClinicalDayReason, DateTime.Now, DateTime.Now);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
    }
}
