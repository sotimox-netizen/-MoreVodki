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
            KeyboardNavigationBehavior.Enable(this);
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
                StartApp(role, BuffEmploey);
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
        public void StartApp(EnumRoles role, Employe employe)
        {
          switch(role)
            {
                case EnumRoles.Admin:
                    var MainWindow = new MainWindow(employe);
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
