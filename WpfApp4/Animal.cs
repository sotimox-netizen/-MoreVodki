using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Media3D;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WpfApp4
{
    
    public enum AnimalStatus
    {
        InShelter, // В приюте
        Adopted, // Отдан в семью
        UnderTreatment, // На лечении
        Available // Ищет дом
    }

    public enum  EnumSex
    {
        Самец,
        Самка,
    }
    public sealed class Animal : INotifyPropertyChanged
    {
        public AnimalStatus _status;
        private string _Number;
        public string Number
        {
            get => _Number;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("некорректный номер");
                    return;
                }

                _Number = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(_Number)));
            }
        }
        private string _Name;
        public string Name
        {
            get => _Name;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Имя не может быть пустым");
                    return;
                }
                else
                {
                    _Name = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(_Name)));
                }
            }
        }
        public string Species { get; set; }
        public string Breed { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        public EnumSex Sex { get; set; }

        public AnimalStatus Status
        {
            get => _status;
            set
            {
                if (_status == value)
                    return;

                _status = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
            }
        }

        public DateTime ArrivalDate { get; set; }
        public string DisplayName => $"{Number} · {Name}";
        public string Description => $"{Species} · {Breed}";
        public event PropertyChangedEventHandler? PropertyChanged;

        public Animal()
        {
            Number = "";
            Name = "";
            Species = "";
            Breed = "";
            Age = 0;
            Weight = 0.0;
            Sex = EnumSex.Самец;
            _status = AnimalStatus.InShelter;
            ArrivalDate = DateTime.Today;
        }

        public Animal(string number, string name, string species, string breed, int age, double weight, EnumSex sex, AnimalStatus status, DateTime arrivalDate)
        {
            Number = number;
            Name = name;
            Species = species;
            Breed = breed;
            Age = age;
            Weight = weight;
            Sex = sex;
            _status = status;
            ArrivalDate = arrivalDate;
        }

        private static TextBox AddTextField(string label, StackPanel panel)
        {
            panel.Children.Add(new TextBlock
            {
                Text = label,
                FontSize = 12,
            });
            
            var textbox = new TextBox
            {
                Height = 35,
                Padding = new Thickness(8, 5, 8, 5)
            };
            panel.Children.Add(textbox);
            return textbox;
        }

        public static void addAnimal(ObservableCollection<Animal> animals)
        {
            if (animals == null)
                throw new ArgumentNullException(nameof(animals));

            var panel = new StackPanel
            {
                Margin = new Thickness(22),
                Width = 340
            };

            panel.Children.Add(new TextBlock
            {
                Text = "Добавление животного",
                FontSize = 14,
                FontWeight = FontWeights.Bold
            });
            var nameField = AddTextField("Имя животного", panel);
            var speciesField = AddTextField("Вид животного", panel);
            var breedField = AddTextField("Порода животного", panel);
            var ageField = AddTextField("Возраст животного", panel);
            var weightField = AddTextField("Вес животного", panel);

            panel.Children.Add(new TextBlock
            {
                Text = "Пол животного",
                Margin = new Thickness(0, 8, 0, 3)
            });

            var sexField = new ComboBox
            {
                Height = 35,
                ItemsSource = Enum.GetValues(typeof(EnumSex))
            };
            panel.Children.Add(sexField);

            var enter = new Button
            {
                Content = "Добавить",
                Width = 100,
                Margin = new Thickness(0, 10, 0, 0)
            };
            panel.Children.Add(enter);


            var dialog = new Window
            {
                Title = "Добавить животное",
                Content = panel,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };
           
            enter.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(nameField.Text) || string.IsNullOrWhiteSpace(speciesField.Text) || string.IsNullOrWhiteSpace(breedField.Text) || 
                !int.TryParse(ageField.Text, out _) || !double.TryParse(weightField.Text, out _) || sexField.SelectedItem == null)
                {
                    MessageBox.Show("Проверьте заполнение полей.");
                    return;
                }

                int age = int.Parse(ageField.Text);
                double weight = double.Parse(weightField.Text);
                EnumSex sex = (EnumSex)sexField.SelectedItem!;

                
                int nextNumber = 1;

                foreach (Animal existingAnimal in animals)
                {
                    string numberText = existingAnimal.Number.Replace("A-", "");

                    if (int.TryParse(numberText, out int existingNumber))
                        nextNumber = Math.Max(nextNumber, existingNumber + 1);
                }

                var newAnimal = new Animal(
                    $"A-{nextNumber}",
                    nameField.Text.Trim(),
                    speciesField.Text.Trim(),
                    breedField.Text.Trim(),
                    age,
                    weight,
                    sex,
                    AnimalStatus.Available,
                    DateTime.Today

                );

                animals.Add(newAnimal);
                dialog.DialogResult = true;
            };

            KeyboardNavigationBehavior.Enable(dialog);
            dialog.ShowDialog();
        }

        public static ObservableCollection<Animal> SeedDataAnimal()
        {
            ObservableCollection<Animal> _animals = new();


            _animals.Add(new("101", "Рыжик", "пес", "Пjтрон", 67, 18.4, EnumSex.Самец, AnimalStatus.Available, new(2026, 10, 12)));
            _animals.Add(new("102", "Луна", "Кошка", "Британская", 1, 4.1, EnumSex.Самка, AnimalStatus.Available, new(2026, 10, 18)));
            _animals.Add(new("103", "Бим", "Собака", "Овчарка", 5, 29.0, EnumSex.Самец, AnimalStatus.UnderTreatment, new(2026, 11, 2)));
            _animals.Add(new("104", "Муся", "Кошка", "Метис", 3, 3.6, EnumSex.Самка, AnimalStatus.Available, new(2026, 11, 5)));
            _animals.Add(new("105", "Тайсон", "Собака", "Лабрадор", 4, 31.2, EnumSex.Самец, AnimalStatus.Available, new(2026, 11, 8)));
            return _animals;
        }

    }

}
