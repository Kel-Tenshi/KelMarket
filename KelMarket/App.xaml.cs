using System.Configuration;
using System.Data;
using System.Windows;

namespace KelMarket
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Создаем и показываем окно входа
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
        }
        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            // Показываем сообщение об ошибке
            MessageBox.Show("Произошла критическая ошибка:\n" + e.Exception.Message + "\n\n" + e.Exception.StackTrace,
                            "Ошибка",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);

            // Предотвращаем закрытие приложения (если ошибка не смертельная)
            e.Handled = true;
        }
    }
    

}
