using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SpClientReleaseManager : RootManager
    {
        public SpClientReleaseManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ClientReleaseListEnvelope GetListEnvelope(ClientReleaseListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientReleaseListHelper();
            }
            return GetClientReleaseRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpClientRelease spClientRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    //SpMajorRelease spMajorRelease = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno.Equals(spClientRelease.CrMrrecno));
                    //if (spMajorRelease != null)
                    //{
                    //    spClientRelease.CrGendesc = spMajorRelease.MrGendesc;
                    //}
                    spClientRelease.CrCrdate = DateTime.Now;
                    spClientRelease.CrChgdate = DateTime.Now;
                    spClientRelease.CrUpdate = DateTime.Now;
                    if (spClientRelease.createcrEtdate != null)
                    {
                        spClientRelease.CrEtdate = (DateTime)spClientRelease.createcrEtdate;
                    }
                    if (spClientRelease.createcrEldate != null)
                    {
                        spClientRelease.CrEldate = (DateTime)spClientRelease.createcrEldate;
                    }
                    if (spClientRelease.createcrAtdate != null)
                    {
                        spClientRelease.CrAtdate = (DateTime)spClientRelease.createcrAtdate;
                    }
                    if (spClientRelease.createcrAldate != null)
                    {
                        spClientRelease.CrAldate = (DateTime)spClientRelease.createcrAldate;
                    }
                    GetClientReleaseRepository().Create(spClientRelease);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Client Release it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpClientRelease spClientRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    //SpMajorRelease spMajorRelease = this._ctx.SpMajorReleases.FirstOrDefault(x => x.MrRecno.Equals(spClientRelease.CrMrrecno));
                    //if (spMajorRelease != null)
                    //{
                    //    spClientRelease.CrGendesc = spMajorRelease.MrGendesc;
                    //}
                    spClientRelease.CrCrdate = DateTime.Now;
                    spClientRelease.CrChgdate = DateTime.Now;
                    spClientRelease.CrUpdate = DateTime.Now;
                    if (spClientRelease.createcrEtdate != null)
                    {
                        spClientRelease.CrEtdate = (DateTime)spClientRelease.createcrEtdate;
                    }
                    if (spClientRelease.createcrEldate != null)
                    {
                        spClientRelease.CrEldate = (DateTime)spClientRelease.createcrEldate;
                    }
                    if (spClientRelease.createcrAtdate != null)
                    {
                        spClientRelease.CrAtdate = (DateTime)spClientRelease.createcrAtdate;
                    }
                    if (spClientRelease.createcrAldate != null)
                    {
                        spClientRelease.CrAldate = (DateTime)spClientRelease.createcrAldate;
                    }
                    if (spClientRelease.createcrCrdate != null)
                    {
                        spClientRelease.CrCrdate = (DateTime)spClientRelease.createcrCrdate;
                    }
                    GetClientReleaseRepository().Update(spClientRelease);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Client Release it's dependents in DB: " + e.StackTrace);
                }
            }
        }
       
        public SpClientRelease Get(int crRecno)
        {
            SpClientRelease spClientRelease = GetClientReleaseRepository().Get(crRecno);          
            return spClientRelease;
        }
        /* public List<SpContact> GetDetailByCtCuRecno(int ctCurecno)
         {
             return GetContactRepository().GetDetailByCtCuRecno(ctCurecno);
         }

         public List<SpContact> GetDropdownList()
         {
             return GetContactRepository().GetDropdownList();
         }
         public void Delete(int ctRecno)
         {
             GetContactRepository().Delete(ctRecno);
         }*/
        public void Delete(int crRecno)
        {
            GetClientReleaseRepository().Delete(crRecno);
        }        
        public void updateSchedule(SpClientRelease spClientRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {                   
                                    
                    GetClientReleaseRepository().Update(spClientRelease);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Client Release it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void markSent(SpClientRelease spClientRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {

                    GetClientReleaseRepository().Update(spClientRelease);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Mark Sent in Client Release it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void markApplied(SpClientRelease spClientRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpClientRelease updateMarkApplied = GetClientRepository().GetClientRelease(spClientRelease.CrCurecno);
                    updateMarkApplied.CrAldate = spClientRelease.CrAldate;
                    updateMarkApplied.LiveBy = spClientRelease.LiveBy;
                    updateMarkApplied.IsApplied = spClientRelease.IsApplied = true;
                    GetClientReleaseRepository().Update(spClientRelease);
                    transaction.Commit();                    
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Mark Applied in Client Release it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void saveClientReleases(SpClientRelease spClientRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    foreach (var clent in spClientRelease.clientList)
                    {
                        if (clent.ChackboxReadonly!=true && clent.Selected==true)
                        {
                            SpClientRelease clientRelease=new SpClientRelease();
                            if (spClientRelease.createcrEldate != null)
                            {
                                clientRelease.CrEldate = spClientRelease.createcrEldate;
                            }
                            else
                            {
                                clientRelease.CrEldate = Convert.ToDateTime("1753-1-1 12:00:00.000");
                            }
                            clientRelease.CrRecno = 0;
                            clientRelease.CrMrrecno = spClientRelease.CrMrrecno;
                            clientRelease.CrCurecno = clent.CuRecno;
                            clientRelease.CrCrdate = DateTime.Now;
                            clientRelease.CrChgdate = DateTime.Now;
                            clientRelease.CrUpdate = DateTime.Now;
                            clientRelease.CrEtdate = (DateTime)spClientRelease.createcrEtdate;
                            clientRelease.CrAtdate = Convert.ToDateTime("1753-1-1 12:00:00.000");
                            clientRelease.CrAldate = Convert.ToDateTime("1753-1-1 12:00:00.000");
                            GetClientReleaseRepository().Create(clientRelease);
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Client Release it's dependents in DB: " + e.StackTrace);
                }
            }
        }
    }
}
