using KelMarket.HelpFunc;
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

namespace KelMarket
{
    /// <summary>
    /// Логика взаимодействия для DialogDelGame.xaml
    /// </summary>
    public partial class DialogDelGame : Window
    {
        public DialogDelGame()
        {
            InitializeComponent(); 
            this.DataContext = new DialogDelGameVM();
        }

        private void Close_Cancel(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
        private void SelectAll_Click(object sender, RoutedEventArgs e)
        {
            GamesListBox.SelectAll();
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selectedCount = GamesListBox.SelectedItems.Count;

            if (selectedCount > 0)
            {
                var result = KelMessageBox.Show($"Выделено игр для удаления: {selectedCount}", "Удаление", MessageBoxButton.OKCancel);
                if (result == MessageBoxResult.OK)
                {

                    this.DialogResult = true;
                }
                
            }
            else
            {
                KelMessageBox.Show("Выберите хотя бы одну игру.", "Внимание");
            }
        }
    }
}
