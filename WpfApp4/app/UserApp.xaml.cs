using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp4
{
    /// <summary>
    /// Логика взаимодействия для UserApp.xaml
    /// </summary>
    public partial class UserApp : Window
    {

        private readonly ObservableCollection<Animal> _animals = new();
        private readonly ObservableCollection<Request> _requests = new();
        private void Filter_Changed(object sender, RoutedEventArgs e) => _animalView?.Refresh();
        private ICollectionView? _animalView;
        public UserApp()
        {
            InitializeComponent();
            KeyboardNavigationBehavior.Enable(this);
            _animals = Animal.SeedDataAnimal();
            _requests = Request.SeedDataRequests();
            _animalView = CollectionViewSource.GetDefaultView(_animals);
            _animalView.Filter = FilterAnimal;
            AnimalsGrid.ItemsSource = _animalView;
            RequestsGrid.ItemsSource = _requests;
            SpeciesFilter.SelectedIndex = 0;
            SexFilter.SelectedIndex = 0;
            BreedFilter.SelectedIndex = 0;
            RefreshSummary();
        }

        private bool FilterAnimal(object item)
        {
            if (item is not Animal animal) return false;

            string search = SearchBox?.Text?.Trim() ?? "";
            if (search.Length > 0 && !$"{animal.Name} {animal.Number} {animal.Breed}".Contains(search, StringComparison.CurrentCultureIgnoreCase)) return false;

            string species = (SpeciesFilter?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все виды";
            if (species != "Все виды" && animal.Species != species) return false;

            string sex = (SexFilter?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Любой пол";
            if (sex != "Любой пол" && animal.Sex != (EnumSex)Enum.Parse(typeof(EnumSex), sex)) return false;

            string breed = (BreedFilter?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все породы";
            return breed == "Все породы" || animal.Breed == breed;
        }
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
                return;

            IInputElement? focused = Keyboard.FocusedElement;

            if (focused is ComboBox comboBox && comboBox.IsDropDownOpen)
                return;

            if (focused is TextBox textBox && textBox.AcceptsReturn)
                return;

            if (focused is not UIElement element)
                return;

            bool isInput = element is TextBox
                || element is ComboBox
                || element is PasswordBox;

            if (!isInput)
                return;

            e.Handled = true;
            element.MoveFocus(
                new TraversalRequest(FocusNavigationDirection.Next));
        }
        private void RefreshSummary()
        {
            int housed = _animals.Count(a => a.Status != AnimalStatus.Adopted);
            int available = _animals.Count(a => a.Status == AnimalStatus.Available);
            int treatment = _animals.Count(a => a.Status == AnimalStatus.UnderTreatment);
            int adopted = _animals.Count(a => a.Status == AnimalStatus.Adopted);
            InShelterMetric.Text = housed.ToString();
            AvailableMetric.Text = available.ToString();
            TreatmentMetric.Text = treatment.ToString();
            
        }


        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Clear();
            SpeciesFilter.SelectedIndex = 0;
            SexFilter.SelectedIndex = 0;
            BreedFilter.SelectedIndex = 0;
            _animalView?.Refresh();
        }

        private void CreateRequest_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new RequestPanel(_animals, _requests)
            {
                Owner = this
            };

            dialog.ShowDialog();
        }

        private void RequestsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
