using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MaLibrairieForme
{
    
    public abstract class Forme : IEstDans
    {
        #region VARIABLES MEMBRES
        protected Coordonnees _pointAccroche;

        public Coordonnees PointAccroche
        {
            get { return _pointAccroche; }
            set { _pointAccroche = value; }
        }
    #endregion

        #region CONSTRUCTEURS
    protected Forme()
        {
            PointAccroche = new Coordonnees();
        }
        #endregion

        #region METHODES
        public abstract void Affiche();
        public abstract bool CoordonneeEstDans(Coordonnees p);
        #endregion
    }
}
