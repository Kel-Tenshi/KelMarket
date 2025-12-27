using KelMarket.HelpFunc;
using System.Text.RegularExpressions;
using System.Windows;

namespace KelMarket
{
    public partial class RegisterWindow : Window
    {
        private UserService _service;

        public RegisterWindow(UserService service)
        {
            InitializeComponent();
            _service = service;
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            string login = RegLogin.Text;
            string pass = RegPass.Password;
            string name = RegName.Text;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(pass) ||
                string.IsNullOrWhiteSpace(name))
            {
                KelMessageBox.Show("Все поля (Логин, Имя, Пароль) должны быть заполнены!", "Ошибка");
                return;
            }

            if (!Regex.IsMatch(login, @"^[a-zA-Z0-9_]+$"))
            {
                KelMessageBox.Show("Логин может содержать только английские буквы, цифры и знак подчеркивания (_).\nПробелы и кириллица запрещены.", "Недопустимые символы");
                return;
            }

            if (login.Length < 3)
            {
                KelMessageBox.Show("Логин слишком короткий (минимум 3 символа).", "Ошибка");
                return;
            }

            UserRole role = (RegRole.SelectedIndex == 1) ? UserRole.Admin : UserRole.User;
            bool success = _service.Register(login, pass, name, role);

            if (success)
            {
                KelMessageBox.Show("Аккаунт успешно создан!");
                this.Close();
            }
            else
            {
                KelMessageBox.Show("Такой логин уже занят :(", "Ошибка");
            }
        }
    }
}