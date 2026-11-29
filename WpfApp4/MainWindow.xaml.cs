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
        private readonly ObservableCollection<RequestRecord> _requests = new();
        private readonly ObservableCollection<MedicalRecord> _medical = new();
        private ICollectionView? _animalView;
        private int _nextAnimalNumber = 106;

        public MainWindow()
        {
            InitializeComponent();
            SeedData();
            _animalView = CollectionViewSource.GetDefaultView(_animals);
            _animalView.Filter = FilterAnimal;
            AnimalsGrid.ItemsSource = _animalView;
            RequestsGrid.ItemsSource = _requests;
            MedicalGrid.ItemsSource = _medical;
            MedicalAnimalBox.ItemsSource = _animals;
            SpeciesFilter.SelectedIndex = 0;
            SexFilter.SelectedIndex = 0;
            BreedFilter.SelectedIndex = 0;
            RequestTypeBox.SelectedIndex = 0;
            ProcedureBox.SelectedIndex = 0;
            MedicalDatePicker.SelectedDate = DateTime.Today;
            VetNameBox.Text = "Ветеринарный врач";
            MedicalAnimalBox.SelectedIndex = 0;
            RefreshSummary();
        }

        private void SeedData()
        {
            _animals.Add(new("101", "Рыжик", "пес", "Пjтрон", 67, 18.4, EnumSex.Самец, AnimalStatus.Available, new(2026, 10, 12), ""));
            _animals.Add(new("102", "Луна", "Кошка", "Британская", 1, 4.1, EnumSex.Самка, AnimalStatus.Available, new(2026, 10, 18), ""));
            _animals.Add(new("103", "Бим", "Собака", "Овчарка", 5, 29.0, EnumSex.Самец, AnimalStatus.UnderTreatment, new(2026, 11, 2), ""));
            _animals.Add(new("104", "Муся", "Кошка", "Метис", 3, 3.6, EnumSex.Самка, AnimalStatus.Available, new(2026, 11, 5), ""));
            _animals.Add(new("105", "Тайсон", "Собака", "Лабрадор", 4, 31.2, EnumSex.Самец, AnimalStatus.Available, new(2026, 11, 8), ""));
            _requests.Add(new("24.11.2026", "Принять в семью", "Анна Смирнова", "+7 900 123-45-67", "Луна", "Новая"));
            _requests.Add(new("25.11.2026", "Передать в приют", "Илья Волков", "+7 901 234-56-78", "Собака, щенок", "На рассмотрении"));
            _medical.Add(new("22.11.2026", "Бим · 103", "Первичный осмотр", "И. В. Орлова"));
            _medical.Add(new("23.11.2026", "Рыжик · 101", "Вакцинация", "И. В. Орлова"));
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
            _requests.Insert(0, new(DateTime.Today.ToString("dd.MM.yyyy"), "Выдача в семью", "Новый владелец", "—", $"{animal.Name} · {animal.Number}", "Оформлена"));
            AnimalsGrid.Items.Refresh();
            RefreshSummary();
        }

        private void CreateRequest_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ClientNameBox.Text) || string.IsNullOrWhiteSpace(ClientPhoneBox.Text) || string.IsNullOrWhiteSpace(RequestPetBox.Text)) { MessageBox.Show(this, "Заполните ФИО, телефон и сведения о питомце.", "Новая заявка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            string type = (RequestTypeBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Заявка";
            _requests.Insert(0, new(DateTime.Today.ToString("dd.MM.yyyy"), type, ClientNameBox.Text.Trim(), ClientPhoneBox.Text.Trim(), RequestPetBox.Text.Trim(), "Новая"));
            ClientNameBox.Clear(); ClientPhoneBox.Clear(); RequestPetBox.Clear();
            RefreshSummary();
            MessageBox.Show(this, "Заявка добавлена в журнал.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CreateMedical_Click(object sender, RoutedEventArgs e)
        {
            if (MedicalAnimalBox.SelectedItem is not Animal animal || string.IsNullOrWhiteSpace(VetNameBox.Text)) { MessageBox.Show(this, "Выберите животное и укажите врача.", "Запись о приёме", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            string procedure = (ProcedureBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Осмотр";
            string date = (MedicalDatePicker.SelectedDate ?? DateTime.Today).ToString("dd.MM.yyyy");
            _medical.Insert(0, new(date, $"{animal.Name} · {animal.Number}", procedure, VetNameBox.Text.Trim()));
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
            ReportRequests.Text = _requests.Count(r => r.Status is "Новая" or "На рассмотрении").ToString();
            int dogs = _animals.Count(a => a.Species == "Собака" && a.Status != AnimalStatus.Adopted);
            int cats = _animals.Count(a => a.Species == "Кошка" && a.Status != AnimalStatus.Adopted);
            ReportDogs.Text = $"Собаки · {dogs}";
            ReportCats.Text = $"Кошки · {cats}";
            int total = Math.Max(1, dogs + cats);
            DogsBar.Value = dogs * 100.0 / total;
            CatsBar.Value = cats * 100.0 / total;
        }

        private void Account_Click(object sender, RoutedEventArgs e)
        {
            var admin = new Employe("санечка", "admin", EnumRoles.Admin);
            var User = new Employe("антошка", "User", EnumRoles.User);
            var veterinarian = new Employe("Яночка", "vet", EnumRoles.veterinarian);

            var employees = new[] { admin, User, veterinarian };

            var loginDialog = new Employe();

            loginDialog.Authenticated += employee =>
            {
                string displayName = employee.Login;
                string selectedRole = employee.Role.ToString();

                AccountButton.Content = $"{displayName} · {selectedRole}";
            };

            loginDialog.avtorization(employees);


        }

        public record RequestRecord(string Date, string Type, string Client, string Phone, string Pet, string Status);
        public record MedicalRecord(string Date, string Pet, string Procedure, string Vet);
    }
}
