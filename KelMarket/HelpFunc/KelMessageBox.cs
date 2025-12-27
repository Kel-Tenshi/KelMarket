using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace KelMarket.HelpFunc
{
    public static class KelMessageBox
    {
        public static MessageBoxResult Show(string message, string title = "Уведомление", MessageBoxButton buttons = MessageBoxButton.OK)
        {
            var msgBox = new KelMessageBoxWindow(message, title, buttons);

            msgBox.ShowDialog();

            return msgBox.Result;
        }
    }
}
