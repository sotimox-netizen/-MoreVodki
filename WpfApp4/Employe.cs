using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace WpfApp4
{
    public enum EnumRoles
    {
        Admin,
        User,
        veterinarian,
        Guest
    }


    public class Employe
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
        private EnumRoles _role;
        public EnumRoles Role
        { get => _role; set => _role = value; }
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


        public EnumRoles Enter_Click(Employe[] employees, string login, string password)
        {
            string hashedPassword;
            byte[] data = Encoding.UTF8.GetBytes(password);
            byte[] hashBytes = SHA256.HashData(data);
            hashedPassword = Convert.ToHexString(hashBytes);
            for(int i = 0; i < employees.Length; i++)
            {
                if (employees[i].Login == login && employees[i].HashPassword == hashedPassword)
                {
                    Login = employees[i].Login;
                    Role = employees[i].Role;
                    MessageBox.Show($"Добро пожаловать, {Role}!");
                    return Role;
                }
                
                
            }
            MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return EnumRoles.Guest;
        }
    }

}
