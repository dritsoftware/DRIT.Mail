using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DRIT.Mail.Mapi.Property;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Mapi.UnitTest.Property
{
    [TestClass]
    public class ReflectionPropertyDefinitionsTests
    {
        [TestMethod]
        public void Construct()
        {
            var propertyDefinitions = new ReflectionPropertyDefinitions();
        }
    }
}
