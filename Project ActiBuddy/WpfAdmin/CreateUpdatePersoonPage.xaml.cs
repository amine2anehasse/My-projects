using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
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
    /// Interaction logic for CreateUpdatePersoonPage.xaml
    /// </summary>
    public partial class CreateUpdatePersoonPage : Page
    {
        #region Fields

        // Bool om te weten ofdat er een persoon gemodifieerd of aangemaakt moet zijn
        private bool isCreate;
        private Persoon gekozenPersoon;
        private Persoon currentAdmin;

        #endregion

        #region Initializatie

        public CreateUpdatePersoonPage()
        {
            InitializeComponent();

            isCreate = true;
        }

        public CreateUpdatePersoonPage(Persoon persoon, Persoon admin)
        {
            InitializeComponent();
            isCreate = false;
            gekozenPersoon = persoon;
            currentAdmin = admin;
            txtVoorNaam.Text = persoon.Voornaam;
            txtAchterNaam.Text = persoon.Achternaam;
            txtLogin.Text = persoon.Login;
            if (persoon.IsAdmin == 1)
            {
                cbxIsAdmin.IsChecked = true;
            }
            ProfielFoto(persoon);
        }

        #endregion

        #region Methoden

        public static string HashPaswoord(string password)
        {
            try
            {
                using (SHA256 sha256Hash = SHA256.Create())
                {
                    byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                    StringBuilder builder = new StringBuilder();
                    for (int i = 0; i < bytes.Length; i++)
                    {
                        builder.Append(bytes[i].ToString("x2"));
                    }
                    return builder.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in HashPaswoord method: {ex.Message}");
                throw;
            }
        }

        private void ProfielFoto(Persoon persoon)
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
                    imgProfielFoto.Source = bitmapImage;
                }
                else
                {
                    imgProfielFoto.Source = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ProfielFoto method: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het laden van de profielfoto.");
            }
        }

        private byte[] GetNoProfilePhoto()
        {
            try
            {
                string defaultImagePath = "C:\\Odisee\\OOAD project Noa Golger\\SlnActiBuddy\\WpfAdmin\\img\\noprofile.png";

                BitmapImage bitmapImage = new BitmapImage(new Uri(defaultImagePath, UriKind.Relative));
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.CreateOptions = BitmapCreateOptions.IgnoreImageCache;

                using (MemoryStream ms = new MemoryStream())
                {
                    BitmapEncoder encoder = new JpegBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(bitmapImage));
                    encoder.Save(ms);
                    return ms.ToArray();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetNoProfilePhoto method: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het ophalen van de standaard profielfoto.");
                return null;
            }
        }

        private byte[] GetImageBytesFromBitmap(BitmapSource bitmapSource)
        {
            try
            {
                if (bitmapSource == null)
                {
                    return null;
                }

                BitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmapSource));

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    encoder.Save(memoryStream);
                    return memoryStream.ToArray();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetImageBytesFromBitmap method: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het converteren van de afbeelding naar bytes.");
                return null;
            }
        }

        byte IsAdmin()
        {
            return cbxIsAdmin.IsChecked == true ? (byte)1 : (byte)0;
        }

        bool FormChecking()
        {
            return !string.IsNullOrEmpty(txtVoorNaam.Text) && !string.IsNullOrEmpty(txtAchterNaam.Text) && !string.IsNullOrEmpty(txtLogin.Text);
        }

        private void ModifyPerson(Persoon persoon)
        {
            try
            {
                if (FormChecking())
                {
                    persoon.Voornaam = txtVoorNaam.Text;
                    persoon.Achternaam = txtAchterNaam.Text;
                    persoon.Login = txtLogin.Text;
                    if (!string.IsNullOrEmpty(pwdPaswoord.Password))
                    {
                        persoon.Paswoord = HashPaswoord(pwdPaswoord.Password);
                    }
                    persoon.IsAdmin = IsAdmin();

                    BitmapSource bitmapSource = imgProfielFoto.Source as BitmapSource;
                    persoon.Profielfoto = GetImageBytesFromBitmap(bitmapSource);
                    persoon.UpdateInDb();
                    NavigationService?.Navigate(new PersonenPage(currentAdmin));
                }
                else
                {
                    tbxVoorNaamError.Text = string.IsNullOrEmpty(txtVoorNaam.Text) ? "Vul je voornaam in." : "";
                    tbxAchterNaamError.Text = string.IsNullOrEmpty(txtAchterNaam.Text) ? "Vul je achternaam in." : "";
                    tbxLoginError.Text = string.IsNullOrEmpty(txtLogin.Text) ? "Vul een login in." : "";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ModifyPerson method: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het wijzigen van de persoon.");
            }
        }

        private void CreatePerson()
        {
            try
            {
                if (FormChecking())
                {
                    Persoon persoon = new Persoon
                    {
                        Voornaam = txtVoorNaam.Text,
                        Achternaam = txtAchterNaam.Text,
                        Login = txtLogin.Text,
                        Paswoord = HashPaswoord(pwdPaswoord.Password),
                        RegDatum = DateTime.Now,
                        IsAdmin = IsAdmin(),
                        Profielfoto = GetImageBytesFromBitmap(imgProfielFoto.Source as BitmapSource) ?? GetNoProfilePhoto()
                    };
                    persoon.InsertInDb();
                    NavigationService?.Navigate(new PersonenPage(gekozenPersoon));
                }
                else
                {
                    tbxVoorNaamError.Text = string.IsNullOrEmpty(txtVoorNaam.Text) ? "Vul je voornaam in." : "";
                    tbxAchterNaamError.Text = string.IsNullOrEmpty(txtAchterNaam.Text) ? "Vul je achternaam in." : "";
                    tbxLoginError.Text = string.IsNullOrEmpty(txtLogin.Text) ? "Vul een login in." : "";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreatePerson method: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het aanmaken van de persoon.");
            }
        }

        #endregion

        #region Events

        private void BtnKiesFoto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new Microsoft.Win32.OpenFileDialog
                {
                    Filter = "Afbeeldingsbestand | (*.jpg, *.jpeg, *.png, *.gif);*.jpg;*.jpeg;*.png;*.gif",
                    Title = "Kies een afbeelding."
                };

                bool? result = dialog.ShowDialog();
                if (result.HasValue && result.Value)
                {
                    byte[] imageData = File.ReadAllBytes(dialog.FileName);

                    BitmapImage bitmapImage = new BitmapImage();
                    using (MemoryStream stream = new MemoryStream(imageData))
                    {
                        bitmapImage.BeginInit();
                        bitmapImage.StreamSource = stream;
                        bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                        bitmapImage.EndInit();
                    }

                    imgProfielFoto.Source = bitmapImage;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in BtnKiesFoto_Click method: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het kiezen van de afbeelding.");
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (isCreate)
                {
                    CreatePerson();
                }
                else
                {
                    ModifyPerson(gekozenPersoon);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in BtnSave_Click method: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het opslaan van de persoon.");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in BtnCancel_Click method: {ex.Message}");
                MessageBox.Show("Er is een fout opgetreden bij het annuleren.");
            }
        }

        #endregion
    }
}
