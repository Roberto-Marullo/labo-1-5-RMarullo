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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit;
using OptionsLibrary;
using System.ComponentModel;

namespace Labo4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class OptionsWindow : Window
    {
        public bool CanClose = false;
        public delegate void OptionsHandler(object sender, OptionEventArgs e);
        
        public event OptionsHandler OptionsUpdated;

        public OptionsWindow()
        {
            InitializeComponent();
        }

        private void ColorPicker_SelectedColorChanged(object sender, RoutedPropertyChangedEventArgs<Color?> e)
        {
            if (cp.SelectedColor.HasValue)
            {

                Color C = cp.SelectedColor.Value;
                this.Background = new SolidColorBrush(C);
                var Red = C.R;
                var Green = C.G;
                var Blue = C.B;
                long colorVal = Convert.ToInt64(Blue * (Math.Pow(256, 0)) + Green * (Math.Pow(256, 1)) + Red * (Math.Pow(256, 2)));
            }
        }

        private void Button_Ok_Click(object sender, RoutedEventArgs e)
        {
            int taillePolice;

            try
            {
                taillePolice = int.Parse(TaillePolice.Text);
                if (OptionsUpdated != null)
                {
                    OnOptionsChange(this, new OptionEventArgs(taillePolice, cp.SelectedColor.Value));
                }
                this.Hide();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Erreur lors de la modification des options");
            }
        }

        private void Button_Appliquer_Click(object sender, RoutedEventArgs e)
        {
            int taillePolice;
            try
            {
                taillePolice = int.Parse(TaillePolice.Text);

                if(OptionsUpdated!=null)
                {
                    OnOptionsChange(this, new OptionEventArgs(taillePolice, cp.SelectedColor.Value));
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Erreur lors de la modification des options");
            }
        }

        private void Button_Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if(!CanClose)
            {
                e.Cancel = true;
            } 
            base.OnClosing(e);
            this.Hide();
        }

        public void OnOptionsChange(object sender, OptionEventArgs e)
        {
            OptionsUpdated(this, e);
        }
    }
}
