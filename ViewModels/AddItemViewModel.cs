using TheReelList_Lab2.Models;

namespace TheReelList_Lab2.ViewModels;

public class AddItemViewModel : BaseViewModel
{
    private string _title = string.Empty;
    private int _year;
    private int _rating;
    private string _status = string.Empty;
    private string _notes = string.Empty;
    private string _itemType = string.Empty;
    private int _totalSeasons;
    private int _currentSeason;
    private int _currentEpisode;
    private int _duration;

    public string Title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(); ValidateTitle(); }
    }

    public int Year
    {
        get => _year;
        set { _year = value; OnPropertyChanged(); ValidateYear(); }
    }

    public int Rating
    {
        get => _rating;
        set { _rating = value; OnPropertyChanged(); ValidateRating(); }
    }

    public string Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }

    public string Notes
    {
        get => _notes;
        set { _notes = value; OnPropertyChanged(); }
    }

    public string ItemType
    {
        get => _itemType;
        set { _itemType = value; OnPropertyChanged(); }
    }

    public int TotalSeasons
    {
        get => _totalSeasons;
        set { _totalSeasons = value; OnPropertyChanged(); ValidateTotalSeasons(); }
    }

    public int CurrentSeason
    {
        get => _currentSeason;
        set { _currentSeason = value; OnPropertyChanged(); ValidateCurrentSeason(); }
    }

    public int CurrentEpisode
    {
        get => _currentEpisode;
        set { _currentEpisode = value; OnPropertyChanged(); }
    }

    public int Duration
    {
        get => _duration;
        set { _duration = value; OnPropertyChanged(); ValidateDuration(); }
    }

    public string TitleError { get; private set; } = string.Empty;
    public string YearError { get; private set; } = string.Empty;
    public string RatingError { get; private set; } = string.Empty;
    public string TotalSeasonsError { get; private set; } = string.Empty;
    public string CurrentSeasonError { get; private set; } = string.Empty;
    public string DurationError { get; private set; } = string.Empty;
    
    public bool HasErrors => !string.IsNullOrEmpty(TitleError) || 
                             !string.IsNullOrEmpty(YearError) ||
                             !string.IsNullOrEmpty(RatingError);

    public AddItemViewModel()
    {
        ItemType = "Movie";
        Status = "Заплановано";
        Rating = 1;
        Year = DateTime.Now.Year;
        TotalSeasons = 1;
        CurrentSeason = 1;
        CurrentEpisode = 1;
        Duration = 90;
    }

    private void ValidateTitle()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            TitleError = "❌ Назва не може бути порожньою";
        }
        else if (Title.Length > 200)
        {
            TitleError = "❌ Назва не може перевищувати 200 символів";
        }
        else
        {
            TitleError = string.Empty;
        }
        OnPropertyChanged(nameof(TitleError));
    }

    private void ValidateYear()
    {
        if (Year < 1888)
        {
            YearError = "❌ Рік не може бути раніше 1888";
        }
        else if (Year > DateTime.Now.Year + 2)
        {
            YearError = $"❌ Рік не може бути пізніше {DateTime.Now.Year + 2}";
        }
        else
        {
            YearError = string.Empty;
        }
        OnPropertyChanged(nameof(YearError));
    }

    private void ValidateRating()
    {
        if (Rating < 1 || Rating > 10)
        {
            RatingError = "❌ Рейтинг має бути від 1 до 10";
        }
        else
        {
            RatingError = string.Empty;
        }
        OnPropertyChanged(nameof(RatingError));
    }

    private void ValidateTotalSeasons()
    {
        if (TotalSeasons < 1)
        {
            TotalSeasonsError = "❌ Кількість сезонів має бути не менше 1";
        }
        else
        {
            TotalSeasonsError = string.Empty;
        }
        OnPropertyChanged(nameof(TotalSeasonsError));
    }

    private void ValidateCurrentSeason()
    {
        if (CurrentSeason < 1)
        {
            CurrentSeasonError = "❌ Поточний сезон не може бути менше 1";
        }
        else if (CurrentSeason > TotalSeasons && TotalSeasons > 0)
        {
            CurrentSeasonError = $"❌ Поточний сезон не може перевищувати {TotalSeasons}";
        }
        else
        {
            CurrentSeasonError = string.Empty;
        }
        OnPropertyChanged(nameof(CurrentSeasonError));
    }

    private void ValidateDuration()
    {
        if (Duration < 1)
        {
            DurationError = "❌ Тривалість має бути більше 0 хвилин";
        }
        else if (Duration > 600)
        {
            DurationError = "❌ Тривалість не може перевищувати 600 хвилин (10 годин)";
        }
        else
        {
            DurationError = string.Empty;
        }
        OnPropertyChanged(nameof(DurationError));
    }

    public Movie? CreateMovie()
    {
        if (HasErrors)
        {
            ErrorMessage = "Будь ласка, виправте помилки валідації";
            return null;
        }

        try
        {
            var movie = new Movie(Title.Trim(), Year);
            movie.Rating = Rating;
            movie.Status = Status;
            movie.Notes = Notes?.Trim() ?? string.Empty;
            return movie;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Помилка створення фільму: {ex.Message}";
            return null;
        }
    }

    public TVSeries? CreateTVSeries()
    {
        if (HasErrors)
        {
            ErrorMessage = "Будь ласка, виправте помилки валідації";
            return null;
        }

        try
        {
            var series = new TVSeries(Title.Trim(), Year, TotalSeasons);
            series.Rating = Rating;
            series.Status = Status;
            series.Notes = Notes?.Trim() ?? string.Empty;
            series.CurrentSeason = CurrentSeason;
            series.CurrentEpisode = CurrentEpisode;
            return series;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Помилка створення серіалу: {ex.Message}";
            return null;
        }
    }

    public async Task<bool> ConfirmSave()
    {
        Console.WriteLine($"💾 Зберегти '{Title.Trim()}'? (так/ні)");
        var response = await Task.Run(() => Console.ReadLine());
        return response?.ToLower() == "так";
    }

    public void ResetForm()
    {
        Title = string.Empty;
        Year = DateTime.Now.Year;
        Rating = 1;
        Status = "Заплановано";
        Notes = string.Empty;
        TotalSeasons = 1;
        CurrentSeason = 1;
        CurrentEpisode = 1;
        Duration = 90;
        
        TitleError = string.Empty;
        YearError = string.Empty;
        RatingError = string.Empty;
        TotalSeasonsError = string.Empty;
        CurrentSeasonError = string.Empty;
        DurationError = string.Empty;
        
        Console.WriteLine("🔄 Форму додавання очищено");
    }

    public async Task DemoAddMovie()
    {
        Title = "   Інтерстеллар   ";
        Year = 2014;
        Rating = 10;
        Status = "Переглянуто";
        Notes = "  Шедевр Нолана  ";
        
        if (await ConfirmSave())
        {
            var movie = CreateMovie();
            if (movie != null)
            {
                Console.WriteLine($"✅ Додано до колекції: {movie}");
                ResetForm();
            }
        }
    }
}