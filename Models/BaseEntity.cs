namespace TheReelList_Lab2.Models;

public abstract class BaseEntity
{
    public string Id { get; set; }
    public bool IsDeleted { get; set; }      // Пункт 18: Soft Delete
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    protected BaseEntity()
    {
        Id = Guid.NewGuid().ToString();       // Пункт 2: Унікальний ID
        IsDeleted = false;
        CreatedAt = DateTime.Now;
    }
}