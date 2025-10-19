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
using GMap.NET;
using GMap.NET.WindowsPresentation;

namespace WpfUser
{
    /// <summary>
    /// Interaction logic for ActiviteitenPage.xaml
    /// </summary>
    public partial class ActiviteitenPage : Page
    {
        #region Fields

        private Activiteit gekozenactiviteit;
        private List<Activiteit> _activiteiten;
        private Persoon _gebruiker;

        #endregion

        #region Initializatie

        public ActiviteitenPage(Persoon gebruiker)
        {
            InitializeComponent();
            _gebruiker = gebruiker;
            VulcmbLeeftijdscategorie();
            LoadActiviteiten();
            _activiteiten = Activiteit.GetAll();
            txbDatum.Text = "N/A";
            txbOrganisator.Text = "N/A";
            txbMaxPersonen.Text = "N/A";
            txbBeschrijving.Text = "...";
        }

        #endregion

        #region Methoden

        public bool CanInschrijven(Activiteit activiteit)
        {
            int currentParticipants = Deelname.TelDeelnemers(activiteit.Id);
            return currentParticipants < activiteit.MaxPersonen;
        }

        private void LoadActiviteiten()
        {
            _activiteiten = Activiteit.GetAll();
            PopulateMapWithMarkers(_activiteiten);
        }

        private void PopulateMapWithMarkers(List<Activiteit> activiteiten)
        {
            mapView.Markers.Clear();

            if (activiteiten == null)
            {
                return;
            }

            foreach (Activiteit activiteit in activiteiten)
            {
                AddMarkerToMap(activiteit);
            }
        }

        private void AddMarkerToMap(Activiteit activiteit)
        {
            GMapMarker marker = new GMapMarker(new PointLatLng(Convert.ToDouble(activiteit.Latitude), Convert.ToDouble(activiteit.Longitude)))
            {
                Shape = new Image
                {
                    Source = ByteArrayToImageSource(activiteit.Icoon),
                    Width = 32,
                    Height = 32,
                    ToolTip = activiteit.Titel
                },
            };
            marker.Shape.MouseDown += (sender, args) => ShowActiviteitDetails(activiteit);
            mapView.Markers.Add(marker);
        }

        private void ShowActiviteitDetails(Activiteit activiteit)
        {
            gekozenactiviteit = activiteit;
            int currentUserId = _gebruiker.Id;
            int selectedActiviteitId = gekozenactiviteit.Id;
            bool isSubscribed = Deelname.GetAll().Any(d => d.PersoonId == currentUserId && d.ActiviteitId == selectedActiviteitId);
            tbxTitel.Text = activiteit.Titel;
            txbDatum.Text = activiteit.DatumTijd.ToString("dd MMMM yyyy");
            txbOrganisator.Text = activiteit.GetOrganisateurNaam(activiteit.OrganisatorId);
            txbMaxPersonen.Text = activiteit.MaxPersonen.ToString();
            txbBeschrijving.Text = activiteit.Beschrijving;
            txbDeelnemers.Text = $"nog {activiteit.MaxPersonen - Deelname.TelDeelnemers(activiteit.Id)} van {activiteit.MaxPersonen} plaatsen over";
            btnInschrijven.IsEnabled = CanInschrijven(activiteit);

            if (isSubscribed)
            {
                Deelname existingDeelname = Deelname.GetAll().FirstOrDefault(d => d.PersoonId == currentUserId && d.ActiviteitId == selectedActiviteitId);
                if (existingDeelname != null)
                {
                    btnInschrijven.Content = "Uitschrijven";
                    btnInschrijven.IsEnabled = true;
                }
            }
            else
            {
                btnInschrijven.Content = "Inschrijven";
            }
        }

        private BitmapImage ByteArrayToImageSource(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0)
                return null;

            using (var ms = new MemoryStream(imageData))
            {
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = ms;
                image.EndInit();
                return image;
            }
        }

        private void VulcmbLeeftijdscategorie()
        {
            cmbLeeftijdscategorie.Items.Clear();

            cmbLeeftijdscategorie.Items.Add("Alle leeftijdsgroepen");

            List<int> leeftijdsgroepen = Activiteit.Telleeftijdsgroepen();

            foreach (int leeftijdsgroep in leeftijdsgroepen)
            {
                cmbLeeftijdscategorie.Items.Add(leeftijdsgroep);
            }

            cmbLeeftijdscategorie.SelectedIndex = 0;
        }

        private void FilterEnToonActiviteiten()
        {
            List<Activiteit> gefilterdeActiviteiten = _activiteiten;
            gefilterdeActiviteiten = FilterOpSoort(gefilterdeActiviteiten);
            gefilterdeActiviteiten = FilterOpZoekterm(gefilterdeActiviteiten);
            gefilterdeActiviteiten = FilterOpLeeftijdsGroep(gefilterdeActiviteiten);
            PopulateMapWithMarkers(gefilterdeActiviteiten);
        }

