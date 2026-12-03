using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для login.xaml
    /// </summary>
    public partial class login : Window
    {
        public login()
        {
            InitializeComponent();
        }

        public void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var employees = new Employe[]
            {
                new Employe("admin", "admin", EnumRoles.Admin),
                new Employe("user", "user", EnumRoles.User),
                new Employe("vet", "vet", EnumRoles.veterinarian)
            };

            string login = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();
            Employe BuffEmploey = new Employe();
            EnumRoles role = BuffEmploey.Enter_Click(employees, login, password);

            if (role != EnumRoles.Guest)
                StartApp(role);
        }

        public void StartApp(EnumRoles role)
        {
          switch(role)
            {
                case EnumRoles.Admin:
                    var MainWindow = new MainWindow();
                    MainWindow.Show();
                    this.Close();
                    break;

                case EnumRoles.User:
                    UserApp userApp = new UserApp();
                    userApp.Show();
                    this.Close();
                    break;

                case EnumRoles.veterinarian:
                    VetApp vetApp = new VetApp();
                    vetApp.Show();
                    this.Close();
                    break;

                default:
                    MessageBox.Show("Неверный логин или пароль.");
                    break;
            }
        }

    }
}
