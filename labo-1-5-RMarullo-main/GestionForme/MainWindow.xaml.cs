using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using MaLibrairieForme;
using Labo4;
using OptionsLibrary;

namespace GestionForme
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IDisposable
    {
        private ObservableCollection<Forme> _collectionFormes = new ObservableCollection<Forme>();
        readonly OptionsWindow optionsWindow;
        private ObservableCollection<Carre> _collectionCarres = new ObservableCollection<Carre>();



        public ObservableCollection<Forme> CollectionFormes
        {
            get { return this._collectionFormes; }
        }
        public ObservableCollection<Carre> CollectionCarres
        {
            get { return this._collectionCarres; }
        }
        public MainWindow()
        {
            InitializeComponent();

            ListView FormesListeView = this.ListFormes;
            FormesListeView.ItemsSource = CollectionFormes;
            FormesListeView.SelectionChanged += new SelectionChangedEventHandler(selectionForme);

            ListCarres.DataContext = CollectionCarres;

            optionsWindow = new OptionsWindow();
            optionsWindow.OptionsUpdated += OnOptionsEvent;
        }

        public void selectionForme(object sender, SelectionChangedEventArgs e)
        {
            var liste = sender as ListView;
            if (!(liste?.SelectedItem is Forme SelectedForme))
                return;

            labelSelection.Content = SelectedForme;


        }


        #region AjouterCarre
        private void Add_Forme_Carre(object sender, RoutedEventArgs e)
        {
            AjouterCarre ajouterCarre = new AjouterCarre();
            ajouterCarre.Owner = this;
            ajouterCarre.ShowDialog();

            if (ajouterCarre.LongeurCarre.Text.Length > 0)//TODO check if value changed or not
            {
                CollectionFormes.Add(ajouterCarre.CurrentSquare);
                CollectionCarres.Add(ajouterCarre.CurrentSquare);
            }
        }
        #endregion

        #region AjouterRectangle
        private void Add_Forme_Rectangle(object sender, RoutedEventArgs e)
        {
            AjouterRectangle ajouterRectangle = new AjouterRectangle();
            ajouterRectangle.Owner = this;
            ajouterRectangle.ShowDialog();

            if (ajouterRectangle.LargeurRectangle.Text.Length > 0 && ajouterRectangle.LongeurRectangle.Text.Length > 0 && ajouterRectangle.PAXRectangle.Text.Length > 0 && ajouterRectangle.PAYRectangle.Text.Length > 0)
            {
                CollectionFormes.Add(ajouterRectangle.newRectangle);
            }
        }
        #endregion

        #region AjouterCercle
        private void Add_Forme_Cercle(object sender, RoutedEventArgs e)
        {
            AjouterCercle ajouterCercle = new AjouterCercle();
            ajouterCercle.Owner = this;
            ajouterCercle.ShowDialog();

            if (ajouterCercle.RayonCercle.Text.Length > 0 && ajouterCercle.PAXCercle.Text.Length > 0 && ajouterCercle.PAYCercle.Text.Length > 0)
            {
                CollectionFormes.Add(ajouterCercle.newCercle);
            }
        }
        #endregion

        #region MenuExit
        private void Menu_Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        #endregion

        #region MenuOption
        private void Menu_Options_Click(object sender, RoutedEventArgs e)
        {
            optionsWindow.Show();
        }
        public void OnOptionsEvent(object sender, OptionEventArgs e)
        {
            if (sender is OptionsWindow)
            {
                this.Background = new SolidColorBrush(e.BackgroundColor);
                this.FontSize = e.TaillePolice;
            }

        }

        public void Dispose()
        {
            optionsWindow.OptionsUpdated -= OnOptionsEvent;
        }

        protected override void OnClosed(EventArgs e)
        {
            this.optionsWindow.CanClose = true;
            this.Dispose();
            this.optionsWindow.Close();
            base.OnClosed(e);
        }
        #endregion

        #region others
        private void SupprimerCarre_Click(object sender, RoutedEventArgs e)
        {
            if (!(ListCarres.SelectedItem is Carre SelectedSquare))
                return;

            CollectionCarres.Remove(SelectedSquare);
            CollectionFormes.Remove(SelectedSquare);

        }

        private void ModifierCarre_Click(object sender, RoutedEventArgs e)
        {
            if (!(ListCarres.SelectedItem is Carre SelectedSquare))
                return;

            Carre tmp = SelectedSquare;
            AjouterCarre ajouterCarre = new AjouterCarre(SelectedSquare);
            ajouterCarre.Owner = this;
            ajouterCarre.ShowDialog();
        }
        #endregion

        private void Creer_Carre(object sender, RoutedEventArgs e)
        {
            Carre carre = new Carre();
            CollectionFormes.Add(carre);
            CollectionCarres.Add(carre);
        }
    }
}
