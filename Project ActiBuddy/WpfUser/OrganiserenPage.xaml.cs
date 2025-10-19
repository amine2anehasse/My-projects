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

namespace WpfUser
{
    /// <summary>
    /// Interaction logic for OrganiserenPage.xaml
    /// </summary>
    public partial class OrganiserenPage : Page
    {
        #region Fields

        private List<Activiteit> _activiteiten = new List<Activiteit>();
        private Persoon gebruiker;

        #endregion

        #region Initializatie

        public OrganiserenPage(Persoon gebruiker)
        {
            InitializeComponent();
            this.gebruiker = gebruiker;
            LoadActiviteiten();
        }

        #endregion

        #region Methoden

        private void LoadActiviteiten()
        {
            _activiteiten = Activiteit.GetAll();

            _activiteiten = _activiteiten.Where(a => a.OrganisatorId == gebruiker.Id).ToList();

            FilterEnToonActiviteiten();
        }

        private void FilterEnToonActiviteiten()
        {
            List<Activiteit> gefilterdeActiviteiten = _activiteiten;

            gefilterdeActiviteiten = FilterOpSoort(gefilterdeActiviteiten);

            gefilterdeActiviteiten = FilterOpZoekterm(gefilterdeActiviteiten);

            gefilterdeActiviteiten = FilterOpDatum(gefilterdeActiviteiten);

            gefilterdeActiviteiten = gefilterdeActiviteiten.OrderByDescending(a => a.DatumTijd).ToList();

            ToonActiviteiten(gefilterdeActiviteiten);
        }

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

        private List<Activiteit> FilterOpDatum(List<Activiteit> activiteiten)
        {
            if (DpkDatum.SelectedDate.HasValue)
            {
                DateTime geselecteerdeDatum = DpkDatum.SelectedDate.Value.Date;
                activiteiten = activiteiten.Where(a => a.DatumTijd.Date == geselecteerdeDatum).ToList();
            }
            return activiteiten;
        }

        private void ToonActiviteiten(List<Activiteit> activiteiten)
        {
            pnlActiviteiten.Children.Clear();

            foreach (var activiteit in activiteiten)
            {
                // Reeds bestaande code om activiteiten te tonen in de UI
                Grid grid = new Grid();
                grid.Width = 325;

                Border border = new Border();
                border.Background = (Brush)new BrushConverter().ConvertFrom("#FF8BA5C1");
                border.Margin = new Thickness(10);

                border.Child = grid;

                byte[] imgActiviteit = activiteit.Icoon;

                Image image = new Image();
                image.Width = 50;
                image.Height = 50;
                image.Margin = new Thickness(5);

                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = new MemoryStream(imgActiviteit);
                bitmapImage.EndInit();

                image.Source = bitmapImage;
                image.HorizontalAlignment = HorizontalAlignment.Left;
                image.VerticalAlignment = VerticalAlignment.Top;

                TextBlock txbDatum = new TextBlock();
                txbDatum.Text = activiteit.DatumTijd.ToString("dd MMMM yyyy");
                txbDatum.HorizontalAlignment = HorizontalAlignment.Left;
                txbDatum.FontWeight = FontWeights.Bold;
                txbDatum.TextWrapping = TextWrapping.Wrap;

                TextBlock txbOrganisateurNaam = new TextBlock();
                string naam = activiteit.GetOrganisateurNaam(activiteit.OrganisatorId);
                txbOrganisateurNaam.Text = $"georganiseerd door: {naam}";
                txbOrganisateurNaam.HorizontalAlignment = HorizontalAlignment.Left;
                txbOrganisateurNaam.TextWrapping = TextWrapping.Wrap;

                TextBlock txbDeelnemers = new TextBlock();
                txbDeelnemers.Text = $"{Deelname.TelDeelnemers(activiteit.Id)}/{activiteit.MaxPersonen} deelnemers";
                txbDeelnemers.HorizontalAlignment = HorizontalAlignment.Left;
                txbDeelnemers.TextWrapping = TextWrapping.Wrap;

                TextBlock txbTitel = new TextBlock();
                txbTitel.Text = activiteit.Titel;
                txbTitel.HorizontalAlignment = HorizontalAlignment.Left;
                txbTitel.FontSize = 18;
                txbTitel.FontWeight = FontWeights.Bold;

                TextBlock txbBeschrijving = new TextBlock();
                txbBeschrijving.Text = activiteit.Beschrijving;
                txbBeschrijving.HorizontalAlignment = HorizontalAlignment.Left;
                txbBeschrijving.TextWrapping = TextWrapping.Wrap;

                Button btnInfo = new Button();
                btnInfo.Content = "📄";
                btnInfo.Width = 20;
                btnInfo.Height = 20;
                btnInfo.Tag = activiteit.Id;
                btnInfo.Margin = new Thickness(5);
                btnInfo.Background = (Brush)new BrushConverter().ConvertFrom("White");

                Button btnModify = new Button();
                btnModify.Content = "🖋️";
                btnModify.Width = 20;
                btnModify.Height = 20;
                btnModify.Tag = activiteit.Id;
                btnModify.Background = (Brush)new BrushConverter().ConvertFrom("CornflowerBlue");
                btnModify.Margin = new Thickness(5);

                Button btnDelete = new Button();
                btnDelete.Content = "🗑️";
                btnDelete.Width = 20;
                btnDelete.Height = 20;
                btnDelete.Tag = activiteit.Id;
                btnDelete.Background = (Brush)new BrushConverter().ConvertFrom("DarkRed");
                btnDelete.Margin = new Thickness(5);

                btnInfo.Click += DetailButton_Click;
                btnModify.Click += ModifyButton_Click;
                btnDelete.Click += DeleteButton_Click;

                StackPanel stackPanelMiddle = new StackPanel();
                stackPanelMiddle.Children.Add(txbDatum);
                stackPanelMiddle.Children.Add(txbOrganisateurNaam);
                stackPanelMiddle.Children.Add(txbDeelnemers);
                stackPanelMiddle.HorizontalAlignment = HorizontalAlignment.Right;
                stackPanelMiddle.Orientation = Orientation.Vertical;
                stackPanelMiddle.Margin = new Thickness(5);
                stackPanelMiddle.Width = 200;

                StackPanel stackPanelButton = new StackPanel();
                stackPanelButton.Children.Add(btnInfo);
                stackPanelButton.Children.Add(btnModify);
                stackPanelButton.Children.Add(btnDelete);
                stackPanelButton.Orientation = Orientation.Vertical;

                StackPanel stackPanelTop = new StackPanel();
                stackPanelTop.Children.Add(image);
                stackPanelTop.Children.Add(stackPanelMiddle);
                stackPanelTop.Children.Add(stackPanelButton);

                stackPanelTop.VerticalAlignment = VerticalAlignment.Top;
                stackPanelTop.Orientation = Orientation.Horizontal;
                stackPanelTop.Margin = new Thickness(10);

                StackPanel stackPanelBottom = new StackPanel();
                stackPanelBottom.Children.Add(txbTitel);
                stackPanelBottom.Children.Add(txbBeschrijving);
                stackPanelBottom.HorizontalAlignment = HorizontalAlignment.Left;
                stackPanelBottom.VerticalAlignment = VerticalAlignment.Top;
                stackPanelBottom.Margin = new Thickness(15);

                StackPanel stackPanel = new StackPanel();
                stackPanel.Children.Add(stackPanelTop);
                stackPanel.Children.Add(stackPanelBottom);
                stackPanel.HorizontalAlignment = HorizontalAlignment.Left;
                stackPanel.VerticalAlignment = VerticalAlignment.Top;
                stackPanel.Orientation = Orientation.Vertical;
                stackPanel.Width = 325;

                grid.Children.Add(stackPanel);
                pnlActiviteiten.Children.Add(border);
            }
        }

