using Microsoft.VisualStudio.TestTools.UnitTesting;
using MaLibrairieForme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RectangleTests
{
    [TestClass()]
    public class RectangleTests
    {
        [TestMethod()]
        public void CoordonneeEstDansTest()
        {
            Rectangle rec = new Rectangle(10, 5, 0, 0);
            var co = new Coordonnees(5, 5);
            bool b = rec.CoordonneeEstDans(co);
            Assert.IsTrue(b);
        }

        [TestMethod()]
        public void CoordonneeEstDansTest1()
        {
            Rectangle rec = new Rectangle(20, 10, 0, 0);
            var co = new Coordonnees(21, 10);
            bool b = rec.CoordonneeEstDans(co);
            Assert.IsFalse(b);
        }
    }
}