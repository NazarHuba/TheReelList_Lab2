using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TheReelList_Lab2.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool _isBusy;
    private string _errorMessage = string.Empty;  // Ініціалізуємо
    private bool _isEmpty;

    public bool IsBusy
    {
        get => _isBusy;
        set { _isBusy = value; OnPropertyChanged(); }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { _errorMessage = value; OnPropertyChanged(); }
    }

    public bool IsEmpty
    {
        get => _isEmpty;
        set { _isEmpty = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // Змінюємо protected на public
    public async Task SafeExecuteAsync(Func<Task> action, string errorContext)
    {
        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            await action();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"❌ Помилка при {errorContext}: {ex.Message}";
            Console.WriteLine(ErrorMessage);
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Змінюємо protected на public
    public void SafeExecute(Action action, string errorContext)
    {
        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            action();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"❌ Помилка при {errorContext}: {ex.Message}";
            Console.WriteLine(ErrorMessage);
        }
        finally
        {
            IsBusy = false;
        }
    }
    
    // Перевантажений метод для Func з поверненням значення
    public T? SafeExecute<T>(Func<T> action, string errorContext)
    {
        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            return action();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"❌ Помилка при {errorContext}: {ex.Message}";
            Console.WriteLine(ErrorMessage);
            return default;
        }
        finally
        {
            IsBusy = false;
        }
    }
}