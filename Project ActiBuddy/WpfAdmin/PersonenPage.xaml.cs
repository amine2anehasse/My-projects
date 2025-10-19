using System;
using System.Collections.Generic;
using System.IO;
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
    /// Interaction logic for PersonenPage.xaml
    /// </summary>
    public partial class PersonenPage : Page
    {
        #region Fields

        private Persoon admin;

        #endregion

        #region Initializatie

        public PersonenPage(Persoon admin)
        {
            InitializeComponent();
            this.admin = admin;
            try
            {
                GetPersonen();
                SetNA();
                btnDelete.IsEnabled = false;
                btnModify.IsEnabled = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing PersonenPage: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het initialiseren van de pagina.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Methoden

        private void SetNA()
        {
            lblLogin.Content = "N/A";
            lblDatum.Content = "N/A";
            lblIsAdmin.Content = "N/A";
            imgProfielfoto.Source = null;
        }

        private void GetPersonen()
        {
            try
            {
                lsbPersonen.Items.Clear();
                List<Persoon> persons = Persoon.GetAll();
                foreach (Persoon person in persons)
                {
                    lsbPersonen.Items.Add(person);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching persons: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het ophalen van de personenlijst.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Profielfoto(Persoon persoon)
        {
            try
            {
                byte[] imageData = persoon.Profielfoto;
                if (imageData != null)
                {
                    BitmapImage bitmapImage = new BitmapImage();
                    using (MemoryStream memoryStream = new MemoryStream(imageData))
                    {
                        bitmapImage.BeginInit();
                        bitmapImage.StreamSource = memoryStream;
                        bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                        bitmapImage.EndInit();
                    }
                    imgProfielfoto.Source = bitmapImage;
                }
                else
                {
                    imgProfielfoto.Source = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing profile photo: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het verwerken van de profielfoto.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string ToStringAdmin(Persoon persoon)
        {
            try
            {
                return persoon.IsAdmin == 1 ? "ja" : "nee";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting admin status to string: {ex.Message}");
                return "Onbekend";
            }
        }

        private string ToStringDate(Persoon persoon)
        {
            try
            {
                return persoon.RegDatum.ToString("dd MMMM yyyy");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error formatting registration date: {ex.Message}");
                return "Onbekend";
            }
        }

        #endregion

        #region Events

        private void BtnModify_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Persoon gekozenPersoon = lsbPersonen.SelectedItem as Persoon;
                if (gekozenPersoon != null)
                {
                    NavigationService?.Navigate(new CreateUpdatePersoonPage(gekozenPersoon, admin));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to CreateUpdatePersoonPage: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het navigeren naar de pagina voor het bewerken van een persoon.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Persoon gekozenPersoon = lsbPersonen.SelectedItem as Persoon;
                if (gekozenPersoon != null)
                {
                    NavigationService?.Navigate(new ConfirmatiePage(gekozenPersoon, admin));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to ConfirmatiePage: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het navigeren naar de bevestigingspagina.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(new CreateUpdatePersoonPage());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to CreateUpdatePersoonPage for new entry: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het navigeren naar de pagina voor het aanmaken van een nieuwe persoon.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LsbPersonen_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                Persoon selectedPerson = lsbPersonen.SelectedItem as Persoon;
                if (selectedPerson != null)
                {
                    lblLogin.Content = selectedPerson.Login;
                    lblDatum.Content = ToStringDate(selectedPerson);
                    lblIsAdmin.Content = ToStringAdmin(selectedPerson);
                    Profielfoto(selectedPerson);
                    btnDelete.IsEnabled = true;
                    btnModify.IsEnabled = true;
                }
                else
                {
                    SetNA();
                    btnDelete.IsEnabled = false;
                    btnModify.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling person selection change: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het verwerken van de geselecteerde persoon.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion
    }
}
