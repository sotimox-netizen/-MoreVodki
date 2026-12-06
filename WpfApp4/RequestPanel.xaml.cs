using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace WpfApp4
{
    public partial class RequestPanel : Window
    {
        private readonly ObservableCollection<Animal> _animals;
        private readonly ObservableCollection<Request> _requests;

        internal RequestPanel(ObservableCollection<Animal> animals, ObservableCollection<Request> requests)
        {
            InitializeComponent();
            KeyboardNavigationBehavior.Enable(this);
            _animals = animals;
            _requests = requests;
            PetComboBox.ItemsSource = _animals;
            PetComboBox.DisplayMemberPath = nameof(Animal.DisplayName);
            PetComboBox.SelectedIndex = 0;
        }

        private void SubmitRequest_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text) ||
                string.IsNullOrWhiteSpace(NumberTextBox.Text) ||
                PetComboBox.SelectedItem is not Animal animal)
            {
                MessageBox.Show(this, "Заполните имя и телефон, затем выберите питомца.",
                    "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _requests.Insert(0, new Request(
                DateTime.Today,
                AnimalStatus.Adopted,
                UsernameTextBox.Text.Trim(),
                NumberTextBox.Text.Trim(),
                animal));

            DialogResult = true;
        }
    }
}