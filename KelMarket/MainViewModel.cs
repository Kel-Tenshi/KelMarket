using KelMarket.HelpFunc;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;


namespace KelMarket
{
    class MainViewModel : INotifyPropertyChanged
    {
        public ICommand AddGameWindow {  get; }
        public ICommand DelGameWindow { get; }
        public ICommand Search { get; }
        public ICommand OpenGameCommand { get; }
        public ICommand BackToMenuCommand { get; }
        public ICommand BuyGameCommand { get; }
        public User CurrentUser { get; private set; }

        private Visibility _adminVisibility = Visibility.Collapsed;
        public Visibility AdminVisibility
        {
            get => _adminVisibility;
            set { _adminVisibility = value; OnPropertyChanged(); }
        }

        private Visibility _listVisibility = Visibility.Visible;
        public Visibility ListVisibility
        {
            get => _listVisibility;
            set { _listVisibility = value; OnPropertyChanged(); }
        }

        private Visibility _gamePageVisibility = Visibility.Collapsed;
        public Visibility GamePageVisibility
        {
            get => _gamePageVisibility;
            set { _gamePageVisibility = value; OnPropertyChanged(); }
        }

 

        private GameProfile? _selectedGame;
        public GameProfile? SelectedGame
        {
            get => _selectedGame;
            set { _selectedGame = value; OnPropertyChanged(); }
        }

        private string _welcomeMessage;
        public string WelcomeMessage
        {
            get => _welcomeMessage;
            set { _welcomeMessage = value; OnPropertyChanged(); }
        }

        private Visibility _buyButtonVisibility = Visibility.Visible;
        public Visibility BuyButtonVisibility
        {
            get => _buyButtonVisibility;
            set { _buyButtonVisibility = value; OnPropertyChanged(); }
        }

        private Visibility _playButtonVisibility = Visibility.Collapsed;
        public Visibility PlayButtonVisibility
        {
            get => _playButtonVisibility;
            set { _playButtonVisibility = value; OnPropertyChanged(); }
        }

        public ICommand PlayGameCommand { get; }

        public ObservableCollection<GameProfile>? GameProfilesAll { get; set; }

        private ObservableCollection<GameProfile>? _gamesProfVisible;
        public ObservableCollection<GameProfile>? GamesProfVisible
        {
            get => _gamesProfVisible;
            set { _gamesProfVisible = value; OnPropertyChanged(); }
        }
        private ObservableCollection<CheckableGenre>? _allGenres;
        public ObservableCollection<CheckableGenre>? AllGenres
        {
            get => _allGenres;
            set { _allGenres = value; OnPropertyChanged(); }
        }
        private string _selectedSortOption;
        public string SelectedSortOption
        {
            get => _selectedSortOption;
            set
            {
                _selectedSortOption = value;
                OnPropertyChanged();
                ApplySort();
            }
        }

        public List<string> SortOptions { get; } = new List<string>
        {
            "Название (А-Я)",
            "Название (Я-А)",
            "Цена (по возрастанию)",
            "Цена (по убыванию)",
            "Рейтинг (высокий)",
            "Рейтинг (низкий)"
        };
        private int _selectedLibraryFilterIndex = 0;
        public int SelectedLibraryFilterIndex
        {
            get => _selectedLibraryFilterIndex;
            set
            {
                _selectedLibraryFilterIndex = value;
                OnPropertyChanged();
             
            }
        }
        public string FilterTitle { get; set; } = "";
        public string FilterPriceMin { get; set; } = "";
        public string FilterPriceMax { get; set; } = "";
        public string FilterPublisher { get; set; } = "";
        public string FilterRating { get; set; } = "";

