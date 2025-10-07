using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject1.Configutrations
{
    public enum Environments
    {
        QA,
        Production,
        HotFix,
        Development
    }
    public  class Settings
    {
        public static string QAUrl { get { return EnvironmentDetails.EnvironmentURL("QA"); } }
        public static string ProductionUrl { get { return EnvironmentDetails.EnvironmentURL("Prod");  } }
        public static string HotFix { get { return EnvironmentDetails.EnvironmentURL("HotFix"); } }
        public static string DevUrl { get { return EnvironmentDetails.EnvironmentURL("Dev"); } }
    }
}
