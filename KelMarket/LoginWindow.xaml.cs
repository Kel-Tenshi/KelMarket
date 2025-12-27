using KelMarket.HelpFunc;
using System.Windows;

namespace KelMarket
{
    public partial class LoginWindow : Window
    {
        private UserService _userService;

        public LoginWindow()
        {
            InitializeComponent();
            _userService = new UserService();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string pass = PassBox.Password;

            var user = _userService.Authenticate(login, pass);

            if (user != null)
            {
                MainWindow main = new MainWindow(user);
                main.Show();
                Application.Current.MainWindow = main;

                this.Close();
            }
            else
            {
                KelMessageBox.Show("Неверный логин или пароль", "Ошибка");
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow regWin = new RegisterWindow(_userService);
            regWin.Owner = this;
            regWin.ShowDialog();
        }
    }
}