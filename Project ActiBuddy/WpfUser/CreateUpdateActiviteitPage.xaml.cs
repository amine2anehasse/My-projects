using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
using GMap.NET.WindowsPresentation;

namespace WpfUser
{
    /// <summary>
    /// Interaction logic for CreateUpdateActiviteitPage.xaml
    /// </summary>
    public partial class CreateUpdateActiviteitPage : Page
    {
        #region Fields

        // Bool om te weten of de activiteit gemodifeerd of aangemaakt is
        private bool isModify = false;

        private Activiteit activiteit;
        private Persoon gebruiker;
        GMapMarker currentMarker;

        #endregion

        #region Initializatie

        public CreateUpdateActiviteitPage(Persoon gebruiker)
        {
            InitializeComponent();
            cmbExtra.IsEnabled = false;
            this.gebruiker = gebruiker;
        }
        public CreateUpdateActiviteitPage(Persoon gebruiker, Activiteit activiteit)
        {
            InitializeComponent();
            isModify = true;
            this.activiteit = activiteit;

            txtTitel.Text = activiteit.Titel;
            txtBeschrijving.Text = activiteit.Beschrijving;
            dtpDatuumTijd.SelectedDate = activiteit.DatumTijd;
            ActiviteitIcoon(activiteit);
            txtMaxpersonen.Text = activiteit.MaxPersonen.ToString();
            txtLeefdtijdsgroep.Text = activiteit.Leeftijdsgroep.ToString();
            SetComboBoxes(activiteit);

            this.gebruiker = gebruiker;
        }

        #endregion

        #region Methoden

        // Gevonden op https://stackoverflow.com/questions/1268552/how-do-i-get-a-textbox-to-only-accept-numeric-input-in-wpf
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9,]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        // Gebaseerd op https://stackoverflow.com/questions/42973526/how-to-integrate-gmap-net-in-wpf-how-to-work-with-gmap-net-winforms-controls-in
        private void MapView_Loaded(object sender, RoutedEventArgs e)
        {
            GMap.NET.GMaps.Instance.Mode = GMap.NET.AccessMode.ServerAndCache;
            mapView.MapProvider = GMap.NET.MapProviders.OpenStreetMapProvider.Instance;
            mapView.MinZoom = 2;
            mapView.MaxZoom = 17;
            mapView.Zoom = 2;
            if (isModify == true)
            {
                mapView.Zoom = 14;
                mapView.Position = new GMap.NET.PointLatLng(Convert.ToDouble(activiteit.Latitude), Convert.ToDouble(activiteit.Longitude));
            }
            mapView.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            mapView.CanDragMap = true;
            mapView.DragButton = MouseButton.Left;

            if (isModify == true)
            {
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
        }

        private void ActiviteitIcoon(Activiteit activiteit)
        {
            byte[] imageData = activiteit.Icoon;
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
                imgIcoon.Source = bitmapImage;
            }
            else
            {
                imgIcoon.Source = null;
            }
        }

        private byte[] GetImageBytesFromBitmap(BitmapSource bitmapSource)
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

