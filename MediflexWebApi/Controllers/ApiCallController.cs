
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
//using BusinessTeir.BusinessObjects;
using EntityModel.Models;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/Test")]
    [ApiController]
    public class ApiCallController : ControllerBase
    {
       

        [HttpPost("LoginTest")]
        public IActionResult Login(LoginModel log)
        {
            LoginModel login = new LoginModel();
            Device device = new Device();



            login.reqClass = "Admin";
            login.reqMethod = "login";
           // login.username = "0000-0000000-00";
            login.password = "TEST2";
            login.initial = true;
            login.deviceId = "757ce50d9e4ef3bd";

            device.appVersion = 10077;
            device.appBuild = DateTime.Now.ToString();
            device.pdaMaker = "Google";
            device.pdaModel = "sdk_gphone_x86_64_arm64";
            device.pdaBuild = "sdk_gphone_x86_64_arm64 - userdebug 11 RSR1.201211.001.A1 7054069 dev - keys";
            device.pdaDesign = "generic_x86_64_arm64";
            device.pdaProduct = "sdk_gphone_x86_64_arm64";
            device.pdaSerial = "unknown";
            device.pdaOS = "Android";
            device.pdaVersion = "11";
            device.pdaSDK = 30;
            login.device = device;
        //  var result=  new ApiCallManager().LoginCheck(login);

            return Content(null);
        }
        //public IActionResult GPSUpdate(GPSModel log)
        //{
        //    var result = new ApiCallManager().GPSUpdate(log);
        //    return Content("");
        ////}
        //[HttpPost("assign")]
        //public IActionResult TaskAssign(GPSModel log)
        //{
        //   // var result = new ApiCallManager().GPSUpdate(log);
        //    return Content(null);
        //}
        //[HttpPost("GetList")]
        //public IActionResult TaskUpdate(TaskReceiveModel tsreceive)
        //{
        //    tsreceive.userInfo.carrierId = 362;
        //   //new ManifestStageUpdate().UpdateManifestAcceptStage();
        //    var result = new ApiCallManager().TaskUpdate(tsreceive);
        //    return Content("", "application/json");
        //}
        
    }
}