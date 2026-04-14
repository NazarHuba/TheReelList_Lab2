using System.Text.RegularExpressions;

namespace TheReelList_Lab2.Services;

public static class ValidationService
{
    // Пункт 1: Валідація обов'язкових полів
    public static bool IsNotEmpty(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            Console.WriteLine($"❌ {fieldName} не може бути порожнім");
            return false;
        }
        return true;
    }

    // Пункт 3: Обмеження числових значень
    public static bool IsNotNegative(double value, string fieldName)
    {
        if (value < 0)
        {
            Console.WriteLine($"❌ {fieldName} не може бути від'ємним");
            return false;
        }
        return true;
    }

    // Пункт 4: Валідація формату Email
    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;
        
        var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        return regex.IsMatch(email);
    }

    // Пункт 5: Логіка дат
    public static bool IsNotFutureDate(DateTime date, string fieldName)
    {
        if (date > DateTime.Now)
        {
            Console.WriteLine($"❌ {fieldName} не може бути в майбутньому");
            return false;
        }
        return true;
    }

    public static bool IsNotPastDate(DateTime date, string fieldName)
    {
        if (date < DateTime.Now)
        {
            Console.WriteLine($"❌ {fieldName} не може бути в минулому");
            return false;
        }
        return true;
    }

    // Пункт 7: Обмеження довжини тексту
    public static bool IsLengthValid(string text, int maxLength, string fieldName)
    {
        if (text.Length > maxLength)
        {
            Console.WriteLine($"❌ {fieldName} не може перевищувати {maxLength} символів");
            return false;
        }
        return true;
    }

    // Пункт 20: Валідація діапазону
    public static bool IsInRange(int value, int min, int max, string fieldName)
    {
        if (value < min || value > max)
        {
            Console.WriteLine($"❌ {fieldName} має бути від {min} до {max}");
            return false;
        }
        return true;
    }
}