        private void SetExtraComboBox(Activiteit activiteit)
        {
            switch (activiteit.Soort)
            {
                case Activiteit.ActiviteitSoort.Sport:
                    ComboBoxItem itemSport = (ComboBoxItem)cmbExtra.Items[0];
                    itemSport.Content = "n.v.t";
                    ComboBoxItem itemSport2 = (ComboBoxItem)cmbExtra.Items[1];
                    itemSport2.Content = "makkelijk";
                    ComboBoxItem itemSport3 = (ComboBoxItem)cmbExtra.Items[2];
                    itemSport3.Content = "gemiddeld";
                    ComboBoxItem itemSport4 = (ComboBoxItem)cmbExtra.Items[3];
                    itemSport4.Content = "zwaar";
                    ComboBoxItem itemSport5 = (ComboBoxItem)cmbExtra.Items[4];
                    itemSport5.Visibility = Visibility.Collapsed;
                    break;
                case Activiteit.ActiviteitSoort.Cultuur:
                    ComboBoxItem itemCultuur = (ComboBoxItem)cmbExtra.Items[0];
                    itemCultuur.Content = "n.v.t";
                    ComboBoxItem itemCultuur2 = (ComboBoxItem)cmbExtra.Items[1];
                    itemCultuur2.Content = "muziek";
                    ComboBoxItem itemCultuur3 = (ComboBoxItem)cmbExtra.Items[2];
                    itemCultuur3.Content = "theater";
                    ComboBoxItem itemCultuur4 = (ComboBoxItem)cmbExtra.Items[3];
                    itemCultuur4.Content = "dans";
                    ComboBoxItem itemCultuur5 = (ComboBoxItem)cmbExtra.Items[4];
                    itemCultuur5.Content = "andere";
                    itemCultuur5.Visibility = Visibility.Visible;
                    break;
                case Activiteit.ActiviteitSoort.Hobby:
                    ComboBoxItem itemHobby = (ComboBoxItem)cmbExtra.Items[0];
                    itemHobby.Content = "n.v.t";
                    ComboBoxItem itemHobby2 = (ComboBoxItem)cmbExtra.Items[1];
                    itemHobby2.Content = "beginner";
                    ComboBoxItem itemHobby3 = (ComboBoxItem)cmbExtra.Items[2];
                    itemHobby3.Content = "halfgevorderd";
                    ComboBoxItem itemHobby4 = (ComboBoxItem)cmbExtra.Items[3];
                    itemHobby4.Content = "gevorderd";
                    ComboBoxItem itemHobby5 = (ComboBoxItem)cmbExtra.Items[4];
                    itemHobby5.Visibility = Visibility.Collapsed;
                    break;
                default:
                    break;
            }
        }

        private void SetComboBoxes(Activiteit activiteit)
        {
            switch (activiteit.Soort)
            {
                case Activiteit.ActiviteitSoort.Sport:
                    cmbSoort.SelectedIndex = 0;
                    ActiviteitSport activiteitSport = new ActiviteitSport();
                    activiteitSport = activiteitSport.GetDetail(activiteit.Id);
                    SetExtraComboBox(activiteit);
                    switch (activiteitSport.Moeilijkheid)
                    {
                        case ActiviteitSport.ActiviteitMoeilijkheid.Nvt:
                            cmbExtra.SelectedIndex = 0;
                            break;
                        case ActiviteitSport.ActiviteitMoeilijkheid.Makkelijk:
                            cmbExtra.SelectedIndex = 1;
                            break;
                        case ActiviteitSport.ActiviteitMoeilijkheid.Gemiddeld:
                            cmbExtra.SelectedIndex = 2;
                            break;
                        case ActiviteitSport.ActiviteitMoeilijkheid.Zwaar:
                            cmbExtra.SelectedIndex = 3;
                            break;
                    }
                    break;
                case Activiteit.ActiviteitSoort.Cultuur:
                    cmbSoort.SelectedIndex = 1;
                    ActiviteitCultuur activiteitCultuur = new ActiviteitCultuur();
                    activiteitCultuur = activiteitCultuur.GetDetail(activiteit.Id);
                    SetExtraComboBox(activiteit);
                    switch (activiteitCultuur.Sector)
                    {
                        case ActiviteitCultuur.ActiviteitSector.Nvt:
                            cmbExtra.SelectedIndex = 0;
                            break;
                        case ActiviteitCultuur.ActiviteitSector.Muziek:
                            cmbExtra.SelectedIndex = 1;
                            break;
                        case ActiviteitCultuur.ActiviteitSector.Theater:
                            cmbExtra.SelectedIndex = 2;
                            break;
                        case ActiviteitCultuur.ActiviteitSector.Dans:
                            cmbExtra.SelectedIndex = 3;
                            break;
                        case ActiviteitCultuur.ActiviteitSector.Andere:
                            cmbExtra.SelectedIndex = 4;
                            break;
                    }
                    break;
                case Activiteit.ActiviteitSoort.Hobby:
                    cmbSoort.SelectedIndex = 2;
                    ActiviteitHobby activiteitHobby = new ActiviteitHobby();
                    activiteitHobby = activiteitHobby.GetDetail(activiteit.Id);
                    SetExtraComboBox(activiteit);
                    switch (activiteitHobby.Niveau)
                    {
                        case ActiviteitHobby.ActiviteitNiveau.Nvt:
                            cmbExtra.SelectedIndex = 0;
                            break;
                        case ActiviteitHobby.ActiviteitNiveau.Beginner:
                            cmbExtra.SelectedIndex = 1;
                            break;
                        case ActiviteitHobby.ActiviteitNiveau.Halfgevorderd:
                            cmbExtra.SelectedIndex = 2;
                            break;
                        case ActiviteitHobby.ActiviteitNiveau.Gevorderd:
                            cmbExtra.SelectedIndex = 3;
                            break;
                    }
                    break;
                default:
                    break;
            }
        }

