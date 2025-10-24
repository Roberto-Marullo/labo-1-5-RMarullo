using MaLibrairieForme;

namespace Labo1
{
    class Program
    {
        static void Main(string[] args)
        {
            #region TEST 1
            Console.WriteLine(" ************************************************** ");
            Console.WriteLine(" ********************  TEST 1  ******************** ");
            Console.WriteLine(" ************************************************** ");

            Coordonnees c = new Coordonnees(5, 6);
            Coordonnees c2 = new Coordonnees(100, 200);

            Carre car = new Carre(2, 3, 10);
            Carre car2 = new Carre(10, c);
            Carre car3 = new Carre(15, 15, 30);
            Carre car4 = new Carre(9, 100, 50);
            Carre car5 = new Carre(6, 27, 40);

            Cercle cerc = new Cercle(10, 154, 50);
            Cercle cerc2 = new Cercle(15, c2);

            Rectangle r = new Rectangle(14, 5, 64, 10);
            Rectangle r2 = new Rectangle(20, 12, c);

            Console.WriteLine(c.ToString());
            Console.WriteLine(c2.ToString());
            Console.WriteLine(car.ToString());
            Console.WriteLine(car2.ToString());
            Console.WriteLine(car3.ToString());
            Console.WriteLine(car4.ToString());
            Console.WriteLine(car5.ToString());
            Console.WriteLine(cerc.ToString());
            Console.WriteLine(cerc2.ToString());
            Console.WriteLine(r.ToString());
            Console.WriteLine(r2.ToString());

            Console.ReadKey();
            #endregion

            #region TEST 2
            Console.WriteLine("************************************************** ");
            Console.WriteLine(" ********************  TEST 2  ******************** ");
            Console.WriteLine(" ************************************************** ");

            List<Forme> listeForme = new List<Forme>();

            listeForme.Add(car);
            listeForme.Add(car2);
            listeForme.Add(cerc);
            listeForme.Add(cerc2);
            listeForme.Add(r);
            listeForme.Add(r2);

            foreach (Forme F in listeForme)
            {
                Console.WriteLine(F.ToString());
            }

            Console.ReadKey();
            #endregion

            #region TEST 3
            Console.WriteLine("************************************************** ");
            Console.WriteLine(" ********************  TEST 3  ******************** ");
            Console.WriteLine(" ************************************************** ");
            
            foreach(Forme F in listeForme)
            {
                Console.WriteLine(F.ToString());
            }

            Console.ReadKey();
            #endregion

            #region TEST 4
            Console.WriteLine("************************************************** ");
            Console.WriteLine(" ********************  TEST 4  ******************** ");
            Console.WriteLine(" ************************************************** ");
            
            foreach(Forme F in listeForme)
            {
                if(F is ISommets)
                {
                    F.Affiche();
                }
            }
            Console.ReadKey();
            #endregion

            #region TEST 5
            Console.WriteLine("************************************************** ");
            Console.WriteLine(" ********************  TEST 5  ******************** ");
            Console.WriteLine(" ************************************************** ");

            foreach (Forme F in listeForme)
            {
                if (!(F is ISommets))
                {
                    F.Affiche();
                }
            }
            Console.ReadKey();
            #endregion

            #region TEST 6
            Console.WriteLine("************************************************** ");
            Console.WriteLine(" ********************  TEST 6  ******************** ");
            Console.WriteLine(" ************************************************** ");
            
            List<Carre> listeCarre = new List<Carre>();

            listeCarre.Add(car);
            listeCarre.Add(car2);
            listeCarre.Add(car3);
            listeCarre.Add(car4);
            listeCarre.Add(car5);

            Console.WriteLine("Affichage de la liste de carre :\n");

            foreach (Carre C in listeCarre)
            {
                C.Affiche();
            }

            listeCarre.Sort();

            Console.WriteLine("Affichage de la liste de carre triee : \n");

            foreach (Carre C in listeCarre)
            {
                C.Affiche();
            }
            Console.ReadKey();
            #endregion

            #region TEST 7
            Console.WriteLine("************************************************** ");
            Console.WriteLine(" ********************  TEST 7  ******************** ");
            Console.WriteLine(" ************************************************** ");

            Console.WriteLine("Affichage de la liste de carre :");
            foreach (Carre C in listeCarre)
            {
                C.Affiche();
            }

            listeCarre.Sort(new FormeAbscisseComparer());

            Carre reference = new Carre(2, 10, 10);

            Carre res = listeCarre.Find(
                delegate (Carre car)
                {
                    if (car != null)
                    {
                        return car.Longueur == reference.Longueur;
                    }
                    return false;
                }
            );

            Console.WriteLine("Resultat : \n");
            if (res != null)
            {
                res.Affiche();
            }

            Console.WriteLine("\n\t Appuyez sur une touche pour passer a l'etape 8\n");
            Console.ReadKey();
            #endregion

            #region TEST 8
            Console.WriteLine("************************************************** ");
            Console.WriteLine(" ********************  TEST 8  ******************** ");
            Console.WriteLine(" ************************************************** ");

            Console.WriteLine("Affichage de la liste de carre :");
            foreach (Carre C in listeCarre)
            {
                C.Affiche();
            }

            List<Carre> listeCarreTmp = new List<Carre>();
            Carre carreRef = new Carre(15, 20, 10);

            Console.WriteLine("Affichage du carre de reference :");
            carreRef.Affiche();

            listeCarreTmp = listeCarre.FindAll(
                delegate (Carre carre)
                {
                    if (carre != null)
                    {
                        return carre.Longueur == carreRef.Longueur;
                    }
                    return false;
                }
             );

            Console.WriteLine("Affichage des carres egales a celle de reference :");
            foreach (Carre Carrees in listeCarreTmp)
            {
                Carrees.Affiche();
            }

            Console.WriteLine("\n\t Appuyez sur une touche pour passer a l'etape 9\n");
            Console.ReadKey();
            #endregion

            #region TEST 9
            Console.WriteLine("************************************************** ");
            Console.WriteLine(" ********************  TEST 9  ******************** ");
            Console.WriteLine(" ************************************************** ");

            Console.WriteLine("Affichage de la liste de carre :");
            foreach (Carre C in listeCarre)
            {
                C.Affiche();
            }

            Rectangle r3 = new Rectangle(3, 5, 6, 15);
            List<Forme> listeforme2 = new List<Forme>() { car, cerc, r2, car4, r3, car5, cerc2 };

            Coordonnees cible = new Coordonnees(6, 15);

            List<Forme> list3 = listeforme2.FindAll
            (
                delegate (Forme f)
                {
                    return f.CoordonneeEstDans(cible);
                }
            );
            Console.WriteLine("\n\t Appuyez sur une touche pour passer a l'etape 10\n");
            Console.ReadKey();
            #endregion

            #region TEST 10


            Console.WriteLine("************************************************** ");
            Console.WriteLine(" ********************  TEST 10  ******************** ");
            Console.WriteLine(" ************************************************** ");

            Console.WriteLine("Tri surface avant: \n");
            foreach (Forme f in listeforme2)
            {
                Console.WriteLine(f);
            }
            Console.WriteLine("\n");

            listeforme2.Sort(new FormeSurfaceComparer());

            Console.WriteLine("Tri surface après: \n");
            foreach (Forme f in listeforme2)
            {
                Console.WriteLine(f);
            }
            #endregion
        }
    }
}
