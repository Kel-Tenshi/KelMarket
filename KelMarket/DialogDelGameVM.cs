using KelMarket.HelpFunc;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace KelMarket
{
    public class GameItem : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        public string? name { get; set; } = string.Empty;
        public string? publisher { get; set; } = string.Empty;
        public string? pathToGame { get; set; } = string.Empty;

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged();
            }
        }
    }

    class DialogDelGameVM : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<GameItem> GamesList { get; set; }

        public List<GameItem> SelectedGames
        {
            get
            {
                return GamesList.Where(game => game.IsSelected).ToList();
            }
        }

        public DialogDelGameVM()
        {
            LoadProfiles();
        }

        public void LoadProfiles()
        {
            string baseDir = AppContext.BaseDirectory;
            string pathGames = Path.Combine(baseDir, "Games");

            GamesList = new ObservableCollection<GameItem>();

            if (!Directory.Exists(pathGames)) return;

            foreach (string dirgame in Directory.EnumerateDirectories(pathGames))
            {
                GameProfile profile = LoadProfile(dirgame);

                if (!string.IsNullOrEmpty(profile.Title))
                {
                    GamesList.Add(new GameItem
                    {
                        name = profile.Title,           
                        publisher = profile.Publisher,  
                        pathToGame = dirgame            
                    });
                }
            }
        }

        private GameProfile LoadProfile(string path)
        {
            GameProfile result = null!;
            try
            {
                var gameStats = JsonHelper.ReadDictionary(Path.Combine(path, GPFiles.data));
                var gameGenre = JsonHelper.ReadList(Path.Combine(path, GPFiles.genre));

                result = new GameProfile
                {
                    Title = gameStats[GPAttributes.Title],
                    Publisher = gameStats[GPAttributes.Publisher],
                };
            }
            catch (Exception ex)
            {
                result = new GameProfile { };
            }
            return result;
        }

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}