        bool FormChecking()
        {
            if ((txtTitel.Text != string.Empty) && (txtBeschrijving.Text != string.Empty) && (txtLeefdtijdsgroep.Text != string.Empty) && (txtMaxpersonen.Text != string.Empty) && (dtpDatuumTijd.SelectedDate != null) && (cmbSoort.SelectedItem != null) && (cmbExtra.SelectedItem != null) && (imgIcoon.Source != null))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void ModifyActiviteit(Activiteit activiteit)
        {
            if (FormChecking() == true)
            {
                BitmapSource bitmapSource = imgIcoon.Source as BitmapSource;
                switch (cmbSoort.SelectedIndex)
                {
                    case 0:
                        ActiviteitSport activiteitSport = new ActiviteitSport();
                        switch (cmbExtra.SelectedIndex)
                        {
                            case 0:
                                activiteitSport.Moeilijkheid = ActiviteitSport.ActiviteitMoeilijkheid.Nvt;
                                break;
                            case 1:
                                activiteitSport.Moeilijkheid = ActiviteitSport.ActiviteitMoeilijkheid.Makkelijk;
                                break;
                            case 2:
                                activiteitSport.Moeilijkheid = ActiviteitSport.ActiviteitMoeilijkheid.Gemiddeld;
                                break;
                            case 3:
                                activiteitSport.Moeilijkheid = ActiviteitSport.ActiviteitMoeilijkheid.Zwaar;
                                break;
                            default:
                                break;
                        }
                        activiteitSport.Id = activiteit.Id;
                        activiteitSport.Titel = txtTitel.Text;
                        activiteitSport.Beschrijving = txtBeschrijving.Text;
                        activiteitSport.DatumTijd = Convert.ToDateTime(dtpDatuumTijd.SelectedDate);
                        activiteitSport.Icoon = GetImageBytesFromBitmap(bitmapSource);
                        activiteitSport.MaxPersonen = Convert.ToInt32(txtMaxpersonen.Text);
                        activiteitSport.Leeftijdsgroep = Convert.ToInt32(txtLeefdtijdsgroep.Text);
                        activiteitSport.OrganisatorId = gebruiker.Id;
                        activiteitSport.Soort = Activiteit.ActiviteitSoort.Sport;
                        activiteitSport.Latitude = Convert.ToDecimal(mapView.Position.Lat);
                        activiteitSport.Longitude = Convert.ToDecimal(mapView.Position.Lng);
                        activiteitSport.UpdateInDb();
                        break;
                    case 1:
                        ActiviteitCultuur activiteitCultuur = new ActiviteitCultuur();
                        switch (cmbExtra.SelectedIndex)
                        {
                            case 0:
                                activiteitCultuur.Sector = ActiviteitCultuur.ActiviteitSector.Nvt;
                                break;
                            case 1:
                                activiteitCultuur.Sector = ActiviteitCultuur.ActiviteitSector.Muziek;
                                break;
                            case 2:
                                activiteitCultuur.Sector = ActiviteitCultuur.ActiviteitSector.Theater;
                                break;
                            case 3:
                                activiteitCultuur.Sector = ActiviteitCultuur.ActiviteitSector.Dans;
                                break;
                            case 4:
                                activiteitCultuur.Sector = ActiviteitCultuur.ActiviteitSector.Andere;
                                break;
                            default:
                                break;
                        }
                        activiteitCultuur.Id = activiteit.Id;
                        activiteitCultuur.Titel = txtTitel.Text;
                        activiteitCultuur.Beschrijving = txtBeschrijving.Text;
                        activiteitCultuur.DatumTijd = Convert.ToDateTime(dtpDatuumTijd.SelectedDate);
                        activiteitCultuur.Icoon = GetImageBytesFromBitmap(bitmapSource);
                        activiteitCultuur.MaxPersonen = Convert.ToInt32(txtMaxpersonen.Text);
                        activiteitCultuur.Leeftijdsgroep = Convert.ToInt32(txtLeefdtijdsgroep.Text);
                        activiteitCultuur.OrganisatorId = gebruiker.Id;
                        activiteitCultuur.Soort = Activiteit.ActiviteitSoort.Cultuur;
                        activiteitCultuur.Latitude = Convert.ToDecimal(mapView.Position.Lat);
                        activiteitCultuur.Longitude = Convert.ToDecimal(mapView.Position.Lng);
                        activiteitCultuur.UpdateInDb();
                        break;
                    case 2:
                        ActiviteitHobby activiteitHobby = new ActiviteitHobby();
                        switch (cmbExtra.SelectedIndex)
                        {
                            case 0:
                                activiteitHobby.Niveau = ActiviteitHobby.ActiviteitNiveau.Nvt;
                                break;
                            case 1:
                                activiteitHobby.Niveau = ActiviteitHobby.ActiviteitNiveau.Beginner;
                                break;
                            case 2:
                                activiteitHobby.Niveau = ActiviteitHobby.ActiviteitNiveau.Halfgevorderd;
                                break;
                            case 3:
                                activiteitHobby.Niveau = ActiviteitHobby.ActiviteitNiveau.Gevorderd;
                                break;
                            default:
                                break;
                        }
                        activiteitHobby.Id = activiteit.Id;
                        activiteitHobby.Titel = txtTitel.Text;
                        activiteitHobby.Beschrijving = txtBeschrijving.Text;
                        activiteitHobby.DatumTijd = Convert.ToDateTime(dtpDatuumTijd.SelectedDate);
                        activiteitHobby.Icoon = GetImageBytesFromBitmap(bitmapSource);
                        activiteitHobby.MaxPersonen = Convert.ToInt32(txtMaxpersonen.Text);
                        activiteitHobby.Leeftijdsgroep = Convert.ToInt32(txtLeefdtijdsgroep.Text);
                        activiteitHobby.OrganisatorId = gebruiker.Id;
                        activiteitHobby.Soort = Activiteit.ActiviteitSoort.Hobby;
                        activiteitHobby.Latitude = Convert.ToDecimal(mapView.Position.Lat);
                        activiteitHobby.Longitude = Convert.ToDecimal(mapView.Position.Lng);
                        activiteitHobby.UpdateInDb();
                        break;
                    default:
                        break;
                }
                NavigationService?.Navigate(new OrganiserenPage(gebruiker));
            }
            else
            {
                if (txtTitel.Text == string.Empty)
                {
                    tbxTitelError.Text = "Vul een titel in.";
                }
                else
                {
                    tbxTitelError.Text = "";
                }

                if (txtBeschrijving.Text == string.Empty)
                {
                    tbxBeschrijvingError.Text = "Vul een beschrijving in.";
                }
                else
                {
                    tbxBeschrijvingError.Text = "";
                }

                if (dtpDatuumTijd.SelectedDate == null)
                {
                    tbxDatuumTijdError.Text = "Vul een datum in.";
                }
                else
                {
                    tbxDatuumTijdError.Text = "";
                }
                if (txtMaxpersonen.Text == string.Empty)
                {
                    tbxMaxpersonenError.Text = "Vul het maximum aantal deelnemers in.";
                }
                else
                {
                    tbxMaxpersonenError.Text = "";
                }
                if (txtLeefdtijdsgroep.Text == string.Empty)
                {
                    tbxLeefdtijdsgroepError.Text = "Vul een leeftijdsgroep in.";
                }
                else
                {
                    tbxLeefdtijdsgroepError.Text = "";
                }
                if (cmbSoort.SelectedItem == null)
                {
                    tbxSoortError.Text = "Kies welk soort activiteit het is.";
                }
                else
                {
                    tbxSoortError.Text = "";
                }
                if (cmbExtra.SelectedItem == null)
                {
                    tbxExtraError.Text = "Kies uit de combobox.";
                }
                else
                {
                    tbxExtraError.Text = "";
                }
            }
        }

        private void CreateActiviteit()
        {
            if (FormChecking() == true)
            {
                BitmapSource bitmapSource = imgIcoon.Source as BitmapSource;
                switch (cmbSoort.SelectedIndex)
                {
                    case 0:
                        ActiviteitSport activiteitSport = new ActiviteitSport();
                        switch (cmbExtra.SelectedIndex)
                        {
                            case 0:
                                activiteitSport.Moeilijkheid = ActiviteitSport.ActiviteitMoeilijkheid.Nvt;
                                break;
                            case 1:
                                activiteitSport.Moeilijkheid = ActiviteitSport.ActiviteitMoeilijkheid.Makkelijk;
                                break;
                            case 2:
                                activiteitSport.Moeilijkheid = ActiviteitSport.ActiviteitMoeilijkheid.Gemiddeld;
                                break;
                            case 3:
                                activiteitSport.Moeilijkheid = ActiviteitSport.ActiviteitMoeilijkheid.Zwaar;
                                break;
                            default:
                                break;
                        }

                        activiteitSport.Titel = txtTitel.Text;
                        activiteitSport.Beschrijving = txtBeschrijving.Text;
                        activiteitSport.DatumTijd = Convert.ToDateTime(dtpDatuumTijd.SelectedDate);
                        activiteitSport.Icoon = GetImageBytesFromBitmap(bitmapSource);
                        activiteitSport.MaxPersonen = Convert.ToInt32(txtMaxpersonen.Text);
                        activiteitSport.Leeftijdsgroep = Convert.ToInt32(txtLeefdtijdsgroep.Text);
                        activiteitSport.OrganisatorId = gebruiker.Id;
                        activiteitSport.Soort = Activiteit.ActiviteitSoort.Sport;
                        activiteitSport.Latitude = Convert.ToDecimal(mapView.Position.Lat);
                        activiteitSport.Longitude = Convert.ToDecimal(mapView.Position.Lng);
                        activiteitSport.InsertInDb();
                        break;
                    case 1:
                        ActiviteitCultuur activiteitCultuur = new ActiviteitCultuur();
                        switch (cmbExtra.SelectedIndex)
                        {
                            case 0:
                                activiteitCultuur.Sector = ActiviteitCultuur.ActiviteitSector.Nvt;
                                break;
                            case 1:
                                activiteitCultuur.Sector = ActiviteitCultuur.ActiviteitSector.Muziek;
                                break;
                            case 2:
                                activiteitCultuur.Sector = ActiviteitCultuur.ActiviteitSector.Theater;
                                break;
                            case 3:
                                activiteitCultuur.Sector = ActiviteitCultuur.ActiviteitSector.Dans;
                                break;
                            case 4:
                                activiteitCultuur.Sector = ActiviteitCultuur.ActiviteitSector.Andere;
                                break;
                            default:
                                break;
                        }
                        activiteitCultuur.Titel = txtTitel.Text;
                        activiteitCultuur.Beschrijving = txtBeschrijving.Text;
                        activiteitCultuur.DatumTijd = Convert.ToDateTime(dtpDatuumTijd.SelectedDate);
                        activiteitCultuur.Icoon = GetImageBytesFromBitmap(bitmapSource);
                        activiteitCultuur.MaxPersonen = Convert.ToInt32(txtMaxpersonen.Text);
                        activiteitCultuur.Leeftijdsgroep = Convert.ToInt32(txtLeefdtijdsgroep.Text);
                        activiteitCultuur.OrganisatorId = gebruiker.Id;
                        activiteitCultuur.Soort = Activiteit.ActiviteitSoort.Cultuur;
                        activiteitCultuur.Latitude = Convert.ToDecimal(mapView.Position.Lat);
                        activiteitCultuur.Longitude = Convert.ToDecimal(mapView.Position.Lng);
                        activiteitCultuur.InsertInDb();
                        break;
                    case 2:
                        ActiviteitHobby activiteitHobby = new ActiviteitHobby();
                        switch (cmbExtra.SelectedIndex)
                        {
                            case 0:
                                activiteitHobby.Niveau = ActiviteitHobby.ActiviteitNiveau.Nvt;
                                break;
                            case 1:
                                activiteitHobby.Niveau = ActiviteitHobby.ActiviteitNiveau.Nvt;
                                break;
                            case 2:
                                activiteitHobby.Niveau = ActiviteitHobby.ActiviteitNiveau.Nvt;
                                break;
                            case 3:
                                activiteitHobby.Niveau = ActiviteitHobby.ActiviteitNiveau.Nvt;
                                break;
                            default:
                                break;
                        }
                        activiteitHobby.Titel = txtTitel.Text;
                        activiteitHobby.Beschrijving = txtBeschrijving.Text;
                        activiteitHobby.DatumTijd = Convert.ToDateTime(dtpDatuumTijd.SelectedDate);
                        activiteitHobby.Icoon = GetImageBytesFromBitmap(bitmapSource);
                        activiteitHobby.MaxPersonen = Convert.ToInt32(txtMaxpersonen.Text);
                        activiteitHobby.Leeftijdsgroep = Convert.ToInt32(txtLeefdtijdsgroep.Text);
                        activiteitHobby.OrganisatorId = gebruiker.Id;
                        activiteitHobby.Soort = Activiteit.ActiviteitSoort.Hobby;
                        activiteitHobby.Latitude = Convert.ToDecimal(mapView.Position.Lat);
                        activiteitHobby.Longitude = Convert.ToDecimal(mapView.Position.Lng);
                        activiteitHobby.InsertInDb();
                        break;
                    default:
                        break;
                }
                NavigationService?.Navigate(new OrganiserenPage(gebruiker));
            }
            else
            {
                if (txtTitel.Text == string.Empty)
                {
                    tbxTitelError.Text = "Vul een titel in.";
                }
                else
                {
                    tbxTitelError.Text = "";
                }

                if (txtBeschrijving.Text == string.Empty)
                {
                    tbxBeschrijvingError.Text = "Vul een beschrijving in.";
                }
                else
                {
                    tbxBeschrijvingError.Text = "";
                }

                if (dtpDatuumTijd.SelectedDate == null)
                {
                    tbxDatuumTijdError.Text = "Vul een datum in.";
                }
                else
                {
                    tbxDatuumTijdError.Text = "";
                }
                if (txtMaxpersonen.Text == string.Empty)
                {
                    tbxMaxpersonenError.Text = "Vul het maximum aantal deelnemers in.";
                }
                else
                {
                    tbxMaxpersonenError.Text = "";
                }
                if (txtLeefdtijdsgroep.Text == string.Empty)
                {
                    tbxLeefdtijdsgroepError.Text = "Vul een leeftijdsgroep in.";
                }
                else
                {
                    tbxLeefdtijdsgroepError.Text = "";
                }
                if (cmbSoort.SelectedItem == null)
                {
                    tbxSoortError.Text = "Kies welk soort activiteit het is.";
                }
                else
                {
                    tbxSoortError.Text = "";
                }
                if (cmbExtra.SelectedItem == null)
                {
                    tbxExtraError.Text = "Kies uit de combobox.";
                }
                else
                {
                    tbxExtraError.Text = "";
                }
            }
        }
        #endregion

        #region Events

        private void BtnIcoon_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new Microsoft.Win32.OpenFileDialog();
                dialog.Filter = "Afbeeldingsbestand | (*.jpg, *.jpeg, *.png, *.gif);*.jpg;*.jpeg;*.png;*.gif";
                dialog.Title = "Kies een afbeelding.";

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

                    imgIcoon.Source = bitmapImage;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (isModify == true)
                {
                    ModifyActiviteit(activiteit);
                }
                else
                {
                    CreateActiviteit();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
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
                Console.WriteLine($"Fout bij het drukken van de button: {ex.Message}");
            }
        }

