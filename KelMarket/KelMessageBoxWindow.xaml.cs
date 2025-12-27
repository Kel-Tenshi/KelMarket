using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace KelMarket
{
    public partial class KelMessageBoxWindow : Window
    {
        public MessageBoxResult Result { get; private set; } = MessageBoxResult.None;

        public KelMessageBoxWindow(string message, string title, MessageBoxButton buttons)
        {
            InitializeComponent();

            TxtMessage.Text = message;
            TxtTitle.Text = title;

            // Настройка видимости кнопок
            switch (buttons)
            {
                case MessageBoxButton.OK:
                    BtnOK.Visibility = Visibility.Visible;
                    break;
                case MessageBoxButton.OKCancel:
                    BtnOK.Visibility = Visibility.Visible;
                    BtnCancel.Visibility = Visibility.Visible;
                    break;
                case MessageBoxButton.YesNo:
                    BtnYes.Visibility = Visibility.Visible;
                    BtnNo.Visibility = Visibility.Visible;
                    break;
                case MessageBoxButton.YesNoCancel:
                    BtnYes.Visibility = Visibility.Visible;
                    BtnNo.Visibility = Visibility.Visible;
                    BtnCancel.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            // 1. Записываем результат
            if (sender == BtnOK) Result = MessageBoxResult.OK;
            else if (sender == BtnYes) Result = MessageBoxResult.Yes;
            else if (sender == BtnNo) Result = MessageBoxResult.No;
            else if (sender == BtnCancel) Result = MessageBoxResult.Cancel;

            // 2. ВМЕСТО this.Close() вызываем анимацию закрытия
            StartCloseAnimation();
        }

        private void StartCloseAnimation()
        {
            Storyboard sb = this.FindResource("CloseWindowAnim") as Storyboard;
            if (sb != null)
            {
                // Клонируем, чтобы можно было изменять (иногда нужно для потокобезопасности UI)
                // Но чаще достаточно просто запустить с параметром:

                sb.Completed += (s, e) =>
                {
                    this.Close();
                };

                // БЫЛО: sb.Begin();  <-- Ошибка здесь

                // СТАЛО:
                sb.Begin(this); // <-- Мы говорим: "Примени анимацию к ЭТОМУ окну"
            }
            else
            {
                this.Close();
            }
        }

        private void DragWindow(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
    }
}