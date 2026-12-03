using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace WpfApp4
{
    class Request
    {
        private DateTime _date;
        public DateTime Date { get => _date; set => _date = value; }
        private AnimalStatus _type;
        public AnimalStatus Type { get => _type; set => _type = value; }
        private string _client;
        public string Client { get => _client; set => _client = value; }
        private string _phone;
        public string Phone { get => _phone; set => _phone = value; }
        private string _pet;
        public string Pet { get => _pet; set => _pet = value; }

        public Request(DateTime date, AnimalStatus type, string client, string phone, Animal pet)
        {
            Date = date;
            Type = type;
            Client = client;
            Phone = phone;
            Pet = pet.Name;

        }

        public static ObservableCollection<Request> SeedDataRequests()
        {
            ObservableCollection<Request> _requests = new();
            _requests.Add(new(new DateTime(2026, 11, 24), AnimalStatus.Adopted, "Анна Смирнова", "+7 900 123-45-67", new Animal("103", "Луна", "Кошка", "Сиамская", 2, 4.5, EnumSex.Самка, AnimalStatus.Available, DateTime.Today)));
            _requests.Add(new(new DateTime(2026, 11, 25), AnimalStatus.InShelter, "Илья Волков", "+7 901 234-56-78", new Animal("101", "Собака, щенок", "Собака", "Лабрадор", 1, 15.0, EnumSex.Самец, AnimalStatus.Available, DateTime.Today)));
            return _requests;
        }
    }

    class Medical
    {

        private DateTime _date;
        public DateTime Date { get => _date; set => _date = value; }
        private string _animal;
        public string Animal { get => _animal; set => _animal = value; }
        private string _procedure;
        public string Procedure { get => _procedure; set => _procedure = value; }
        private string _vet;
        public string Vet { get => _vet; set => _vet = value; }
        public Medical(DateTime date, Animal animal, string procedure, string vet)
        {
            Date = date;
            Animal = animal.Name;
            Procedure = procedure;
            Vet = vet;
        }
        public static ObservableCollection<Medical> SeedDataMedical()
        {
            ObservableCollection<Medical> _medical = new();
            _medical.Add(new(new DateTime(2026, 11, 22), new Animal("103", "Бим", "Собака", "Ротвейлер", 3, 25.0, EnumSex.Самец, AnimalStatus.Available, DateTime.Today), "Первичный осмотр", "И. В. Орлова"));
            _medical.Add(new(new DateTime(2026, 11, 23), new Animal("101", "Рыжик", "Кошка", "Сиамская", 2, 4.5, EnumSex.Самка, AnimalStatus.Available, DateTime.Today), "Вакцинация", "И. В. Орлова"));
            return _medical;
        }
    }
}




    
    
    

