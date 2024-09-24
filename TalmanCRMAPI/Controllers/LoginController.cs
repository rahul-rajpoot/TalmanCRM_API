
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using BusinessTeir.BusinessObjects;
using EntityModel.Models;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Login/")]
    [ApiController]
    public class LoginController : RootApiController
    {

        private readonly ILogger<LoginController> _logger;

        public LoginController(ILogger<LoginController> logger)
        {
            _logger = logger;

        }

        [HttpPost]
        public LoginResponseModel Login([FromBody] LoginModel loginDetails)
        {
            Login login = new AuthManager().GetAuthToken(loginDetails.loginId, loginDetails.password);
            if (login == null) return new LoginResponseModel(false, "Invalid Username or Password.");
            if(login.Status!=1) return new LoginResponseModel(false, "User is "+ login.StatusDesc(login.Status));
            if (string.IsNullOrEmpty(login.AuthToken))
            {
                login.AuthToken = new AuthManager().ResetAuthToken(login.RecNo);
            }
            LoginRole loginRole = new AuthManager().GetLoginRole((int)login.RecNo);
            if (loginRole == null && login.UserType != "C    ")
            {
                loginRole= new AuthManager().createLoginRole(login);
            }
            AuthDetails authDetails = new AuthDetails()
            {
                recno = login.UserType != "C    " ? (int)loginRole.EntityRecNo : (int)login.RecNo,
                loginId = login.LoginId,
                authToken = login.AuthToken,
                password = login.Password,
                name = login.Name,
                role = login.UserType=="C    "?"Customer":"Staff",
                loginRecno= (int)login.RecNo,
                UserImage = login.UserImage,

            };

            return new LoginResponseModel(true, "", authDetails);
        }
        
    }
}
