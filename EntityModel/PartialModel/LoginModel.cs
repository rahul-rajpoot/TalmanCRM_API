using System;
using System.Collections.Generic;
using System.Text;

namespace EntityModel.Models
{
    public class LoginModel
    {
        public string reqClass { get; set; }
        public string reqMethod { get; set; }
        public string loginId { get; set; }
        public int recno { get; set; }
        public string password { get; set; }
        public string name { get; set; }
        public string deviceId { get; set; }
        public bool initial { get; set; } //replace with user id from screen
        public Device device { get; set; }
        // public string "loc":GPS object, //see GPS update message
    }
    public class Device
    {
        public int appVersion { get; set; } //v6mobile app version 
        public string appBuild { get; set; }  //app build date time yyyy-MM-dd hh:mm
        public string pdaVersion { get; set; }// android version number of ios version number
        public string pdaModel { get; set; } // device market model number
        public string pdaDesign { get; set; } // device internal design number
        public int pdaSDK { get; set; } // android sdk level or ios sdk version
        public string pdaProduct { get; set; } // device internal product number
        public string pdaMaker { get; set; } // device manufacture 
        public string pdaSerial { get; set; } // device serial no 
        public string pdaBuild { get; set; } // device internal serial no
        public string pdaOS { get; set; } // android or ios
    }
}



