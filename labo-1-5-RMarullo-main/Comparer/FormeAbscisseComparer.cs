using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaLibrairieForme
{

    public class FormeAbscisseComparer : IComparer<Forme>
    {
        public int Compare(Forme x, Forme y)
        {
            Carre c1 = (Carre)x;

            Carre c2 = (Carre)y;

            return c1.PointAccroche.X.CompareTo(c2.PointAccroche.X);

        }
    }
}