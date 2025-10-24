using Microsoft.VisualStudio.TestTools.UnitTesting;
using MaLibrairieForme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaLibrairieForme.Tests
{
    [TestClass()]
    public class CarreTests
    {
        [TestMethod()]
        public void CoordonneeEstDansTest()
        {
            Carre c = new Carre(10, 0, 0);
            var co = new Coordonnees(5, 5);
            bool b = c.CoordonneeEstDans(co);
            Assert.IsTrue(b);
        }

        [TestMethod()]
        public void CoordonneeEstDansTest1()
        {
            Carre c = new Carre(10, 0, 0);
            var co = new Coordonnees(25, 25);
            bool b = c.CoordonneeEstDans(co);
            Assert.IsFalse(b);
        }
    }
}