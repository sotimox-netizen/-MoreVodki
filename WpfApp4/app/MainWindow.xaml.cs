using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;



namespace WpfApp4
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<Animal> _animals = new();
        private readonly ObservableCollection<Request> _requests = new();
        private readonly ObservableCollection<Medical> _medical = new();
        private ICollectionView? _animalView;
        private readonly Employe _TotalUser;

        public MainWindow(Employe employe)
        {
            InitializeComponent();
            KeyboardNavigationBehavior.Enable(this);
            _animals = Animal.SeedDataAnimal();
            _medical = Medical.SeedDataMedical();
            _requests = Request.SeedDataRequests();
            _animalView = CollectionViewSource.GetDefaultView(_animals);
            _animalView.Filter = FilterAnimal;
            AnimalsGrid.ItemsSource = _animalView;
            RequestsGrid.ItemsSource = _requests;
            MedicalGrid.ItemsSource = _medical;
            MedicalAnimalBox.ItemsSource = _animals;
            SpeciesFilter.SelectedIndex = 0;
            SexFilter.SelectedIndex = 0;
            BreedFilter.SelectedIndex = 0;
            ProcedureBox.SelectedIndex = 0;
            _TotalUser = employe;
            MedicalDatePicker.SelectedDate = DateTime.Today;
            VetNameBox.Text = "Ветеринарный врач";
            MedicalAnimalBox.SelectedIndex = 0;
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

        private void AddAnimal_Click(object sender, RoutedEventArgs e)
        {
            Animal.addAnimal(_animals);
            _animalView?.Refresh();
            RefreshSummary();
        }


        private void Issue_Click(object sender, RoutedEventArgs e)
        {
            if (AnimalsGrid.SelectedItem is not Animal animal) { MessageBox.Show(this, "Сначала выберите животное в каталоге.", "Выдача питомца"); return; }

            if (animal.Status == AnimalStatus.Adopted) { MessageBox.Show(this, "Этот питомец уже пристроен.", "Выдача питомца"); return; }

            if (MessageBox.Show(this, $"Отметить питомца «{animal.Name}» как отданного в семью?", "Подтверждение выдачи", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            animal.Status = AnimalStatus.Adopted;
            _requests.Insert(0, new(DateTime.Today, AnimalStatus.Adopted, "Новый владелец", "—", animal));
            AnimalsGrid.Items.Refresh();
            RefreshSummary();
        }

        private void CheckRequest_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CheckRequest(_requests)
            {
                Owner = this
            };
            dialog.Show();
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
            ReportInShelter.Text = housed.ToString();
            ReportAdopted.Text = adopted.ToString();
            int dogs = _animals.Count(a => a.Species == "Собака" && a.Status != AnimalStatus.Adopted);
            int cats = _animals.Count(a => a.Species == "Кошка" && a.Status != AnimalStatus.Adopted);
            ReportDogs.Text = $"Собаки · {dogs}";
            ReportCats.Text = $"Кошки · {cats}";
        }

       
    }
}
