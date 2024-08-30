using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;
using static iTextSharp.text.pdf.AcroFields;

namespace DAOTeir.Repository
{
    public class ClientRepository
    {
        private localdbContext _ctx;

        public ClientRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ClientListEnvelope GetListEnvelope(ClientListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpClient> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (var item in list)
            {
                if (!String.IsNullOrEmpty(item.CuType))
                {
                    item.CuType = item.CuType.Trim();
                }
                if (String.IsNullOrEmpty(item.CuType))
                {
                    item.CuType = null;
                }
            }
                return new ClientListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpClient> GetQueryCriterion(ClientListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<SpClient> query = this._ctx.SpClients;
            var predicate = PredicateBuilder.True<SpClient>();
            if (!String.IsNullOrEmpty(listHelper.CuName))
            {
                predicate = predicate.And(p => p.CuName.Equals(listHelper.CuName));
            }

            if (!String.IsNullOrEmpty(listHelper.CuCtry))
            {
                predicate = predicate.And(p => p.CuCtry.Equals(listHelper.CuCtry));
            }
            if (!String.IsNullOrEmpty(listHelper.CuRegncde))
            {
                predicate = predicate.And(p => p.CuRegncde.Equals(listHelper.CuRegncde));
            }
            if (!String.IsNullOrEmpty(listHelper.CuIndstry))
            {
                predicate = predicate.And(p => p.CuIndstry.Equals(listHelper.CuIndstry));
            }
            if (!String.IsNullOrEmpty(listHelper.CuType))
            {
                predicate = predicate.And(p => p.CuType.Equals(listHelper.CuType));
            }
            if (!String.IsNullOrEmpty(listHelper.CuTown))
            {
                predicate = predicate.And(p => p.CuTown.Equals(listHelper.CuTown));
            }

            if (!String.IsNullOrEmpty(listHelper.CuNo) && listHelper.CuNo != "undefined")
            {
                predicate = predicate.And(p => p.CuNo.Equals(listHelper.CuNo));
            }
            if (!String.IsNullOrEmpty(listHelper.CuState) && listHelper.CuState != "undefined")
            {
                predicate = predicate.And(p => p.CuState.Equals(listHelper.CuState));
            }
            if (listHelper.CuRecno > 0)
            {
                predicate = predicate.And(p => p.CuRecno.Equals(listHelper.CuRecno));
            }
            if (listHelper.CuObsolF == true)
            {
                predicate = predicate.And(p => p.CuObsolF.Equals(listHelper.CuObsolF));
            }
            if (listHelper.CuObsolF == false)
            {
                predicate = predicate.And(p => p.CuObsolF.Equals(listHelper.CuObsolF));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.CuName.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.CuAdd1.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.CuAdd2.StartsWith(listHelper.QuickSearch) || p.CuTown.StartsWith(listHelper.QuickSearch) || p.CuNo.StartsWith(listHelper.QuickSearch));
            }

            //if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            //{
            //    predicate = predicate.And(p => p.CuRecno.ToString().Equals(listHelper.QuickSearch));
            //}
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "CuNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public SpClient Get(string? cuNo)
        {
            SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuNo == cuNo);
            if (spClient != null)
            {
                //spClient.SpClientSystems = this._ctx.SpClientSystems.Where(x => x.CsCurecno.Equals(spClient.CuRecno)).ToList();
                /*if (spClient.SpClientSystems == null)
                {
                    spClient.SpClientSystems = new List<SpClientSystem>();
                }*/
                /*List<string> SytemList = new List<string>();
                var list = this._ctx.SpClientSystems.Where(x => x.CsCurecno.Equals(spClient.CuRecno)).ToList();
                if(list.Count > 0)
                {
                    
                    foreach (SpClientSystem system in list)
                    {
                        SytemList.Add(system.CsSystype); 
                    }
                }
                spClient.system = commaSeperated(SytemList);*/
            }
            
            return spClient;
        }

