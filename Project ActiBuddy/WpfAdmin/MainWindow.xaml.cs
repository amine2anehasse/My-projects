using System;
using System.Configuration;
using System.IO;
using System.Text;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        #region Fields

        private Persoon admin;

        #endregion

        #region Initializatie

        public MainWindow(Persoon admin)
        {
            InitializeComponent();
            Title = "WPF Admin - welkom " + admin.ToString();
            this.admin = admin;
            try
            {
                ProfielFoto(admin);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading profile photo: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het laden van de profielfoto.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Methoden

        private void ProfielFoto(Persoon admin)
        {
            try
            {
                byte[] imageData = admin.Profielfoto;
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
                    imgProfielPhoto.Source = bitmapImage;
                }
                else
                {
                    imgProfielPhoto.Source = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing profile photo: {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Events

        private void BtnPersonenPage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                frmMain.Content = new PersonenPage(admin);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to PersonenPage: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het navigeren naar de personenpagina.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnActiviteitenPage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                frmMain.Content = new ActiviteitenPage();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to ActiviteitenPage: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het navigeren naar de activiteitenpagina.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnUitloggen_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during logout: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden tijdens het uitloggen.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion
    }
}