using System.Text.RegularExpressions;

namespace TheReelList_Lab2.Models;

public class User : BaseEntity
{
    private string _name = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("❌ Ім'я не може бути порожнім");
            if (value.Length > 100)
                throw new ArgumentException("❌ Ім'я не може перевищувати 100 символів");
            _name = value.Trim();
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("❌ Email не може бути порожнім");
            if (!Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("❌ Невірний формат email");
            _email = value.Trim().ToLower();
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("❌ Пароль не може бути порожнім");
            if (value.Length < 6)
                throw new ArgumentException("❌ Пароль повинен мати мінімум 6 символів");
            _password = value;
        }
    }

    public User(string name, string email, string password)
    {
        Name = name;
        Email = email;
        Password = password;
    }

    public override string ToString() => $"{Name} ({Email})";
}