        public string commaSeperated(List<string> list)
        {
            return string.Join(", ", list);
        }
        public SpClient Create(SpClient spClient)
        {
            this._ctx.SpClients.Add(spClient);
            this._ctx.SaveChanges();
            return spClient;
        }
        public void Update(SpClient spClient)
        {
            this._ctx.SpClients.Update(spClient);
            this._ctx.SaveChanges();
        }
        public ClientListEnvelope GetDropdownList()
        {
            List<SpClient> list = this._ctx.SpClients.ToList();
            return new ClientListEnvelope(list.Count, list);
        }

        public List<SpClient> GetDetailByCtCuRecno(int cuRecno)
        {
            List<SpClient> list = this._ctx.SpClients.Where(x => x.CuNo.Equals(cuRecno)).ToList();
            return list;
        }
        public void Delete(int cuRecno)
        {
            try
            {
                var client = this._ctx.SpClients.FirstOrDefault(c => c.CuRecno == cuRecno);

                if (client != null)
                {
                    this._ctx.SpClients.Remove(client);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting Client from DB: " + e.Message, e);
            }
        }
        public SpClient GetBySuRecno(int? cuRecno)
        {
            SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == cuRecno);
            return spClient;
        }
        public ClientReleaseListEnvelope ClientListByReleaseNo(ClientReleaseListHelper listHelper)
        {
            List<SpClientRelease> list = this._ctx.SpClientReleases.Where(x=>x.CrMrrecno == listHelper.CrMrrecno).ToList();
            return new ClientReleaseListEnvelope(list.Count, list);
        }
        public ClientListEnvelope GetListEnvelopeClient(ClientListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpClient> list = query.ToList();
            /*foreach (var item in list)
            {



                item.obslute = item.CuObsolF == 0 ? false:true ;
                
            }*/
            return new ClientListEnvelope(totalRecordCount, list);
        }

        public List<SpClient> getAllClient()
        {
            List<SpClient> list = this._ctx.SpClients.ToList();
            return list;
        }
        public ClientListEnvelope FullList(ClientListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpClient> list = query.ToList();

            return new ClientListEnvelope(totalRecordCount, list);
        }

        private void SetAdvancedGridFilters(ClientListHelper listHelper)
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

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "cuNo":
                        listHelper.CuNo = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuName":
                        listHelper.CuName = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuTown":
                        listHelper.CuTown = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuRegncde":                      
                        listHelper.CuRegncde = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuCtry":
                        listHelper.CuCtry = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuType":
                        listHelper.CuType = filter.value == "null" ? null : filter.value;
                        break;
                    case "cuIndstry":
                        listHelper.CuIndstry = filter.value == "null" ? null : filter.value;
                        break;
                   
                    case "cuObsolF":
                        if (filter.value != "true")
                        {
                            listHelper.CuObsolF = false;
                        }
                        else
                        {
                            listHelper.CuObsolF = true;
                        }
                        break;


                    case "ctRecno":
                        filter.value = filter.value == "null" ? null : filter.value;
                        if (filter.value != null)
                        {
                            SpContact spContact = this._ctx.SpContacts.FirstOrDefault(x => x.CtCurecno == int.Parse(filter.value));
                            if (spContact != null)
                            {
                                listHelper.CuRecno = spContact.CtRecno;
                            }

                        }

                        break;

                    default:
                        break;
                }
            }
        }
        public SpClient GetByRecNo(int? CuRecno)
        {
            SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == CuRecno);


            return spClient;
        }

        public List<SpClientSystem> GetSystemList(int CuRecno)
        {
            List<SpClientSystem> list = this._ctx.SpClientSystems.Where(x => x.CsCurecno.Equals(CuRecno)).ToList();
            return list;
        }
        public SpClientRelease GetClientRelease(int? cuNo)
        {
            SpClientRelease spClientRelease = this._ctx.SpClientReleases.FirstOrDefault(x => x.CrCurecno == cuNo);
            if (spClientRelease != null)
            {

            }

            return spClientRelease;
        }
    }
}