        private void DetailButton_Click(object sender, RoutedEventArgs e)
        {
            Button detailButton = sender as Button;
            if (detailButton == null) return;

            int activiteitId = Convert.ToInt32(detailButton.Tag);
            Activiteit activiteit = Activiteit.GetById(activiteitId);

            NavigationService?.Navigate(new ReadActiviteitPage(activiteit));
        }

        private void ModifyButton_Click(object sender, RoutedEventArgs e)
        {
            Button detailButton = sender as Button;
            if (detailButton == null) return;

            int activiteitId = Convert.ToInt32(detailButton.Tag);
            Activiteit activiteit = Activiteit.GetById(activiteitId);

            NavigationService?.Navigate(new CreateUpdateActiviteitPage(gebruiker, activiteit));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Button deleteButton = sender as Button;
            if (deleteButton == null) return;

            int exerciseId = Convert.ToInt32(deleteButton.Tag);
            Activiteit activiteit = Activiteit.GetById(exerciseId);

            if (activiteit != null)
            {
                NavigationService?.Navigate(new ConfirmatiePage(activiteit, gebruiker));
            }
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
                Console.WriteLine($"Fout bij het veranderen van de selectie: {ex.Message}");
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
                Console.WriteLine($"Fout bij het veranderen van de selectie: {ex.Message}");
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
                Console.WriteLine($"Fout bij het veranderen van de selectie: {ex.Message}");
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
                Console.WriteLine($"Fout bij het veranderen van de selectie: {ex.Message}");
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
                Console.WriteLine($"Fout bij het veranderen van de selectie: {ex.Message}");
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
                Console.WriteLine($"Fout bij het veranderen van de selectie: {ex.Message}");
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
                Console.WriteLine($"Fout bij het veranderen van de selectie: {ex.Message}");
            }
        }

        private void DpkDatum_OnSelectedDateChanged(object sender, RoutedEventArgs e)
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

        private void BtnWisFilters_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                txbZoekbalk.Clear();
                cbxHobby.IsChecked = false;
                cbxCultuur.IsChecked = false;
                cbxSport.IsChecked = false;
                DpkDatum.SelectedDate = null;

                FilterEnToonActiviteiten();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het veranderen van de selectie: {ex.Message}");
            }
        }

        private void BtnToevoegen_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(new CreateUpdateActiviteitPage(gebruiker));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fout bij het veranderen van de selectie: {ex.Message}");
            }
        }

        #endregion
    }
}
