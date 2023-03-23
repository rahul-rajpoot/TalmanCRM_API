
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using EntityModel.Models;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/ping")]
    [ApiController]
    public class PingController : ControllerBase
    {
        
        //[HttpGet]
        //public IActionResult Getversion()
        //{
        //    PingModel png = new PingModel();
        //    Version v = Assembly.GetExecutingAssembly().GetName().Version;
        //    var date = new FileInfo(Assembly.GetExecutingAssembly().Location).LastWriteTime;
        //    DateTime dt = DateTime.Parse(date.ToString());

        //    png.buildtime = date.ToString();
        //    png.buildnumber = v.ToString();
        //    png.startTime = dt.ToString();
        //    var requestJson = JsonConvert.SerializeObject(png);
        //    return Content(requestJson);
        //}

        
    }
}