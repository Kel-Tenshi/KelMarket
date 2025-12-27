using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Collections.ObjectModel;
using KelMarket.HelpFunc;

namespace KelMarket
{
    public class GameProfile : INotifyPropertyChanged
    {
        private string name = "gameName";
        private string publisher = "someone";
        private string description = "this is game. Yay!";
        private string detdescr = "this is a game about lalala";
        private double rating = 1.00; // от 1 до 5
        private double price = 0.00; // Ура бесплатно!
        private string pathPreview = "/Source/imgPlaceholder.jpg";
        private ObservableCollection<string>? genre;

        public string Title
        {
            get { return name; }
            set
            {
                name = value;
                OnPropertyChanged("Title");
            }
        }

        public string Publisher
        {
            get { return publisher; }
            set
            {
                publisher = value;
                OnPropertyChanged("Publisher");
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                description = value;
                OnPropertyChanged("Description");
            }
        }
        public string DetDescr
        {
            get { return detdescr; }
            set
            {
                detdescr = value;
                OnPropertyChanged("DetDescr");
            }
        }

        public double Rating
        {
            get { return rating; }
            set
            {
                rating = Math.Max(Math.Min(value, 5.00), 1.00);
                OnPropertyChanged("Rating");
            }
        }
        public double Price
        {
            get { return price; }
            set
            {

                price = Math.Max(value, 0);
                OnPropertyChanged("Price");
            }
        }

        public string PathPreview
        {
            get { return pathPreview; }
            set
            {
                string finalPath;
                string candidatePath = null!;

                if (string.IsNullOrEmpty(value))
                {
                    finalPath = "/Source/imgPlaceholder.jpg";
                    KelMessageBox.Show($"Пустой путь: {value}");
                }
                else
                {
                    if (Path.IsPathFullyQualified(value))
                    {
                        candidatePath = value;
                    }
                    else
                    {
                        candidatePath = Path.Combine(AppContext.BaseDirectory, value);
                    }

                    if (File.Exists(candidatePath))
                    {
                        finalPath = candidatePath;
                    }
                    else
                    {
                        finalPath = "/Source/imgPlaceholder.jpg";
                    }
                }

                if (pathPreview != finalPath)
                {
                    pathPreview = finalPath;
                    OnPropertyChanged("PathPreview");
                }
            }
        }

        public ObservableCollection<string>? Genre
        {
            get { return genre; }
            set
            {
                genre = value;
                OnPropertyChanged("Genre");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
