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
    /// Логика взаимодействия для VetApp.xaml
    /// </summary>
    public partial class VetApp : Window
    {
        private readonly ObservableCollection<Animal> _animals = new();
        private readonly ObservableCollection<Medical> _medical = new();
        private ICollectionView? _animalView;
        public VetApp()
        {
            InitializeComponent();
            KeyboardNavigationBehavior.Enable(this);
            _animals = Animal.SeedDataAnimal();
            _medical = Medical.SeedDataMedical();
            _animalView = CollectionViewSource.GetDefaultView(_animals);
            _animalView.Filter = FilterAnimal;
            AnimalsGrid.ItemsSource = _animals;
            MedicalAnimalBox.ItemsSource = _animals;
            MedicalGrid.ItemsSource = _medical;
            SpeciesFilter.SelectedIndex = 0;
            SexFilter.SelectedIndex = 0;
            BreedFilter.SelectedIndex = 0;
            MedicalAnimalBox.SelectedIndex = 0;
            MedicalDatePicker.SelectedDate = DateTime.Today;

            MedicalDatePicker.SelectedDate = DateTime.Today;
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


        private void Filter_Changed(object sender, RoutedEventArgs e) => _animalView?.Refresh();

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Clear();
            SpeciesFilter.SelectedIndex = 0;
            SexFilter.SelectedIndex = 0;
            BreedFilter.SelectedIndex = 0;
            _animalView?.Refresh();
        }

        

       

        private void CreateMedical_Click(object sender, RoutedEventArgs e)
        {
            if (MedicalAnimalBox.SelectedItem is not Animal animal || string.IsNullOrWhiteSpace(VetNameBox.Text)) { MessageBox.Show(this, "Выберите животное и укажите врача.", "Запись о приёме", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            string procedure = (ProcedureBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Осмотр";
            DateTime date = MedicalDatePicker.SelectedDate ?? DateTime.Today;
            _medical.Insert(0, new(date, animal, procedure, VetNameBox.Text.Trim()));
            MessageBox.Show(this, "Запись добавлена в ветеринарный журнал.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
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



    }

}
