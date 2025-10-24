using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaLibrairieForme
{
    public class Cercle : Forme
    {
        #region VARIABLES MEMBRES
        private int _rayon;
        public int Rayon
        {
            get { return _rayon; }
            set { _rayon = value; }
        }
        #endregion

        #region CONSTRUCTEURS
        public Cercle(int r = 1, int x = 0, int y = 0)
        {
            _rayon = r;
            PointAccroche.X = x;
            PointAccroche.Y = y;
        }

        public Cercle(int r, Coordonnees c)
        {
            _rayon = r;
            PointAccroche = c;
        }
        #endregion

        public override string ToString()
        {
            return "Rayon : " + _rayon + " Point d'accroche : " + PointAccroche.ToString();
        }
        public override void Affiche()
        {
            Console.WriteLine(ToString());
        }
        public override bool CoordonneeEstDans(Coordonnees p)
        {
            return Math.Pow(p.X - PointAccroche.X, 2) + Math.Pow(p.Y - PointAccroche.Y, 2) <= Math.Pow(_rayon, 2);
        }
    }
}
