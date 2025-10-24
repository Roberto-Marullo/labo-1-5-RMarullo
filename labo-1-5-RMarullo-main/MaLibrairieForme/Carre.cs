using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaLibrairieForme
{
    public class Carre : Forme, ISommets, IComparable<Carre>
    {
        #region VARIABLES MEMBRES
        private int _longueur;

        public int Longueur
        {
            get { return _longueur; }
            set { _longueur = value; }
        }
        #endregion

        #region CONSTRUCTEURS
        public Carre(int l=1, int x=0, int y=0)
        {
            _longueur = l;
            PointAccroche.X = x;
            PointAccroche.Y = y;
        }

        public Carre(int l, Coordonnees c)
        {
            _longueur = l;
            PointAccroche = c;
        }

        #endregion
        public override string ToString()
        {
            return "Longueur : " + _longueur + " Point d'accroche : " + PointAccroche.ToString();
        }
        public override void Affiche()
        {
            Console.WriteLine(ToString());
        }
        public override bool CoordonneeEstDans(Coordonnees p)
        {
            return PointAccroche.X <= p.X && PointAccroche.X + _longueur >= p.X && PointAccroche.Y <= p.Y && PointAccroche.Y + _longueur >= p.Y; 
        }
        public int CompareTo(Carre other)
        {
            return Longueur.CompareTo(other.Longueur);
        }

        public byte Points
        {
            get { return 4; }
        }
    }
}
