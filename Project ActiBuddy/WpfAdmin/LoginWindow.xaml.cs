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

namespace WpfAdmin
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
            txbLogin.Text = "Rogier";
            pwbPasswoord.Password = "test1";
        }

        #endregion

        #region Events 

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = txbLogin.Text;
                string passwoord = pwbPasswoord.Password;

                // Authentificatie van de admin
                Persoon admin = Persoon.Logs(login, passwoord);

                if (admin == null)
                {
                    txbError.Text = "Ongeldige inloggegevens.";
                }
                else if (admin.IsAdmin == 1)
                {
                    // Open de mainwindow bij succesvol inloggen
                    MainWindow adminWindow = new MainWindow(admin);
                    adminWindow.Show();
                    this.Close();
                }
                else
                {
                    txbError.Text = "Dit zijn gegevens van een gebruiker!";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during login attempt: {ex.Message}");
                txbError.Text = "Er is een fout opgetreden bij het inloggen. Probeer het opnieuw.";
            }
        }

        #endregion
    }
}
