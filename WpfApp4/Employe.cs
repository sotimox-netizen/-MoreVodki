using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace WpfApp4
{
    public enum EnumRoles
    {
        Admin,
        User,
        veterinarian,
        Guest
    }


    internal class Employe
    {
        public string Login 
        { get; set; } = string.Empty;

        private string _hashPassword;

        private string HashPassword
        {
            get { return _hashPassword; }
            set
            {
                
                byte[] data = Encoding.UTF8.GetBytes(value);
                byte[] hashBytes = SHA256.HashData(data);
                _hashPassword = Convert.ToHexString(hashBytes); 
            }
        }
        public EnumRoles Role
        { get => Role; set; }
        public event Action<Employe>? Authenticated;

        public Employe()
        {
            this.Login = "";
            this.HashPassword = "";
            this.Role = EnumRoles.Guest;
        }

        public Employe(string login, string password, EnumRoles role)
        {
            this.Login = login;
            this.HashPassword = password;
            this.Role = role;
        }

        public void avtorization(Employe[] employees)
        {
            var panel = new StackPanel 
            {
                Margin = new Thickness(22),
                Width = 340 
            };

            panel.Children.Add(new TextBlock
            {
                Text = "Вход",
                FontSize =14,
                FontWeight = FontWeights.Bold
            });
            
             panel.Children.Add(new TextBlock
            {
                Text = "Логин",
                Margin = new Thickness(0, 7, 0, 4)
            });
            var loginTextBox = new TextBox
            {
                Height = 35,
                Padding = new Thickness(8, 5, 8, 5)
            };
            panel.Children.Add(loginTextBox);


            panel.Children.Add(new TextBlock
            {
                Text = "Пароль",
                Margin = new Thickness(0, 7, 0, 4)
            });

            var Password = new PasswordBox
            {
                Height = 35,
                Padding = new Thickness(8, 5, 8, 5)
            };
            panel.Children.Add(Password);

          

            var enter = new Button
            {
                Content = "Войти",
                Width = 100,
                Margin = new Thickness(0, 10, 0, 0)
            };
            panel.Children.Add(enter);
            Password.PasswordChanged += (sender, e) =>
            {
                string password = Password.Password;
                enter.IsEnabled = !string.IsNullOrEmpty(password);
            };
            loginTextBox.TextChanged += (sender, e) =>
            {
                string login = loginTextBox.Text;
                enter.IsEnabled = !string.IsNullOrEmpty(login);
            };

            enter.Click += (_, _) =>
            {
                Enter_Click(employees, loginTextBox.Text, Password);
            };




            var dialog = new Window
            {
                Title = "логин",
                Content = panel,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };
            
            dialog.ShowDialog();

        }
        private void Enter_Click(Employe[] employees, string login, PasswordBox passwordBox)
        {
            string hashedPassword;
            byte[] data = Encoding.UTF8.GetBytes(passwordBox.Password);
            byte[] hashBytes = SHA256.HashData(data);
            hashedPassword = Convert.ToHexString(hashBytes);
            for(int i = 0; i < employees.Length; i++)
            {
                if (employees[i].Login == login && employees[i].HashPassword == hashedPassword)
                {
                    Authenticated?.Invoke(employees[i]);
                    MessageBox.Show($"Добро пожаловать, {employees[i].Role}!");
                    return;
                }
            }
            MessageBox.Show("Неверный логин или пароль. Попробуйте еще раз.");

        }
    }

}
