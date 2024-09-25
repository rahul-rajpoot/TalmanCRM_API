using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;

namespace DAOTeir.Repository
{
    public class StaffRepository
    {
        private localdbContext _ctx;

        public StaffRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public StaffListEnvelope GetListEnvelope(StaffListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpStaff> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new StaffListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpStaff> GetQueryCriterion(StaffListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<SpStaff> query = this._ctx.SpStaffs;
            var predicate = PredicateBuilder.True<SpStaff>();
            if (!String.IsNullOrEmpty(listHelper.SfName) && listHelper.SfName!="null")
            {
                predicate = predicate.And(p => p.SfName.Contains(listHelper.SfName));
            }
            if (!String.IsNullOrEmpty(listHelper.SfNo) && listHelper.SfNo != "null")
            {
                predicate = predicate.And(p => p.SfNo.Contains(listHelper.SfNo));
            }
            if (listHelper.SfRecno > 0)
            {
                predicate = predicate.And(p => p.SfRecno.Equals(listHelper.SfRecno));
            }
            if (listHelper.Status != null)
            {
                predicate = predicate.And(p => p.Status.Equals(listHelper.Status));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.SfName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.SfDept.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.SfEmail.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.SfRecno.ToString().Equals(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "SfRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public SpStaff GetLogin(string loginId, string password)
        {
            return this._ctx.SpStaffs.FirstOrDefault(x => x.SfEmail.Equals(loginId) && x.Password.Equals(password));
        }

        public SpStaff GetByAuthToken(string authToken)
        {
            return this._ctx.SpStaffs.FirstOrDefault(x => x.AuthToken == authToken);
        }
        public void UpdateAuthToken(long loginid, string authToken)
        {
            string query = string.Format("UPDATE spStaff SET auth_token='{0}' WHERE sf_recno='{1}'", authToken, loginid);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
        public SpStaff Get(int? sfRecno)
        {
            SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == sfRecno);
            return spStaff;
        }
        public SpStaff GetByLoginEmail(string? email)
        {
            SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfEmail == email);
            return spStaff;
        }
        public SpStaff Create(SpStaff spStaff)
        {
            this._ctx.SpStaffs.Add(spStaff);
            this._ctx.SaveChanges();
            return spStaff;
        }
        public void Update(SpStaff spStaff)
        {
            this._ctx.SpStaffs.Update(spStaff);
            this._ctx.SaveChanges();
        }       
        public void Delete(int sfRecno)
        {
            try
            {
                var staff = this._ctx.SpStaffs.FirstOrDefault(c => c.SfRecno == sfRecno);
                if (staff != null)
                {
                    this._ctx.SpStaffs.Remove(staff);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }
        }

        public void UpdateStatus(int id, int status)
        {
            DateTime sfendate = DateTime.Now;
            string query = string.Format("UPDATE spStaff SET status='{0}' , sf_endate='{1}' WHERE sf_recno='{2}'", status, sfendate.ToString("yyyy-MM-dd"), id);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
        public void ResetPassword(int recno, string password)
        {
            DateTime sfupdate = DateTime.Now;
            string query = string.Format("UPDATE spStaff SET password='{0}' , sf_update='{1}' , sf_upsfrn='{2}' WHERE sf_recno='{3}'", password, sfupdate.ToString("yyyy-MM-dd HH:mm:ss.fff"), recno, recno);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        public string CheckCodeEmail(string code, string email)
        {
            var staffcode = this._ctx.SpStaffs.FirstOrDefault(c => c.SfNo == code);
            if (staffcode != null)
            {
                return "Staff Code already exist.";
            }
            var staffemail = this._ctx.SpStaffs.FirstOrDefault(c => c.SfEmail == email);
            if (staffemail != null)
            {
                return "Staff Email already exist.";
            }
            return "";
        }
        public string CheckEmail(int recno, string email)
        {
            var staff = this._ctx.SpStaffs.FirstOrDefault(c => c.SfRecno == recno);
            if (staff != null)
            {
                if (staff.SfEmail == email)
                {
                    return "";
                }
                else
                {
                    var staffemail = this._ctx.SpStaffs.FirstOrDefault(c => c.SfEmail == email);
                    if (staffemail != null)
                    {
                        return "Staff Email already exist.";
                    }
                }
            }
            return "";
        }
        private void SetAdvancedGridFilters(StaffListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;
            List<GridFilter> filters = new List<GridFilter>();
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");
            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }

            //foreach (GridFilter filter in filters)
            //{
            //    switch (filter.property)
            //    {
            //        case "staffCode":
            //         listHelper.SfNo = filter.value;
            //          break;
            //        case "staffName":
            //            listHelper.SfName = filter.value;
            //            break;
            //        case "active":
            //            listHelper.Status = null;
            //            if (filter.value=="true")
            //            {
            //                listHelper.Status =1;
            //            }
            //            break;
            //        default:
            //            break;
            //    }
            //}
            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "staffCode":
                        listHelper.SfNo = filter.value;
                        break;
                    case "staffName":
                        listHelper.SfName = filter.value;
                        break;
                    case "active":
                        listHelper.Status = null;
                        if (filter.value == "true")
                        {
                            listHelper.Status = 1;
                        }
                        break;
                    case "status":
                        if (filter.value != "null")
                        {
                            switch (filter.value)
                            {
                                case "1":
                                    listHelper.Status = 1; // Active
                                    break;
                                case "2":
                                    listHelper.Status = 2; // Suspended
                                    break;
                                case "3":
                                    listHelper.Status = 3; // Gone
                                    break;
                                default:
                                    listHelper.Status = 0; // Default or unknown status
                                    break;
                            }
                        }
                        break; // Add this break statement to avoid fall-through
                    default:
                        break; // This can remain as is
                }
            }

        }
        public StaffListEnvelope FullList(StaffListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpStaff> list = query.ToList();
            return new StaffListEnvelope(totalRecordCount, list);
        }
        public List<SpStaff> GetStaffListPdf(StaffListHelper listHelper)
        {
            IQueryable<SpStaff> query = GetQueryCriterion(listHelper);
            return query.OrderByDescending(x => x.SfRecno).ToList();
        }
        public List<SpStaff> GetList()
        {
            List<SpStaff> list = this._ctx.SpStaffs.ToList();
            return list;
        }
        public StaffListEnvelope GetDropdownList()
        {
            List<SpStaff> list = this._ctx.SpStaffs.Where(x => x.Status == 1).ToList();
            list= list.OrderBy(x=> x.SfName).ToList();
            return new StaffListEnvelope(list.Count, list);
        }
    }
}
