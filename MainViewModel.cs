using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MovieOption
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ITMDBService _tmdbService;
        private string _applicationTitle = "Movie Picker";
        private ObservableCollection<Movie> _popularMovies = new ObservableCollection<Movie>();
        private bool _isLoading;
        private string _searchQuery;
        public RelayCommand<Movie> AddReviewCommand { get; }

        //wow ril iznen
        public MainViewModel(ITMDBService tmdbService)
        {
            _tmdbService = tmdbService;
            SearchMoviesCommand = new RelayCommand(async () => await SearchMoviesAsync());
            ShowMovieDetailsCommand = new RelayCommand<Movie>(ShowMovieDetails);
            RefreshDataCommand = new RelayCommand(async () => await RefreshDataAsync());


            _ = LoadInitialDataAsync();
        }

        public string ApplicationTitle
        {
            get => _applicationTitle;
            set
            {
                _applicationTitle = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Movie> PopularMovies
        {
            get => _popularMovies;
            set
            {
                _popularMovies = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                _searchQuery = value;
                OnPropertyChanged();
            }
        }

  
        public RelayCommand SearchMoviesCommand { get; }
        public RelayCommand<Movie> ShowMovieDetailsCommand { get; }
        public RelayCommand RefreshDataCommand { get; }

        private async Task LoadInitialDataAsync()
{
    if (IsLoading) return;

    IsLoading = true;
    System.Diagnostics.Debug.WriteLine($"начало: {DateTime.Now:HH:mm:ss} ===");

    try
    {
        
        System.Diagnostics.Debug.WriteLine("вызов ");
        
        var movies = await _tmdbService.GetPopularMoviesAsync();
        
        System.Diagnostics.Debug.WriteLine($"2. Получено фильмов: {movies?.Count ?? -1}");

        PopularMovies.Clear();

        if (movies != null && movies.Count > 0)
        {
            foreach (var movie in movies)
            {
                PopularMovies.Add(movie);
            }
            System.Diagnostics.Debug.WriteLine($"3. Успешно добавлено в UI: {PopularMovies.Count} фильмов");
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("фильмы пустые");
            
            var fallback = new List<Movie>
            {
                new Movie { Title = "Фильм 1", Overview = "Описание 1", ReleaseDate = DateTime.Now },
                new Movie { Title = "Фильм 2", Overview = "Описание 2", ReleaseDate = DateTime.Now },
                new Movie { Title = "Фильм 3", Overview = "Описание 3", ReleaseDate = DateTime.Now }
            };
            
            foreach (var movie in fallback)
            {
                PopularMovies.Add(movie);
            }
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"5. ОШИБКА: {ex.Message}");
        System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
        
        PopularMovies.Clear();
        PopularMovies.Add(new Movie 
        { 
            Title = "Данные загружаются", 
            Overview = "Пожалуйста подождите" 
        });
    }
    finally
    {
        IsLoading = false;
        System.Diagnostics.Debug.WriteLine($"завершение загрузки: {DateTime.Now:HH:mm:ss} ===");
    }
}

        private async Task SearchMoviesAsync()
        {
            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                System.Diagnostics.Debug.WriteLine("пустой запрос поиска");
                await LoadInitialDataAsync();
                return;
            }

            IsLoading = true;

            System.Diagnostics.Debug.WriteLine($"поиск запущен: '{SearchQuery}' ===");

            try
            {
                var movies = await _tmdbService.SearchMoviesAsync(SearchQuery);

                System.Diagnostics.Debug.WriteLine($"Найдено фильмов: {movies?.Count ?? 0}");

                PopularMovies.Clear();

                if (movies != null && movies.Count > 0)
                {
                    foreach (var movie in movies)
                    {
                        PopularMovies.Add(movie);
                        System.Diagnostics.Debug.WriteLine($"Добавлен результат: '{movie.Title}'");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Результаты поиска пустые");
                    PopularMovies.Add(new Movie
                    {
                        Title = $"Не найдено фильмов по запросу: '{SearchQuery}'",
                        Overview = "Попробуйте другой запрос",
                        ReleaseDate = DateTime.Now
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ошикба: {ex.Message}");

                PopularMovies.Clear();
                PopularMovies.Add(new Movie
                {
                    Title = "Ошибка поиска",
                    Overview = ex.Message,
                    ReleaseDate = DateTime.Now
                });
            }
            finally
            {
                IsLoading = false;
                System.Diagnostics.Debug.WriteLine("поиск завершен");
            }
        }

        private void ShowMovieDetails(Movie movie)
        {
            if (movie != null)
            {
                System.Diagnostics.Debug.WriteLine($"Выбран фильм: {movie.Title}");
               
            }
        }

        private async Task RefreshDataAsync()
        {
            await LoadInitialDataAsync();
        }

    
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

 
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object parameter) => _execute();

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool> _canExecute;

        public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke((T)parameter) ?? true;

        public void Execute(object parameter) => _execute((T)parameter);

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}