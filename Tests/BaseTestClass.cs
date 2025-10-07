using NUnit.Framework.Constraints;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestProject1.Configutrations;

namespace UnitTestProject1.Tests
{
    public class BaseTestClass
    {
        private Dictionary<Environments, string> PossibleEnvironmets
        {
            get
            {
                return new Dictionary<Environments, string>()
                {
                    {Environments.QA , Settings.QAUrl },
                    {Environments.Production , Settings.ProductionUrl },
                    {Environments.HotFix , Settings.HotFix },
                    {Environments.Development , Settings.DevUrl }
                };
            }
        }
        private Environments CurrentEnvironment { get; set; }
        protected string CurrentEnvironmentURL
        {
            get
            {
                string url;
                if (PossibleEnvironmets.TryGetValue(CurrentEnvironment, out url))
                    {
                    return url;
                }
                throw new InvalidOperationException(string.Format("Invalid Environment"));
            }
        }
        public BaseTestClass(Environments environment)
        {
            CurrentEnvironment = environment;
        }
        public BaseTestClass()
        {

        }
    }
}
