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
    /// Interaction logic for AjouterRectangle.xaml
    /// </summary>
    public partial class AjouterRectangle : Window
    {
        public MaLibrairieForme.Rectangle newRectangle = new MaLibrairieForme.Rectangle();
        public AjouterRectangle()
        {
            InitializeComponent();
        }

        private void RectangleAjouter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                newRectangle.Longueur = int.Parse(LongeurRectangle.Text);
                newRectangle.Largeur = int.Parse(LargeurRectangle.Text);
                newRectangle.PointAccroche.X = int.Parse(PAXRectangle.Text);
                newRectangle.PointAccroche.Y = int.Parse(PAYRectangle.Text);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout du Rectangle");
            }
        }
    }
}
