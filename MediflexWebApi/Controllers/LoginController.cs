
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using BusinessTeir.BusinessObjects;
using EntityModel.Models;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/Login/")]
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

            if (string.IsNullOrEmpty(login.AuthToken))
            {
                login.AuthToken = new AuthManager().ResetAuthToken(login.Recno);
            }

            AuthDetails authDetails = new AuthDetails()
            {
                recno = login.Recno,
                loginId = login.Loginid,
                authToken = login.AuthToken,
                password = login.Password,
                name = login.Name
            };

            return new LoginResponseModel(true, "", authDetails); ;
        }
    }
}