        public MainViewModel(User user)
        {
            CurrentUser = user;
            WelcomeMessage = $"Привет, {user.DisplayName}!";

            if (CurrentUser.Role == UserRole.Admin)
            {
                AdminVisibility = Visibility.Visible;
            }
            else
            {
                AdminVisibility = Visibility.Collapsed;
            }
            PlayGameCommand = new RelayCommand(PlayGame);
            AddGameWindow = new RelayCommand(ExecuteAddGameWindow);
            DelGameWindow = new RelayCommand(ExecuteDelGameWindow);
            Search = new RelayCommand(ExecuteSearch);
            OpenGameCommand = new RelayCommand(OpenGamePage);
            BackToMenuCommand = new RelayCommand(BackToMenu);
            BuyGameCommand = new RelayCommand(BuyGame);

            LoadProfiles();
            AllGenresSet();
            SelectedSortOption = SortOptions[0];
            ValidateUserGames();
        }

        private void ValidateUserGames()
        {
            if (CurrentUser.OwnedGames == null) CurrentUser.OwnedGames = new List<string>();

            if (GameProfilesAll == null || GameProfilesAll.Count == 0) return;

            var validGames = CurrentUser.OwnedGames
                .Where(ownedTitle => GameProfilesAll.Any(gp => gp.Title == ownedTitle))
                .ToList();

            if (validGames.Count != CurrentUser.OwnedGames.Count)
            {
                CurrentUser.OwnedGames = validGames;
                UserService service = new UserService();
                service.UpdateUserData(CurrentUser);

                OnPropertyChanged(nameof(CurrentUser));
            }
        }

        private void OpenGamePage(object obj)
        {
            if (obj is GameProfile game)
            {
                SelectedGame = game;
                UpdateGameButtonsState();
                ListVisibility = Visibility.Collapsed;  
                GamePageVisibility = Visibility.Visible;
            }
        }

