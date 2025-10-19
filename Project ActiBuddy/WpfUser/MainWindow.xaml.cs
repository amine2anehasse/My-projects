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

namespace WpfUser
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        #region Fields

        private readonly Persoon gebruiker;

        #endregion

        #region Initializatie

        public MainWindow(Persoon gebruiker)
        {
            InitializeComponent();

            // Controleer of de gebruiker null is om uitzonderingen te voorkomen
            if (gebruiker == null)
            {
                throw new ArgumentNullException(nameof(gebruiker), "User cannot be null.");
            }

            this.gebruiker = gebruiker;

            // Zet de titel van het venster met de naam van de gebruiker
            Title = $"WPF User - welkom {gebruiker}";

            // Laad de profielfoto van de gebruiker
            try
            {
                LoadProfilePhoto(gebruiker);
            }
            catch (Exception ex)
            {
                // Log de fout en geef eventueel een fallback-actie
                Console.WriteLine($"Fout bij het laden van de profielfoto: {ex.Message}");
                imgProfielPhoto.Source = null; // Zet profielfoto op null als er een fout optreedt
            }
        }

        #endregion

        #region Methods

        private void LoadProfilePhoto(Persoon user)
        {
            byte[] imageData = user.Profielfoto;

            if (imageData != null)
            {
                try
                {
                    // Converteer de byte array naar een BitmapImage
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
                catch (Exception ex)
                {
                    // Log de fout en stel de profielfoto in op null bij een fout
                    Console.WriteLine($"Fout bij het converteren van de profielfoto: {ex.Message}");
                    imgProfielPhoto.Source = null;
                }
            }
            else
            {
                // Als er geen afbeelding is, stel de profielfoto in op null
                imgProfielPhoto.Source = null;
            }
        }

        #endregion

        #region Events

        private void BtnActiviteitenPage_Click(object sender, RoutedEventArgs e)
        {
            // Navigeer naar de ActiviteitenPage met de gebruiker als parameter
            frmMain.Content = new ActiviteitenPage(gebruiker);
        }

        private void BtnOrganiserenPage_Click(object sender, RoutedEventArgs e)
        {
            // Navigeer naar de OrganiserenPage met de gebruiker als parameter
            frmMain.Content = new OrganiserenPage(gebruiker);
        }

        private void BtnUitloggen_Click(object sender, RoutedEventArgs e)
        {
            // Toon het loginvenster en sluit het huidige venster
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        #endregion
    }
}