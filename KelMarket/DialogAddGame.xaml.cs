using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using KelMarket.HelpFunc;

namespace KelMarket
{
    /// <summary>
    /// Логика взаимодействия для DialogAddGame.xaml
    /// </summary>
    public partial class DialogAddGame : Window
    {
        public DialogAddGame()
        {
            InitializeComponent();
            this.DataContext = new DialogAddGameVM();
        }

        private void Close_OK(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is DialogAddGameVM vm)
            {
                bool isTextInvalid = string.IsNullOrWhiteSpace(vm.name) ||
                                     string.IsNullOrWhiteSpace(vm.publisher) ||
                                     string.IsNullOrWhiteSpace(vm.description) ||
                                     string.IsNullOrWhiteSpace(vm.genres) ||
                                     string.IsNullOrWhiteSpace(vm.detDescr);

                bool isNumbersInvalid = vm.rating == null || vm.price == null;

                bool isPathInvalid = string.IsNullOrWhiteSpace(vm.PathToImage) || vm.PathToImage == "Nope";

                if (isTextInvalid || isNumbersInvalid || isPathInvalid)
                {
                    KelMessageBox.Show("Пожалуйста, заполните все поля корректно и выберите изображение!", "Ошибка заполнения");
                    return;
                }

                this.DialogResult = true;
            }
        }

        private void Close_Cancel(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

    }
}
