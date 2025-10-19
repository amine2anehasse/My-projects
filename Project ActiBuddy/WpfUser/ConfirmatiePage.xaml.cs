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
using CLActiBuddy;

namespace WpfUser
{
    /// <summary>
    /// Interaction logic for ConfirmatiePage.xaml
    /// </summary>
    public partial class ConfirmatiePage : Page
    {
        #region Fields

        private Activiteit gekozenActiviteit;
        private Persoon gebruiker;

        #endregion

        #region Initializatie

        public ConfirmatiePage(Activiteit activiteit, Persoon gebruiker)
        {
            InitializeComponent();
            gekozenActiviteit = activiteit;
            this.gebruiker = gebruiker;
            tbxConfirmatie.Text = $"Wil je de activiteit {activiteit.Titel} verwijderen?"; 
        }

        #endregion

        #region Events

        private void BtnJa_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                gekozenActiviteit.DeleteFromDb();
                NavigationService.Navigate(new OrganiserenPage(gebruiker));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting activity: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het verwijderen van de activiteit. Probeer het opnieuw.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnNee_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating back: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het terug navigeren. Probeer het opnieuw.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion
    }
}
