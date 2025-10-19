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

namespace WpfAdmin
{
    /// <summary>
    /// Interaction logic for ConfirmatiePage.xaml
    /// </summary>
    public partial class ConfirmatiePage : Page
    {
        #region Fields

        private bool isJezelf;
        private bool isActiviteit = false;
        private Persoon gekozenPersoon;
        private Persoon currentAdmin;
        private Activiteit gekozenActiviteit;

        #endregion

        #region Initializatie

        // Confirmatie initializatie voor verwijdering van een persoon
        public ConfirmatiePage(Persoon persoon, Persoon admin)
        {
            InitializeComponent();
            gekozenPersoon = persoon;
            currentAdmin = admin;
            isJezelf = persoon.Id == admin.Id;

            // Differentiatie tussen het deleten van je eigen account en een ander account om bugs te vermijden in mainwindow na verwijdering
            if (isJezelf == true)
            {
                tbxConfirmatie.Text = "Wil je jouw eigen account verwijderen?";
            }
            else
            {
                tbxConfirmatie.Text = $"Wil je de account van {persoon} verwijderen?";
            }
        }

        // Confirmatie initializatie voor verwijdering een activiteit
        public ConfirmatiePage(Activiteit activiteit)
        {
            InitializeComponent();
            gekozenActiviteit = activiteit;
            isActiviteit = true;
            tbxConfirmatie.Text = $"Wil je de activiteit {activiteit.Titel} verwijderen?";
        }

        #endregion

        #region Events

        private void BtnJa_Click(object sender, RoutedEventArgs e)
        {
                if (isActiviteit == true)
                {
                    // Verwijder de gekozen activiteit en navigeer terug naar de activiteitenpagina
                    gekozenActiviteit.DeleteFromDb();
                    NavigationService.Navigate(new ActiviteitenPage());
                }
                else
                {
                    if (isJezelf == true)
                    {
                        // Verwijder het eigen account en sluit de applicatie
                        gekozenPersoon.DeleteFromDb();
                        Application.Current.Shutdown();
                    }
                    else
                    {
                        // Verwijder het gekozen account en navigeer naar de personenpagina
                        gekozenPersoon.DeleteFromDb();
                        NavigationService.Navigate(new PersonenPage(currentAdmin));
                    }
                }
        }

        private void BtnNee_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Navigeer terug naar de vorige pagina
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during BtnNee_Click operation: {ex.Message}");
            }
        }

        #endregion
    }
}
