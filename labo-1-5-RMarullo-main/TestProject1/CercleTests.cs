using Microsoft.VisualStudio.TestTools.UnitTesting;
using MaLibrairieForme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CercleTests
{
    [TestClass()]
    public class CercleTests
    {
        [TestMethod()]
        public void CoordonneeEstDansTest()
        {
            Cercle cerc = new Cercle(2, 0, 0);
            var co = new Coordonnees(5, 5);
            bool b = cerc.CoordonneeEstDans(co);
            Assert.IsFalse(b);
        }

        [TestMethod()]
        public void CoordonneeEstDansTest1()
        {
            Cercle cerc = new Cercle(100, 5, 5);
            var co = new Coordonnees(5, 5);
            bool b = cerc.CoordonneeEstDans(co);
            Assert.IsTrue(b);
        }
    }
}