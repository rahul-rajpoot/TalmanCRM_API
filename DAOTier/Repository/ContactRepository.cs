using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;
using NodaTime;

namespace DAOTeir.Repository
{
    public class ContactRepository
    {
        private localdbContext _ctx;

        public ContactRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ContactListEnvelope GetListEnvelope(ContactListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpContact> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (var contacts in list)
            {
                SpClient? client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(contacts.CtCurecno));
                if (client != null)
                {
                    contacts.clientName = client.CuName;
                    contacts.ClientNo = client.CuNo;
                    contacts.ClientStatus = client.CuObsolF;
                }
            }
            return new ContactListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpContact> GetQueryCriterion(ContactListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<SpContact> query = this._ctx.SpContacts;
            var predicate = PredicateBuilder.True<SpContact>();
            if (!String.IsNullOrEmpty(listHelper.CtName))
            {
                predicate = predicate.And(p => p.CtName.Equals(listHelper.CtName));
            }
            if (listHelper.CtRecno > 0)
            {
                predicate = predicate.And(p => p.CtRecno.Equals(listHelper.CtRecno));
            }
            if (listHelper.CtCurecno > 0)
            {
                predicate = predicate.And(p => p.CtCurecno.Equals(listHelper.CtCurecno));
            }
            if (listHelper.SearchCtObsolF != null)
            {
                predicate = predicate.And(p => p.CtObsolF.Equals(listHelper.SearchCtObsolF));
            }
            if (listHelper.CtCrmstatusf == false)
            {
                predicate = predicate.And(p => p.CtCrmstatusf.Equals(listHelper.CtCrmstatusf) || p.CtCrmstatusf == null);
            }
            if (listHelper.CtCrmstatusf == true)
            {
                predicate = predicate.And(p => p.CtCrmstatusf.Equals(listHelper.CtCrmstatusf));
            }
            if (!String.IsNullOrEmpty(listHelper.CtName))
            {
                predicate = predicate.And(p => p.CtName.Equals(listHelper.CtName));
            }
            if (!String.IsNullOrEmpty(listHelper.CtEmail))
            {
                predicate = predicate.And(p => p.CtEmail.Equals(listHelper.CtEmail));
            }
            if (!String.IsNullOrEmpty(listHelper.CtTown))
            {
                predicate = predicate.And(p => p.CtTown.Equals(listHelper.CtTown));
            }
            if (!String.IsNullOrEmpty(listHelper.CtState))
            {
                predicate = predicate.And(p => p.CtState.Equals(listHelper.CtState));
            }
            if (!String.IsNullOrEmpty(listHelper.CuType) && listHelper.CuType != "undefined")
            {
                List<int> systemCurecNoList = this.GetCurecnoBasisOnCuType(listHelper.CuType);
                predicate = predicate.And(p => systemCurecNoList.Contains(p.CtCurecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.CtRecno.ToString().Equals(listHelper.QuickSearch) || p.CtName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.CtPostn.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.CtEmail.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "CtRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public SpContact Get(int Id)
        {
            SpContact spContact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno == Id); 
            return spContact;
        }
        public SpContact Create(SpContact spContact)
        {
            this._ctx.SpContacts.Add(spContact);
            this._ctx.SaveChanges();
            return spContact;
        }
        public void Update(SpContact spContact)
        {
            this._ctx.SpContacts.Update(spContact);
            this._ctx.SaveChanges();
        }

        public List<SpContact> GetDetailByCtCuRecno(int ctCurecno)
        {
            List<SpContact> list = this._ctx.SpContacts.Where(x => x.CtCurecno.Equals(ctCurecno)).ToList();
            return list;
        }
        public List<SpContact> GetDropdownList()
        {
            List<SpContact> list = this._ctx.SpContacts.ToList();
            return list;
        }
        public void Delete(int ctRecno)
        {
            try
            {
                var contact = this._ctx.SpContacts.FirstOrDefault(c => c.CtRecno == ctRecno);

                if (contact != null)
                {
                    this._ctx.SpContacts.Remove(contact);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }
        }
        private void SetAdvancedGridFilters(ContactListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;
            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");

            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                    if (tokens.Length < 3) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));

                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "ctName":
                        listHelper.CtName = filter.value == "null" ? null : filter.value;
                        break;
                    case "ctTown":
                        listHelper.CtTown = filter.value == "null" ? null : filter.value;
                        break;
                    case "ctEmail":
                        listHelper.CtEmail = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuType":
                        listHelper.CuType = filter.value == "null" ? null : filter.value;
                        break;
                    case "ctCurecno":
                        filter.value = filter.value == "null" ? null : filter.value;
                        if (filter.value != null)
                        {
                            listHelper.CtCurecno = int.Parse(filter.value);
                        }

                        break;
                    case "ctState":
                        listHelper.CtState = filter.value == "null" ? null : filter.value;
                        break;

                    default:
                        break;
                }
            }
        }
        public ContactListEnvelope GetAllDropdownList()
        {
            List<SpContact> list = this._ctx.SpContacts.ToList();
            return new ContactListEnvelope(list.Count, list);
        }
        public SpContact GetContactName(int? ctRecno)
        {
            SpContact spContact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno == ctRecno);
            return spContact;
        }

        public void ChangeStatus(int ctRecno, bool status)
        {
            if (status == true)
            {
                String query = String.Format("UPDATE spContacts SET ct_obsol_f='{0}'WHERE ct_recno={1} ", status, ctRecno);
                this._ctx.Database.ExecuteSqlRaw(query);
                this._ctx.SaveChanges();
            }
            if (status == false)
            {
                String query = String.Format("UPDATE spContacts SET ct_obsol_f='{0}' WHERE ct_recno={1} ", status, ctRecno);
                this._ctx.Database.ExecuteSqlRaw(query);
                this._ctx.SaveChanges();
            }
        }
        private List<int> GetCurecnoBasisOnCuType(string cuType)
        {
            var cuRecNoList = this._ctx.SpClients.Where(x => x.CuType.Equals(cuType)).ToList();
            List<int> getCuRecno = cuRecNoList.Select(p => p.CuRecno).ToList();
            return getCuRecno;
        }
    }
}
