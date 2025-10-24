using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaLibrairieForme

{
    public class FormeSurfaceComparer : IComparer<Forme>
    {
        public int Compare(Forme x, Forme y)
        {
            return MathUtil.MathUtil.Aire(x).CompareTo(MathUtil.MathUtil.Aire(y));
        }
    }
}
