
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
            var role = "Customer";
            SpStaff login = new AuthManager().GetAuthToken(loginDetails.loginId, loginDetails.password);
            if (login == null) return new LoginResponseModel(false, "Invalid Username or Password.");
            if(login.Status!=1) return new LoginResponseModel(false, "User is "+ login.StatusDesc(login.Status));
            if (string.IsNullOrEmpty(login.AuthToken))
            {
                login.AuthToken = new AuthManager().ResetAuthToken(login.SfRecno);
            }

            AuthDetails authDetails = new AuthDetails()
            {
                recno = login.SfRecno,
                loginId = login.SfEmail,
                authToken = login.AuthToken,
                password = login.Password,
                name = login.SfName,
                email = login.SfEmail,
                role = role,
            };

            return new LoginResponseModel(true, "", authDetails); ;
        }
    }
}
