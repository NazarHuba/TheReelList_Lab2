using System;

namespace TheReelList_Lab2.Models;

public enum Priority
{
    Низький = 1,
    Середній = 2,
    Високий = 3
}

public class WatchItem : BaseEntity
{
    private string _title = string.Empty;  // Ініціалізуємо
    private Priority _priority;
    private bool _isCompleted;

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("❌ Назва не може бути порожньою");
            _title = value.Trim();
        }
    }

    public Priority Priority
    {
        get => _priority;
        set => _priority = value;
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            _isCompleted = value;
            if (value)
                CompletedAt = DateTime.Now;
        }
    }

    public DateTime? CompletedAt { get; private set; }
    public DateTime? DueDate { get; set; }

    public WatchItem(string title, Priority priority = Priority.Середній)
    {
        Title = title;
        Priority = priority;
        IsCompleted = false;
    }

    public bool IsOverdue()
    {
        return DueDate.HasValue && DueDate < DateTime.Now && !IsCompleted;
    }
}