        private void BackToMenu(object obj)
        {
            SelectedGame = null;
            
            GamePageVisibility = Visibility.Collapsed;
            ListVisibility = Visibility.Visible;
        }
        private void PlayGame(object obj)
        {
            KelMessageBox.Show($"Вы запустили игру!", "Запуск");
        }
        private void UpdateGameButtonsState()
        {
            if (SelectedGame == null || CurrentUser == null) return;

            bool isOwned = CurrentUser.OwnedGames.Contains(SelectedGame.Title);

            if (isOwned)
            {
                BuyButtonVisibility = Visibility.Collapsed;
                PlayButtonVisibility = Visibility.Visible;
            }
            else
            {
                BuyButtonVisibility = Visibility.Visible;
                PlayButtonVisibility = Visibility.Collapsed;
            }
        }
        private void BuyGame(object obj)
        {
            if (SelectedGame == null) return;

            if (CurrentUser.OwnedGames.Contains(SelectedGame.Title))
            {
                KelMessageBox.Show("Эта игра у вас уже куплена!", "Ошибка");
                return;
            }

            if (CurrentUser.Balance < SelectedGame.Price)
            {
                KelMessageBox.Show($"Недостаточно средств!\nНужно: {SelectedGame.Price}\nУ вас: {CurrentUser.Balance}", "Ошибка");
                return;
            }

            // 3. Покупка
            CurrentUser.Balance -= SelectedGame.Price;
            CurrentUser.OwnedGames.Add(SelectedGame.Title);


            UserService service = new UserService();
            service.UpdateUserData(CurrentUser);


            OnPropertyChanged("CurrentUser");
            RefreshBalance();
            UpdateGameButtonsState();
            ExecuteSearch(null);
            KelMessageBox.Show($"Игра \"{SelectedGame.Title}\" успешно куплена!", "Успех");
        }
        public string BalanceDisplay
        {
            get
            {
                return $"{CurrentUser?.Balance.ToString("N2")} ₽";
            }
        }
        public void RefreshBalance()
        {
            OnPropertyChanged(nameof(BalanceDisplay));
        }
        private void ApplySort()
        {
            if (GamesProfVisible == null || !GamesProfVisible.Any()) return;

            IEnumerable<GameProfile> sorted;

            switch (SelectedSortOption)
            {
                case "Название (А-Я)":
                    sorted = GamesProfVisible.OrderBy(g => g.Title);
                    break;
                case "Название (Я-А)":
                    sorted = GamesProfVisible.OrderByDescending(g => g.Title);
                    break;
                case "Цена (по возрастанию)":
                    sorted = GamesProfVisible.OrderBy(g => g.Price);
                    break;
                case "Цена (по убыванию)":
                    sorted = GamesProfVisible.OrderByDescending(g => g.Price);
                    break;
                case "Рейтинг (высокий)":
                    sorted = GamesProfVisible.OrderByDescending(g => g.Rating);
                    break;
                case "Рейтинг (низкий)":
                    sorted = GamesProfVisible.OrderBy(g => g.Rating);
                    break;
                default:
                    return;
            }

            GamesProfVisible = new ObservableCollection<GameProfile>(sorted);
        }
        private void ExecuteSearch(object obj)
        {
            if (GameProfilesAll == null) return;

            IEnumerable<GameProfile> query = GameProfilesAll;

            if (!string.IsNullOrWhiteSpace(FilterTitle))
            {
                query = query.Where(g => g.Title != null &&
                                         g.Title.Contains(FilterTitle, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(FilterPublisher))
            {
                query = query.Where(g => g.Publisher != null &&
                                         g.Publisher.Contains(FilterPublisher, StringComparison.OrdinalIgnoreCase));
            }

            if (double.TryParse(FilterPriceMin, out double minPrice))
            {
                query = query.Where(g => g.Price >= minPrice);
            }

            if (double.TryParse(FilterPriceMax, out double maxPrice))
            {
                query = query.Where(g => g.Price <= maxPrice);
            }

            if (double.TryParse(FilterRating, out double minRating))
            {
                query = query.Where(g => g.Rating >= minRating);
            }

            var selectedGenres = AllGenres?.Where(x => x.IsSelected).Select(x => x.Name).ToList();

            if (selectedGenres != null && selectedGenres.Any())
            {
                query = query.Where(game =>
                {
                    if (game.Genre == null) return false;
                    return game.Genre.Intersect(selectedGenres).Any();
                });
            }
            if (CurrentUser != null)
            {
                if (SelectedLibraryFilterIndex == 1)
                {
                    query = query.Where(g => CurrentUser.OwnedGames.Contains(g.Title));
                }
                else if (SelectedLibraryFilterIndex == 2)
                {
                    query = query.Where(g => !CurrentUser.OwnedGames.Contains(g.Title));
                }
            }
            GamesProfVisible = new ObservableCollection<GameProfile>(query);

            ApplySort();
        }

        public void LoadProfiles()
        {
            string baseDir = AppContext.BaseDirectory;
            string pathGames = Path.Combine(baseDir, "Games");
            GameProfilesAll = new ObservableCollection<GameProfile>();

            if (Directory.Exists(pathGames))
            {
                foreach (string dirgame in Directory.EnumerateDirectories(pathGames))
                {
                    GameProfilesAll.Add(LoadProfile(dirgame));
                }
            }
            GamesProfVisible = new ObservableCollection<GameProfile>(GameProfilesAll);
            ApplySort();
        }
        public GameProfile LoadProfile(string path)
        {
            GameProfile result = null!;
            try
            {
                var gameStats = JsonHelper.ReadDictionary(Path.Combine(path, GPFiles.data));
                var gameGenre = JsonHelper.ReadList(Path.Combine(path, GPFiles.genre));

                result = new GameProfile
                {
                    Title = gameStats[GPAttributes.Title],
                    Description = gameStats[GPAttributes.Description],
                    DetDescr = gameStats[GPAttributes.DetDescr],
                    Rating = Convert.ToDouble(gameStats[GPAttributes.Rating]),
                    Publisher = gameStats[GPAttributes.Publisher],
                    Price = Convert.ToDouble(gameStats[GPAttributes.Price]),
                    PathPreview = Path.Combine(path, GPFiles.image),
                    Genre = new ObservableCollection<string>(gameGenre),
                    

                };
            }
            catch (Exception ex)
            {
                result  = new GameProfile { };
            }
            return result;
        }

        public void AllGenresSet()
        {
            var uniqueGenres = GameProfileHelper.GetUniqueGenres(GameProfilesAll!);

            AllGenres = new ObservableCollection<CheckableGenre>();
            foreach (var g in uniqueGenres)
            {
                AllGenres.Add(new CheckableGenre(g));
            }
            OnPropertyChanged("AllGenres");
        }

        private void ExecuteAddGameWindow(object obj)
        {
            DialogAddGame addGames = new DialogAddGame();
            addGames.Owner = Application.Current.MainWindow;
            bool? result = addGames.ShowDialog();
            if (result == true)
            {
                SaveGameProfile(addGames.DataContext as DialogAddGameVM);
            }
            else { }
        }
        private void ExecuteDelGameWindow(object obj)
        {
            DialogDelGame delGames = new DialogDelGame();
            delGames.Owner = Application.Current.MainWindow;
            bool? result = delGames.ShowDialog();
            if (result == true)
            {
                DeleteSelectedGameProfiles(delGames.DataContext as DialogDelGameVM);
            }
        }

        private void DeleteSelectedGameProfiles(DialogDelGameVM? ddgVM)
        {
            foreach (GameItem item in ddgVM.SelectedGames)
            {
                
                Directory.Delete(item.pathToGame, true);
                LoadProfiles();
                AllGenresSet();
                OnPropertyChanged("GameProfilesAll");
                OnPropertyChanged("GamesProfVisible");
            }
        }
        private void SaveGameProfile(DialogAddGameVM? dagVM)
        {
            if (dagVM == null) return;

            string finalTitle = string.IsNullOrWhiteSpace(dagVM.name) ? "gameName" : dagVM.name.Trim();
            string finalPublisher = string.IsNullOrWhiteSpace(dagVM.publisher) ? "someone" : dagVM.publisher.Trim();
            string finalDescription = string.IsNullOrWhiteSpace(dagVM.description) ? "this is game. Yay!" : dagVM.description.Trim();

            double finalRating = Math.Clamp(dagVM.rating ?? 1.0, 1.0, 5.0);
            double finalPrice = (dagVM.price == null || dagVM.price < 0) ? 0.0 : dagVM.price.Value;
            char[] invalidChars = Path.GetInvalidFileNameChars();

            string sanitizedTitle = string.Join("_", finalTitle.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries)).Trim();

            string baseFolderName = sanitizedTitle.Replace(" ", "_");

            if (string.IsNullOrWhiteSpace(baseFolderName))
            {
                baseFolderName = "Game_Profile";
            }

            string folderName = baseFolderName;
            string gamesRoot = "Games";
            int counter = 1;
            while (Directory.Exists(JsonHelper.ResolvePath(Path.Combine(gamesRoot, folderName))))
            {
                folderName = $"{baseFolderName}_{counter}";
                counter++;
            }

            string targetFolderPath = Path.Combine(gamesRoot, folderName);
            Directory.CreateDirectory(JsonHelper.ResolvePath(targetFolderPath));

            Dictionary<string, string> data = new Dictionary<string, string>
            {
                [GPAttributes.Title] = finalTitle,
                [GPAttributes.Price] = finalPrice.ToString(),
                [GPAttributes.Publisher] = finalPublisher,
                [GPAttributes.Description] = finalDescription,
                [GPAttributes.DetDescr] = string.IsNullOrWhiteSpace(dagVM.detDescr) ? finalDescription : dagVM.detDescr,
                [GPAttributes.Rating] = finalRating.ToString(),
            };

            List<string> genres = new List<string>(GameProfileHelper.ParseGenresFromString(dagVM.genres));

            JsonHelper.WriteDictionary($"{targetFolderPath}/data.json", data);
            JsonHelper.WriteList($"{targetFolderPath}/genre.json", genres);

            if (!string.IsNullOrEmpty(dagVM.PathToImage) && File.Exists(dagVM.PathToImage))
            {
                File.Copy(dagVM.PathToImage, JsonHelper.ResolvePath($"{targetFolderPath}/image.png"), true);
            }


            LoadProfiles();
            AllGenresSet();
            OnPropertyChanged("GameProfilesAll");
            OnPropertyChanged("GamesProfVisible");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
