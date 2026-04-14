namespace TheReelList_Lab2.Models;

public class TVSeries : BaseEntity
{
    private string _title = string.Empty;
    private int _startYear;
    private int _rating;
    private int _currentSeason;
    private int _currentEpisode;
    private int _totalSeasons;
    private string _status = string.Empty;
    private string _notes = string.Empty;

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("❌ Назва серіалу не може бути порожньою");
            _title = value.Trim();
        }
    }

    public int StartYear
    {
        get => _startYear;
        set
        {
            if (value < 1900 || value > DateTime.Now.Year + 2)
                throw new ArgumentException($"❌ Рік має бути між 1900 та {DateTime.Now.Year + 2}");
            _startYear = value;
        }
    }

    public int Rating
    {
        get => _rating;
        set
        {
            if (value < 1 || value > 10)
                throw new ArgumentException("❌ Рейтинг має бути від 1 до 10");
            _rating = value;
        }
    }

    public int TotalSeasons
    {
        get => _totalSeasons;
        set
        {
            if (value < 1)
                throw new ArgumentException("❌ Кількість сезонів має бути не менше 1");
            _totalSeasons = value;
        }
    }

    public int CurrentSeason
    {
        get => _currentSeason;
        set
        {
            if (value < 1 || value > TotalSeasons)
                throw new ArgumentException($"❌ Сезон має бути від 1 до {TotalSeasons}");
            _currentSeason = value;
        }
    }

    public int CurrentEpisode
    {
        get => _currentEpisode;
        set => _currentEpisode = value < 1 ? 1 : value;
    }

    public string Status
    {
        get => _status;
        set => _status = value ?? "Заплановано";
    }

    public string Notes
    {
        get => _notes;
        set => _notes = value ?? string.Empty;
    }

    public TVSeries(string title, int startYear, int totalSeasons)
    {
        Title = title;
        StartYear = startYear;
        TotalSeasons = totalSeasons;
        Rating = 1;
        CurrentSeason = 1;
        CurrentEpisode = 1;
        Status = "Заплановано";
        Notes = string.Empty;
    }

    public double GetProgressPercentage()
    {
        int totalEpisodes = TotalSeasons * 10;
        int watchedEpisodes = (CurrentSeason - 1) * 10 + CurrentEpisode;
        return Math.Round((double)watchedEpisodes / totalEpisodes * 100, 1);
    }

    public string GetProgressString() => $"{CurrentSeason} сезон, {CurrentEpisode} серія ({GetProgressPercentage()}%)";

    public void CheckIfOverdue()
    {
        if (Status == "В процесі" && DateTime.Now > CreatedAt.AddDays(30))
        {
            Status = "Прострочено";
        }
    }

    public override string ToString() => $"{Title} ({StartYear}) - {GetProgressString()}";
}