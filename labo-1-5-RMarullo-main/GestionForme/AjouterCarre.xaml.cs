using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MaLibrairieForme;

namespace GestionForme
{
    /// <summary>
    /// Interaction logic for AjouterCarre.xaml
    /// </summary>
    public partial class AjouterCarre : Window
    {
        public Carre newCarre = new Carre();
        private Carre _currentSquare;
        public Carre CurrentSquare
        {
            get { return _currentSquare; }
            set { _currentSquare = value; }
        }
        public AjouterCarre()
        {
            InitializeComponent();
            CurrentSquare = new Carre();
            LongeurCarre.DataContext = CurrentSquare;
            PAXCarre.DataContext= CurrentSquare;
            PAYCarre.DataContext= CurrentSquare;
        }

        public AjouterCarre(Carre c)
        {
            InitializeComponent();
            CurrentSquare = c;
            LongeurCarre.DataContext = CurrentSquare;
            PAXCarre.DataContext = CurrentSquare;
            PAYCarre.DataContext = CurrentSquare;
        }

        private void CarreAjouter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CurrentSquare.Longueur = int.Parse(LongeurCarre.Text);
                CurrentSquare.PointAccroche.X = int.Parse(PAXCarre.Text);
                CurrentSquare.PointAccroche.Y = int.Parse(PAYCarre.Text);

                this.Close();
            }
            catch(Exception ex) 
            {
                MessageBox.Show("Erreur lors de l'ajout du Carre");
            }

        }
    }
}
