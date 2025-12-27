using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;


namespace KelMarket
{
    class DialogAddGameVM : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ICommand? OpenFileImage { get; }
        public string? PathToImage { get; set; }
        public string? name {  get; set; }
        public string? publisher { get; set; }
        public string? description { get; set; }
        public string? detDescr { get; set; }
        public string? genres { get; set; }
        public double? rating { get; set; }
        public double? price { get; set; }

        public DialogAddGameVM()
        {
            OpenFileImage = new RelayCommand(OpenDialogImage);
            PathToImage = "Nope";
        }




        public void OpenDialogImage(object obj)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "PNG изображения (*.png)|*.png";
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            bool? result = openFileDialog.ShowDialog();
            if (result == true)
            {
                PathToImage = openFileDialog.FileName;
                OnPropertyChanged("PathToImage");
            }
        }

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
