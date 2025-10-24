using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaLibrairieForme
{
    public class Rectangle : Forme, ISommets
    {
        #region VARIABLES MEMBRES
        private int _longueur;
        private int _largeur;
        public int Longueur
        {
            get { return _longueur; }
            set { _longueur = value; }
        }
        public int Largeur
        {
            get { return _largeur; }
            set { _largeur = value; }
        }
        #endregion

        #region CONSTRUCTEURS
        public Rectangle(int lo = 1, int la = 1, int x = 0, int y = 0)
        {
            _longueur = lo;
            _largeur = la;
            PointAccroche.X = x;
            PointAccroche.Y = y;
        }

        public Rectangle(int lo, int la, Coordonnees c)
        {
            _longueur = lo;
            _largeur = la;
            PointAccroche = c;
        }

        #endregion
        public override string ToString()
        {
            return "Longueur : " + _longueur + " Largeur : "+ _largeur +" Point d'accroche : " + PointAccroche.ToString();
        }
        public override void Affiche()
        {
            Console.WriteLine(ToString());
        }
        public override bool CoordonneeEstDans(Coordonnees p)
        {
            return PointAccroche.X <= p.X && PointAccroche.X + _longueur >= p.X && PointAccroche.Y <= p.Y && PointAccroche.Y + _largeur >= p.Y;
        }

        public byte Points
        {
            get { return 4; }
        }
    }
}