        // Zelfde principe als in wpfadmin, sneuvel de list tot dat alle filters toegepast zijn
        private List<Activiteit> FilterOpSoort(List<Activiteit> activiteiten)
        {
            List<Activiteit.ActiviteitSoort> selectedSoorten = new List<Activiteit.ActiviteitSoort>();

            if (cbxHobby.IsChecked == true)
            {
                selectedSoorten.Add(Activiteit.ActiviteitSoort.Hobby);
            }
            if (cbxCultuur.IsChecked == true)
            {
                selectedSoorten.Add(Activiteit.ActiviteitSoort.Cultuur);
            }
            if (cbxSport.IsChecked == true)
            {
                selectedSoorten.Add(Activiteit.ActiviteitSoort.Sport);
            }

            if (selectedSoorten.Any())
            {
                activiteiten = activiteiten.Where(a => selectedSoorten.Contains(a.Soort)).ToList();
            }

            return activiteiten;
        }

        // Gevonden met chatGPT
        private List<Activiteit> FilterOpZoekterm(List<Activiteit> activiteiten)
        {
            string zoekterm = txbZoekbalk.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(zoekterm))
            {
                activiteiten = activiteiten.Where(a =>
                    a.Titel.ToLower().Contains(zoekterm) ||
                    a.Beschrijving.ToLower().Contains(zoekterm)).ToList();
            }
            return activiteiten;
        }

        private List<Activiteit> FilterOpLeeftijdsGroep(List<Activiteit> activiteiten)
        {
            string selectedLeeftijdsgroep = cmbLeeftijdscategorie.SelectedItem.ToString();

            if (selectedLeeftijdsgroep == "Alle leeftijdsgroepen")
            {
                return activiteiten;
            }
            int leeftijdsgroep = Convert.ToInt32(selectedLeeftijdsgroep);
            return activiteiten.Where(a => a.Leeftijdsgroep == leeftijdsgroep).ToList();
        }

        // Gebaseerd op https://stackoverflow.com/questions/42973526/how-to-integrate-gmap-net-in-wpf-how-to-work-with-gmap-net-winforms-controls-in
        private void MapView_Loaded(object sender, RoutedEventArgs e)
        {
            GMaps.Instance.Mode = AccessMode.ServerAndCache;

            mapView.MapProvider = GMap.NET.MapProviders.OpenStreetMapProvider.Instance;
            
            mapView.Position = new GMap.NET.PointLatLng(50.5010789, 4.4764595);
            mapView.MouseWheelZoomType = MouseWheelZoomType.MousePositionAndCenter;
            mapView.CanDragMap = true;
            mapView.DragButton = MouseButton.Left;
        }

        #endregion

        #region Events

        private void TxbZoekbak_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                FilterEnToonActiviteiten();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
            }
        }

        private void CbxSport_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                FilterEnToonActiviteiten();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
            }
        }

        private void CbxCultuur_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                FilterEnToonActiviteiten();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
            }
        }

        private void CbxHobby_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                FilterEnToonActiviteiten();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
            }
        }
        private void CbxSport_UnChecked(object sender, RoutedEventArgs e)
        {
            try
            {
                FilterEnToonActiviteiten();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
            }
        }

        private void CbxCultuur_UnChecked(object sender, RoutedEventArgs e)
        {
            try
            {
                FilterEnToonActiviteiten();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
            }
        }

        private void CbxHobby_UnChecked(object sender, RoutedEventArgs e)
        {
            try
            {
                FilterEnToonActiviteiten();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
            }
        }

        private void CmbLeeftijdscategorie_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                FilterEnToonActiviteiten();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het veranderen van de selectie: {ex.Message}");
            }
        }

        private void BtnInschrijven_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int currentUserId = _gebruiker.Id;
                int selectedActiviteitId = gekozenactiviteit.Id;

                bool isSubscribed = Deelname.GetAll().Any(d => d.PersoonId == currentUserId && d.ActiviteitId == selectedActiviteitId);

                Activiteit selectedActiviteit = Activiteit.GetById(selectedActiviteitId);

                int currentParticipants = Deelname.TelDeelnemers(selectedActiviteitId);

                if (isSubscribed)
                {
                    Deelname existingDeelname = Deelname.GetAll().FirstOrDefault(d => d.PersoonId == currentUserId && d.ActiviteitId == selectedActiviteitId);
                    if (existingDeelname != null)
                    {
                        existingDeelname.DeleteFromDb();
                        txbDeelnemers.Text = $"nog {gekozenactiviteit.MaxPersonen - Deelname.TelDeelnemers(gekozenactiviteit.Id)} van {gekozenactiviteit.MaxPersonen} plaatsen over";
                        btnInschrijven.Content = "Inschrijven";
                    }
                }
                else
                {
                    if (currentParticipants >= selectedActiviteit.MaxPersonen)
                    {
                        btnInschrijven.IsEnabled = false;
                    }
                    else
                    {
                        Deelname newDeelname = new Deelname
                        {
                            PersoonId = currentUserId,
                            ActiviteitId = selectedActiviteitId
                        };

                        newDeelname.InsertInDb();
                        txbDeelnemers.Text = $"nog {gekozenactiviteit.MaxPersonen - Deelname.TelDeelnemers(gekozenactiviteit.Id)} van {gekozenactiviteit.MaxPersonen} plaatsen over";
                        btnInschrijven.Content = "Uitschrijven";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
            }
        }

        #endregion
    }
}