        private void CmbSoort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                cmbExtra.IsEnabled = true;
                cmbExtra.SelectedIndex = 0;
                switch (cmbSoort.SelectedIndex)
                {
                    case 0:
                        ComboBoxItem itemSport = (ComboBoxItem)cmbExtra.Items[0];
                        itemSport.Content = "n.v.t";
                        ComboBoxItem itemSport2 = (ComboBoxItem)cmbExtra.Items[1];
                        itemSport2.Content = "makkelijk";
                        ComboBoxItem itemSport3 = (ComboBoxItem)cmbExtra.Items[2];
                        itemSport3.Content = "gemiddeld";
                        ComboBoxItem itemSport4 = (ComboBoxItem)cmbExtra.Items[3];
                        itemSport4.Content = "zwaar";
                        ComboBoxItem itemSport5 = (ComboBoxItem)cmbExtra.Items[4];
                        itemSport5.Visibility = Visibility.Collapsed;
                        break;
                    case 1:
                        ComboBoxItem itemCultuur = (ComboBoxItem)cmbExtra.Items[0];
                        itemCultuur.Content = "n.v.t";
                        ComboBoxItem itemCultuur2 = (ComboBoxItem)cmbExtra.Items[1];
                        itemCultuur2.Content = "muziek";
                        ComboBoxItem itemCultuur3 = (ComboBoxItem)cmbExtra.Items[2];
                        itemCultuur3.Content = "theater";
                        ComboBoxItem itemCultuur4 = (ComboBoxItem)cmbExtra.Items[3];
                        itemCultuur4.Content = "dans";
                        ComboBoxItem itemCultuur5 = (ComboBoxItem)cmbExtra.Items[4];
                        itemCultuur5.Content = "andere";
                        itemCultuur5.Visibility = Visibility.Visible;
                        break;
                    case 2:
                        ComboBoxItem itemHobby = (ComboBoxItem)cmbExtra.Items[0];
                        itemHobby.Content = "n.v.t";
                        ComboBoxItem itemHobby2 = (ComboBoxItem)cmbExtra.Items[1];
                        itemHobby2.Content = "beginner";
                        ComboBoxItem itemHobby3 = (ComboBoxItem)cmbExtra.Items[2];
                        itemHobby3.Content = "halfgevorderd";
                        ComboBoxItem itemHobby4 = (ComboBoxItem)cmbExtra.Items[3];
                        itemHobby4.Content = "gevorderd";
                        ComboBoxItem itemHobby5 = (ComboBoxItem)cmbExtra.Items[4];
                        itemHobby5.Visibility = Visibility.Collapsed;
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het veranderen van de selectie: {ex.Message}");
            }
        }

        #endregion
    }
}
