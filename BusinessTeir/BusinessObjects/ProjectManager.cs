using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class ProjectManager : RootManager
    {
        public ProjectManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ProjectListEnvelope GetListEnvelope(ProjectListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ProjectListHelper();
            }
            return GetProjectRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpProject spProject)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetProjectRepository().Create(spProject);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Support Requests it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpProject spProject)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetProjectRepository().Update(spProject);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Support Requests it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpProject Get(string? pjNo)
        {
            SpProject spProject = GetProjectRepository().Get(pjNo);          
            return spProject;
        }
        public ProjectListEnvelope GetDropdownList()
        {
            return GetProjectRepository().GetDropdownList();
        }
    }
}
