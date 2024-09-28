using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using static System.Net.Mime.MediaTypeNames;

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
        public ErrorMessageException Create(SpProject spProject)
        {
            ErrorMessageException response = new ErrorMessageException();

            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var projNo = GetProjectRepository().GetByPjNo(spProject.PjNo);
                    if (projNo == null)
                    {
                        spProject.PjCrlogin = "  ";
                        spProject.PjUplogin = "  ";

                        GetProjectRepository().Create(spProject);
                        transaction.Commit();
                    }
                    else {
                        response.errorMsg = "Project No " + spProject.PjNo + "  is Already Exists. ";
                    }
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating project it's dependents in DB: " + e.StackTrace);
                    response.errorMsg = e.Message;
                }
            }
            return response;
        }
        public void Update(SpProject spProject)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spProject.PjUpdate = DateTime.Now;
                    spProject.PjChgdate = DateTime.Now;
                    if (spProject.PjCrlogin == null)
                    {
                        spProject.PjCrlogin = "";
                    }
                    spProject.PjUplogin = "  ";
                  
                    if (spProject.createPjCrdate != null)
                    {
                        spProject.PjCrdate = (DateTime)spProject.createPjCrdate;
                    }
                    GetProjectRepository().Update(spProject);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update project it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpProject Get(int PjRecno)
        {
            SpProject spProject = GetProjectRepository().Get(PjRecno);
            return spProject;
        }
        public void Delete(int PjRecno)
        {
            GetProjectRepository().Delete(PjRecno);
        }
        public ProjectListEnvelope GetDropdownList()
        {
            return GetProjectRepository().GetDropdownList();
        }
        public void onInactiveProject(int PjRecno)
        {
            GetProjectRepository().onInactiveProject(PjRecno);
        }
        public void onActiveProject(int PjRecno)
        {
            GetProjectRepository().onActiveProject(PjRecno);
        }
        public void onDefaultProject(int PjRecno)
        {
            GetProjectRepository().onDefaultProject(PjRecno);
        }
    }
}