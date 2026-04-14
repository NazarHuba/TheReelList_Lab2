namespace TheReelList_Lab2.Models;

public class Movie : BaseEntity
{
    private string _title = string.Empty;
    private int _year;
    private int _rating;
    private string _status = string.Empty;
    private string _notes = string.Empty;

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("❌ Назва фільму не може бути порожньою");
            if (value.Length > 200)
                throw new ArgumentException("❌ Назва не може перевищувати 200 символів");
            _title = value.Trim();
        }
    }

    public int Year
    {
        get => _year;
        set
        {
            if (value < 1888 || value > DateTime.Now.Year + 2)
                throw new ArgumentException($"❌ Рік має бути між 1888 та {DateTime.Now.Year + 2}");
            _year = value;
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

    public Movie(string title, int year)
    {
        Title = title;
        Year = year;
        Rating = 1;
        Status = "Заплановано";
        Notes = string.Empty;
    }

    public override string ToString() => $"{Title} ({Year}) - Рейтинг: {Rating}/10";
}