using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject1.Configutrations
{
    public static class EnvironmentDetails 
    {
        //public static string Environments(string env)
        //{
        //    string url = "";
        //    return url;
        //}
        public static string EnvironmentURL(string url)
        {
            string localUrl = "";
            switch (url)
            {
                case "QA":
                    localUrl = ConfigurationManager.AppSettings["QA"];
                    break;
                case "prod":
                    localUrl = ConfigurationManager.AppSettings["Prod"];
                    break;
                default:
                    break;
            }
            return localUrl;
        }
    }
}
