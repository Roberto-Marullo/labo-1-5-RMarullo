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
    /// Interaction logic for AjouterCercle.xaml
    /// </summary>
    public partial class AjouterCercle : Window
    {
        public Cercle newCercle = new Cercle();
        public AjouterCercle()
        {
            InitializeComponent();
        }
        private void CercleAjouter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                newCercle.Rayon = int.Parse(RayonCercle.Text);
                newCercle.PointAccroche.X = int.Parse(PAXCercle.Text);
                newCercle.PointAccroche.Y = int.Parse(PAYCercle.Text);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout du Cercle");
            }
        }
    }
}
