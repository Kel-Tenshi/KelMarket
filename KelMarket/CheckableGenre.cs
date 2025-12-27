using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KelMarket
{
    public class CheckableGenre : INotifyPropertyChanged
    {
        private bool isSelected;
        public string Name { get; set; }

        public bool IsSelected
        {
            get => isSelected;
            set
            {
                isSelected = value;
                OnPropertyChanged();
            }
        }

        public CheckableGenre(string name)
        {
            Name = name;
            IsSelected = false;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}