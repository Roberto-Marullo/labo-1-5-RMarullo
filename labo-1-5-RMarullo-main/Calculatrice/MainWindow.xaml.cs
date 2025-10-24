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
using Labo4;
using OptionsLibrary;

namespace Calculatrice
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IDisposable
    {
        OptionsWindow optionsWindow;
        public MainWindow()
        {
            InitializeComponent();

            optionsWindow = new OptionsWindow();
            optionsWindow.OptionsUpdated += OnOptionsEvent;
        }

        private void Menu_Option_Click(object sender, RoutedEventArgs e)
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

    }
}
