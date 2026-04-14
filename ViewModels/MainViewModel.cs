using TheReelList_Lab2.Models;
using TheReelList_Lab2.Services;

namespace TheReelList_Lab2.ViewModels;

public class MainViewModel : BaseViewModel
{
    private List<Movie> _movies;
    private List<TVSeries> _series;
    private List<WatchItem> _watchlist;
    private readonly SearchService _searchService;
    private string _searchQuery;

    public List<Movie> Movies
    {
        get => _movies;
        set
        {
            _movies = value;
            IsEmpty = _movies.Count == 0 && _series.Count == 0;
            OnPropertyChanged();
        }
    }

    public List<TVSeries> Series
    {
        get => _series;
        set
        {
            _series = value;
            IsEmpty = _movies.Count == 0 && _series.Count == 0;
            OnPropertyChanged();
        }
    }

    public List<WatchItem> Watchlist
    {
        get => _watchlist;
        set { _watchlist = value; OnPropertyChanged(); }
    }

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            _searchQuery = value;
            OnPropertyChanged();
            PerformSearch();  // Пункт 19: Автоматичне оновлення при зміні пошуку
        }
    }

    public MainViewModel()
    {
        _searchService = new SearchService();
        _movies = new List<Movie>();
        _series = new List<TVSeries>();
        _watchlist = new List<WatchItem>();
        _searchQuery = string.Empty;
        
        LoadSampleData();
    }

    private void LoadSampleData()
    {
        var movie = new Movie("Інтерстеллар", 2014);
        movie.Rating = 10;
        movie.Status = "Переглянуто";
        Movies.Add(movie);

        var series = new TVSeries("Останні з нас", 2023, 2);
        series.Rating = 9;
        series.Status = "В процесі";
        series.CurrentSeason = 1;
        series.CurrentEpisode = 4;
        Series.Add(series);
    }

    // Пункт 14: Форматування даних для UI
    public string GetFormattedDate(DateTime date)
    {
        return date.ToString("dd.MM.yyyy HH:mm");
    }

    public string GetMovieCountInfo()
    {
        return $"📽️ Фільми: {Movies.Count}";
    }

    public string GetSeriesCountInfo()
    {
        return $"📺 Серіали: {Series.Count}";
    }

    // Пункт 6 з групи 1: Норма споживання (для трекера)
    public double CalculateDailyWaterNorm(double weightKg)
    {
        // 30-40 мл на кг ваги
        return weightKg * 35;
    }

    private void PerformSearch()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            LoadSampleData();
            return;
        }

        SafeExecute(() =>
        {
            var filtered = _searchService.SearchMovies(_movies, SearchQuery);
            Movies = filtered;
        }, "пошуку");
    }

    // Пункт 6: Підтвердження видалення
    public async Task<bool> ConfirmDeletion(string itemName)
    {
        Console.WriteLine($"⚠️ Ви дійсно хочете видалити '{itemName}'? (так/ні)");
        var response = Console.ReadLine();
        return response?.ToLower() == "так";
    }

    public void DeleteMovie(string movieId)
    {
        SafeExecute(async () =>
        {
            var movie = Movies.FirstOrDefault(m => m.Id == movieId);
            if (movie != null && await ConfirmDeletion(movie.Title))
            {
                // Пункт 18: Soft Delete
                movie.IsDeleted = true;
                Movies.Remove(movie);
                Console.WriteLine($"✅ Фільм '{movie.Title}' видалено");
            }
        }, "видалення фільму");
    }

    // Пункт 7 з групи 1: Заборона дублікатів
    public bool AddToWatchlist(WatchItem item)
    {
        if (_watchlist.Any(w => w.Title.Equals(item.Title, StringComparison.OrdinalIgnoreCase)))
        {
            ErrorMessage = "❌ Цей елемент вже є у списку перегляду";
            return false;
        }
        
        _watchlist.Add(item);
        return true;
    }

    // Пункт 3 з групи 1: Сортування за пріоритетом
    public List<WatchItem> GetSortedWatchlistByPriority()
    {
        return _watchlist.OrderByDescending(w => w.Priority).ThenBy(w => w.CreatedAt).ToList();
    }

    // Пункт 4 з групи 1: Розрахунок стріку (безперервних днів)
    public int CalculateStreak(List<bool> dailyCompletions)
    {
        int streak = 0;
        for (int i = dailyCompletions.Count - 1; i >= 0; i--)
        {
            if (dailyCompletions[i])
                streak++;
            else
                break;
        }
        return streak;
    }
}