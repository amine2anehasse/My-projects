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
using CLActiBuddy;

namespace WpfUser
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        #region Initializatie 

        public LoginWindow()
        {
            InitializeComponent();

            txbLogin.Text = "Abdel";
            pwbPasswoord.Password = "test3";
        }

        #endregion

        #region Events 

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txbLogin.Text.Trim();
            string password = pwbPasswoord.Password;

            // Controleer of login of wachtwoord leeg is
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txbError.Text = "Vul zowel gebruikersnaam als wachtwoord in.";
                return;
            }

            try
            {
                // Probeer in te loggen met de ingevoerde gegevens
                Persoon gebruiker = await Task.Run(() => Persoon.Logs(login, password));

                if (gebruiker == null)
                {
                    // Foutmelding bij ongeldige inloggegevens
                    txbError.Text = "Ongeldige inloggegevens.";
                }
                else if (gebruiker.IsAdmin == 1)
                {
                    // Foutmelding als de gebruiker een admin is
                    txbError.Text = "Dit zijn gegevens van een admin!";
                }
                else
                {
                    // Als de gebruiker geldig is, open dan het hoofdvenster
                    MainWindow gebruikerWindow = new MainWindow(gebruiker);
                    gebruikerWindow.Show();
                    this.Close(); // Sluit het loginvenster
                }
            }
            catch (Exception ex)
            {
                txbError.Text = "Er is een fout opgetreden tijdens het inloggen. Probeer het opnieuw.";
                Console.WriteLine($"Fout bij inloggen: {ex.Message}");
            }
        }

        #endregion
    }
}