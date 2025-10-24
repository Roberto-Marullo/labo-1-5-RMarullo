using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaLibrairieForme;

namespace MathUtil
{
    public static class MathUtil
    {
        public static double Aire(Forme f)
        {
            if(f is Carre car)
            {
                return Math.Pow(car.Longueur, 2);
            }
            else if (f is Rectangle rec)
            {
                return rec.Longueur * rec.Largeur;
            }
            else if (f is Cercle cerc)
            {
                return (float)(Math.PI * Math.Pow(cerc.Rayon, 2));
            }
            else { return 0; }
        }


        static bool Comparer(int Max, int Min, int Valeur)
        {
            if(Valeur > Max)
            {
                return false;
            }
            else if(Valeur < Min)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
