using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaLibrairieForme
{
    public class Coordonnees
    {
        #region VARIABLES MEMBRES
        private int _x;
        private int _y;
        public int X
        {
            get {return _x;}
            set {_x = value;}
        }
        public int Y
        {
            get { return _y;}
            set { _y = value;}
        }
        #endregion

        #region CONSTRUCTEUR
        public Coordonnees(int x = 0, int y = 0)
        {
            _x = x;
            _y = y;
        }
        public override string ToString()
        {
            return "(" + _x + "," + _y + ")";
        }
    #endregion
}
}
