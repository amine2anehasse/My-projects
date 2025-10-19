using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using CLActiBuddy;
using GMap.NET.WindowsPresentation;

namespace WpfAdmin
{
    /// <summary>
    /// Interaction logic for ReadActiviteitPage.xaml
    /// </summary>
    public partial class ReadActiviteitPage : Page
    {
        #region Fields

        private Activiteit activiteit;
        GMapMarker currentMarker;

        #endregion

        #region Initializatie

        public ReadActiviteitPage(Activiteit activiteit)
        {
            InitializeComponent();
            ActiviteitIcoon(activiteit);
            this.activiteit = activiteit;
            tbxTitel.Text = $"{activiteit.Soort}: {activiteit.Titel}";
            tbxDatum.Text = $"{activiteit.DatumTijd.ToString("dd MMMM yyyy")} ";
            tbxPersonen.Text = $"{Deelname.TelDeelnemers(activiteit.Id)}/{activiteit.MaxPersonen} deelnemers";
            tbxBeschrijving.Text = $"{activiteit.Beschrijving}";
            tbxOrganisateur.Text = $"Georganiseerd door {activiteit.GetOrganisateurNaam(activiteit.OrganisatorId)}";
            switch (activiteit.Soort)
            {
                case Activiteit.ActiviteitSoort.Sport:  
                    ActiviteitSport activiteitSport = new ActiviteitSport();
                    activiteitSport = activiteitSport.GetDetail(activiteit.Id);
                    tbxExtra.Text = $"Moeilijkheid: {activiteitSport.Moeilijkheid}";
                    break;
                case Activiteit.ActiviteitSoort.Cultuur:
                    ActiviteitCultuur activiteitCultuur = new ActiviteitCultuur();
                    activiteitCultuur = activiteitCultuur.GetDetail(activiteit.Id);
                    tbxExtra.Text = $"Sector: {activiteitCultuur.Sector}";
                    break;
                case Activiteit.ActiviteitSoort.Hobby:
                    ActiviteitHobby activiteitHobby = new ActiviteitHobby();
                    activiteitHobby = activiteitHobby.GetDetail(activiteit.Id);
                    tbxExtra.Text = $"Niveau: {activiteitHobby.Niveau}";
                    break;
                default:
                    break;
            }
        }

        #endregion

        #region Methoden

        private void ActiviteitIcoon(Activiteit activiteit)
        {
            byte[] imageData = activiteit.Icoon;
            BitmapImage bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.StreamSource = new MemoryStream(imageData);
            bitmapImage.EndInit();
            imgIcoon.Source = bitmapImage;
        }

        // Gebaseerd op https://stackoverflow.com/questions/42973526/how-to-integrate-gmap-net-in-wpf-how-to-work-with-gmap-net-winforms-controls-in
        private void MapView_Loaded(object sender, RoutedEventArgs e)
        {
            GMap.NET.GMaps.Instance.Mode = GMap.NET.AccessMode.ServerAndCache;
            mapView.MapProvider = GMap.NET.MapProviders.OpenStreetMapProvider.Instance;
            mapView.MinZoom = 2;
            mapView.MaxZoom = 18;
            mapView.Zoom = 15;
            mapView.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            mapView.CanDragMap = true;
            mapView.DragButton = MouseButton.Left;
            mapView.Position = new GMap.NET.PointLatLng(Convert.ToDouble(activiteit.Latitude), Convert.ToDouble(activiteit.Longitude));

            currentMarker = new GMapMarker(mapView.Position);
            {
                currentMarker.Position = new GMap.NET.PointLatLng(Convert.ToDouble(activiteit.Latitude), Convert.ToDouble(activiteit.Longitude));
                currentMarker.Offset = new Point(-10, -10);
                currentMarker.ZIndex = int.MaxValue;
                var image = new Image();
                image.Source = imgIcoon.Source;
                image.Height = 30;
                image.Width = 30;
                currentMarker.Shape = image;
            }
            mapView.Markers.Add(currentMarker);
        }
        #endregion

        #region Events

        private void BtnGoBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
            }
        }

        #endregion
    }
}
